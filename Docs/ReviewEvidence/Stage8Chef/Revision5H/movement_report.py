"""Compare all Gameplay phases and the historical steady-walk metric."""

import argparse
import csv
from pathlib import Path
import sys

review = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(review / "Revision5G"))
sys.path.insert(0, str(review / "Revision5E"))
from analyze_gait import analyze
from compare_gait import summary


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
        for label, path in (("before", args.before), ("after", args.after)):
            writer.writerows((label, *row) for row in summary(path))

    with args.output.with_suffix(".windows.csv").open("w", newline="", encoding="utf-8") as output:
        writer = csv.writer(output, lineterminator="\n")
        writer.writerow(("run", "variant", "kg", "phase", "support_rows", "windows", "short_windows",
                         "gaps_over_50ms", "invalid_ground_rows", "reach_limited_rows",
                         "min_clearance_m", "max_clearance_m", "median_m", "p95_m", "p99_m", "peak_m"))
        for label, path in (("before", args.before), ("after", args.after)):
            windows, _ = analyze(path)
            writer.writerows((label, *row) for row in windows)


if __name__ == "__main__":
    main()
