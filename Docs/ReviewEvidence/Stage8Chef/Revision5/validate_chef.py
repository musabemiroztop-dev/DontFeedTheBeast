"""Sample posed meshes at the clip rate and measure support-foot displacement."""
import math
import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree

scene = bpy.context.scene
rig = bpy.data.objects["ChefRig"]
uniform = bpy.data.objects["Chef Uniform"]
boots = bpy.data.objects["Chef Trousers & Boots"]
meshes = [o for o in bpy.data.collections["Chef | Model & Rig"].all_objects if o.type == "MESH"]
assert sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in meshes) == 53288
assert len(rig.data.bones) == 16
uniform.data.calc_loop_triangles()
boots.data.calc_loop_triangles()
tris = [tuple(t.vertices) for t in uniform.data.loop_triangles]
skirt = [t for t in tris if min(t) >= 3024 and max(t) < 3199]
jacket = [t for t in tris if max(t) < 2624]
belt = [t for t in tris if min(t) >= 4120 and max(t) < 4360]
trousers = [tuple(t.vertices) for t in boots.data.loop_triangles]
top_sides = [i for i in range(3227,3256) if abs(uniform.data.vertices[i].co.x) > .31]

def coordinates(obj):
    evaluated = obj.evaluated_get(bpy.context.evaluated_depsgraph_get())
    return [evaluated.matrix_world @ v.co for v in evaluated.data.vertices]

def size(kg):
    return 1 - .52 * 42 / (42 + kg - 10) - .48 * 360 / (360 + kg - 10)

neutral = size(60)
fps = scene.render.fps / scene.render.fps_base
print("Frame rate", fps)
print("kg,frames,skirtJacketFrames,skirtTrouserFrames,maxSeamDistanceMm,walkSpeedMetersPerSecond,maxSupportFootDisplacementMeters,supportSamples")
for kg in (20, 40, 60, 80, 120, 220, 320, 500, 1000, 2000):
    gain = max(0., (size(kg) - neutral) / (1 - neutral))
    loss = max(0., (neutral-size(kg)) / neutral)
    bulk = (1 - 630 / (630 + max(0., kg - 60))) ** 1.35
    walk_speed = 2.8 + 4.2 / (1 + ((kg - 10) / 110) ** 1.3)
    frames = jacket_hits = trouser_hits = support_samples = 0
    max_seam = max_foot_slip = 0.
    contact_origin = [None, None]
    for clip in ("Idle", "Walk"):
        action = bpy.data.actions[clip]
        rig.animation_data.action = action
        rig.animation_data.action_slot = action.slots[0]
        start, end = map(int, action.frame_range)
        for frame in range(start, end+1):
            phase = (frame-start)/(end-start)
            walking = clip == "Walk"
            pulse = (.82 if walking else .28) * (1 - math.cos(phase * math.tau * (2 if walking else 1))) / 2
            sway = min(1., gain * gain * (1 + .18 * bulk) * pulse)
            values = {"WeightGain":gain, "WeightLoss":loss, "WeightBulk":bulk, "WeightSway":sway}
            scene.frame_set(frame)
            for obj in meshes:
                for name, value in values.items():
                    key=obj.data.shape_keys.key_blocks.get(name)
                    if key:
                        key.value=value
            bpy.context.view_layer.update()
            cloth=coordinates(uniform)
            legs=coordinates(boots)
            skirt_tree=BVHTree.FromPolygons(cloth, skirt, all_triangles=True, epsilon=0)
            jacket_tree=BVHTree.FromPolygons(cloth, jacket, all_triangles=True, epsilon=0)
            trouser_tree=BVHTree.FromPolygons(legs, trousers, all_triangles=True, epsilon=0)
            belt_tree=BVHTree.FromPolygons(cloth, belt, all_triangles=True)
            jacket_hits += bool(skirt_tree.overlap(jacket_tree))
            trouser_hits += bool(skirt_tree.overlap(trouser_tree))
            max_seam=max(max_seam, *(belt_tree.find_nearest(cloth[i])[3] for i in top_sides))
            frames+=1
            if walking:
                soles=[min((p for p in legs if (p.x > 0) == positive),key=lambda p:p.z) for positive in (False,True)]
                ground=min(p.z for p in soles)
                forward=Vector((0,-walk_speed*(frame-start)/fps,0))
                for index, sole in enumerate(soles):
                    if sole.z-ground > .006:
                        contact_origin[index]=None
                        continue
                    point=sole+forward
                    point.z=0
                    contact_origin[index]=contact_origin[index] or point.copy()
                    max_foot_slip=max(max_foot_slip,(point-contact_origin[index]).length)
                    support_samples+=1
    print(f"{kg},{frames},{jacket_hits},{trouser_hits},{max_seam*1000:.3f},{walk_speed:.3f},{max_foot_slip:.3f},{support_samples}",flush=True)
    assert not jacket_hits and not trouser_hits, f"{kg} kg skirt intersects the jacket or trousers"
    if kg >= 500:
        assert max_seam < .060, f"{kg} kg upper apron edge drifted beyond the 60 mm envelope"
