using DontFeedTheBeast.Audio;
using System;
using System.Globalization;
using DontFeedTheBeast.AI;
using DontFeedTheBeast.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace DontFeedTheBeast.UI
{
    internal sealed class RunOverlay
    {
        private static readonly Color Ink = new Color32(40, 22, 34, 255);
        private static readonly Color Panel = new Color32(58, 31, 45, 255);
        private static readonly Color Cream = new Color32(255, 238, 204, 255);
        private static readonly Color Gold = new Color32(255, 187, 71, 255);
        private static readonly Color Cocoa = new Color32(97, 48, 65, 255);
        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

        private readonly GameObject canvas;
        private readonly GameObject pause;
        private readonly GameObject results;
        private readonly Text pauseMessage;
        private readonly Text resultMessage;
        private readonly Button resume;
        private readonly Button retry;
        private readonly Text[] values = new Text[6];
        private readonly Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public RunOverlay(Transform host, GameplayFlow flow)
        {
            if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
            {
                var input = new GameObject("Gameplay EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                input.transform.SetParent(host, false);
            }

            canvas = new GameObject("Run Menu Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.transform.SetParent(host, false);
            var renderer = canvas.GetComponent<Canvas>();
            renderer.renderMode = RenderMode.ScreenSpaceOverlay;
            renderer.sortingOrder = 100;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.matchWidthOrHeight = .5f;

            var veil = Block(canvas.transform, "Dimmer", new Rect(0, 0, 1, 1),
                new Color32(23, 12, 24, 181), true);
            var pauseFrame = Frame(veil, "PausePanel", new Rect(.30f, .19f, .40f, .62f));
            pause = pauseFrame.parent.gameObject;
            Label(pauseFrame, "DON'T FEED THE BEAST", new Rect(.07f, .80f, .86f, .10f), 19, Gold, true);
            Label(pauseFrame, "DURAKLATILDI", new Rect(.06f, .63f, .88f, .16f), 50, Cream, true);
            resume = ActionButton(pauseFrame, "Devam Et", new Rect(.13f, .44f, .74f, .13f), true, () => flow.Resume());
            ActionButton(pauseFrame, "Yeniden Başlat", new Rect(.13f, .27f, .74f, .13f), false, () => flow.Restart());
            ActionButton(pauseFrame, "Ana Menüye Dön", new Rect(.13f, .10f, .74f, .13f), false, () => flow.ReturnToMenu());

            pauseMessage = Label(pauseFrame, "", new Rect(.05f, .015f, .90f, .07f), 15, Cream, false);

            var resultFrame = Frame(veil, "GameOver", new Rect(.25f, .12f, .50f, .76f));
            results = resultFrame.parent.gameObject;
            Label(resultFrame, "DON'T FEED THE BEAST", new Rect(.07f, .875f, .86f, .085f), 18, Gold, true);
            Label(resultFrame, "TUR BİTTİ", new Rect(.05f, .755f, .90f, .13f), 49, Cream, true);
            var captions = new[] { "Skor", "Hayatta kalma", "En yüksek kilo", "Yenilen yemek", "AI güncellemeleri", "Yerel rekor" };
            for (int i = 0; i < values.Length; i++)
            {
                float x = .07f + .44f * (i % 2);
                float y = .585f - .146f * (i / 2);
                var tile = Block(resultFrame, captions[i], new Rect(x, y, .42f, .127f), Ink);
                Label(tile, captions[i], new Rect(.07f, .56f, .86f, .35f), 17, Gold, true, TextAnchor.MiddleLeft);
                values[i] = Label(tile, "", new Rect(.07f, .04f, .86f, .52f), 29, Cream, true, TextAnchor.MiddleLeft);
            }
            ProfileLabel = Label(resultFrame, "", new Rect(.06f, .195f, .88f, .082f), 21, Cream, false);
            retry = ActionButton(resultFrame, "Tekrar Oyna", new Rect(.07f, .06f, .42f, .105f), true, () => flow.Restart());
            ActionButton(resultFrame, "Ana Menüye Dön", new Rect(.51f, .06f, .42f, .105f), false, () => flow.ReturnToMenu());
            resultMessage = Label(resultFrame, "", new Rect(.05f, .006f, .90f, .05f), 15, Cream, false);
            Hide();
        }

        private Text ProfileLabel { get; }

        public void ShowPause()
        {
            pauseMessage.text = "";
            canvas.SetActive(true);
            results.SetActive(false);
            pause.SetActive(true);
            resume.Select();
        }

        public void ShowResults(RunResult result, AIProfileId profile)
        {
            resultMessage.text = "";
            double seconds = Math.Max(0, result.ElapsedSeconds);
            values[0].text = result.Score.ToString("N0", Turkish);
            values[1].text = FormattableString.Invariant($"{Math.Floor(seconds / 60):00}:{Math.Floor(seconds % 60):00}");
            values[2].text = result.PeakWeightKg.ToString("N1", Turkish) + " kg";
            values[3].text = result.FoodCount.ToString("N0", Turkish);
            values[4].text = $"{result.TrainingCount:N0} toplam · +{result.TrainingGained:N0} bu tur";
            values[5].text = result.HighScore.ToString("N0", Turkish);
            ProfileLabel.text = profile == AIProfileId.PretrainedPersonal
                ? "Önceden Eğitilmiş Canavar" : "Sıfırdan Öğrenen Canavar";
            canvas.SetActive(true);
            pause.SetActive(false);
            results.SetActive(true);
            retry.Select();
        }

        public void Hide()
        {
            EventSystem eventSystem = EventSystem.current;
            GameObject selected = eventSystem != null ? eventSystem.currentSelectedGameObject : null;
            if (selected != null && selected.transform.IsChildOf(canvas.transform))
                eventSystem.SetSelectedGameObject(null);
            canvas.SetActive(false);
        }

        public void ShowSaveError()
        {
            const string message = "AI profili kaydedilemedi. Yeniden deneyin.";
            pauseMessage.text = message;
            resultMessage.text = message;
        }

        public void LockActions() => canvas.GetComponent<GraphicRaycaster>().enabled = false;

        private static RectTransform Frame(Transform parent, string name, Rect bounds)
        {
            var frame = Block(parent, name, bounds, Gold);
            return Block(frame, "Panel", new Rect(.008f, .008f, .984f, .984f), Panel);
        }

        private static RectTransform Block(Transform parent, string name, Rect bounds, Color color, bool raycast = false)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            SetBounds(rect, bounds);
            var image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = raycast;
            return rect;
        }

        private Text Label(Transform parent, string value, Rect bounds, int size, Color color,
            bool bold, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            var go = new GameObject(value.Length > 0 ? value : "Value", typeof(RectTransform), typeof(Text));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            SetBounds(rect, bounds);
            var label = go.GetComponent<Text>();
            label.font = font;
            label.text = value;
            label.color = color;
            label.fontSize = size;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.alignment = alignment;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 13;
            label.resizeTextMaxSize = size;
            label.raycastTarget = false;
            return label;
        }

        private Button ActionButton(Transform parent, string value, Rect bounds, bool primary, Action click)
        {
            var rect = Block(parent, value, bounds, Color.white, true);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = rect.GetComponent<Image>();
            var colors = button.colors;
            colors.normalColor = primary ? Gold : Cocoa;
            colors.highlightedColor = primary ? new Color32(255, 214, 121, 255) : new Color32(134, 71, 88, 255);
            colors.selectedColor = colors.highlightedColor;
            colors.pressedColor = primary ? new Color32(243, 147, 54, 255) : new Color32(78, 39, 56, 255);
            colors.fadeDuration = .12f;
            button.colors = colors;
            Label(rect, value, new Rect(.05f, .06f, .90f, .88f), 27, primary ? Ink : Cream, true);
            button.onClick.AddListener(() =>
            {
                AudioDirector.Play(SoundCue.MenuClick);
                click();
            });
            return button;
        }

        private static void SetBounds(RectTransform rect, Rect bounds)
        {
            rect.anchorMin = bounds.min;
            rect.anchorMax = bounds.max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}
