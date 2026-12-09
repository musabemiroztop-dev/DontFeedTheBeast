"""Classify real Sprint samples using both soles and the claimed stance."""

import argparse
import csv
from collections import defaultdict
from itertools import groupby
from pathlib import Path


def classify(pair):
    if len(pair) != 2 or {row["foot"] for row in pair} != {"Foot.L", "Foot.R"}:
        raise ValueError("Sprint frame lacks paired feet")
    if any(row["floor_hit"] != "1" or row["controller_grounded"] != "1" for row in pair):
        return "unknown"
    heights = [float(row["sole_clearance_m"]) for row in pair]
    support = [height for row, height in zip(pair, heights) if row["clip_support"] == "1"]
    if any(abs(height) > .03 for height in support):
        return "invalid_claimed_support"
    if support:
        return "valid_claimed_support"
    if all(height > .03 for height in heights):
        return ("unclaimed_airborne" if all(row["anim_state"] == "Sprint" for row in pair)
                else "airborne_outside_sprint")
    return "no_claimed_support"


def summarize(path):
    counts = defaultdict(lambda: defaultdict(int))
    intervals = defaultdict(lambda: [None, 0.0])
    airborne = ("unclaimed_airborne", "airborne_outside_sprint")
    with path.open(newline="", encoding="utf-8-sig") as source:
        rows = (row for row in csv.DictReader(source) if row["phase"] in ("sprint", "sprint_stop"))
        def key(row):
            return int(row["target_kg"]), int(row["repetition"]), row["phase"], row["frame"]

        for (kg, repetition, phase, _), sample in groupby(rows, key):
            pair = list(sample)
            kind = classify(pair)
            trial = kg, repetition, phase
            counts[trial][kind] += 1
            clock = float(pair[0]["game_time_s"])
            for category in airborne:
                interval = intervals[trial, category]
                if kind == category:
                    if interval[0] is None or clock - interval[0][1] > .05:
                        interval[0] = (clock, clock)
                    start, _ = interval[0]
                    interval[0] = start, clock
                    interval[1] = max(interval[1], clock - start)
                else:
                    interval[0] = None
    return counts, intervals


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    parser.add_argument("inputs", nargs="+", type=Path)
    args = parser.parse_args()
    with args.output.open("w", newline="", encoding="utf-8") as output:
        writer = csv.writer(output, lineterminator="\n")
        writer.writerow(("run", "kg", "repeat", "phase", "class", "frames", "max_sampled_airborne_ms"))
        for path in args.inputs:
            trials, intervals = summarize(path)
            for key, counts in sorted(trials.items()):
                writer.writerows((path.parent.name, *key, kind, count,
                                  round(intervals[key, kind][1] * 1000, 3)
                                  if kind in ("unclaimed_airborne", "airborne_outside_sprint") else "")
                                 for kind, count in sorted(counts.items()))


if __name__ == "__main__":
    main()
