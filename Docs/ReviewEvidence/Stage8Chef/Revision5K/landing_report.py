"""Report sampled touchdown travel and sprint flight separately from support."""

import argparse
import csv
import gzip
import math
from collections import defaultdict
from itertools import groupby
from pathlib import Path
from statistics import median


def physical_contact(row):
    return row["floor_hit"] == row["controller_grounded"] == "1" and abs(float(row["sole_clearance_m"])) <= .03


def rows(path):
    opener = gzip.open if path.suffix == ".gz" else open
    with opener(path, "rt", newline="", encoding="utf-8-sig") as source:
        yield from csv.DictReader(source)


def summarize(path):
    trial = defaultdict(list)
    for row in rows(path):
        trial[int(row["target_kg"]), int(row["repetition"])].append(row)
    for (kg, repeat), samples in sorted(trial.items()):
        feet = {}
        metrics = defaultdict(lambda: [[], [], 0, 0, 0, 0.0])
        flight_start = None
        previous_phase = None
        previous_time = None
        for frame, entries in groupby(samples, lambda row: row["frame"]):
            pair = list(entries)
            if len(pair) != 2 or len({row["foot"] for row in pair}) != 2:
                raise ValueError(f"{path}: invalid foot pair at {frame}")
            row = pair[0]
            phase = row["phase"]
            now = float(row["game_time_s"])
            if phase != previous_phase or (previous_time is not None and now - previous_time > .05):
                flight_start = None
                feet.clear()
            previous_phase, previous_time = phase, now
            stats = metrics[phase]
            root = float(row["root_x"]), float(row["root_z"])
            for foot in pair:
                key = foot["foot"]
                contact = physical_contact(foot)
                sole = float(foot["sole_x"]), float(foot["sole_z"])
                last_contact, previous_touchdown = feet.get(key, (None, None))
                if contact and last_contact is False:
                    stats[0].append(math.dist(sole, root))
                    if previous_touchdown is not None:
                        stats[1].append(math.dist(sole, previous_touchdown))
                    previous_touchdown = sole
                elif contact and previous_touchdown is None:
                    previous_touchdown = sole
                feet[key] = contact, previous_touchdown
            floor = all(row["floor_hit"] == row["controller_grounded"] == "1" for row in pair)
            claimed_high = floor and any(row["clip_support"] == "1" and
                                           abs(float(row["sole_clearance_m"])) > .03 for row in pair)
            air = floor and all(float(row["sole_clearance_m"]) > .03 for row in pair)
            flight = air and phase == "sprint" and all(
                row["clip_support"] == "0" and row["anim_state"] == "Sprint" for row in pair
            )
            stats[2] += claimed_high
            stats[3] += flight
            stats[4] += air and not flight
            if air and not flight:
                if flight_start is None:
                    flight_start = now
                stats[5] = max(stats[5], now - flight_start)
            else:
                flight_start = None

        for phase, values in sorted(metrics.items()):
            landings, strides, high, flight, unexpected, longest = values
            yield (kg, repeat, phase, len(landings), median(landings) if landings else "",
                   median(strides) if strides else "", high, flight, unexpected, round(longest * 1000, 3))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    parser.add_argument("captures", type=Path, nargs="+")
    args = parser.parse_args()
    with args.output.open("w", encoding="utf-8", newline="") as output:
        writer = csv.writer(output, lineterminator="\n")
        writer.writerow(("run", "kg", "repeat", "phase", "landings", "median_root_to_sole_m",
                         "median_same_foot_stride_m", "invalid_claimed_support_frames",
                         "sprint_flight_candidate_frames", "unsupported_airborne_frames",
                         "longest_unsupported_airborne_ms"))
        for path in args.captures:
            label = path.parent.name if path.suffix == ".csv" else path.name.removesuffix("-frames.csv.gz")
            writer.writerows((label, *row) for row in summarize(path))


if __name__ == "__main__":
    main()
