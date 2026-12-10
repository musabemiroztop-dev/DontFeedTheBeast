"""Measure complete authored support windows in paired Gameplay captures."""

import argparse
import csv
import math
from collections import defaultdict
from pathlib import Path
from statistics import median


def percentile(values, fraction):
    values = sorted(values)
    index = (len(values) - 1) * fraction
    lower = math.floor(index)
    upper = math.ceil(index)
    return values[lower] + (values[upper] - values[lower]) * (index - lower)


def classify(row, elapsed):
    phase = row["phase"]
    if phase == "stop":
        if row["anim_transition"] == "1":
            return "walk_idle_blend"
        return "stop_walk" if row["anim_state"] == "Walk" else "stopped_idle"
    if phase == "sprint_stop":
        if row["anim_transition"] == "1":
            return "sprint_stop_blend"
        return "sprint_stopped_idle" if row["anim_state"] == "Idle" else "sprint_stop_moving"
    if phase == "walk":
        return "acceleration" if elapsed < .35 else "steady_walk"
    if phase == "speed_change":
        return "deceleration" if elapsed < .35 else "slow_walk"
    if phase in ("turn_left", "turn_right"):
        return phase if elapsed < .25 else "after_" + phase
    return phase


def analyze(path):
    feet = defaultdict(list)
    phases = defaultdict(list)
    with path.open(newline="", encoding="utf-8-sig") as file:
        for row in csv.DictReader(file):
            key = row["variant"], row["target_kg"]
            trial = row["repetition"]
            feet[key + (trial, row["foot"])].append(row)
            if row["foot"] == "Foot.L":
                phases[key].append(float(row["unity_dt_s"]) * 1000)

    windows = defaultdict(list)
    stats = defaultdict(lambda: [0, 0, 0, 0, 0, math.inf, -math.inf])
    for (variant, kg, trial, _foot), rows in feet.items():
        phase_starts = {}
        chain = []
        last_time = None
        active_key = None

        def finish():
            if len(chain) >= 3:
                x, z = chain[0]
                windows[active_key].append(max(math.hypot(a - x, b - z) for a, b in chain))
            elif chain:
                stats[active_key][1] += 1
            chain.clear()

        for row in rows:
            real = float(row["real_time_s"])
            game = float(row["game_time_s"])
            command = row["phase"]
            label = classify(row, game - phase_starts.setdefault(command, game))
            group = variant, kg, label
            if active_key != group or (last_time is not None and real - last_time > .05):
                if active_key == group:
                    stats[group][2] += 1
                finish()
                active_key = group
            last_time = real

            transition = row["anim_transition"] == "1"
            # Include the entire authored support window even if the visual sole
            # drifts out of the contact height band. Record those misses separately.
            cycle = float(row["anim_phase"]) % 1
            authored_support = (cycle < .5) == (row["foot"] == "Foot.L")
            support = row["clip_support"] == "1" if variant not in ("matched_baseline", "baseline") else authored_support
            eligible = label in ("walk_idle_blend", "stopped_idle", "sprint_stop_blend",
                                 "sprint_stopped_idle") or (
                row["anim_state"] in ("Walk", "Sprint") and not transition and support)
            grounded = row["controller_grounded"] == "1" and row["floor_hit"] == "1"
            values = stats[group]
            if not eligible or not grounded:
                if eligible:
                    values[3] += 1
                finish()
                continue
            values[0] += 1
            values[4] += int(row["reach_limited"])
            clearance = float(row["sole_clearance_m"])
            values[5] = min(values[5], clearance)
            values[6] = max(values[6], clearance)
            chain.append((float(row["sole_x"]), float(row["sole_z"])))
        finish()
    result = []
    for key, values in sorted(stats.items()):
        if key[2] == "idle":
            continue
        support, short, gaps, invalid, reach, min_y, max_y = values
        samples = windows[key]
        result.append((*key, support, len(samples), short, gaps, invalid, reach,
                       "" if not support else min_y, "" if not support else max_y,
                       "" if not samples else median(samples),
                       "" if not samples else percentile(samples, .95),
                       "" if not samples else percentile(samples, .99),
                       "" if not samples else max(samples)))
    frame_times = [(variant, kg, len(times), 1000 / (sum(times) / len(times)),
                    median(times), percentile(times, .95), max(times))
                   for (variant, kg), times in sorted(phases.items())]
    return result, frame_times


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("baseline", type=Path)
    parser.add_argument("candidate", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    args.output.mkdir(parents=True, exist_ok=True)
    baseline, before_frame_times = analyze(args.baseline)
    candidate, after_frame_times = analyze(args.candidate)
    with (args.output / "gait-windows.csv").open("w", newline="", encoding="utf-8") as file:
        csv.writer(file).writerows([
            ("variant", "kg", "phase", "support_rows", "windows", "short_windows", "gaps_over_50ms",
             "invalid_ground_rows", "reach_limited_rows", "min_clearance_m", "max_clearance_m",
             "median_m", "p95_m", "p99_m", "peak_m"), *baseline, *candidate])
    with (args.output / "sampled-frame-times.csv").open("w", newline="", encoding="utf-8") as file:
        csv.writer(file).writerows([
            ("variant", "kg", "sampled_frames", "editor_delta_rate_hz", "median_ms", "p95_ms", "max_ms"),
            *before_frame_times, *after_frame_times])


if __name__ == "__main__":
    main()
