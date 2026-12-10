"""Apply separate local corrective deltas to identical baked Gameplay poses."""

import csv
from pathlib import Path
import sys

import bpy

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "Revision5H"))
from cloth_depth import analyze, geometry_regions


def skirt_clearance(posed, phase, kg):
    if kg >= 140:
        return
    mesh = bpy.data.objects["Chef Uniform"].data
    vertices = posed["Chef Uniform"]
    weight = max(0, min(1, (140 - kg) / 80))
    for index in range(3024, 3199):
        rest = mesh.vertices[index].co
        side = min(1, abs(rest.x) / .30)
        below_belt = max(0, min(1, (.88 - rest.z) / .23))
        x_sign = 1 if vertices[index].x >= 0 else -1
        vertices[index].x += x_sign * .038 * side * below_belt * weight
        vertices[index].z += .025 * side * below_belt * weight


def sleeve_clearance(posed, phase, kg):
    mesh = bpy.data.objects["Chef Sleeves & Hands"].data
    vertices = posed["Chef Sleeves & Hands"]
    weight = min(1, max(0, (kg - 60) / 1940))
    moving = .45 if phase in ("idle", "stop", "sprint_stop") else 1
    for index, vertex in enumerate(vertices):
        rest = mesh.vertices[index].co
        taper = max(0, min(1, (1.36 - rest.z) / .25))
        inward = max(0, min(1, (.53 - abs(vertex.x)) / .3))
        x_sign = 1 if vertex.x >= 0 else -1
        vertex.x += x_sign * taper * inward * moving * (.032 + .048 * weight)


def wide_sleeve_clearance(posed, phase, kg):
    """A wider weight-dependent mask tests the neutral-mask failure in heavy poses."""
    mesh = bpy.data.objects["Chef Sleeves & Hands"].data
    weight = max(0, min(1, (kg - 60) / 1940))
    if weight == 0:
        return
    moving = .45 if phase in ("idle", "stop", "sprint_stop") else 1
    for index, vertex in enumerate(posed["Chef Sleeves & Hands"]):
        rest = mesh.vertices[index].co
        taper = max(0, min(1, (1.36 - rest.z) / .25))
        inward = max(0, min(1, (.53 + .45 * weight - abs(vertex.x)) / .35))
        x_sign = 1 if vertex.x >= 0 else -1
        vertex.x += x_sign * taper * inward * moving * (.035 + .055 * weight)


def main():
    output, *captures = map(Path, sys.argv[sys.argv.index("--") + 1:])
    regions = geometry_regions()
    modifiers = (("baseline", None), ("skirt_only", skirt_clearance), ("sleeves_only", sleeve_clearance),
                 ("wide_sleeves_only", wide_sleeve_clearance))
    pairs = (("skirt", "pants"), ("forearms", "belly"), ("skirt", "jacket"), ("skirt", "knees"))
    header = ("candidate", "capture", "phase", "kg", "frame", "game_s", "region", "obstacle", "pairs",
              "vertex_to_obstacle_max_mm", "vertex_to_obstacle_inner_mm",
              "obstacle_to_vertex_max_mm", "obstacle_to_vertex_inner_mm",
              "source_rest_regions", "obstacle_rest_regions")
    with output.open("w", newline="", encoding="utf-8") as stream:
        writer = csv.writer(stream, lineterminator="\n")
        writer.writerow(header)
        for label, modifier in modifiers:
            class LabeledRows:
                def writerow(self, row):
                    writer.writerow((label, *row))

            for path in captures:
                analyze(path, regions, LabeledRows(), modifier, pairs)


if __name__ == "__main__":
    main()
