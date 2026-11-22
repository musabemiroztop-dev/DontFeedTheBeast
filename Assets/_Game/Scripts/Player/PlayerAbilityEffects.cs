using System.Collections.Generic;
using DontFeedTheBeast.Core;
using UnityEngine;

namespace DontFeedTheBeast.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerAbilities), typeof(PlayerDodge))]
    public sealed class PlayerAbilityEffects : MonoBehaviour
    {
        [SerializeField] private GameClock gameClock;
        [SerializeField] private Material lineMaterial;

        private readonly List<Pulse> pulses = new();
        private PlayerAbilities abilities;
        private PlayerDodge dodge;
        private PlayerStats stats;

        private double SimulationTime => gameClock != null ? gameClock.ElapsedTime : Time.timeAsDouble;

        private sealed class Pulse
        {
            public LineRenderer Line;
            public Vector3 Origin;
            public Vector3 Forward;
            public float Radius;
            public float Arc;
            public float Width;
            public Color Color;
            public double StartedAt;
            public float Duration;
        }

        private void Awake()
        {
            abilities = GetComponent<PlayerAbilities>();
            dodge = GetComponent<PlayerDodge>();
            stats = GetComponent<PlayerStats>();
        }

        private void OnEnable()
        {
            abilities.AttackUsed += ShowAttack;
            dodge.DodgeStarted += ShowDodge;
            stats.RunReset += Clear;
        }

        private void OnDisable()
        {
            abilities.AttackUsed -= ShowAttack;
            dodge.DodgeStarted -= ShowDodge;
            stats.RunReset -= Clear;
            Clear();
        }

        private void ShowAttack(PlayerAttack attack, Vector3 origin, Vector3 forward, float radius)
        {
            switch (attack)
            {
                case PlayerAttack.ShoulderBash:
                    Spawn(origin + Vector3.up * 0.8f, forward, radius, 82f, 0.14f,
                        new Color(1f, 0.83f, 0.38f), 0.2f);
                    break;
                case PlayerAttack.BellySlam:
                    Spawn(origin + Vector3.up * 0.07f, forward, radius, 158f, 0.2f,
                        new Color(1f, 0.35f, 0.12f), 0.34f);
                    Spawn(origin + Vector3.up * 0.18f, forward, radius * 0.75f, 120f, 0.1f,
                        new Color(1f, 0.8f, 0.32f), 0.27f);
                    break;
                case PlayerAttack.Shockwave:
                    Spawn(origin + Vector3.up * 0.07f, forward, radius, 360f, 0.17f,
                        new Color(1f, 0.74f, 0.19f), 0.46f);
                    Spawn(origin + Vector3.up * 0.14f, forward, radius * 0.8f, 360f, 0.09f,
                        new Color(1f, 0.91f, 0.52f), 0.42f);
                    break;
            }
        }

        private void ShowDodge(double time, Vector3 direction)
        {
            Spawn(transform.position + Vector3.up * 0.08f, -direction, 0.95f, 126f, 0.09f,
                new Color(0.99f, 0.91f, 0.74f), 0.22f);
        }

        private void Spawn(Vector3 origin, Vector3 forward, float radius, float arc, float width,
            Color color, float duration)
        {
            if (lineMaterial == null)
                return;

            var effect = new GameObject("Ability Pulse");
            effect.transform.SetParent(transform, false);
            LineRenderer line = effect.AddComponent<LineRenderer>();
            line.sharedMaterial = lineMaterial;
            line.useWorldSpace = true;
            line.positionCount = arc == 360f ? 49 : 23;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;

            var pulse = new Pulse
            {
                Line = line, Origin = origin, Forward = forward, Radius = radius, Arc = arc,
                Width = width, Color = color, StartedAt = SimulationTime, Duration = duration
            };
            pulses.Add(pulse);
            Draw(pulse, 0f);
        }

        private void LateUpdate()
        {
            double time = SimulationTime;
            for (int index = pulses.Count - 1; index >= 0; index--)
            {
                Pulse pulse = pulses[index];
                float progress = (float)((time - pulse.StartedAt) / pulse.Duration);
                if (progress >= 1f)
                {
                    Destroy(pulse.Line.gameObject);
                    pulses.RemoveAt(index);
                }
                else
                {
                    Draw(pulse, progress);
                }
            }
        }

        private static void Draw(Pulse pulse, float progress)
        {
            LineRenderer line = pulse.Line;
            float radius = pulse.Radius * Mathf.Lerp(0.28f, 1f, progress);
            Color color = pulse.Color;
            color.a = 1f - progress;
            line.startColor = color;
            line.endColor = color;
            line.widthMultiplier = pulse.Width * color.a;
            for (int index = 0; index < line.positionCount; index++)
            {
                float angle = pulse.Arc * ((float)index / (line.positionCount - 1) - 0.5f);
                Vector3 radial = Quaternion.AngleAxis(angle, Vector3.up) * pulse.Forward;
                line.SetPosition(index, pulse.Origin + radial * radius);
            }
        }

        private void Clear()
        {
            foreach (Pulse pulse in pulses)
                if (pulse.Line != null)
                    Destroy(pulse.Line.gameObject);
            pulses.Clear();
        }
    }
}
