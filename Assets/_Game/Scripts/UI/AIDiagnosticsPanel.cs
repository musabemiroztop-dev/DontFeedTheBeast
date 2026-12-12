using System.Globalization;
using System.Linq;
using System.Text;
using DontFeedTheBeast.AI;
using DontFeedTheBeast.Enemy;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace DontFeedTheBeast.UI
{
    [DisallowMultipleComponent]
    public sealed class AIDiagnosticsPanel : MonoBehaviour
    {
        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
        private RectTransform plate;
        private Text details;
        private LokmaciDirector director;
        private int? currentState;
        private float nextRefresh;

        private void Start()
        {
            director = gameObject.scene.GetRootGameObjects()
                .Select(root => root.GetComponentInChildren<LokmaciDirector>())
                .FirstOrDefault(candidate => candidate);
        }

        internal void Build(Font font)
        {
            var area = new GameObject("AI Telemetry", typeof(RectTransform), typeof(Image));
            plate = (RectTransform)area.transform;
            plate.SetParent(transform, false);
            plate.anchorMin = plate.anchorMax = plate.pivot = Vector2.one;
            plate.anchoredPosition = new Vector2(-32f, -168f);
            plate.sizeDelta = new Vector2(565f, 540f);
            var background = area.GetComponent<Image>();
            background.color = new Color32(36, 20, 24, 245);
            background.raycastTarget = false;

            var heading = AddText("AI Başlık", font, 26, new Color32(250, 184, 70, 255), 1f, 1f, 58f);
            heading.fontStyle = FontStyle.Bold;
            heading.text = "LOKMACI  ·  AI GÖZLEMİ                 F3";
            details = AddText("AI Değerleri", font, 22, new Color32(255, 239, 211, 255), 0f, 1f, 0f);
            details.rectTransform.offsetMax = new Vector2(-20f, -63f);
            details.rectTransform.offsetMin = new Vector2(20f, 18f);
            details.alignment = TextAnchor.UpperLeft;
            plate.gameObject.SetActive(false);
        }

        private Text AddText(string name, Font font, int size, Color color, float bottom, float top, float height)
        {
            var item = new GameObject(name, typeof(RectTransform), typeof(Text));
            var rect = (RectTransform)item.transform;
            rect.SetParent(plate, false);
            rect.anchorMin = new Vector2(0f, bottom);
            rect.anchorMax = new Vector2(1f, top);
            rect.offsetMin = new Vector2(20f, -height);
            rect.offsetMax = new Vector2(-20f, -8f);
            var text = item.GetComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAnchor.MiddleLeft;
            text.supportRichText = false;
            text.raycastTarget = false;
            return text;
        }

        private void Update()
        {
            if (Keyboard.current?.f3Key.wasPressedThisFrame == true)
            {
                plate.gameObject.SetActive(!plate.gameObject.activeSelf);
                nextRefresh = 0f;
            }
            if (!plate.gameObject.activeSelf || Time.unscaledTime < nextRefresh)
                return;

            nextRefresh = Time.unscaledTime + .1f;
            Refresh();
        }

        private void Refresh()
        {
            if (!director)
            {
                details.text = "AI henüz hazır değil.";
                return;
            }

            var enemy = director.Active;
            if (!enemy)
                currentState = null;
            else if (enemy.TryReadCurrentState(out int live))
                currentState = live;

            QLearningPolicy policy = director.Policy;
            var content = new StringBuilder(540);
            content.AppendLine(director.ActiveProfile == AIProfileId.PretrainedPersonal
                ? "Profil  ·  Ön eğitimli kişisel" : "Profil  ·  Eğitimsiz kişisel");
            content.AppendLine($"Durum  ·  {(currentState is int state ? DescribeState(state) : "—")}");
            if (currentState is int row)
                content.AppendLine($"Q  ·  A1 {Number(policy.GetValue(row, AttackActions.A1))}   A2 {Number(policy.GetValue(row, AttackActions.A2))}   A3 {Number(policy.GetValue(row, AttackActions.A3))}");
            else
                content.AppendLine("Q  ·  A1 —   A2 —   A3 —");
            if (director.LastDecision is AttackDecision choice)
            {
                content.AppendLine($"Seçim  ·  {choice.Attempt.Action}  |  Durum #{choice.Attempt.State}  |  {choice.Available}");
                string mode = choice.Explored ? "Exploration · rastgele" : "Exploitation · en yüksek Q";
                string tie = !choice.Explored && choice.CandidateCount > 1 ? " (eşitlik)" : "";
                content.AppendLine($"{mode}{tie}  |  ε {Number(choice.Epsilon)}");
            }
            else
                content.AppendLine("Seçim  ·  —");
            content.AppendLine($"Epsilon  ·  {Number(policy.Epsilon)}   |   Öğrenme  {policy.TrainingCount}");
            content.AppendLine($"Tur  ·  İsabet {director.HitCount}   |   Iska {director.MissCount}");

            if (director.RecentAttacks.Count > 0)
            {
                AttackResolution last = director.RecentAttacks.Last();
                content.AppendLine($"Son  ·  {last.Attempt.Action} {Outcome(last.Outcome)}  |  Ödül {Reward(last)}");
                content.AppendLine($"Q  ·  {Number(last.QBefore)} → {Number(last.QAfter)}");
            }
            else
                content.AppendLine("Son sonuç  ·  —");

            content.AppendLine().AppendLine("SON 5 SALDIRI");
            foreach (var result in director.RecentAttacks.Reverse())
                content.AppendLine($"{result.Attempt.Action}  ·  #{result.Attempt.State}  ·  {Outcome(result.Outcome)}  ·  {Reward(result)}");
            details.text = content.ToString();
        }

        private static string DescribeState(int state)
        {
            string distance = (state / 18) switch { 0 => "Yakın", 1 => "Orta", _ => "Uzak" };
            string action = (state / 6 % 3) switch { 0 => "Hareketli", 1 => "Sabit", _ => "Yemek ritüeli" };
            string reaction = (state % 3) switch { 0 => "Erken", 1 => "Son an", _ => "Nadir / bilinmiyor" };
            string weight = state / 3 % 2 == 0 ? "Hafif" : "Ağır";
            return $"#{state}  {distance} / {action} / {weight} / {reaction}";
        }

        private static string Outcome(AttackOutcome outcome) => outcome switch
        {
            AttackOutcome.Hit => "İsabet",
            AttackOutcome.Displaced => "Yer değiştirdi",
            AttackOutcome.Missed => "Iska",
            AttackOutcome.Interrupted => "Kesildi",
            AttackOutcome.Invulnerable => "Korundu",
            _ => "İptal"
        };

        private static string Number(double value) => value.ToString("0.000", Turkish);
        private static string Reward(AttackResolution result) =>
            result.Reward?.ToString("+0.##;-0.##;0", Turkish) ?? "—";
    }
}
