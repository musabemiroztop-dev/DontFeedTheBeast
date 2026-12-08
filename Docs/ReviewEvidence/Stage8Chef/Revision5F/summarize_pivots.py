"""Report actual support clearance and pivot handoffs from paired Gameplay captures."""
import argparse
import csv
from collections import defaultdict
from pathlib import Path


def summarize(path):
    frames = defaultdict(list)
    results = defaultdict(lambda: [0, 0, 0, 0, None, None, 0])
    with path.open(newline="", encoding="utf-8-sig") as source:
        for row in csv.DictReader(source):
            key = (row["variant"], int(row["target_kg"]), int(row["repetition"]), row["phase"])
            frames[(*key, row["frame"])].append(row)
    for (*key, _), feet in frames.items():
        if len(feet) != 2 or {foot["foot"] for foot in feet} != {"Foot.L", "Foot.R"}:
            raise ValueError(f"{path}: incomplete paired sample at {key}")
        support, missing, elevated, reach, low, high, ungrounded_handoff = results[tuple(key)]
        for foot in feet:
            if foot["clip_support"] != "1":
                continue
            support += 1
            if foot["controller_grounded"] != "1" or foot["floor_hit"] != "1":
                missing += 1
                continue
            clearance = float(foot["sole_clearance_m"]) * 1000
            elevated += clearance > 30
            reach += int(foot["reach_limited"])
            low = clearance if low is None else min(low, clearance)
            high = clearance if high is None else max(high, clearance)
        if any(foot["pivot_swing"] == "1" for foot in feet) and not any(
            foot["pivot_swing"] == "0" and foot["clip_support"] == "1" and
            foot["controller_grounded"] == "1" and foot["floor_hit"] == "1" and
            abs(float(foot["sole_clearance_m"])) <= .030 for foot in feet
        ):
            ungrounded_handoff += 1
        results[tuple(key)] = [support, missing, elevated, reach, low, high, ungrounded_handoff]
    return sorted(results.items())


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    parser.add_argument("inputs", type=Path, nargs="+")
    args = parser.parse_args()
    with args.output.open("w", encoding="utf-8", newline="") as output:
        writer = csv.writer(output, lineterminator="\n")
        writer.writerow(("variant", "kg", "repeat", "phase", "support_rows", "missing_ground_rows",
                         "above_30mm_rows", "reach_limited_rows", "lowest_support_mm",
                         "highest_support_mm", "swing_frames_without_other_ground_support"))
        for path in args.inputs:
            writer.writerows((*key, *values) for key, values in summarize(path))


if __name__ == "__main__":
    main()
