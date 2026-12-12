using System;
using System.Globalization;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Player;
using UnityEngine;
using UnityEngine.UI;

namespace DontFeedTheBeast.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler))]
    public sealed class GameplayHud : MonoBehaviour
    {
        private const float EdgeMargin = 32f;
        private const float ResourceWidth = 400f;
        private const float SummaryWidth = 300f;
        private const float RowHeight = 52f;
        private const float RowStride = 61f;
        private const float AbilityWidth = 295f;
        private const float AbilityHeight = 104f;
        private const float AbilityGap = 12f;
        private const int HeartCount = PlayerStats.MaximumHealth;

        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly Vector2 TopLeft = new(0f, 1f);
        private static readonly Vector2 TopRight = Vector2.one;
        private static readonly Vector2 BottomCenter = new(.5f, 0f);
        private static readonly Color32 Ink = new(64, 27, 24, 255);
        private static readonly Color32 Shadow = new(31, 14, 16, 128);
        private static readonly Color32 Mocha = new(83, 38, 31, 249);
        private static readonly Color32 Well = new(54, 26, 23, 255);
        private static readonly Color32 Cream = new(255, 228, 180, 255);
        private static readonly Color32 Highlight = new(255, 246, 222, 255);
        private static readonly Color32 Gold = new(250, 184, 70, 255);
        private static readonly Color32 Red = new(230, 78, 56, 255);
        private static readonly Color32 Blue = new(65, 180, 223, 255);
        private static readonly Color32 Green = new(164, 229, 103, 255);
        private static readonly Color32 Muted = new(239, 207, 178, 255);

        [SerializeField] private PlayerStats stats;
        [SerializeField] private PlayerAbilities abilities;
        [SerializeField] private PlayerDodge dodge;
        [SerializeField] private GameClock clock;

        private readonly HudShape[] heartFills = new HudShape[HeartCount];
        private readonly AbilityCard[] cards = new AbilityCard[4];
        private Font font;
        private Canvas canvas;
        private UnityEngine.UI.Text weightValue;
        private UnityEngine.UI.Text hungerValue;
        private UnityEngine.UI.Text energyValue;
        private UnityEngine.UI.Text scoreValue;
        private UnityEngine.UI.Text timeValue;
        private HudShape hungerFill;
        private HudShape energyFill;
        private int score;

        public void Configure(PlayerStats stats, PlayerAbilities abilities, PlayerDodge dodge, GameClock clock)
        {
            this.stats = stats;
            this.abilities = abilities;
            this.dodge = dodge;
            this.clock = clock;
        }

        public void SetScore(int value)
        {
            score = value;
        }

        private void Awake()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Build();
            gameObject.AddComponent<AIDiagnosticsPanel>().Build(font);
        }

        private void LateUpdate()
        {
            if (stats == null)
                return;

            bool introducing = clock != null && clock.IsIntroducing;
            if (canvas.enabled == introducing)
                canvas.enabled = !introducing;
            if (introducing)
                return;

            PlayerResourceSnapshot current = stats.Current;
            weightValue.text = FormatWeight(current.WeightKg);
            hungerValue.text = Percentage(current.Hunger);
            energyValue.text = Percentage(Math.Floor(current.Energy));
            scoreValue.text = score.ToString("N0", Turkish);
            timeValue.text = FormatTime(clock != null ? clock.RunElapsedTime : 0d);
            SetFill(hungerFill, current.Hunger / PlayerStats.MaximumHunger);
            SetFill(energyFill, current.Energy / PlayerStats.MaximumEnergy);

            for (int i = 0; i < heartFills.Length; i++)
            {
                GameObject heart = heartFills[i].gameObject;
                bool isFilled = i < current.Health;
                if (heart.activeSelf != isFilled)
                    heart.SetActive(isFilled);
            }

            bool paused = Time.timeScale <= 0f || (clock != null && clock.IsPaused);
            RenderAttack(cards[0], PlayerAttack.ShoulderBash, current, paused);
            RenderAttack(cards[1], PlayerAttack.BellySlam, current, paused);
            RenderAttack(cards[2], PlayerAttack.Shockwave, current, paused);
            RenderDodge(cards[3], current, paused);
        }

        private void Build()
        {
            canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var root = (RectTransform)transform;

            RectTransform resources = Slot(root, "Resources", TopLeft, new Vector2(EdgeMargin, -EdgeMargin),
                new Vector2(ResourceWidth, RowStride * 3f + 50f));
            weightValue = BuildMetric(resources, "Weight", "Kilo", HudSymbol.Weight, Gold, 0f, ResourceWidth);
            hungerValue = BuildMeter(resources, "Hunger", "Açlık", HudSymbol.Hunger, Red, -RowStride, out hungerFill);
            energyValue = BuildMeter(resources, "Energy", "Enerji", HudSymbol.Energy, Blue, -2f * RowStride, out energyFill);
            BuildHearts(resources);

            RectTransform summary = Slot(root, "RunSummary", TopRight, new Vector2(-EdgeMargin, -EdgeMargin),
                new Vector2(SummaryWidth, 2f * RowStride));
            scoreValue = BuildMetric(summary, "Score", "Skor", HudSymbol.Star, Gold, 0f, SummaryWidth);
            timeValue = BuildMetric(summary, "Time", "Süre", HudSymbol.Clock, Red, -RowStride, SummaryWidth);

            float totalWidth = cards.Length * AbilityWidth + (cards.Length - 1) * AbilityGap;
            RectTransform bar = Slot(root, "AbilityBar", BottomCenter, new Vector2(0f, EdgeMargin),
                new Vector2(totalWidth, AbilityHeight));
            cards[0] = BuildAbility(bar, 0, "ShoulderBash", "Omuz Atışı", "Sol Tık", HudSymbol.Shoulder, Gold);
            cards[1] = BuildAbility(bar, 1, "BellySlam", "Belly Slam", "Q", HudSymbol.Slam, new Color32(255, 155, 90, 255));
            cards[2] = BuildAbility(bar, 2, "Shockwave", "Shockwave", "E", HudSymbol.Shockwave, Blue);
            cards[3] = BuildAbility(bar, 3, "Dodge", "Kaçınma", "Space", HudSymbol.Dodge, Cream);
        }

        private UnityEngine.UI.Text BuildMetric(RectTransform parent, string id, string title, HudSymbol symbol,
            Color accent, float y, float width)
        {
            RectTransform row = BuildRow(parent, id, title, symbol, accent, y, width);
            float valueWidth = width - 140f;
            RectTransform value = Slot(row, id + "Well", TopRight, new Vector2(-6f, -7f),
                new Vector2(valueWidth, 38f));
            Shape(value, "Background", Well, radius: 14f);
            return Label(value, id + "Value", "", Highlight, 27, TextAnchor.MiddleCenter, bold: true);
        }

        private UnityEngine.UI.Text BuildMeter(RectTransform parent, string id, string title, HudSymbol symbol,
            Color accent, float y, out HudShape fill)
        {
            RectTransform row = BuildRow(parent, id, title, symbol, accent, y, ResourceWidth);
            RectTransform value = Slot(row, id + "Well", TopRight, new Vector2(-6f, -7f),
                new Vector2(ResourceWidth - 140f, 38f));
            Shape(value, "Background", Well, radius: 14f);
            RectTransform track = Inset(value, "Track", 3f);
            fill = Shape(track, id + "Fill", accent, radius: 11f);
            UnityEngine.UI.Text label = Label(value, id + "Value", "", Highlight, 24,
                TextAnchor.MiddleCenter, bold: true);
            var shadow = label.gameObject.AddComponent<Outline>();
            shadow.effectColor = Ink;
            shadow.effectDistance = new Vector2(1.35f, -1.35f);
            return label;
        }

        private RectTransform BuildRow(RectTransform parent, string id, string title, HudSymbol symbol,
            Color accent, float y, float width)
        {
            RectTransform row = Slot(parent, id, TopLeft, new Vector2(0f, y), new Vector2(width, RowHeight));
            Plate(row, Cream, 18f);
            RectTransform icon = Slot(row, "Icon", TopLeft, new Vector2(8f, -6f), new Vector2(40f, 40f));
            Shape(icon, "IconPlate", Mocha, radius: 13f);
            Shape(Inset(icon, "IconInset", 5f), "Symbol", accent, symbol);
            RectTransform label = Slot(row, "Title", TopLeft, new Vector2(54f, -2f), new Vector2(80f, 48f));
            Label(label, id + "Title", title, Ink, 22, TextAnchor.MiddleLeft, bold: true);
            return row;
        }

        private void BuildHearts(RectTransform resources)
        {
            RectTransform hearts = Slot(resources, "Hearts", TopLeft, new Vector2(4f, -3f * RowStride + 1f),
                new Vector2(282f, 50f));
            for (int i = 0; i < heartFills.Length; i++)
            {
                string id = "Heart" + (i + 1);
                RectTransform heart = Slot(hearts, id, TopLeft, new Vector2(i * 52f, 0f), new Vector2(52f, 48f));
                Shape(heart, id + "Outline", Ink, HudSymbol.Heart);
                Shape(Inset(heart, "Rim", 2f), id + "Rim", Highlight, HudSymbol.Heart);
                RectTransform inner = Inset(heart, "Inner", 5f);
                Shape(inner, id + "Empty", Well, HudSymbol.Heart);
                heartFills[i] = Shape(inner, id + "Fill", Red, HudSymbol.Heart);
                RectTransform glint = Slot(heartFills[i].rectTransform, "Glint", TopLeft,
                    new Vector2(13f, -10f), new Vector2(8f, 4f));
                Shape(glint, "Shine", new Color32(255, 179, 148, 255), radius: 2f);
            }
        }

        private AbilityCard BuildAbility(RectTransform parent, int index, string id, string title, string key,
            HudSymbol symbol, Color accent)
        {
            float x = index * (AbilityWidth + AbilityGap);
            RectTransform card = Slot(parent, id, TopLeft, new Vector2(x, 0f),
                new Vector2(AbilityWidth, AbilityHeight));
            HudShape frame = Plate(card, Mocha, 20f);
            RectTransform icon = Slot(card, "Icon", TopLeft, new Vector2(14f, -13f), new Vector2(48f, 48f));
            Shape(icon, "IconPlate", Well, radius: 13f);
            Shape(Inset(icon, "IconInset", 5f), "Symbol", accent, symbol);

            bool longKey = key.Length > 1;
            float keyWidth = longKey ? 78f : 34f;
            RectTransform keycap = Slot(card, "Keycap", TopRight, new Vector2(-12f, -14f),
                new Vector2(keyWidth, 32f));
            Shape(keycap, "Background", Cream, radius: 10f);
            Label(keycap, id + "Key", key, Ink, 18, TextAnchor.MiddleCenter, bold: true);
            RectTransform label = Slot(card, "Title", TopLeft, new Vector2(71f, -15f),
                new Vector2(AbilityWidth - keyWidth - 89f, 36f));
            Label(label, id + "Title", title, Highlight, 23, TextAnchor.MiddleLeft, bold: true);

            RectTransform status = Slot(card, "Status", TopLeft, new Vector2(13f, -66f),
                new Vector2(AbilityWidth - 26f, 28f));
            Shape(status, "Background", Well, radius: 9f);
            UnityEngine.UI.Text statusLabel = Label(Inset(status, "TextInset", 3f), id + "Status",
                "", Highlight, 17, TextAnchor.MiddleCenter, bold: true);
            return new AbilityCard(frame, statusLabel);
        }

        private void RenderAttack(AbilityCard card, PlayerAttack attack, PlayerResourceSnapshot current, bool paused)
        {
            if (abilities == null)
            {
                card.Set("Kullanılamıyor", Muted);
                return;
            }

            AbilityStatus status = abilities.GetStatus(attack);
            if (!status.IsUnlocked)
            {
                card.Set("Kilitli · Gerekli kilo " + status.UnlockWeightKg.ToString("N0", Turkish) + " kg", Muted);
                return;
            }

            RenderAvailability(card, current, paused, status.CooldownRemaining, status.EnergyCost, status.CanUse);
        }

        private void RenderDodge(AbilityCard card, PlayerResourceSnapshot current, bool paused)
        {
            if (dodge == null)
            {
                card.Set("Kullanılamıyor", Muted);
                return;
            }

            if (current.IsAlive && !paused && dodge.IsDodging)
            {
                card.Set("Kaçınıyor", Gold);
                return;
            }

            RenderAvailability(card, current, paused, dodge.CooldownRemaining, dodge.EnergyCost, dodge.DodgeAllowed);
        }

        private static void RenderAvailability(AbilityCard card, PlayerResourceSnapshot current,
            bool paused, double cooldown, double cost, bool allowsAction)
        {
            if (!current.IsAlive)
                card.Set("Tur bitti", Muted);
            else if (paused)
                card.Set("Duraklatıldı", Muted);
            else if (cooldown > 0d)
                card.Set("Bekleme · " + (Math.Ceiling(cooldown * 10d) / 10d).ToString("0.0", Turkish) + " sn", Gold);
            else if (current.Energy < cost)
                card.Set("Enerji yetersiz · " + cost.ToString("0.#", Turkish) + " gerekli", new Color32(255, 148, 130, 255));
            else if (!allowsAction)
                card.Set("Kullanılamıyor", Muted);
            else
                card.Set("Hazır · " + cost.ToString("0.#", Turkish) + " enerji", Green);
        }

        private static HudShape Plate(RectTransform parent, Color fill, float radius)
        {
            RectTransform shadow = Inset(parent, "ShadowLayer", 0f);
            shadow.anchoredPosition = new Vector2(1f, -4f);
            Shape(shadow, "Shadow", Shadow, radius: radius);
            Shape(parent, "Outline", Ink, radius: radius);
            HudShape rim = Shape(Inset(parent, "RimLayer", 2f), "Rim", Cream, radius: radius - 2f);
            Shape(Inset(parent, "SurfaceLayer", 4f), "Surface", fill, radius: radius - 4f);
            return rim;
        }

        private static HudShape Shape(RectTransform parent, string name, Color color,
            HudSymbol symbol = HudSymbol.None, float radius = 0f)
        {
            RectTransform rect = Inset(parent, name, 0f);
            var graphic = rect.gameObject.AddComponent<HudShape>();
            graphic.color = color;
            graphic.Symbol = symbol;
            graphic.Radius = radius;
            graphic.raycastTarget = false;
            return graphic;
        }

        private UnityEngine.UI.Text Label(RectTransform parent, string name, string value, Color color,
            int height, TextAnchor alignment, bool bold)
        {
            RectTransform rect = Inset(parent, name, 0f);
            var label = rect.gameObject.AddComponent<UnityEngine.UI.Text>();
            label.font = font;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.fontSize = height;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = Mathf.Min(15, height);
            label.resizeTextMaxSize = height;
            label.alignment = alignment;
            label.color = color;
            label.raycastTarget = false;
            label.supportRichText = false;
            label.text = value;
            return label;
        }

        private static RectTransform Slot(RectTransform parent, string name, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            RectTransform rect = CreateRect(parent, name);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = offset;
            rect.sizeDelta = size;
            return rect;
        }

        private static RectTransform Inset(RectTransform parent, string name, float pixels)
        {
            RectTransform rect = CreateRect(parent, name);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.one * pixels;
            rect.offsetMax = -Vector2.one * pixels;
            return rect;
        }

        private static RectTransform CreateRect(RectTransform parent, string name)
        {
            var child = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)child.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static void SetFill(HudShape fill, double percent)
        {
            RectTransform rect = fill.rectTransform;
            rect.anchorMax = new Vector2(Mathf.Clamp01((float)percent), 1f);
        }

        private static string Percentage(double value) => "%" + value.ToString("0", Turkish);

        private static string FormatWeight(double weightKg)
        {
            // A displayed value must not imply that an exact ability threshold has been reached.
            double displayedWeight = Math.Round(weightKg, 1);
            if (displayedWeight > weightKg)
                displayedWeight -= 0.1d;
            return displayedWeight.ToString("N1", Turkish) + " kg";
        }

        private static string FormatTime(double seconds)
        {
            long elapsed = Math.Max(0L, (long)seconds);
            return (elapsed / 60).ToString("00", Turkish) + ":" + (elapsed % 60).ToString("00", Turkish);
        }

        private readonly struct AbilityCard
        {
            private readonly HudShape frame;
            private readonly UnityEngine.UI.Text status;

            public AbilityCard(HudShape frame, UnityEngine.UI.Text status)
            {
                this.frame = frame;
                this.status = status;
            }

            public void Set(string message, Color color)
            {
                status.text = message;
                status.color = color;
                frame.color = color;
            }
        }
    }
}
