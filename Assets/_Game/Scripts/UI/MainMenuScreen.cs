using DontFeedTheBeast.Audio;
using System;
using System.Globalization;
using DontFeedTheBeast.AI;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DontFeedTheBeast.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler))]
    [RequireComponent(typeof(GraphicRaycaster))]
    public sealed class MainMenuScreen : MonoBehaviour
    {
        private const string GameplayScene = "Gameplay";
        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly Color32 Ink = new(39, 19, 24, 255);
        private static readonly Color32 Wine = new(87, 34, 39, 255);
        private static readonly Color32 Brick = new(131, 51, 44, 255);
        private static readonly Color32 Copper = new(178, 104, 65, 255);
        private static readonly Color32 Gold = new(255, 197, 100, 255);
        private static readonly Color32 Cream = new(255, 236, 198, 255);
        private static readonly Color32 Muted = new(236, 194, 158, 255);

        private Font font;
        private CanvasGroup interaction;
        private RectTransform mainPage;
        private RectTransform controlsPage;
        private RectTransform settingsPage;
        private Text untrainedCount;
        private Text pretrainedCount;
        private Text profileLabel;
        private Text status;
        private HudShape untrainedOutline;
        private HudShape pretrainedOutline;
        private Button untrainedButton;
        private Button pretrainedButton;
        private Button controlsButton;
        private Button settingsButton;
        private Button controlsBack;
        private Slider masterVolume;

        public AIProfileId SelectedProfile { get; private set; }
        public bool IsLaunching { get; private set; }

        private void Awake()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600f, 900f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            interaction = gameObject.AddComponent<CanvasGroup>();

            var root = (RectTransform)transform;
            BuildBackdrop(root);
            BuildHome(root);
            BuildControls(root);
            BuildSettings(root);
            EnsureEventSystem();
            SetProfile(AIProfileSession.SelectedProfile);
            RefreshProfileSummaries();
        }

        private void Start() => Focus(SelectedProfile == AIProfileId.PretrainedPersonal ? pretrainedButton : untrainedButton);

        private void Update()
        {
            if (Keyboard.current?.escapeKey.wasPressedThisFrame != true)
                return;

            if (controlsPage.gameObject.activeSelf)
                ShowHome(controlsButton);
            else if (settingsPage.gameObject.activeSelf)
                ShowHome(settingsButton);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (focused && !IsLaunching && untrainedCount != null)
                RefreshProfileSummaries();
        }

        public void RefreshProfileSummaries()
        {
            DisplaySummary(untrainedCount, AIProfileSession.GetSummary(AIProfileId.UntrainedPersonal));
            DisplaySummary(pretrainedCount, AIProfileSession.GetSummary(AIProfileId.PretrainedPersonal));
        }

        private static void DisplaySummary(Text label, AIProfileSummary summary)
        {
            string count = summary.TrainingCount.ToString("N0", Turkish) + " güncelleme";
            if (!string.IsNullOrEmpty(summary.WarningMessage))
                count += " · Yedek başlangıç";
            label.text = count;
        }

        private void SetProfile(AIProfileId profile)
        {
            if (IsLaunching)
                return;

            SelectedProfile = profile;
            AIProfileSession.SelectProfile(profile);
            bool pretrained = profile == AIProfileId.PretrainedPersonal;
            untrainedOutline.color = pretrained ? Copper : Gold;
            pretrainedOutline.color = pretrained ? Gold : Copper;
            profileLabel.text = pretrained ? "Seçili profil · Önceden eğitilmiş" : "Seçili profil · Sıfırdan öğrenen";
        }

        private void Launch()
        {
            if (IsLaunching)
                return;
            if (!Application.CanStreamedLevelBeLoaded(GameplayScene))
            {
                status.text = "Gameplay sahnesi açılamadı.";
                return;
            }

            IsLaunching = true;
            interaction.interactable = false;
            interaction.blocksRaycasts = false;
            status.text = "Arena hazırlanıyor…";
            AIProfileSession.SelectProfile(SelectedProfile);
            if (SceneManager.LoadSceneAsync(GameplayScene, LoadSceneMode.Single) != null)
                return;

            IsLaunching = false;
            interaction.interactable = true;
            interaction.blocksRaycasts = true;
            status.text = "Arena açılamadı. Yeniden deneyin.";
        }

        private void Quit()
        {
            if (IsLaunching)
                return;
#if UNITY_EDITOR
            status.text = "Çıkış, Windows oyuncusunda uygulamayı kapatır.";
#else
            Application.Quit();
#endif
        }

        private void BuildBackdrop(RectTransform root)
        {
            AddShape(Stretch(root, "Backdrop"), Ink, 0f);
            var panorama = Resources.Load<Texture2D>("Stage7/ColiseumPanorama");
            if (panorama != null)
            {
                var art = Stretch(root, "ColiseumBackdrop").gameObject.AddComponent<RawImage>();
                art.texture = panorama;
                art.color = new Color32(175, 126, 111, 255);
                art.raycastTarget = false;
                var ratio = art.gameObject.AddComponent<AspectRatioFitter>();
                ratio.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                ratio.aspectRatio = panorama.width / (float)panorama.height;
            }

            AddShape(Stretch(root, "WarmTint"), new Color32(43, 18, 30, 86), 0f);
            RectTransform top = Rect(root, "FestivalTrim", Vector2.up * 447f, new Vector2(1600f, 6f));
            AddShape(top, Gold, 0f);
        }

        private void BuildHome(RectTransform root)
        {
            mainPage = Rect(root, "MainPanel", new Vector2(-380f, 0f), new Vector2(720f, 822f));
            Frame(mainPage, new Color32(57, 22, 28, 249), 28f);
            TextAt(mainPage, "Overline", "BÜYÜK AÇIK BÜFE", new Vector2(0f, 344f), new Vector2(626f, 38f),
                23, Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            TextAt(mainPage, "GameTitle", "DON’T FEED\nTHE BEAST", new Vector2(0f, 255f), new Vector2(626f, 146f),
                74, Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
            TextAt(mainPage, "ProfileHeading", "RAKİBİNİ SEÇ", new Vector2(0f, 147f), new Vector2(626f, 32f),
                21, Muted, TextAnchor.MiddleLeft, FontStyle.Bold);

            untrainedButton = ProfileCard(mainPage, "UntrainedProfile", "Sıfırdan Öğrenen Canavar",
                "Karşılaşmalarınızla öğrenmeye başlar.", "UntrainedTrainingCount", 78f,
                () => SetProfile(AIProfileId.UntrainedPersonal), out untrainedOutline, out untrainedCount);
            pretrainedButton = ProfileCard(mainPage, "PretrainedProfile", "Önceden Eğitilmiş Canavar",
                "Eğitimli bir modelle başlar ve öğrenmeyi sürdürür.", "PretrainedTrainingCount", -40f,
                () => SetProfile(AIProfileId.PretrainedPersonal), out pretrainedOutline, out pretrainedCount);

            profileLabel = TextAt(mainPage, "SelectedProfile", "", new Vector2(0f, -122f),
                new Vector2(626f, 34f), 21, Gold, TextAnchor.MiddleLeft);
            MakeButton(mainPage, "PlayButton", "OYNA", new Vector2(0f, -180f), new Vector2(626f, 69f),
                Gold, Ink, 31, Launch);
            controlsButton = MakeButton(mainPage, "ControlsButton", "Kontroller", new Vector2(-211f, -264f),
                new Vector2(204f, 55f), Brick, Cream, 23, ShowControls);
            settingsButton = MakeButton(mainPage, "SettingsButton", "Ses Ayarları", new Vector2(0f, -264f),
                new Vector2(204f, 55f), Brick, Cream, 23, ShowSettings);
            MakeButton(mainPage, "QuitButton", "Çıkış", new Vector2(211f, -264f),
                new Vector2(204f, 55f), Brick, Cream, 23, Quit);
            status = TextAt(mainPage, "MenuStatus", "", new Vector2(0f, -339f), new Vector2(626f, 55f),
                20, Cream, TextAnchor.MiddleLeft);
        }

        private void BuildControls(RectTransform root)
        {
            controlsPage = Rect(root, "ControlsPanel", Vector2.zero, new Vector2(760f, 650f));
            Frame(controlsPage, Wine, 26f);
            TextAt(controlsPage, "ControlsTitle", "Kontroller", new Vector2(0f, 243f), new Vector2(640f, 75f),
                50, Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
            string[] keys = { "W A S D", "Shift", "Space", "Sol Tık", "Q", "E", "Esc" };
            string[] actions =
            {
                "Hareket et", "Koş", "Kaçın · Her kiloda", "Omuz Atışı · Her kiloda",
                $"Belly Slam · {PlayerAbilities.BellySlamUnlockKg} kg'da açılır",
                $"Shockwave · {PlayerAbilities.ShockwaveUnlockKg} kg'da açılır",
                "Duraklat / devam et"
            };
            for (int i = 0; i < keys.Length; i++)
            {
                float y = 167f - i * 51f;
                RectTransform badge = Rect(controlsPage, "Key" + i, new Vector2(-244f, y), new Vector2(149f, 43f));
                AddShape(badge, Gold, 13f);
                AddText(Stretch(badge, "Label"), keys[i], 23, Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
                TextAt(controlsPage, "Action" + i, actions[i], new Vector2(77f, y),
                    new Vector2(469f, 43f), 26, Cream, TextAnchor.MiddleLeft);
            }
            controlsBack = MakeButton(controlsPage, "ControlsBackButton", "Geri", new Vector2(-231f, -235f),
                new Vector2(177f, 57f), Gold, Ink, 25, () => ShowHome(controlsButton));
            controlsPage.gameObject.SetActive(false);
        }

        private void BuildSettings(RectTransform root)
        {
            settingsPage = Rect(root, "SettingsPanel", Vector2.zero, new Vector2(760f, 638f));
            Frame(settingsPage, Wine, 26f);
            TextAt(settingsPage, "SettingsTitle", "Ses Ayarları", new Vector2(0f, 226f), new Vector2(640f, 75f),
                50, Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
            masterVolume = VolumeRow("MasterVolume", "Genel", 116f, AudioPreferences.Master, value => AudioPreferences.Master = value);
            VolumeRow("MusicVolume", "Müzik", 12f, AudioPreferences.Music, value => AudioPreferences.Music = value);
            VolumeRow("EffectsVolume", "Efekt", -92f, AudioPreferences.Effects, value => AudioPreferences.Effects = value);
            MakeButton(settingsPage, "SettingsBackButton", "Geri", new Vector2(-231f, -229f),
                new Vector2(177f, 57f), Gold, Ink, 25, () => ShowHome(settingsButton));
            settingsPage.gameObject.SetActive(false);
        }

        private Slider VolumeRow(string name, string title, float y, float start, Action<float> save)
        {
            var row = Rect(settingsPage, name + "Row", new Vector2(0f, y), new Vector2(640f, 92f));
            TextAt(row, name + "Title", title, new Vector2(-101f, 25f), new Vector2(438f, 38f),
                25, Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
            var valueLabel = TextAt(row, name + "Value", "", new Vector2(262f, 25f), new Vector2(116f, 38f),
                22, Gold, TextAnchor.MiddleRight, FontStyle.Bold);
            var control = Rect(row, name, new Vector2(0f, -20f), new Vector2(640f, 42f));
            var slider = control.gameObject.AddComponent<Slider>();
            AddShape(Rect(control, "Track", Vector2.zero, new Vector2(614f, 18f)), Ink, 8f, interactive: true);
            var fillArea = Stretch(control, "FillArea", new Vector2(13f, 13f), new Vector2(-13f, -13f));
            RectTransform fill = Stretch(fillArea, "Fill");
            AddShape(fill, Gold, 8f);
            RectTransform handleArea = Stretch(control, "HandleArea", new Vector2(13f, 0f), new Vector2(-13f, 0f));
            var handle = Rect(handleArea, "Handle", Vector2.zero, new Vector2(30f, 30f));
            var thumb = AddShape(handle, Cream, 15f, interactive: true);
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = thumb;
            slider.SetValueWithoutNotify(start);
            DisplayVolume(valueLabel, start);
            slider.onValueChanged.AddListener(value =>
            {
                save(value);
                DisplayVolume(valueLabel, value);
            });
            SetSelectableColors(slider);
            return slider;
        }

        private static void DisplayVolume(Text label, float value) =>
            label.text = "%" + Mathf.RoundToInt(value * 100f).ToString(Turkish);

        private Button ProfileCard(RectTransform parent, string id, string title, string description,
            string countName, float y, Action action, out HudShape outline, out Text count)
        {
            var root = Rect(parent, id, new Vector2(0f, y), new Vector2(626f, 106f));
            var button = root.gameObject.AddComponent<Button>();
            outline = AddShape(Stretch(root, "Outline"), Gold, 19f, interactive: true);
            AddShape(Inset(root, "Surface", 3f), Wine, 17f);
            TextAt(root, id + "Title", title, new Vector2(-4f, 24f), new Vector2(574f, 37f),
                26, Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
            TextAt(root, id + "Description", description, new Vector2(-4f, -3f), new Vector2(574f, 30f),
                19, Muted, TextAnchor.MiddleLeft);
            count = TextAt(root, countName, "", new Vector2(-4f, -31f), new Vector2(574f, 30f),
                19, Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            button.targetGraphic = outline;
            button.onClick.AddListener(() =>
            {
                AudioDirector.Play(SoundCue.MenuClick);
                action();
            });
            SetSelectableColors(button);
            return button;
        }

        private Button MakeButton(RectTransform parent, string name, string label, Vector2 center, Vector2 size,
            Color surface, Color textColor, int fontSize, Action action)
        {
            var root = Rect(parent, name, center, size);
            var button = root.gameObject.AddComponent<Button>();
            AddShape(Stretch(root, "Border"), Copper, 16f);
            button.targetGraphic = AddShape(Inset(root, "Face", 2f), surface, 14f, interactive: true);
            AddText(Inset(root, "Label", 5f), label, fontSize, textColor, TextAnchor.MiddleCenter, FontStyle.Bold);
            button.onClick.AddListener(() =>
            {
                AudioDirector.Play(SoundCue.MenuClick);
                action();
            });
            SetSelectableColors(button);
            return button;
        }

        private static void SetSelectableColors(Selectable selectable)
        {
            ColorBlock colors = selectable.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color32(255, 228, 159, 255);
            colors.selectedColor = new Color32(255, 225, 135, 255);
            colors.pressedColor = new Color32(206, 165, 116, 255);
            colors.fadeDuration = 0.08f;
            selectable.colors = colors;
        }

        private void ShowControls()
        {
            if (IsLaunching)
                return;
            mainPage.gameObject.SetActive(false);
            controlsPage.gameObject.SetActive(true);
            Focus(controlsBack);
        }

        private void ShowSettings()
        {
            if (IsLaunching)
                return;
            mainPage.gameObject.SetActive(false);
            settingsPage.gameObject.SetActive(true);
            Focus(masterVolume);
        }

        private void ShowHome(Selectable source)
        {
            controlsPage.gameObject.SetActive(false);
            settingsPage.gameObject.SetActive(false);
            mainPage.gameObject.SetActive(true);
            Focus(source);
        }

        private static void Focus(Selectable selectable) =>
            EventSystem.current?.SetSelectedGameObject(selectable.gameObject);

        private void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null)
                return;

            var system = new GameObject("Menu Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));
            SceneManager.MoveGameObjectToScene(system, gameObject.scene);
        }

        private static void Frame(RectTransform root, Color face, float radius)
        {
            AddShape(Stretch(root, "Border"), Copper, radius);
            AddShape(Inset(root, "Lining", 3f), Ink, radius - 3f);
            AddShape(Inset(root, "Surface", 6f), face, radius - 6f);
        }

        private Text TextAt(RectTransform parent, string name, string text, Vector2 center, Vector2 size, int fontSize,
            Color color, TextAnchor alignment, FontStyle style = FontStyle.Normal) =>
            AddText(Rect(parent, name, center, size), text, fontSize, color, alignment, style);

        private Text AddText(RectTransform rect, string text, int fontSize, Color color, TextAnchor alignment,
            FontStyle style)
        {
            var label = rect.gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = fontSize;
            label.fontStyle = style;
            label.alignment = alignment;
            label.color = color;
            label.raycastTarget = false;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 16;
            label.resizeTextMaxSize = fontSize;
            label.text = text;
            return label;
        }

        private static HudShape AddShape(RectTransform rect, Color color, float radius, bool interactive = false)
        {
            var shape = rect.gameObject.AddComponent<HudShape>();
            shape.color = color;
            shape.Radius = radius;
            shape.raycastTarget = interactive;
            return shape;
        }

        private static RectTransform Rect(RectTransform parent, string name, Vector2 center, Vector2 size)
        {
            var rect = Child(parent, name);
            rect.anchorMin = rect.anchorMax = Vector2.one * 0.5f;
            rect.anchoredPosition = center;
            rect.sizeDelta = size;
            return rect;
        }

        private static RectTransform Inset(RectTransform parent, string name, float amount) =>
            Stretch(parent, name, Vector2.one * amount, Vector2.one * -amount);

        private static RectTransform Stretch(RectTransform parent, string name, Vector2 min = default, Vector2 max = default)
        {
            var rect = Child(parent, name);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = min;
            rect.offsetMax = max;
            return rect;
        }

        private static RectTransform Child(RectTransform parent, string name)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            return rect;
        }
    }
}
