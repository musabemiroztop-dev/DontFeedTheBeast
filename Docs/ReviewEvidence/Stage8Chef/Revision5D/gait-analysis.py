"""Analyze the two real Unity Editor Gameplay CSV captures from Revision 5C."""
import argparse
import csv
import math
import statistics
import sys
from collections import defaultdict
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "Revision5B"))
from summarize_gait import MAX_SAMPLE_GAP_S, MIN_WINDOW_SAMPLES, contact_windows, window_metrics

WEIGHTS = (60, 500, 1000, 2000)
VARIANTS = ("baseline", "cadence_probe")
PHASES = {
    "acceleration": ("walk", 0, .35),
    "straight": ("walk", .35, math.inf),
    "deceleration": ("speed_change", 0, .35),
    "reduced_speed": ("speed_change", .35, math.inf),
    "turn_90": ("turn", 0, .25),
    "after_turn": ("turn", .25, math.inf),
    "stop_walk": ("stop", 0, math.inf),
    "stop_blend": ("stop", 0, math.inf),
}
FIELDS = ("variant", "kg", "phase", "foot", "samples", "controller_grounded", "floor_hit",
          "combined_contact", "eligible_samples", "windows", "slip_median_m", "slip_p95_m",
          "slip_p99_m", "slip_max_m", "median_ankle_excursion_m", "median_window_ms",
          "sample_gap_median_ms", "sample_gap_max_ms", "peak_unity_dt_ms",
          "median_root_speed_mps", "median_walk_rate", "median_stance_anim_cycles",
          "peak_anim_root_delta_m",
          "yaw_range_deg", "median_root_travel_m", "median_articulation_back_m",
          "median_yaw_forward_m", "median_yaw_sweep_m",
          "median_articulation_cancel_pct")


def quantile(values, fraction):
    if not values:
        return None
    ordered = sorted(values)
    rank = (len(ordered) - 1) * fraction
    low = math.floor(rank)
    high = math.ceil(rank)
    return ordered[low] + (ordered[high] - ordered[low]) * (rank - low)


def read_capture(path, variant):
    grouped = defaultdict(list)
    with path.open(newline="", encoding="utf-8-sig") as source:
        reader = csv.DictReader(source)
        required = {"controller_grounded", "floor_hit", "contact", "sole_clearance_m"}
        if not required.issubset(reader.fieldnames or []):
            raise ValueError(f"{path}: independent contact channels are required")
        for row in reader:
            kg = int(row["target_kg"])
            if row["variant"] != variant or kg not in WEIGHTS or row["foot"] not in ("Foot.L", "Foot.R"):
                raise ValueError(f"{path}: unexpected run, weight or foot in frame {row['frame']}")
            signals = [row[field] for field in ("controller_grounded", "floor_hit", "contact")]
            if any(signal not in ("0", "1") for signal in signals):
                raise ValueError(f"{path}: invalid contact flag in frame {row['frame']}")
            if signals[-1] == "1" and (signals[:2] != ["1", "1"] or
                    abs(float(row["sole_clearance_m"])) > .02501 or
                    not math.isfinite(float(row["sole_clearance_m"]))):
                raise ValueError(f"{path}: inconsistent contact in frame {row['frame']}")
            grouped[kg, row["phase"], row["foot"]].append(row)
    for kg in WEIGHTS:
        for phase in {"idle", *(name for name, _, _ in PHASES.values())}:
            for foot in ("Foot.L", "Foot.R"):
                rows = grouped[kg, phase, foot]
                times = [float(row["real_time_s"]) for row in rows]
                if not times or any(b <= a for a, b in zip(times, times[1:])):
                    raise ValueError(f"{path}: missing or non-monotone samples at {kg}/{phase}/{foot}")
    return grouped


def blend_windows(rows):
    """Split the stop blend using the same contact and timing rules as stable Walk."""
    window = []
    for row in rows:
        eligible = row["anim_transition"] == "1" and row["contact"] == "1"
        gap = window and float(row["real_time_s"]) - float(window[-1]["real_time_s"]) > MAX_SAMPLE_GAP_S
        if not eligible or gap:
            if len(window) >= MIN_WINDOW_SAMPLES:
                yield window
            window = []
        if eligible:
            window.append(row)
    if len(window) >= MIN_WINDOW_SAMPLES:
        yield window


def endpoint_motion(window):
    first, last = window[0], window[-1]
    offset_x = float(first["sole_x"]) - float(first["root_x"])
    offset_z = float(first["sole_z"]) - float(first["root_z"])
    angle = math.radians(float(last["root_yaw_deg"]) - float(first["root_yaw_deg"]))
    yaw_x = math.cos(angle) * offset_x + math.sin(angle) * offset_z - offset_x
    yaw_z = -math.sin(angle) * offset_x + math.cos(angle) * offset_z - offset_z
    dx = float(last["root_x"]) - float(first["root_x"])
    dz = float(last["root_z"]) - float(first["root_z"])
    root = math.hypot(dx, dz)
    yaw_sweep = math.hypot(yaw_x, yaw_z)
    if root < .02:
        return yaw_sweep, None, None, None
    yaw_forward = (yaw_x * dx + yaw_z * dz) / root
    sole_forward = ((float(last["sole_x"]) - float(first["sole_x"])) * dx +
                    (float(last["sole_z"]) - float(first["sole_z"])) * dz) / root
    backstep = root + yaw_forward - sole_forward
    return yaw_sweep, yaw_forward, backstep, 100 * backstep / root


def summarize(variant, kg, phase, foot, sequences):
    blend = phase == "stop_blend"
    windows = [win for seq in sequences for win in
               (blend_windows(seq) if blend else contact_windows(seq))]
    rows = [row for sequence in sequences for row in sequence]
    metrics = [window_metrics(window) for window in windows]
    slip = [metric["max_excursion_m"] for metric in metrics]
    gaps = [1000 * (float(b["real_time_s"]) - float(a["real_time_s"]))
            for sequence in sequences for a, b in zip(sequence, sequence[1:])]
    ankle = [max(math.hypot(float(row["ankle_x"]) - float(window[0]["ankle_x"]),
                           float(row["ankle_z"]) - float(window[0]["ankle_z"]))
                 for row in window) for window in windows]
    endpoint = [endpoint_motion(window) for window in windows]
    yaw, yaw_forward, back, cancel = zip(*endpoint) if endpoint else ((), (), (), ())
    walk = [row for row in rows if row["anim_state"] == "Walk" and row["anim_transition"] == "0"]
    cycles = [float(window[-1]["anim_phase"]) - float(window[0]["anim_phase"])
              for window in windows if not blend]
    yaw_total = max((sum(abs((float(b["root_yaw_deg"]) - float(a["root_yaw_deg"]) + 180) % 360 - 180)
                         for a, b in zip(seq, seq[1:])) for seq in sequences), default=0)

    def median(values):
        return quantile([value for value in values if value is not None], .5)

    values = (
        variant, kg, phase, foot, len(rows),
        *(sum(row[key] == "1" for row in rows) for key in
          ("controller_grounded", "floor_hit", "contact")),
        sum(row["contact"] == "1" and (row["anim_transition"] == "1" if blend else
            row["anim_transition"] == "0" and row["anim_state"] == "Walk") for row in rows),
        len(windows), *(quantile(slip, pct) for pct in (.5, .95, .99, 1)),
        median(ankle), median([1000 * m["duration_s"] for m in metrics]), median(gaps),
        max(gaps, default=None), max((1000 * float(row["unity_dt_s"]) for row in rows), default=None),
        median([float(row["root_speed_mps"]) for row in rows]),
        median([float(row["anim_speed"]) for row in walk]), median(cycles),
        max((float(row["anim_root_delta_m"]) for row in rows), default=None),
        yaw_total, median([m["root_displacement_m"] for m in metrics]),
        median(back), median(yaw_forward), median(yaw), median(cancel),
    )
    return dict(zip(FIELDS, values, strict=True))


def analyze(path, variant):
    grouped = read_capture(path, variant)
    for kg in WEIGHTS:
        for phase, (recorded, start, end) in PHASES.items():
            by_foot = {foot: grouped[kg, recorded, foot] for foot in ("Foot.L", "Foot.R")}
            origin = min(float(seq[0]["game_time_s"]) for seq in by_foot.values())
            selected = {foot: [r for r in seq if start <= float(r["game_time_s"]) - origin < end]
                        for foot, seq in by_foot.items()}
            for foot, rows in selected.items():
                yield summarize(variant, kg, phase, foot, [rows])
            yield summarize(variant, kg, phase, "both", list(selected.values()))


def plot(rows, destination):
    import matplotlib
    matplotlib.use("Agg")
    import matplotlib.pyplot as plt
    import numpy as np

    by_key = {(r["variant"], r["kg"], r["phase"]): r for r in rows if r["foot"] == "both"}
    colors = ("#24536d", "#ad4e30")
    plt.rcParams.update({"font.family": "DejaVu Sans", "axes.spines.top": False,
                         "axes.spines.right": False, "text.color": "#163040"})
    fig, axes = plt.subplots(1, 2, figsize=(12, 5.0), layout="constrained")
    fig.suptitle("Şef 5D · Düz yürüyüşte taban kayması", fontsize=17, fontweight="bold")
    x = np.arange(len(WEIGHTS))
    for ax, field, label in zip(axes, ("slip_median_m", "slip_max_m"), ("Medyan", "En büyük")):
        for i, (variant, color) in enumerate(zip(VARIANTS, colors)):
            source = [by_key[variant, kg, "straight"] for kg in WEIGHTS]
            heights = [row[field] for row in source]
            bars = ax.bar(x + (i - .5) * .34, heights, width=.34, color=color,
                          label=("1× baseline", "1,35× kadans")[i])
            ax.bar_label(bars, labels=[f"{value:.2f}" for value in heights], padding=3, fontsize=9)
        ax.set(xticks=x, xticklabels=["60", "500", "1.000", "2.000"],
               xlabel="Kilo (kg)", ylabel="Yatay taban gezintisi (m)", title=label)
        ax.set_ylim(0, 1.14 * ax.get_ylim()[1])
        ax.grid(axis="y", alpha=.2)
        ax.set_axisbelow(True)
    axes[0].legend(frameon=False)
    fig.savefig(destination / "weight-comparison.png", dpi=160)
    plt.close(fig)

    phases = ("acceleration", "straight", "deceleration", "turn_90", "stop_walk", "stop_blend")
    phase_labels = ("Hızlanma", "Düz", "Yavaşlama", "90° dönüş", "Durma · Walk", "Durma · Blend")
    fig, axes = plt.subplots(1, 2, figsize=(14, 5.3), layout="constrained", sharey=True)
    fig.suptitle("Şef 5D · Faz başına 95. yüzdelik kayma (m)", fontsize=17, fontweight="bold")
    for ax, variant, title in zip(axes, VARIANTS, ("1× baseline", "1,35× kadans")):
        values = [[by_key[variant, kg, phase]["slip_p95_m"] for phase in phases] for kg in WEIGHTS]
        heat = ax.imshow(np.asarray(values, dtype=float), vmin=0, vmax=5, cmap="YlGnBu", aspect="auto")
        for i, kg in enumerate(WEIGHTS):
            for j, phase in enumerate(phases):
                row = by_key[variant, kg, phase]
                value = row["slip_p95_m"]
                label = f"{value:.2f}\nn={row['windows']}" if value is not None else "—\nn=0"
                ax.text(j, i, label, ha="center", va="center", fontsize=9,
                        color="white" if value is not None and value > 2.8 else "#172b38")
        ax.set(xticks=range(len(phases)), xticklabels=phase_labels, yticks=range(len(WEIGHTS)),
               yticklabels=["60", "500", "1.000", "2.000"], title=title)
        ax.tick_params(axis="x", labelrotation=30)
    axes[0].set_ylabel("Kilo (kg)")
    fig.colorbar(heat, ax=axes, shrink=.8)
    fig.savefig(destination / "foot-slip-analysis.png", dpi=160)
    plt.close(fig)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("baseline", type=Path)
    parser.add_argument("cadence", type=Path)
    parser.add_argument("--out", type=Path, default=Path(__file__).parent)
    parser.add_argument("--csv-only", action="store_true")
    args = parser.parse_args()
    rows = [row for path, variant in zip((args.baseline, args.cadence), VARIANTS)
            for row in analyze(path, variant)]
    args.out.mkdir(parents=True, exist_ok=True)
    with (args.out / "gait-comparison.csv").open("w", encoding="utf-8", newline="") as output:
        writer = csv.DictWriter(output, fieldnames=FIELDS, lineterminator="\n")
        writer.writeheader()
        writer.writerows({key: f"{value:.6f}" if isinstance(value, float) else value
                          for key, value in row.items()} for row in rows)
    if not args.csv_only:
        plot(rows, args.out)


if __name__ == "__main__":
    main()
