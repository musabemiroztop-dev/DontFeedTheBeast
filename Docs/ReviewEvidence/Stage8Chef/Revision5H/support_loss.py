"""Extract paired per-frame diagnostics around the first support violation."""

import argparse
import csv
import math
from collections import defaultdict
from pathlib import Path


def time_to_limit(row):
    """Seconds until the fixed target exceeds reach at the recorded velocity."""
    hip = [float(row[f"hip_{axis}"]) for axis in "xyz"]
    target = [float(row[f"target_{axis}"]) for axis in "xyz"]
    velocity = [float(row[f"velocity_{axis}"]) for axis in "xyz"]
    yaw_rate = math.radians(float(row["yaw_deg_s"]))
    # Horizontal hip motion from the measured yaw around the character root.
    velocity[0] += yaw_rate * (hip[2] - float(row["root_z"]))
    velocity[2] -= yaw_rate * (hip[0] - float(row["root_x"]))
    offset = [h - p for h, p in zip(hip, target)]
    a = sum(v * v for v in velocity)
    b = 2 * sum(p * v for p, v in zip(offset, velocity))
    c = sum(p * p for p in offset) - float(row["max_reach_m"]) ** 2
    if c >= 0:
        return 0.0
    if a < 1e-8:
        return ""
    return (-b + math.sqrt(b * b - 4 * a * c)) / (2 * a)


def physical_contact(row):
    return row["controller_grounded"] == row["floor_hit"] == "1" and abs(float(row["sole_clearance_m"])) <= .03


def violation(pair):
    support = [row for row in pair if row["planted"] == "1"]
    if any(row["controller_grounded"] != "1" for row in pair):
        return ""
    if any(row["pivot"] == "1" for row in pair) and not any(physical_contact(row) for row in support):
        return "pivot_without_opposite_support"
    if any(row["floor_hit"] == "1" and float(row["sole_clearance_m"]) > .03 for row in support):
        return "planted_above_30mm"
    if any(float(row["margin_m"]) < 0 for row in support):
        return "planted_target_out_of_reach"
    return ""


def capture(source):
    trials = defaultdict(lambda: defaultdict(list))
    for row in csv.DictReader(source):
        trials[row["kg"], row["repeat"]][int(row["frame"])].append(row)
    for (kg, _repeat), series in sorted(trials.items()):
        frames = [pair for _, pair in sorted(series.items())]
        for pair in frames:
            if len(pair) != 2 or {r["foot"] for r in pair} != {"Foot.L", "Foot.R"}:
                raise ValueError(f"Incomplete pair in frame {pair[0]['frame']}")
        phase = "turn_left" if kg == "1000" else "sprint"
        requested = [pair for pair in frames if pair[0]["phase"] == phase]
        events = [(pair, violation(pair)) for pair in requested]
        event, reason = next(
            ((pair, reason) for pair, reason in events if reason in
             ("pivot_without_opposite_support", "planted_above_30mm")),
            next(((pair, reason) for pair, reason in events if reason), (requested[0], "no_violation")),
        )
        # If the turn command begins with an exhausted anchor, backtrack
        # through the same continuous violation to its onset.
        position = frames.index(event)
        start = float(event[0]["real_s"])
        while position > 0 and violation(frames[position - 1]) == reason:
            prior = frames[position - 1][0]
            if int(frames[position][0]["frame"]) - int(prior["frame"]) != 1:
                break
            if start - float(prior["real_s"]) > .25:
                break
            position -= 1
        event = frames[position]
        center = float(event[0]["real_s"])
        landings = {}
        for foot in ("Foot.L", "Foot.R"):
            last = None
            landing = None
            for pair in reversed(frames):
                row = next(row for row in pair if row["foot"] == foot)
                if last is not None and int(row["frame"]) + 1 != last:
                    landing = None
                if physical_contact(row):
                    landing = float(row["game_s"])
                landings[foot, row["frame"]] = landing
                last = int(row["frame"])
        for pair in frames:
            any_contact = any(physical_contact(row) for row in pair)
            flagged = any(row["planted"] == "1" for row in pair)
            flight = not flagged and not any_contact and all(row["anim_state"] == "Sprint" for row in pair)
            for row in pair:
                offset = float(row["real_s"]) - center
                if abs(offset) > .25:
                    continue
                swing = float(row["pivot_remaining_s"]) or float(row["gait_estimated_remaining_s"])
                observed = landings[row["foot"], row["frame"]]
                reach = time_to_limit(row)
                yield dict(row, offset_ms=f"{offset * 1000:.3f}", event=reason,
                           physical_contact=int(physical_contact(row)),
                           sprint_without_claimed_stance=int(flight),
                           predicted_reach_s=reach,
                           estimated_landing_game_s=float(row["game_s"]) + swing if swing else "",
                           observed_contact_game_s="" if observed is None else observed)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("input", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    with args.input.open(newline="", encoding="utf-8-sig") as source:
        rows = list(capture(source))
    with args.output.open("w", newline="", encoding="utf-8") as dest:
        writer = csv.DictWriter(dest, fieldnames=list(rows[0]), lineterminator="\n")
        writer.writeheader()
        writer.writerows(rows)


if __name__ == "__main__":
    main()
