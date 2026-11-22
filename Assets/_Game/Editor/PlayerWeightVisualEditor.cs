using DontFeedTheBeast.Player;
using UnityEditor;
using UnityEngine;

namespace DontFeedTheBeast.Editor
{
    [CustomEditor(typeof(PlayerWeightVisual))]
    public sealed class PlayerWeightVisualEditor : UnityEditor.Editor
    {
        private static readonly double[] PreviewWeights =
        {
            16d, 26d, 36d, 60d, 80d, 120d, 220d, 320d, 500d, 1000d, 2000d
        };

        private double previewWeight = 60d;
        private bool rejected;

        public override bool RequiresConstantRepaint() => EditorApplication.isPlaying;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var visual = (PlayerWeightVisual)target;
            PlayerStats stats = visual.GetComponentInParent<PlayerStats>();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Kilo Önizlemesi", EditorStyles.boldLabel);
            if (!EditorApplication.isPlaying || stats == null)
            {
                EditorGUILayout.HelpBox("Kilo örneklerini Gameplay sahnesinde Play Mode açıkken deneyin.",
                    MessageType.Info);
                return;
            }

            EditorGUILayout.LabelField("Mevcut kilo", $"{stats.Current.WeightKg:0.0} kg");
            for (int row = 0; row < PreviewWeights.Length; row += 4)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    for (int index = row; index < row + 4 && index < PreviewWeights.Length; index++)
                    {
                        double weight = PreviewWeights[index];
                        if (GUILayout.Button($"{weight:0} kg"))
                            ApplyPreview(stats, weight);
                    }
                }
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                previewWeight = EditorGUILayout.DoubleField("Hedef kilo", previewWeight);
                if (GUILayout.Button("Uygula", GUILayout.Width(65f)))
                    ApplyPreview(stats, previewWeight);
            }

            if (rejected)
            {
                EditorGUILayout.HelpBox("Önizleme için oyun devam etmeli ve oyuncu hayatta olmalı.",
                    MessageType.Warning);
            }
        }

        private void ApplyPreview(PlayerStats stats, double weight)
        {
            previewWeight = weight;
            rejected = !stats.ApplyResourceDelta(weightKg: weight - stats.Current.WeightKg);
        }
    }
}
