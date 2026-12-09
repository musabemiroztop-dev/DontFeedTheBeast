"""Build the local apron shape and append only that shape to the existing FBX."""

import importlib
from pathlib import Path
import sys

import bpy


def section(root, name):
    return next(element for element in root.elems if element.id == name)


def apply_shape():
    uniform = bpy.data.objects["Chef Uniform"]
    key = uniform.shape_key_add(name="ApronStrideClearance", from_mix=False)
    basis = uniform.data.shape_keys.key_blocks[0]
    for i in range(3024, 3199):
        x, _, z = basis.data[i].co
        factor = min(1, abs(x) / .30) * max(0, min(1, (.88 - z) / .23))
        key.data[i].co.x += (.038 if x >= 0 else -.038) * factor
        key.data[i].co.y -= .025 * factor
    key.value = 0


def merge(original_path, exported_path, destination):
    sys.path.append(str(Path(bpy.utils.system_resource("SCRIPTS")) / "addons_core"))
    parser = importlib.import_module("io_scene_fbx.parse_fbx")
    encoder = importlib.import_module("io_scene_fbx.encode_bin")
    original, version = parser.parse(str(original_path))
    exported, new_version = parser.parse(str(exported_path))
    assert version == new_version
    objects = section(original, b"Objects").elems
    connections = section(original, b"Connections").elems
    source_objects = section(exported, b"Objects").elems
    source_connections = section(exported, b"Connections").elems

    def parent(child, graph):
        return next(link.props[2] for link in graph if link.props[:2] == [b"OO", child])

    def named(elements, kind, name):
        return [item for item in elements if item.id == kind
                and item.props[1].split(b"\x00")[0] == name]

    shape, = named(source_objects, b"Geometry", b"ApronStrideClearance")
    channel, = [item for item in source_objects if item.props[0] == parent(shape.props[0], source_connections)]
    blend_id = parent(channel.props[0], source_connections)
    mesh_id = parent(blend_id, source_connections)
    mesh_index = [i for i, item in enumerate(source_objects) if item.id == b"Geometry" and item.props[2] == b"Mesh"
                  and item.props[0] == mesh_id][0]
    mesh_order = [item for item in source_objects[:mesh_index] if item.id == b"Geometry" and item.props[2] == b"Mesh"]
    original_mesh = [item for item in objects if item.id == b"Geometry" and item.props[2] == b"Mesh"][len(mesh_order)]
    assert section(original_mesh, b"Vertices").props == section(source_objects[mesh_index], b"Vertices").props
    original_blend, = [item for item in objects if item.id == b"Deformer" and item.props[2] == b"BlendShape"
                       and parent(item.props[0], connections) == original_mesh.props[0]]
    prior_objects = tuple(objects)
    prior_connections = tuple(connections)
    occupied = {item.props[0] for item in objects}
    assert channel.props[0] not in occupied and shape.props[0] not in occupied
    objects.extend((shape, channel))
    for item in source_connections:
        if item.props[:2] not in ([b"OO", shape.props[0]], [b"OO", channel.props[0]]):
            continue
        if item.props[1] == channel.props[0]:
            item.props[2] = original_blend.props[0]
        connections.append(item)
    definitions = section(original, b"Definitions")
    for element in definitions.elems:
        if element.id == b"Count":
            element.props[0] += 2
        elif element.id == b"ObjectType" and element.props[0] in (b"Geometry", b"Deformer"):
            section(element, b"Count").props[0] += 1

    setters = dict(zip(b"BCZYILFDRSilfdbc", (
        "bool", "char", "int8", "int16", "int32", "int64", "float32", "float64", "bytes", "string",
        "int32_array", "int64_array", "float32_array", "float64_array", "bool_array", "byte_array")))

    def encode(element):
        result = encoder.FBXElem(element.id)
        for kind, value in zip(element.props_type, element.props):
            getattr(result, "add_" + setters[kind])(value)
        result.elems.extend(map(encode, element.elems))
        return result

    encoder.write(str(destination), encode(original), version)
    written, _ = parser.parse(str(destination))
    assert tuple(section(written, b"Objects").elems[:-2]) == prior_objects
    assert tuple(section(written, b"Connections").elems[:-2]) == prior_connections


def main():
    original, output = map(Path, sys.argv[sys.argv.index("--") + 1:])
    output.mkdir(parents=True, exist_ok=True)
    apply_shape()
    bpy.context.preferences.filepaths.save_version = 0
    bpy.ops.wm.save_as_mainfile(filepath=str(output / "Chef.blend"))
    bpy.ops.object.select_all(action="DESELECT")
    for obj in bpy.data.collections["Chef | Model & Rig"].all_objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = bpy.data.objects["ChefRig"]
    exported = output / "shape-export.fbx"
    bpy.ops.export_scene.fbx(filepath=str(exported), use_selection=True, add_leaf_bones=False,
        bake_anim=True, apply_scale_options="FBX_SCALE_UNITS", bake_anim_use_nla_strips=False,
        bake_anim_use_all_actions=True, bake_anim_simplify_factor=0.0)
    merge(original, exported, output / "Chef.fbx")


if __name__ == "__main__":
    main()
