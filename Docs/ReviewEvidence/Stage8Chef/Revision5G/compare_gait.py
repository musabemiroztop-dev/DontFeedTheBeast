"""Compare sampled support windows without using Animator state as a contact filter."""

import argparse
import csv
import gzip
import math
from collections import defaultdict
from pathlib import Path
from statistics import median, quantiles


def summary(path):
    frames = defaultdict(list)
    feet = defaultdict(list)
    opener = gzip.open if path.suffix == ".gz" else open
    with opener(path, "rt", newline="", encoding="utf-8-sig") as source:
        for row in csv.DictReader(source):
            group = int(row["target_kg"]), row["phase"]
            trial = int(row["repetition"])
            frames[group, trial, int(row["frame"])].append(row)
            feet[group, trial, row["foot"]].append(row)

    # Counts include every paired sample, including frames without a planted foot.
    counts = defaultdict(lambda: [0, 0, 0, 0, 0, 0, 0.0])
    for (group, trial, frame), pair in frames.items():
        if len(pair) != 2 or {row["foot"] for row in pair} != {"Foot.L", "Foot.R"}:
            raise ValueError(f"{path}: incomplete sample at {group}, trial {trial}, frame {frame}")
        result = counts[group]
        result[0] += 1
        if not all(row["controller_grounded"] == "1" for row in pair):
            result[1] += 1
            continue
        planted = [row for row in pair if row["clip_support"] == "1"]
        measured = [row for row in planted if row["floor_hit"] == "1"]
        heights = [float(row["sole_clearance_m"]) * 1000 for row in measured]
        grounded = any(abs(height) <= 30 for height in heights)
        result[2] += len(planted)
        result[3] += len(planted) - len(measured)
        result[4] += not grounded
        result[5] += not grounded and any(row["pivot_swing"] == "1" for row in pair)
        result[6] = max([result[6], *heights])

    # The authored support flag defines window boundaries. Elevated samples with
    # a valid floor ray remain in the horizontal calculation.
    windows = defaultdict(list)
    short = defaultdict(int)
    for (group, _trial, _foot), rows in feet.items():
        chain = []
        last_time = None

        def finish_window():
            if len(chain) >= 2:
                x, z = chain[0]
                windows[group].append(max(math.hypot(a - x, b - z) for a, b in chain) * 1000)
            elif chain:
                short[group] += 1
            chain.clear()

        for row in sorted(rows, key=lambda sample: float(sample["real_time_s"])):
            now = float(row["real_time_s"])
            eligible = all(row[key] == "1" for key in ("clip_support", "controller_grounded", "floor_hit"))
            if not eligible or (last_time is not None and now - last_time > .05):
                finish_window()
            if eligible:
                chain.append((float(row["sole_x"]), float(row["sole_z"])))
            last_time = now
        finish_window()

    for group, totals in sorted(counts.items()):
        slips = windows[group]
        p95 = quantiles(slips, n=100, method="inclusive")[94] if len(slips) >= 2 else max(slips, default="")
        yield (*group, *totals, len(slips), short[group], median(slips) if slips else "", p95, max(slips, default=""))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("before", type=Path)
    parser.add_argument("after", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    with args.output.open("w", newline="", encoding="utf-8") as output:
        writer = csv.writer(output, lineterminator="\n")
        writer.writerow(("run", "kg", "phase", "paired_frames", "controller_air_frames",
                         "planted_rows", "planted_without_floor_rows", "no_grounded_support_frames",
                         "swing_without_grounded_support_frames", "support_peak_height_mm",
                         "support_windows", "single_sample_windows", "median_slip_mm",
                         "p95_slip_mm", "peak_slip_mm"))
        writer.writerows(("5F", *row) for row in summary(args.before))
        writer.writerows(("5G", *row) for row in summary(args.after))


if __name__ == "__main__":
    main()
