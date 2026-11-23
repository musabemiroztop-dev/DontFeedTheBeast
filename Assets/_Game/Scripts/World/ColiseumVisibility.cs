using System;
using System.Collections.Generic;
using DontFeedTheBeast.Food;
using DontFeedTheBeast.Player;
using UnityEngine;

namespace DontFeedTheBeast.World
{
    [DefaultExecutionOrder(80)]
    [DisallowMultipleComponent]
    public sealed class ColiseumVisibility : MonoBehaviour
    {
        [Serializable]
        public struct Section
        {
            [SerializeField] private Renderer architecture;
            [SerializeField] private Renderer spectators;

            public Section(Renderer architecture, Renderer spectators)
            {
                this.architecture = architecture;
                this.spectators = spectators;
            }

            internal Bounds GetBounds()
            {
                Bounds bounds = architecture.bounds;
                bounds.Encapsulate(spectators.bounds);
                bounds.Expand(.20f);
                return bounds;
            }

            internal void SetHidden(bool hidden)
            {
                if (architecture != null)
                    architecture.forceRenderingOff = hidden;
                if (spectators != null)
                    spectators.forceRenderingOff = hidden;
            }
        }

        private static readonly float[] HorizontalSamples = { .12f, .31f, .50f, .69f, .88f };
        private static readonly float[] VerticalSamples = { .17f, .29f, .42f, .55f, .68f, .81f };

        [SerializeField] private Section[] sections;
        [SerializeField] private Vector2 playableHalfExtents;
        private readonly List<(Ray Ray, float Distance)> sightlines = new(48);
        private IsometricFollowCamera follow;
        private Camera view;
        private Transform actor;
        private Transform practiceTarget;
        private FoodSpawnDirector foodDirector;

        public int SectionCount => sections?.Length ?? 0;
        public int HiddenSectionCount { get; private set; }

        public void Configure(Section[] occluders, Vector2 halfExtents)
        {
            sections = occluders;
            playableHalfExtents = halfExtents;
        }

        private void Start()
        {
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
            {
                if (follow == null)
                    follow = root.GetComponentInChildren<IsometricFollowCamera>();
                if (actor == null && root.TryGetComponent(out PlayerStats player))
                    actor = player.transform;
                if (practiceTarget == null && root.GetComponentInChildren<AbilityTestTarget>() is AbilityTestTarget target)
                    practiceTarget = target.transform;
                if (foodDirector == null && root.TryGetComponent(out FoodSpawnDirector director))
                    foodDirector = director;
            }

            if (follow != null)
                view = follow.GetComponent<Camera>();
        }

        private void LateUpdate()
        {
            if (sections == null || view == null)
                return;

            // Sightlines between points inside the convex field cannot cross the exterior stands.
            if (follow.IsIntroductionPlaying || IsInsideField(view.transform.position))
            {
                if (HiddenSectionCount != 0)
                    Restore();
                return;
            }

            BuildSightlines();
            HiddenSectionCount = 0;
            foreach (Section section in sections)
            {
                Bounds bounds = section.GetBounds();
                bool hidden = BlocksPlayArea(bounds);
                section.SetHidden(hidden);
                if (hidden)
                    HiddenSectionCount++;
            }
        }

        private void BuildSightlines()
        {
            sightlines.Clear();
            var floor = new Plane(transform.up, transform.position + transform.up * .20f);
            foreach (float y in VerticalSamples)
            {
                foreach (float x in HorizontalSamples)
                {
                    Ray ray = view.ViewportPointToRay(new Vector3(x, y));
                    if (!floor.Raycast(ray, out float distance))
                        continue;

                    if (IsInsideField(ray.GetPoint(distance)))
                        sightlines.Add((ray, distance));
                }
            }

            if (actor != null)
            {
                AddVisibleSightline(actor.position + Vector3.up * .65f);
                AddVisibleSightline(actor.position + Vector3.up * 2.2f);
            }
            if (practiceTarget != null)
                AddVisibleSightline(practiceTarget.position + Vector3.up * .85f);
            if (foodDirector != null)
                foreach (FoodInstance food in foodDirector.ActiveFoods)
                    AddVisibleSightline(food.Position + Vector3.up * .27f);
        }

        private bool IsInsideField(Vector3 worldPosition)
        {
            Vector3 local = transform.InverseTransformPoint(worldPosition);
            return Mathf.Abs(local.x) <= playableHalfExtents.x && Mathf.Abs(local.z) <= playableHalfExtents.y;
        }

        private void AddVisibleSightline(Vector3 position)
        {
            Vector3 viewport = view.WorldToViewportPoint(position);
            if (viewport.z <= 0f || viewport.x < 0f || viewport.x > 1f || viewport.y < 0f || viewport.y > 1f)
                return;

            Vector3 direction = position - view.transform.position;
            float distance = direction.magnitude;
            if (distance > .01f)
                sightlines.Add((new Ray(view.transform.position, direction / distance), distance));
        }

        private bool BlocksPlayArea(Bounds bounds)
        {
            foreach (var (ray, distance) in sightlines)
            {
                if (bounds.Contains(ray.origin) ||
                    (bounds.IntersectRay(ray, out float hit) && hit >= 0f && hit < distance))
                    return true;
            }

            return false;
        }

        private void OnDisable() => Restore();

        private void Restore()
        {
            if (sections == null)
                return;

            foreach (Section section in sections)
                section.SetHidden(false);
            HiddenSectionCount = 0;
        }
    }
}
