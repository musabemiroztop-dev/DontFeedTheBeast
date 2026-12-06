"""Check Unity-baked Chef meshes against regions of the matching Blender source.

Run in Blender with the authored model open. Pass an output CSV and one or more
.chefpose files after --. Captures contain actual skinned vertex positions. The
mapping uses matching neutral-pose positions, never Unity import index order.
"""

import csv
from itertools import permutations, product
from pathlib import Path
from statistics import median
import struct
import sys

import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from mathutils.kdtree import KDTree


UNIFORM = "Chef Uniform"
TROUSERS = "Chef Trousers & Boots"
ARMS = "Chef Sleeves & Hands"
MAX_REGISTRATION_ERROR = .00035


def exact(file, size):
    data = file.read(size)
    if len(data) != size:
        raise ValueError(f"Truncated pose capture at byte {file.tell()}.")
    return data


def string(file, first=None):
    # System.IO.BinaryWriter uses a 7-bit unsigned prefix for its UTF-8 length.
    value = exact(file, 1)[0] if first is None else first
    length = value & 127
    shift = 7
    while value & 128:
        if shift >= 35:
            raise ValueError("Invalid string length in pose capture.")
        value = exact(file, 1)[0]
        length |= (value & 127) << shift
        shift += 7
    return exact(file, length).decode("utf-8")


def coordinates(file, count):
    return list(struct.iter_unpack("<fff", exact(file, count * 12)))


def bounds(points):
    minimum = [min(row[axis] for row in points) for axis in range(3)]
    maximum = [max(row[axis] for row in points) for axis in range(3)]
    return (
        [(a + b) * .5 for a, b in zip(minimum, maximum)],
        [b - a for a, b in zip(minimum, maximum)],
    )


def map_source_to_unity(source, rendered):
    tree = KDTree(len(rendered))
    for index, point in enumerate(rendered):
        tree.insert(point, index)
    tree.balance()
    origin, dimensions = bounds(source)
    target, target_dimensions = bounds(rendered)
    centered = [tuple(p - o for p, o in zip(point, origin)) for point in source]
    sample = centered[::max(1, len(centered) // 128)]

    best = None
    for axes in permutations(range(3)):
        ratios = [target_dimensions[i] / dimensions[axis] for i, axis in enumerate(axes)]
        scale = median(ratios)
        if any(abs(r / scale - 1) > .003 for r in ratios):
            continue
        for signs in product((-1, 1), repeat=3):
            adjusted = [s * scale for s in signs]

            def converted(point):
                return tuple(target[i] + point[axis] * adjusted[i] for i, axis in enumerate(axes))

            score = max(tree.find(converted(point))[2] for point in sample)
            if best is None or score < best[0]:
                best = (score, axes, adjusted)

    if best is None:
        raise ValueError("Neutral source and capture bounds did not agree.")
    _, axes, adjusted = best
    matches = [
        tree.find(tuple(target[i] + point[axis] * adjusted[i] for i, axis in enumerate(axes)))
        for point in centered
    ]
    maximum = max(distance for _, _, distance in matches)
    if maximum > MAX_REGISTRATION_ERROR:
        raise ValueError(f"Neutral pose registration error: {maximum:.6f} m.")
    return [index for _, index, _ in matches], maximum


def triangles(mesh, predicate):
    mesh.calc_loop_triangles()
    result = [tuple(tri.vertices) for tri in mesh.loop_triangles if predicate(tri)]
    if not result:
        raise ValueError(f"No source triangles resolved on {mesh.name}.")
    return result


def geometry_regions():
    uniform = bpy.data.objects[UNIFORM].data
    trousers = bpy.data.objects[TROUSERS].data
    arms = bpy.data.objects[ARMS].data

    def center(mesh, triangle):
        return sum((mesh.vertices[i].co for i in triangle.vertices), Vector()) / 3

    def material(mesh, triangle):
        return mesh.materials[triangle.material_index].name

    def section(first, last):
        return lambda tri: min(tri.vertices) >= first and max(tri.vertices) < last

    # These source regions are used by the 5A apron validator. The intended
    # layered waistband, collar and upper arm-to-shoulder joins are excluded
    # from failure counts. The hip diagnostic includes the intended overlap.
    return {
        "skirt": (UNIFORM, triangles(uniform, section(3024, 3199))),
        "jacket": (UNIFORM, triangles(uniform, section(0, 2624))),
        "belt": (UNIFORM, triangles(uniform, section(4120, 4360))),
        "belly": (UNIFORM, triangles(uniform, lambda tri:
            section(0, 2624)(tri) and center(uniform, tri).y < -.04 and center(uniform, tri).z < 1.38)),
        "pants": (TROUSERS, triangles(trousers, lambda tri: material(trousers, tri) == "Chef Pants")),
        "knees": (TROUSERS, triangles(trousers, lambda tri:
            material(trousers, tri) == "Chef Pants" and .35 < center(trousers, tri).z < .70)),
        "hips": (TROUSERS, triangles(trousers, lambda tri:
            material(trousers, tri) == "Chef Pants" and center(trousers, tri).z >= .70)),
        "forearms": (ARMS, triangles(arms, lambda tri: material(arms, tri) == "Chef Skin")),
    }


def analyze(file, regions, output):
    if string(file) != "C5FPOSE1":
        raise ValueError("Unsupported pose capture format.")
    count, = struct.unpack("<I", exact(file, 4))
    if count != 3:
        raise ValueError("Expected the three Chef clothing meshes.")
    meshes = {}
    for _ in range(count):
        name = string(file)
        size, = struct.unpack("<I", exact(file, 4))
        neutral = coordinates(file, size)
        obj = bpy.data.objects[name]
        source = [obj.matrix_world @ vertex.co for vertex in obj.data.vertices]
        remap, error = map_source_to_unity(source, neutral)
        print(f"{name}: {len(source)} source and {size} captured vertices, max error {error * 1000:.3f} mm.")
        meshes[name] = (size, remap)

    required = {UNIFORM, TROUSERS, ARMS}
    if set(meshes) != required:
        raise ValueError(f"Unexpected capture meshes: {sorted(meshes)}.")
    uniform = bpy.data.objects[UNIFORM].data
    side_edge = [i for i in range(3227, 3256) if abs(uniform.vertices[i].co.x) > .31]
    assert side_edge, "Approved upper apron seam coordinates missing."

    frames = 0
    while first := file.read(1):
        label = string(file, first[0])
        kg, seconds, frame, floor = struct.unpack("<fdif", exact(file, 20))
        knee_data = struct.unpack("<ffffff", exact(file, 24))
        posed = {}
        for name, (size, remap) in meshes.items():
            xyz = coordinates(file, size)
            posed[name] = [xyz[index] for index in remap]
        trees = {
            name: BVHTree.FromPolygons(posed[mesh], faces, all_triangles=True)
            for name, (mesh, faces) in regions.items()
        }

        def overlaps(first_region, second_region):
            return len(trees[first_region].overlap(trees[second_region]))

        seam = max(trees["belt"].find_nearest(Vector(posed[UNIFORM][i]))[3] for i in side_edge)
        floor_clearance = min(point[1] for point in posed[TROUSERS]) - floor
        output.writerow((
            Path(file.name).name, label, kg, frame, round(seconds, 6),
            overlaps("skirt", "jacket"), overlaps("skirt", "pants"), overlaps("skirt", "knees"),
            overlaps("belly", "forearms"), overlaps("jacket", "hips"),
            round(seam * 1000, 3), round(floor_clearance * 1000, 3),
            *(round(value, 5) for value in knee_data),
        ))
        frames += 1
    if frames == 0:
        raise ValueError(f"{file.name} has no posed frames.")
    return frames


def main():
    args = sys.argv[sys.argv.index("--") + 1:]
    if len(args) < 2:
        raise ValueError("Usage: blender model.blend -b --python analyze_pose_cloth.py -- output.csv capture.chefpose […]")
    output_path, *captures = map(Path, args)
    regions = geometry_regions()
    with output_path.open("w", encoding="utf-8", newline="") as dest:
        output = csv.writer(dest)
        output.writerow((
            "capture", "phase", "kg", "frame", "seconds", "skirt_jacket_pairs",
            "skirt_pants_pairs", "skirt_knees_pairs", "belly_forearms_pairs",
            "jacket_hips_pairs_with_intentional_waist_overlap", "apron_belt_max_mm",
            "min_ground_clearance_mm", "left_knee_angle_deg", "left_thigh_m",
            "left_shin_m", "right_knee_angle_deg", "right_thigh_m", "right_shin_m",
        ))
        for path in captures:
            with path.open("rb") as file:
                count = analyze(file, regions, output)
            print(f"{path.name}: wrote {count} evaluated frames.")


if __name__ == "__main__":
    main()
