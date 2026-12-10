"""Measure phase-specific crossings on Unity-baked Chef geometry in Blender."""

import csv
from pathlib import Path
import struct
import sys

import bpy
from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "Revision5F"))
from analyze_pose_cloth import (ARMS, TROUSERS, UNIFORM, coordinates, exact,
                                geometry_regions, map_source_to_unity, string)


def crossing_depth(points, triangles, indices, surface, normal_sign):
    """Max local intrusion, estimated from vertices of intersecting triangles."""
    deepest = 0.0
    inner = 0.0
    for vertex in {vertex for index in indices for vertex in triangles[index]}:
        point = points[vertex]
        nearest, normal, _, distance = surface.find_nearest(point)
        if nearest is not None:
            deepest = max(deepest, distance)
            if (point - nearest).dot(normal) * normal_sign < 0:
                inner = max(inner, distance)
    return deepest * 1000, inner * 1000


def winding_sign(source, neutral, remap):
    # Recover reflection from the same neutral vertex registration as the BVH.
    axes = []
    for axis in range(3):
        low = min(range(len(source)), key=lambda index: source[index][axis])
        high = max(range(len(source)), key=lambda index: source[index][axis])
        axes.append((source[high] - source[low], Vector(neutral[remap[high]]) - Vector(neutral[remap[low]])))
    original = Matrix([axis[0] for axis in axes]).determinant()
    transformed = Matrix([axis[1] for axis in axes]).determinant()
    if abs(original) < 1e-8 or abs(transformed) < 1e-8:
        raise ValueError("Degenerate neutral registration for triangle orientation")
    return 1 if original * transformed > 0 else -1


def region_label(name, triangles, index):
    mesh = bpy.data.objects[name].data
    point = sum((mesh.vertices[i].co for i in triangles[index]), Vector()) / 3
    side = "blender_x_positive" if point.x >= 0 else "blender_x_negative"
    area = "below_hip" if point.z < .70 else "hip" if point.z < .95 else "torso"
    return f"{side}:{area}"


def analyze(path, regions, output, transform_pose=None,
            pairs=(("skirt", "pants"), ("forearms", "belly"))):
    with path.open("rb") as file:
        if string(file) != "C5FPOSE1":
            raise ValueError("Unsupported capture")
        count, = struct.unpack("<I", exact(file, 4))
        mapping = {}
        signs = {}
        for _ in range(count):
            name = string(file)
            size, = struct.unpack("<I", exact(file, 4))
            neutral = coordinates(file, size)
            mesh = bpy.data.objects[name]
            source = [mesh.matrix_world @ vertex.co for vertex in mesh.data.vertices]
            remap, _ = map_source_to_unity(source, neutral)
            mapping[name] = size, remap
            signs[name] = winding_sign(source, neutral, remap)
        while first := file.read(1):
            phase = string(file, first[0])
            kg, seconds, frame, _ = struct.unpack("<fdif", exact(file, 20))
            exact(file, 24)
            posed = {}
            for name, (size, remap) in mapping.items():
                xyz = coordinates(file, size)
                posed[name] = [Vector(xyz[index]) for index in remap]
            if transform_pose is not None:
                transform_pose(posed, phase, kg)
            trees = {name: BVHTree.FromPolygons(posed[mesh], triangles, all_triangles=True)
                     for name, (mesh, triangles) in regions.items()}
            for first_name, obstacle in pairs:
                mesh, triangles = regions[first_name]
                obstacle_mesh, obstacle_triangles = regions[obstacle]
                contacts = trees[first_name].overlap(trees[obstacle])
                source_indices = {a for a, _ in contacts}
                obstacle_indices = {b for _, b in contacts}
                depth, inner = crossing_depth(posed[mesh], triangles, source_indices, trees[obstacle],
                                              signs[obstacle_mesh])
                reverse = crossing_depth(posed[obstacle_mesh], obstacle_triangles, obstacle_indices,
                                         trees[first_name], signs[mesh])
                # Open cloth shells are not closed solids. The signed local
                # depths describe individual crossed surfaces.
                output.writerow((path.name, phase, kg, frame, round(seconds, 6), first_name, obstacle,
                                 len(contacts), round(depth, 3), round(inner, 3),
                                 round(reverse[0], 3), round(reverse[1], 3),
                                 "|".join(sorted({region_label(mesh, triangles, i) for i in source_indices})),
                                 "|".join(sorted({region_label(obstacle_mesh, obstacle_triangles, i)
                                                  for i in obstacle_indices}))))


def main():
    output_path, *captures = map(Path, sys.argv[sys.argv.index("--") + 1:])
    regions = geometry_regions()
    with output_path.open("w", encoding="utf-8", newline="") as stream:
        output = csv.writer(stream, lineterminator="\n")
        output.writerow(("capture", "phase", "kg", "frame", "game_s", "region", "obstacle", "pairs",
                         "vertex_to_obstacle_max_mm", "vertex_to_obstacle_inner_mm",
                         "obstacle_to_vertex_max_mm", "obstacle_to_vertex_inner_mm",
                         "source_rest_regions", "obstacle_rest_regions"))
        for path in captures:
            analyze(path, regions, output)


if __name__ == "__main__":
    main()
