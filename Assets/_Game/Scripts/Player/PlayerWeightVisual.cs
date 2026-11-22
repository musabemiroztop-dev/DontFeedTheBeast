using System.Collections.Generic;
using UnityEngine;

namespace DontFeedTheBeast.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerWeightVisual : MonoBehaviour
    {
        [SerializeField] private Material materialTemplate;
        [SerializeField, Range(0.5f, 1.25f)] private float torsoGrowth = 1f;
        [SerializeField, Range(0.5f, 1.25f)] private float bellyGrowth = 1f;
        [SerializeField, Range(0.5f, 1.25f)] private float limbGrowth = 1f;

        private readonly List<Renderer> suppressedRenderers = new();
        private readonly List<Material> materials = new();
        private PlayerStats stats;
        private Transform chef;
        private Transform jacket;
        private Transform belly;
        private Transform apron;
        private Transform head;
        private Transform leftArm;
        private Transform rightArm;
        private Transform leftLeg;
        private Transform rightLeg;
        private float previousGrowth = float.NaN;

        private void OnEnable()
        {
            if (chef == null && !BuildChef())
                return;

            foreach (Renderer renderer in GetComponentsInChildren<Renderer>(true))
            {
                if (renderer.enabled && !renderer.transform.IsChildOf(chef))
                {
                    renderer.enabled = false;
                    suppressedRenderers.Add(renderer);
                }
            }

            stats = GetComponentInParent<PlayerStats>();
            if (stats != null)
                stats.ResourcesChanged += OnResourcesChanged;
            UpdateSilhouette(stats != null ? stats.Current.WeightKg : 60d);
            chef.gameObject.SetActive(true);
        }

        private void OnDisable()
        {
            if (stats != null)
                stats.ResourcesChanged -= OnResourcesChanged;
            if (chef != null)
                chef.gameObject.SetActive(false);

            foreach (Renderer renderer in suppressedRenderers)
            {
                if (renderer != null)
                    renderer.enabled = true;
            }
            suppressedRenderers.Clear();
        }

        private void OnDestroy()
        {
            if (chef != null)
                Destroy(chef.gameObject);
            foreach (Material material in materials)
                Destroy(material);
        }

        private void OnResourcesChanged(PlayerResourceSnapshot resources)
        {
            UpdateSilhouette(resources.WeightKg);
        }

        private void UpdateSilhouette(double weightKg)
        {
            float growth = (float)WeightVisualCurve.Evaluate(weightKg);
            if (growth == previousGrowth)
                return;
            previousGrowth = growth;

            float body = growth * torsoGrowth;
            float gut = growth * bellyGrowth;
            float limbs = growth * limbGrowth;
            jacket.localScale = new Vector3(0.59f + 1.18f * body, 0.82f + 0.38f * body, 0.45f + 0.99f * body);
            jacket.localPosition = new Vector3(0f, 1.02f + 0.13f * body, -0.04f);
            belly.localScale = new Vector3(0.49f + 1.51f * gut, 0.57f + 0.64f * gut, 0.42f + 1.36f * gut);
            belly.localPosition = new Vector3(0f, 0.86f + 0.13f * gut, 0.08f + 0.28f * gut);
            apron.localScale = Vector3.Scale(belly.localScale, new Vector3(0.90f, 0.86f, 0.68f));
            apron.localPosition = belly.localPosition + new Vector3(0f, -0.02f, belly.localScale.z * 0.23f);
            head.localPosition = new Vector3(0f, 1.56f + 0.29f * body, 0.08f + 0.23f * gut);

            float armOffset = 0.31f + 0.60f * body + 0.12f * limbs;
            Vector3 armScale = new(1f + 0.70f * limbs, 1f + 0.23f * limbs, 1f + 0.62f * limbs);
            leftArm.localPosition = new Vector3(-armOffset, 1.04f + 0.18f * body, 0.04f + 0.23f * gut);
            rightArm.localPosition = new Vector3(armOffset, leftArm.localPosition.y, leftArm.localPosition.z);
            leftArm.localScale = rightArm.localScale = armScale;

            float legOffset = 0.15f + 0.33f * limbs;
            leftLeg.localPosition = new Vector3(-legOffset, 0f, -0.02f);
            rightLeg.localPosition = new Vector3(legOffset, 0f, -0.02f);
            // The legs widen around a fixed floor-level pivot, keeping the soles grounded.
            leftLeg.localScale = rightLeg.localScale = new Vector3(1f + 0.82f * limbs, 1f, 1f + 0.52f * limbs);
        }

        private bool BuildChef()
        {
            Shader shader = materialTemplate != null
                ? materialTemplate.shader
                : Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                return false;

            Material red = MakeMaterial(shader, "Tomato red", new Color32(193, 42, 34, 255));
            Material ivory = MakeMaterial(shader, "Warm ivory", new Color32(255, 242, 215, 255));
            Material seam = MakeMaterial(shader, "Apron stitching", new Color32(222, 195, 157, 255));
            Material skin = MakeMaterial(shader, "Peach", new Color32(234, 154, 94, 255));
            Material hair = MakeMaterial(shader, "Roasted brown", new Color32(57, 30, 26, 255));
            Material trousers = MakeMaterial(shader, "Charcoal plum", new Color32(65, 47, 58, 255));
            Material gold = MakeMaterial(shader, "Mustard", new Color32(255, 186, 37, 255));

            chef = Group(transform, "Chef Prototype");
            jacket = Ellipsoid(chef, "Jacket", Vector3.zero, Vector3.one, red);
            belly = Ellipsoid(chef, "Belly", Vector3.zero, Vector3.one, red);
            apron = Ellipsoid(chef, "Apron", Vector3.zero, Vector3.one, ivory);
            Ellipsoid(apron, "Pocket seam", new Vector3(0f, -0.15f, 0.46f), new Vector3(0.37f, 0.29f, 0.10f), seam);
            Ellipsoid(apron, "Pocket", new Vector3(0f, -0.17f, 0.49f), new Vector3(0.33f, 0.22f, 0.08f), ivory);

            head = Group(chef, "Head");
            BuildFace(skin, hair, ivory, gold);
            BuildHat(ivory, red);

            leftArm = BuildArm("Left Arm", -1f, red, ivory, skin);
            rightArm = BuildArm("Right Arm", 1f, red, ivory, skin);
            leftLeg = BuildLeg("Left Leg", trousers, red, ivory);
            rightLeg = BuildLeg("Right Leg", trousers, red, ivory);
            return true;
        }

        private void BuildFace(Material skin, Material hair, Material ivory, Material gold)
        {
            Ellipsoid(head, "Face", Vector3.zero, new Vector3(0.60f, 0.62f, 0.59f), skin);
            Ellipsoid(head, "Hair", new Vector3(0f, 0.12f, -0.10f), new Vector3(0.64f, 0.50f, 0.54f), hair);
            Ellipsoid(head, "Smile", new Vector3(0f, -0.16f, 0.246f), new Vector3(0.22f, 0.105f, 0.095f), hair);
            Ellipsoid(head, "Teeth", new Vector3(0f, -0.143f, 0.284f), new Vector3(0.16f, 0.036f, 0.038f), ivory);
            Ellipsoid(head, "Nose", new Vector3(0f, -0.015f, 0.299f), new Vector3(0.16f, 0.14f, 0.18f), skin);
            Ellipsoid(head, "Neckerchief", new Vector3(0f, -0.31f, 0.16f), new Vector3(0.42f, 0.14f, 0.30f), gold);
            Ellipsoid(head, "Scarf knot", new Vector3(0f, -0.335f, 0.30f), new Vector3(0.125f, 0.13f, 0.105f), gold);

            foreach (float side in new[] { -1f, 1f })
            {
                Ellipsoid(head, "Ear", new Vector3(side * 0.283f, -0.035f, 0.035f),
                    new Vector3(0.145f, 0.19f, 0.145f), skin);
                Ellipsoid(head, "Eye", new Vector3(side * 0.113f, 0.078f, 0.268f),
                    new Vector3(0.13f, 0.15f, 0.081f), ivory);
                Ellipsoid(head, "Pupil", new Vector3(side * 0.108f, 0.074f, 0.305f),
                    new Vector3(0.055f, 0.082f, 0.035f), hair);
                Ellipsoid(head, "Eyebrow", new Vector3(side * 0.122f, 0.17f, 0.241f),
                    new Vector3(0.15f, 0.046f, 0.065f), hair, side * -12f);
                Ellipsoid(head, "Moustache", new Vector3(side * 0.085f, -0.087f, 0.301f),
                    new Vector3(0.25f, 0.092f, 0.115f), hair, side * 16f);
                Ellipsoid(head, "Scarf tie", new Vector3(side * 0.078f, -0.386f, 0.27f),
                    new Vector3(0.10f, 0.20f, 0.07f), gold, side * 29f);
            }
        }

        private void BuildHat(Material ivory, Material red)
        {
            Transform hat = Group(head, "Chef Hat");
            hat.localPosition = new Vector3(0f, 0.26f, -0.025f);
            Ellipsoid(hat, "Red hatband", new Vector3(0f, -0.027f, 0f), new Vector3(0.65f, 0.165f, 0.59f), red);
            Ellipsoid(hat, "Toque base", new Vector3(0f, 0.05f, 0f), new Vector3(0.67f, 0.21f, 0.60f), ivory);
            Ellipsoid(hat, "Center puff", new Vector3(0f, 0.22f, 0.01f), new Vector3(0.52f, 0.44f, 0.63f), ivory);
            Ellipsoid(hat, "Left puff", new Vector3(-0.22f, 0.17f, 0.015f), new Vector3(0.43f, 0.34f, 0.51f), ivory, 13f);
            Ellipsoid(hat, "Right puff", new Vector3(0.22f, 0.17f, 0.015f), new Vector3(0.43f, 0.34f, 0.51f), ivory, -13f);
        }

        private Transform BuildArm(string name, float side, Material red, Material ivory, Material skin)
        {
            Transform arm = Group(chef, name);
            arm.localRotation = Quaternion.Euler(0f, 0f, side * 15f);
            Ellipsoid(arm, "Sleeve", new Vector3(0f, 0.11f, 0f), new Vector3(0.31f, 0.39f, 0.34f), red);
            Ellipsoid(arm, "Cuff", new Vector3(0f, -0.004f, 0.01f), new Vector3(0.27f, 0.12f, 0.29f), ivory);
            Ellipsoid(arm, "Forearm", new Vector3(0f, -0.13f, 0.035f), new Vector3(0.22f, 0.32f, 0.24f), skin);
            Ellipsoid(arm, "Hand", new Vector3(0f, -0.29f, 0.062f), new Vector3(0.25f, 0.23f, 0.26f), skin);
            return arm;
        }

        private Transform BuildLeg(string name, Material trousers, Material red, Material ivory)
        {
            Transform leg = Group(chef, name);
            Ellipsoid(leg, "Trouser leg", new Vector3(0f, 0.407f, 0f), new Vector3(0.27f, 0.56f, 0.31f), trousers);
            Ellipsoid(leg, "Shoe sole", new Vector3(0f, 0.047f, 0.09f), new Vector3(0.32f, 0.094f, 0.53f), ivory);
            Ellipsoid(leg, "Shoe", new Vector3(0f, 0.143f, 0.08f), new Vector3(0.31f, 0.22f, 0.49f), red);
            Ellipsoid(leg, "Shoe cap", new Vector3(0f, 0.131f, 0.251f), new Vector3(0.30f, 0.15f, 0.20f), ivory);
            return leg;
        }

        private Material MakeMaterial(Shader shader, string name, Color color)
        {
            var material = materialTemplate != null ? new Material(materialTemplate) : new Material(shader);
            material.name = name;
            material.hideFlags = HideFlags.DontSave;
            material.color = color;
            materials.Add(material);
            return material;
        }

        private static Transform Group(Transform parent, string name)
        {
            var group = new GameObject(name);
            group.transform.SetParent(parent, false);
            return group.transform;
        }

        private static Transform Ellipsoid(Transform parent, string name, Vector3 position, Vector3 size,
            Material material, float tiltDegrees = 0f)
        {
            GameObject shape = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shape.name = name;
            SphereCollider collider = shape.GetComponent<SphereCollider>();
            collider.enabled = false;
            Destroy(collider);
            shape.GetComponent<MeshRenderer>().sharedMaterial = material;
            Transform part = shape.transform;
            part.SetParent(parent, false);
            part.localPosition = position;
            part.localScale = size;
            part.localRotation = Quaternion.Euler(0f, 0f, tiltDegrees);
            return part;
        }
    }
}
