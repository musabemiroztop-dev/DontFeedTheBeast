"""Test a localized upper-sleeve sculpt against the same Unity poses."""

import csv
from pathlib import Path
import sys

import bpy

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "Revision5H"))
from cloth_depth import analyze, geometry_regions


def upper_sleeve(posed, phase, kg):
    mesh = bpy.data.objects["Chef Sleeves & Hands"].data
    weight = max(0, min(1, (kg - 60) / 940))
    scale = .75 if phase in ("idle", "stop", "sprint_stop") else 1
    for i, vertex in enumerate(posed["Chef Sleeves & Hands"]):
        rest = mesh.vertices[i].co
        # Focus on the upper inner sleeve and blend out before the wrist.
        band = max(0, 1 - abs(rest.z - 1.27) / .27)
        inner = max(0, 1 - abs(rest.x) / .77)
        side = 1 if rest.x >= 0 else -1
        vertex.x += side * .075 * band * inner * weight * scale


def main():
    output, *captures = map(Path, sys.argv[sys.argv.index("--") + 1:])
    with output.open("w", newline="", encoding="utf-8") as stream:
        writer = csv.writer(stream, lineterminator="\n")
        writer.writerow(("capture", "phase", "kg", "frame", "game_s", "region", "obstacle", "pairs",
                         "vertex_to_obstacle_max_mm", "vertex_to_obstacle_inner_mm",
                         "obstacle_to_vertex_max_mm", "obstacle_to_vertex_inner_mm",
                         "source_rest_regions", "obstacle_rest_regions"))
        regions = geometry_regions()
        for path in captures:
            analyze(path, regions, writer, upper_sleeve, (("forearms", "belly"),))


if __name__ == "__main__":
    main()
