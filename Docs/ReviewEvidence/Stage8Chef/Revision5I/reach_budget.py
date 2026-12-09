"""Compute pose-specific reach and the no-sliding stance chord."""

import argparse
import csv
import gzip
import math
from collections import defaultdict
from itertools import groupby
from pathlib import Path
from statistics import median

def report(source, result):
    rows = defaultdict(list)
    flight = defaultdict(lambda: [0, 0])
    wanted = {"walk", "speed_change", "turn_right", "turn_left", "reverse_back", "sprint", "sprint_stop"}
    def sample_key(row):
        return row["kg"], row["repeat"], row["frame"]

    for _, sample_pair in groupby(csv.DictReader(source), sample_key):
        pair = list(sample_pair)
        if len(pair) != 2:
            raise ValueError(f"Incomplete per-frame pair: {pair[0]['frame']}")
        if pair[0]["phase"] not in wanted:
            continue
        group = int(pair[0]["kg"]), pair[0]["phase"]
        if group[1] == "sprint":
            flight[group][0] += int(all(row["controller_grounded"] == row["floor_hit"] == "1"
                and row["planted"] == "0" and row["anim_state"] == "Sprint"
                    and float(row["sole_clearance_m"]) > .03 for row in pair))
            flight[group][1] += int(any(row["planted"] == "1" and row["floor_hit"] == "1"
                and float(row["sole_clearance_m"]) > .03 for row in pair))
        for row, other in (pair, pair[::-1]):
            if any(row[key] != "1" for key in ("floor_hit", "controller_grounded", "planted")):
                continue
            speed = math.hypot(float(row["velocity_x"]), float(row["velocity_z"]))
            if speed <= .12:
                continue
            reach = float(row["max_reach_m"])
            dy = float(row["hip_y"]) - float(row["target_y"])
            horizontal = math.sqrt(max(0, reach * reach - dy * dy))
            yaw = float(row["yaw_deg_s"]) * math.pi / 180
            hip_x = float(row["hip_x"]) - float(row["root_x"])
            hip_z = float(row["hip_z"]) - float(row["root_z"])
            lever = math.hypot(hip_x, hip_z)
            travel = speed * .095
            angle = max(-math.pi, min(math.pi, yaw * .095))
            turning = 2 * lever * math.sin(abs(angle) / 2)
            dx = float(row["velocity_x"]) * .095 + (math.cos(angle) - 1) * hip_x + math.sin(angle) * hip_z
            dz = float(row["velocity_z"]) * .095 - math.sin(angle) * hip_x + (math.cos(angle) - 1) * hip_z
            projected_travel = math.hypot(dx, dz)
            other_swing = float(other["pivot_remaining_s"]) or float(other["gait_estimated_remaining_s"])
            rows[group].append((reach / .994, horizontal, speed, travel, turning,
                                    max(0, travel + turning - 2 * horizontal), projected_travel,
                                float(row["margin_m"]), other_swing))

    writer = csv.writer(result, lineterminator="\n")
    writer.writerow(("kg", "phase", "samples", "median_leg_m", "median_one_sided_horizontal_m",
                     "median_root_mps", "peak_root_mps", "median_required_travel_95ms_m",
                     "peak_yaw_hip_travel_95ms_m", "max_conservative_chord_shortfall_m",
                     "peak_projected_combined_hip_travel_95ms_m",
                     "plant_samples", "planted_overreach_samples", "max_planted_reach_deficit_m",
                     "theoretical_min_steps_per_s_at_medians", "max_support_s_at_medians",
                     "reference_swing_s", "median_other_remaining_swing_s",
                     "sprint_unclaimed_flight_frames", "sprint_raised_claimed_support_frames"))
    for (kg, phase), group in sorted(rows.items()):
        length, horizontal, speed, travel, yaw, short, projected, margins, swing = zip(*group)
        chord = 2 * median(horizontal)
        med_speed = median(speed)
        writer.writerow((kg, phase, len(group), median(length), median(horizontal), med_speed, max(speed),
                         median(travel), max(yaw), max(short), max(projected), len(margins),
                         sum(m < 0 for m in margins), -min(0, min(margins, default=0)),
                         med_speed / chord if chord else "", chord / med_speed, .095,
                         median([value for value in swing if value > 0] or [0]), *flight[kg, phase]))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("diagnostics", type=Path)
    parser.add_argument("report", type=argparse.FileType("w", encoding="utf-8"))
    args = parser.parse_args()
    path = args.diagnostics
    opener = gzip.open if path.suffix == ".gz" else open
    with opener(path, "rt", encoding="utf-8-sig", newline="") as source:
        report(source, args.report)


if __name__ == "__main__":
    main()
