"""Build the approved Lokmacı character. Run with Blender --background --python."""

import math
from pathlib import Path

import bpy
from mathutils import Euler, Vector


PALETTE = {
    "Plum": "743D93", "Violet": "9856A9", "Teal": "439E9C", "Ear": "E07984",
    "Cream": "FFCC91", "Ivory": "FFF0C9", "Ink": "2F1937", "Iris": "C36124",
    "Orange": "F48123", "Fire": "FFAC37", "Leather": "78402C",
    "Gold": "E49A37", "GoldLight": "FFD476", "Red": "A72842",
}


class Sculpt:
    def __init__(self):
        self.vertices = []
        self.faces = []
        self.faces_materials = []
        self.groups = {}

    def add(self, vertices, faces, color, bone):
        offset = len(self.vertices)
        self.vertices.extend(vertices)
        self.groups.setdefault(bone, []).extend(range(offset, len(self.vertices)))
        self.faces.extend(tuple(i + offset for i in face) for face in faces)
        self.faces_materials.extend([color] * len(faces))

    def oval(self, at, radii, color, bone, angles=(0, 0, 0), segments=24, rings=14):
        rotation = Euler(tuple(map(math.radians, angles))).to_matrix()
        def point(x, y, z):
            return Vector(at) + rotation @ Vector((x*radii[0], y*radii[1], z*radii[2]))

        vertices = [point(0, 0, 1)]
        for row in range(1, rings):
            phi = math.pi * row / rings
            for col in range(segments):
                theta = math.tau * col / segments
                vertices.append(point(math.sin(phi)*math.cos(theta), math.sin(phi)*math.sin(theta), math.cos(phi)))
        bottom = len(vertices)
        vertices.append(point(0, 0, -1))
        faces = [(0, 1+col, 1+(col+1)%segments) for col in range(segments)]
        for row in range(rings-2):
            a = 1 + row*segments
            for col in range(segments):
                next_col = (col+1)%segments
                faces.append((a+col, a+segments+col, a+segments+next_col, a+next_col))
        a = bottom-segments
        faces.extend((a+col, bottom, a+(col+1)%segments) for col in range(segments))
        self.add(vertices, faces, color, bone)

    def tube(self, points, radii, color, bone, sides=14, bands=False):
        points = [Vector(p) for p in points]
        vertices = []
        for i, p in enumerate(points):
            tangent = (points[min(i+1, len(points)-1)] - points[max(0, i-1)]).normalized()
            normal = tangent.cross(Vector((0, 1, 0) if abs(tangent.y) < .9 else (1, 0, 0))).normalized()
            across = tangent.cross(normal)
            r = radii[i]
            for j in range(sides):
                angle = math.tau*j/sides
                vertices.append(p + r*(normal*math.cos(angle) + across*math.sin(angle)))
        faces = [tuple(reversed(range(sides)))]
        for i in range(len(points)-1):
            for side in range(sides):
                a = i*sides+side
                b = i*sides+(side+1)%sides
                faces.append((a, b, b+sides, a+sides))
        faces.append(tuple(range(len(vertices)-sides, len(vertices))))
        self.add(vertices, faces, color, bone)
        if bands:
            start = len(self.faces_materials)-len(faces)
            for ring in (1, 3, 5):
                for side in range(sides):
                    self.faces_materials[start+1+ring*sides+side] = "GoldLight"


def make_surface():
    m = Sculpt()
    m.oval((0, .04, .80), (.60, .42, .57), "Plum", "Body")
    m.oval((0, -.257, .752), (.46, .225, .38), "Cream", "Body")
    m.oval((0, .035, .45), (.49, .38, .22), "Teal", "Body")
    m.oval((0, -.004, .495), (.548, .447, .105), "Leather", "Body")
    m.oval((0, -.456, .48), (.155, .048, .127), "Gold", "Body")
    m.oval((0, -.495, .48), (.092, .021, .077), "Leather", "Body")
    m.oval((0, -.428, .33), (.165, .045, .173), "Orange", "Body", (11, 0, 0))
    m.tube([(-.47, -.25, .62), (-.31, -.40, .71), (-.10, -.469, .81),
            (.13, -.458, .93), (.34, -.378, 1.03), (.50, -.24, 1.105)],
           [.066, .077, .081, .08, .074, .057], "Red", "Body")
    m.oval((.15, -.532, .924), (.102, .031, .099), "Gold", "Body")
    m.oval((.15, -.558, .924), (.072, .012, .070), "GoldLight", "Body")
    for x in (.12, .18):
        m.oval((x, -.57, .924), (.01, .012, .043), "Gold", "Body", (0, 27 if x < .15 else -27, 0))

    m.oval((0, -.076, 1.32), (.432, .341, .347), "Violet", "Head")
    m.oval((0, -.295, 1.21), (.35, .198, .218), "Cream", "Head")
    m.oval((0, -.459, 1.215), (.235, .058, .111), "Ink", "Head")
    m.oval((0, -.509, 1.172), (.107, .021, .039), "Ear", "Head")
    m.oval((0, -.465, 1.315), (.132, .079, .060), "Red", "Head")
    for side in (-1, 1):
        suffix = "L" if side < 0 else "R"
        arm, fist, leg = (f"Arm.{suffix}", f"Fist.{suffix}", f"Leg.{suffix}")
        m.oval((.52*side, .005, .98), (.244, .241, .267), "Teal", arm, (0, 24*side, 0))
        m.oval((.674*side, -.026, .768), (.192, .201, .209), "Plum", arm)
        m.oval((.736*side, -.050, .661), (.185, .195, .097), "Leather", fist, (0, -17*side, 0))
        for z in (.621, .706):
            m.oval((.736*side, -.050, z), (.188, .201, .023), "Gold", fist, (0, -17*side, 0))
        for x in (.685, .774, .836):
            m.oval((x*side, -.232, .666), (.024, .021, .023), "GoldLight", fist, segments=12, rings=8)
        m.oval((.79*side, -.093, .484), (.207, .223, .193), "Violet", fist)
        for x, z in ((.67, .46), (.78, .42), (.88, .445)):
            m.oval((x*side, -.268, z), (.059, .066, .072), "Plum", fist)
        m.oval((.325*side, .06, .275), (.234, .243, .244), "Plum", leg)
        m.oval((.344*side, -.111, .119), (.243, .316, .116), "Violet", leg)
        for x in (.206, .343, .474):
            m.oval((x*side, -.367, .089), (.063, .063, .059), "Cream", leg)

        m.oval((.509*side, .02, 1.373), (.276, .133, .129), "Teal", "Head", (0, 26*side, -12*side))
        m.oval((.518*side, -.087, 1.356), (.204, .065, .085), "Ear", "Head", (0, 26*side, -12*side))
        m.tube([(.29*side, .030, 1.526), (.39*side, .035, 1.58), (.461*side, .038, 1.65),
                (.502*side, .035, 1.73), (.510*side, .030, 1.804),
                (.487*side, .006, 1.867), (.452*side, -.024, 1.918), (.438*side, -.048, 1.943)],
               [.119, .110, .093, .077, .065, .048, .028, .003], "Gold", "Head", bands=True)
        m.oval((.159*side, -.354, 1.389), (.127, .076, .108), "Ivory", "Head", (0, 12*side, 0))
        m.oval((.129*side, -.418, 1.381), (.057, .035, .066), "Iris", "Head")
        m.oval((.119*side, -.446, 1.381), (.031, .015, .047), "Ink", "Head")
        m.oval((.106*side, -.458, 1.405), (.015, .009, .018), "Ivory", "Head", segments=12, rings=8)
        m.tube([(.063*side, -.415, 1.437), (.135*side, -.407, 1.483),
                (.213*side, -.369, 1.506), (.289*side, -.309, 1.472)],
               [.031, .046, .048, .024], "Ink", "Head")
        m.tube([(.195*side, -.477, 1.174), (.185*side, -.497, 1.224), (.162*side, -.504, 1.251)],
               [.037, .024, .002], "Ivory", "Head")
        m.oval((.060*side, -.512, 1.322), (.019, .011, .013), "Ink", "Head", segments=12, rings=8)
        for x, y, z, sx in ((.50, -.208, 1.05, .057), (.62, -.205, .93, .043),
                            (.59, .204, 1.08, .067), (.72, .134, .86, .056)):
            m.oval((x*side, y, z), (sx, .027, sx*.66), "Violet", arm, segments=12, rings=8)
        for x, y, z in ((.24,.425,1.0),(.4,.342,.845),(.11,.446,.725),(.3,.344,1.14)):
            m.oval((x*side, y, z), (.054, .023, .041), "Teal", "Body", segments=12, rings=8)

    for x, high in ((-.128, 1.75), (-.063, 1.86), (.01, 1.9), (.082, 1.81), (.148, 1.72)):
        m.tube([(x, -.124, 1.537), (x*1.10, -.114, 1.642),
                (x*1.32, -.046, high-.053), (x*1.36, .045, high)],
               [.061, .058, .036, .002], "Orange" if x < 0 else "Fire", "Head")
    m.tube([(0,.28,.48),(.07,.46,.413),(.24,.61,.31),(.43,.72,.37),(.57,.713,.49),(.61,.675,.57)],
           [.154,.149,.129,.097,.059,.018], "Teal", "Tail")
    for x,y,z in ((.22,.56,.4),(.39,.645,.442),(.53,.666,.52)):
        m.tube([(x,y,z),(x+.01,y+.01,z+.057),(x-.02,y+.021,z+.102)],
               [.051,.032,.003], "Orange", "Tail")
    return m


def build_rig():
    armature = bpy.data.armatures.new("Lokmaci Skeleton")
    rig = bpy.data.objects.new("LokmaciRig", armature)
    bpy.context.collection.objects.link(rig)
    bpy.context.view_layer.objects.active = rig
    rig.select_set(True)
    bpy.ops.object.mode_set(mode="EDIT")
    def bone(name, head, tail, parent=None):
        item = armature.edit_bones.new(name)
        item.head, item.tail = head, tail
        if parent:
            item.parent = armature.edit_bones[parent]

    bone("Root", (0,0,0), (0,0,.18))
    bone("Body", (0,0,.50), (0,0,1.1), "Root")
    bone("Head", (0,-.04,1.17), (0,-.04,1.56), "Body")
    bone("Tail", (0,.28,.48), (.26,.62,.37), "Body")
    for side, suffix in ((-1,"L"),(1,"R")):
        bone(f"Arm.{suffix}", (.485*side,0,.99), (.718*side,-.045,.66), "Body")
        bone(f"Fist.{suffix}", (.718*side,-.045,.66), (.78*side,-.09,.41), f"Arm.{suffix}")
        bone(f"Leg.{suffix}", (.325*side,.07,.44), (.344*side,-.10,.13), "Body")
    bpy.ops.object.mode_set(mode="OBJECT")
    return rig


def attach(sculpt, rig):
    mesh = bpy.data.meshes.new("Lokmaci Surface")
    mesh.from_pydata(sculpt.vertices, [], sculpt.faces)
    model = bpy.data.objects.new("Lokmaci Skin", mesh)
    bpy.context.collection.objects.link(model)
    model.parent = rig
    for name, hex_color in PALETTE.items():
        material = bpy.data.materials.new(name)
        rgb = [int(hex_color[i:i+2], 16)/255 for i in (0,2,4)]
        linear = [(x/12.92 if x <= .04045 else ((x+.055)/1.055)**2.4) for x in rgb]
        material.diffuse_color = (*linear, 1)
        material.use_nodes = True
        shader = material.node_tree.nodes.get("Principled BSDF")
        shader.inputs["Base Color"].default_value = (*linear, 1)
        shader.inputs["Roughness"].default_value = .39 if name in ("Gold","GoldLight") else .58
        mesh.materials.append(material)
    for polygon, material in zip(mesh.polygons, sculpt.faces_materials):
        polygon.material_index = list(PALETTE).index(material)
        polygon.use_smooth = True
    for bone, group in sculpt.groups.items():
        model.vertex_groups.new(name=bone).add(group, 1, "REPLACE")
    modifier = model.modifiers.new("Lokmaci deformation", "ARMATURE")
    modifier.object = rig
    return model


def make_actions(rig):
    # Poses use local bone axes. Gameplay moves the capsule independently.
    def frame(at, lift=0, pitch=0, head=0, left=0, right=0, feet=0, tail=0, roll=0):
        return at, lift, {"Body": (pitch,roll,0), "Head": (head,0,0),
                          "Arm.L": (left,0,0), "Arm.R": (right,0,0),
                          "Fist.L": (.22*left,0,0), "Fist.R": (.22*right,0,0),
                          "Leg.L": (feet,0,0), "Leg.R": (-feet,0,0), "Tail": (0,0,tail)}

    clips = {
        "Idle": [frame(1),frame(18,.020,2,-3,4,-3,0,9),frame(37)],
        "Walk": [frame(1,.025,5,0,-23,23,28,11,-4),frame(9,.007,5,-3),
                 frame(17,.025,5,0,23,-23,-28,-11,4),frame(25,.007,5,3),frame(33,.025,5,0,-23,23,28,11,-4)],
        "Throw": [frame(1),frame(9,.027,-13,-3,18,-78,0,-13,-10),
                  frame(20,.036,-8,-5,8,-84,0,-18,-12),frame(22,.018,19,6,-8,95,0,15,12),
                  frame(30,.01,8,-2,0,37),frame(35)],
        "Bomb": [frame(1),frame(12,.043,-12,8,43,43,0,7),frame(32,.047,-9,5,52,52),
                 frame(48,.035,-4,6,55,55),frame(51,-.07,31,9,22,22,0,-7),
                 frame(57,-.035,10,3,6,6),frame(66)],
        "ChargeReady": [frame(1),frame(8,-.052,22,-11,-35,-35,0,20),
                        frame(20,-.13,34,-18,-52,-52,0,-12),frame(29,-.13,34,-18,-52,-52)],
        "Charge": [frame(1,-.083,35,-15,68,-45,25,25),frame(6,.023,41,-18,-37,69,-26,-25),
                   frame(11,-.08,39,-16,66,-44,24,25),frame(15,.024,33,-15,-36,66,-25,-25),
                   frame(19,-.06,34,-15,68,-45,25,25)],
        "Hit": [frame(1),frame(4,.017,-23,14,29,-18,0,28,12),
                frame(9,-.045,8,-8,-7,14,0,-17,-5),frame(15)],
        "Death": [frame(1),frame(6,.027,-18,8,22,33,0,16,13),
                  frame(14,-.19,-42,11,45,-50,0,-21,32),
                  frame(23,-.29,-68,14,53,-46,0,17,55),
                  frame(29,-.31,-68,14,53,-46,0,17,57)],
    }
    rig.animation_data_create()
    for name, frames in clips.items():
        action = bpy.data.actions.new(name)
        action.use_fake_user = True
        rig.animation_data.action = action
        for number, lift, poses in frames:
            for bone in rig.pose.bones:
                bone.rotation_mode = "XYZ"
                bone.rotation_euler = tuple(map(math.radians, poses.get(bone.name, (0,0,0))))
                bone.location = (0, lift if bone.name == "Body" else 0, 0)
                bone.keyframe_insert("rotation_euler", frame=number, group=bone.name)
                bone.keyframe_insert("location", frame=number, group=bone.name)
    rig.animation_data.action = bpy.data.actions["Idle"]


def main():
    source = Path(__file__).resolve().parent
    root = source.parents[2]
    export = root / "Assets/_Game/Art/Characters/Lokmaci/Lokmaci.fbx"
    bpy.ops.wm.read_factory_settings(use_empty=True)
    rig = build_rig()
    mesh = attach(make_surface(), rig)
    make_actions(rig)
    bpy.context.scene.render.fps = 30
    bpy.context.scene.frame_set(1)
    bpy.context.preferences.filepaths.save_version = 0
    bpy.ops.wm.save_as_mainfile(filepath=str(source / "Lokmaci.blend"))
    rig.select_set(True)
    mesh.select_set(True)
    bpy.ops.export_scene.fbx(filepath=str(export), use_selection=True, add_leaf_bones=False,
                             apply_scale_options="FBX_SCALE_UNITS", bake_anim_use_nla_strips=False,
                             bake_anim_use_all_actions=True, bake_anim_simplify_factor=0)
    print(f"Lokmaci {len(mesh.data.vertices)} vertices, {len(rig.data.bones)} bones, {len(bpy.data.actions)} actions")


if __name__ == "__main__":
    main()
