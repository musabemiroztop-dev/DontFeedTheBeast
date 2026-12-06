"""Summarize validated stance windows from recorded Gameplay gait samples.

A stance window contains only stable Walk samples marked as floor contact. Gaps are
measured from real-time timestamps, not the GameClock delta stored on each frame.
"""
import argparse
import csv
import math
import statistics
from collections import defaultdict
from pathlib import Path

MAX_SAMPLE_GAP_S = 0.05
MIN_WINDOW_SAMPLES = 3


def planar_distance(a, b):
    return math.hypot(float(a["sole_x"]) - float(b["sole_x"]),
                      float(a["sole_z"]) - float(b["sole_z"]))


def is_stable_contact(row):
    # Older Revision 5B CSVs have only the combined contact flag. New captures
    # expose the independent ground-controller and raycast signals as well.
    controller_grounded = row.get("controller_grounded", "1") == "1"
    floor_hit = row.get("floor_hit", "1") == "1"
    return (row["anim_state"] == "Walk"
            and row["anim_transition"] == "0"
            and controller_grounded
            and floor_hit
            and row["contact"] == "1")


def contact_windows(rows, max_gap_s=MAX_SAMPLE_GAP_S):
    """Yield stance windows; invalid animation/contact samples terminate a window."""
    ordered = sorted(rows, key=lambda row: float(row["real_time_s"]))
    window = []
    previous_time = None
    for row in ordered:
        timestamp = float(row["real_time_s"])
        valid = is_stable_contact(row)
        gap = previous_time is not None and timestamp - previous_time > max_gap_s
        if not valid or gap:
            if len(window) >= MIN_WINDOW_SAMPLES:
                yield window
            window = []
        if valid:
            window.append(row)
        previous_time = timestamp
    if len(window) >= MIN_WINDOW_SAMPLES:
        yield window


def window_metrics(window):
    first, last = window[0], window[-1]
    root_dx = float(last["root_x"]) - float(first["root_x"])
    root_dz = float(last["root_z"]) - float(first["root_z"])
    sole_dx = float(last["sole_x"]) - float(first["sole_x"])
    sole_dz = float(last["sole_z"]) - float(first["sole_z"])
    distances = [planar_distance(window[0], row) for row in window]
    real_times = [float(row["real_time_s"]) for row in window]
    gaps = [b - a for a, b in zip(real_times, real_times[1:])]
    root_travel = math.hypot(root_dx, root_dz)
    root_cancel_ratio = None
    if root_travel >= 0.02:
        root_cancel_ratio = 1.0 - (sole_dx * root_dx + sole_dz * root_dz) / (root_travel ** 2)
    return {
        "max_excursion_m": max(distances),
        "net_sole_displacement_m": math.hypot(sole_dx, sole_dz),
        "root_displacement_m": root_travel,
        "duration_s": real_times[-1] - real_times[0],
        "max_sample_gap_s": max(gaps, default=0.0),
        "median_sample_gap_s": statistics.median(gaps) if gaps else 0.0,
        "root_cancel_ratio": root_cancel_ratio,
    }


def summarize(path):
    groups = defaultdict(list)
    with path.open(newline="") as source:
        for row in csv.DictReader(source):
            groups[row["variant"], row["target_kg"], row["phase"], row["foot"]].append(row)

    for key, rows in groups.items():
        windows = list(contact_windows(rows))
        metrics = [window_metrics(window) for window in windows]
        speeds = [float(row["root_speed_mps"]) for row in rows]
        walk_rates = [float(row["anim_speed"]) for row in rows
                      if row["anim_state"] == "Walk" and row["anim_transition"] == "0"]
        row_times = sorted(float(row["real_time_s"]) for row in rows)
        all_gaps = [b - a for a, b in zip(row_times, row_times[1:])]
        ratios = [item["root_cancel_ratio"] for item in metrics
                  if item["root_cancel_ratio"] is not None]
        yield (
            *key, len(rows), len(windows),
            f"{max((m['max_excursion_m'] for m in metrics), default=0.0):.4f}",
            f"{statistics.median([m['net_sole_displacement_m'] for m in metrics]):.4f}" if metrics else "",
            f"{statistics.median([m['root_displacement_m'] for m in metrics]):.4f}" if metrics else "",
            f"{max((m['duration_s'] for m in metrics), default=0.0):.4f}",
            f"{max(all_gaps, default=0.0):.5f}",
            f"{statistics.median(all_gaps):.5f}" if all_gaps else "",
            f"{max((m['max_sample_gap_s'] for m in metrics), default=0.0):.5f}",
            f"{statistics.median(speeds):.4f}" if speeds else "",
            f"{max(speeds, default=0.0):.4f}",
            f"{statistics.median(walk_rates):.4f}" if walk_rates else "",
            f"{statistics.median(ratios):.4f}" if ratios else "",
        )


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    parser.add_argument("frames", type=Path, nargs="+")
    args = parser.parse_args()
    with args.output.open("w", newline="") as output:
        writer = csv.writer(output, lineterminator="\n")
        writer.writerow((
            "variant", "target_kg", "phase", "foot", "frames", "stance_windows",
            "max_stance_excursion_m", "median_net_sole_displacement_m",
            "median_root_displacement_m", "max_stance_duration_s",
            "max_real_sample_gap_s", "median_real_sample_gap_s",
            "max_stance_sample_gap_s", "median_root_mps", "max_root_mps",
            "median_walk_multiplier", "median_root_cancel_ratio",
        ))
        for source in args.frames:
            writer.writerows(summarize(source))


if __name__ == "__main__":
    main()
