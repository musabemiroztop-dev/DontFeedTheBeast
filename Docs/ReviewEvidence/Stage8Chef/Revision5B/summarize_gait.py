"""Summarize consecutive recorded boot contacts, independently by phase and foot."""
import argparse
import csv
import math
import statistics
from collections import defaultdict
from pathlib import Path


def planar_distance(a, b):
    return math.hypot(float(a["sole_x"]) - float(b["sole_x"]),
                      float(a["sole_z"]) - float(b["sole_z"]))


def contacts(rows):
    window = []
    for row in rows:
        consecutive = not window or float(row["game_time_s"]) - float(window[-1]["game_time_s"]) <= .05
        if row["contact"] == "0" or not consecutive:
            if len(window) >= 3:
                yield window
            window = []
        if row["contact"] == "1":
            window.append(row)
    if len(window) >= 3:
        yield window


def stride_ratio(window):
    first, last = window[0], window[-1]
    root_x = float(last["root_x"]) - float(first["root_x"])
    root_z = float(last["root_z"]) - float(first["root_z"])
    squared_travel = root_x * root_x + root_z * root_z
    if squared_travel < .04 or any(row["anim_transition"] == "1" or row["anim_state"] != "Walk"
                                   for row in window):
        return None
    sole_x = float(last["sole_x"]) - float(first["sole_x"])
    sole_z = float(last["sole_z"]) - float(first["sole_z"])
    # 1 means the local foot stroke canceled all root travel along the walk direction.
    return 1 - (sole_x * root_x + sole_z * root_z) / squared_travel


def summarize(path):
    groups = defaultdict(list)
    with path.open(newline="") as source:
        for row in csv.DictReader(source):
            groups[row["variant"], row["target_kg"], row["phase"], row["foot"]].append(row)
    for key, rows in groups.items():
        windows = list(contacts(rows))
        slip = [max(planar_distance(window[0], row) for row in window) for window in windows]
        duration = [float(window[-1]["game_time_s"]) - float(window[0]["game_time_s"])
                    for window in windows]
        speeds = [float(row["root_speed_mps"]) for row in rows]
        walk = [row for row in rows if row["anim_state"] == "Walk" and row["anim_transition"] == "0"]
        clip_speed = [float(row["anim_speed"]) for row in walk]
        ratios = [ratio for window in windows if key[2] == "walk"
                  and (ratio := stride_ratio(window)) is not None]
        yield (*key, len(rows), len(windows),
               f"{max(slip):.4f}" if slip else "",
               f"{statistics.median(slip):.4f}" if slip else "",
               f"{max(duration):.4f}" if duration else "",
               f"{statistics.median(speeds):.4f}", f"{max(speeds):.4f}",
               f"{statistics.median(clip_speed):.4f}" if clip_speed else "",
               f"{max(float(row['game_dt_s']) for row in rows):.5f}",
               f"{max(float(row['anim_root_delta_m']) for row in rows):.6f}",
               f"{statistics.median(ratios):.4f}" if ratios else "")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    parser.add_argument("frames", type=Path, nargs="+")
    args = parser.parse_args()
    with args.output.open("w", newline="") as output:
        writer = csv.writer(output, lineterminator="\n")
        writer.writerow(("variant", "target_kg", "phase", "foot", "frames", "contact_windows",
                         "max_slip_m", "median_window_slip_m", "max_contact_seconds",
                         "median_root_mps", "max_root_mps", "median_walk_multiplier",
                         "max_game_dt_s", "max_anim_root_delta_m", "median_root_cancel_ratio"))
        for source in args.frames:
            writer.writerows(summarize(source))


if __name__ == "__main__":
    main()
