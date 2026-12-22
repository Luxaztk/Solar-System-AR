using System;
using System.IO;
using SolarSystemAR.Core;
using SolarSystemAR.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SolarSystemAR.Editor
{
    /// <summary>
    /// Bộ dựng UI Canvas DÙNG CHUNG cho toàn app (scene demo và scene AR), để mọi
    /// màn hình cùng một bảng màu, bo góc, font và bố cục. Không còn OnGUI.
    /// </summary>
    public static class SolarUiKit
    {
        // ───────────────────────── Bảng màu ─────────────────────────
        public static readonly Color Background = Hex("#050D1A");
        public static readonly Color Surface = Hex("#0C1F35");
        public static readonly Color SurfaceRaised = Hex("#16324F");
        public static readonly Color Primary = Hex("#22C3F0");
        public static readonly Color OnPrimary = Hex("#04121F");
        public static readonly Color SunYellow = Hex("#FDB813");
        public static readonly Color TextMain = Hex("#F2F7FC");
        public static readonly Color TextMuted = Hex("#9FB4CC");

        private static readonly string[] FactLabels =
            { "Khoảng cách", "Bán kính", "Quỹ đạo", "Tự quay", "Nhiệt độ", "Trọng lực", "Vệ tinh", "Vành đai" };

        private const string UiSpriteFolder = "Assets/Art/UI";
        private const int RoundedSpriteRadius = 48;
        private static Sprite roundedSprite;
        private static Sprite circleSprite;
        private static Sprite glowSprite;
        private static Sprite arrowSprite;

        /// <summary>Các phần UI chính, trả về để scene gắn logic.</summary>
        public sealed class AppUi
        {
            public GameObject MainMenu;
            public GameObject Tutorial;
            public GameObject Hud;
            public GameObject Quiz;
            public PlanetInfoPanel InfoPanel;
            public DiscoveryProgressController Discovery;
            public QuizController QuizController;
            public AppMenuController Menu;
            public Text StatusText;
            public Button ResetButton;
            public Button GpsButton;
            public Button GuidesButton;
            public Text GuidesButtonLabel;
            public Button RotationButton;
            public Text RotationButtonLabel;
            public GameObject NavigationRoot;
            public RectTransform NavigationArrow;
            public Text NavigationLabel;
            public Button NavigationButton;
            /// <summary>Nút chọn chế độ tỉ lệ trên menu (chỉ AR).</summary>
            public Button ScaleModeButton;
            public Text ScaleModeLabel;
            public Text ScaleModeHint;
        }

        // ───────────────────────── Dựng toàn bộ UI ─────────────────────────

        /// <summary>
        /// Dựng Menu → Hướng dẫn → HUD (tiến độ, Đố vui, dòng trạng thái) → Info Panel → Quiz.
        /// arMode = true thêm nút "Đặt lại" và "GPS" ở đáy HUD.
        /// </summary>
        public static AppUi BuildAppUi(Transform canvas, SolarSystemScale scale, int bodyCount, bool arMode)
        {
            EnsureSprites();
            var ui = new AppUi();

            ui.Hud = Rect("HUD", canvas).gameObject;
            SetRect(ui.Hud.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            ui.Hud.AddComponent<SafeAreaFitter>();
            ui.Discovery = CreateDiscoveryBar(ui.Hud.transform, bodyCount, out var quizButton);
            ui.StatusText = CreateStatusChip(ui.Hud.transform, arMode
                ? "Di chuyển điện thoại chậm để tìm mặt phẳng, sau đó chạm để đặt Mặt Trời."
                : "Chạm vào một thiên thể để xem thông tin");
            if (arMode)
            {
                ui.NavigationRoot = CreateNavigationBar(
                    ui.Hud.transform,
                    out ui.NavigationArrow,
                    out ui.NavigationLabel,
                    out ui.NavigationButton);
                ui.ResetButton = PillButton("ĐẶT LẠI", ui.Hud.transform, SurfaceRaised, TextMain, 25);
                SetRect(ui.ResetButton.GetComponent<RectTransform>(), new Vector2(0.71f, 0.025f), new Vector2(0.965f, 0.08f), Vector2.zero, Vector2.zero);
                ui.RotationButton = PillButton("QUAY 1×", ui.Hud.transform, SurfaceRaised, Primary, 24);
                SetRect(ui.RotationButton.GetComponent<RectTransform>(), new Vector2(0.435f, 0.025f), new Vector2(0.695f, 0.08f), Vector2.zero, Vector2.zero);
                ui.RotationButtonLabel = ui.RotationButton.GetComponentInChildren<Text>();
                ui.GuidesButton = PillButton("TRỤC: BẬT", ui.Hud.transform, SurfaceRaised, SunYellow, 22);
                SetRect(ui.GuidesButton.GetComponent<RectTransform>(), new Vector2(0.195f, 0.025f), new Vector2(0.42f, 0.08f), Vector2.zero, Vector2.zero);
                ui.GuidesButtonLabel = ui.GuidesButton.GetComponentInChildren<Text>();
                ui.GpsButton = PillButton("GPS", ui.Hud.transform, SurfaceRaised, TextMain, 25);
                SetRect(ui.GpsButton.GetComponent<RectTransform>(), new Vector2(0.035f, 0.025f), new Vector2(0.18f, 0.08f), Vector2.zero, Vector2.zero);
            }

            // Info Panel tạo sau HUD để nằm đè lên các nút đáy khi mở.
            ui.InfoPanel = CreateInfoPanel(canvas, scale, arMode);
            ui.QuizController = CreateQuizPanel(canvas);
            ui.Quiz = ui.QuizController.gameObject;
            CreateMenuAndTutorial(canvas, ui, quizButton, arMode);
            return ui;
        }

        public static Canvas CreateCanvas(string name, Camera screenSpaceCamera)
        {
            var canvasObject = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            if (screenSpaceCamera != null)
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = screenSpaceCamera;
                canvas.planeDistance = 1f;
            }
            else
            {
                // AR: Overlay để vật thể AR ở gần (< 1 m) không che UI.
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            var existing = Object.FindAnyObjectByType<EventSystem>();
            if (existing != null)
            {
                var legacy = existing.GetComponent<StandaloneInputModule>();
                if (legacy != null) Object.DestroyImmediate(legacy);
                if (existing.GetComponent<InputSystemUIInputModule>() == null)
                {
                    existing.gameObject.AddComponent<InputSystemUIInputModule>();
                }

                return;
            }

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        // ───────────────────────── Bảng thông tin thiên thể ─────────────────────────
        private static PlanetInfoPanel CreateInfoPanel(Transform parent, SolarSystemScale scale, bool arMode)
        {
            var root = Rounded("Planet Info Panel", parent, Surface, 40f);
            SetRect(root.rectTransform, new Vector2(0.035f, 0.02f), new Vector2(0.965f, 0.45f), Vector2.zero, Vector2.zero);
            root.gameObject.AddComponent<SafeAreaFitter>();

            var accent = Circle("Màu thiên thể", root.transform, SunYellow);
            SetPoint(accent.rectTransform, new Vector2(0.085f, 0.905f), new Vector2(72f, 72f));

            var title = Text("Tên thiên thể", root.transform, 42, FontStyle.Bold, TextAnchor.MiddleLeft, TextMain);
            title.resizeTextForBestFit = true;
            title.resizeTextMinSize = 26;
            title.resizeTextMaxSize = 42;
            SetRect(title.rectTransform, new Vector2(0.145f, 0.85f), new Vector2(arMode ? 0.455f : 0.65f, 0.96f), Vector2.zero, Vector2.zero);

            var cutaway = PillButton("MẶT CẮT", root.transform, SunYellow, OnPrimary, 22);
            SetRect(cutaway.GetComponent<RectTransform>(),
                new Vector2(arMode ? 0.465f : 0.66f, 0.865f),
                new Vector2(arMode ? 0.655f : 0.86f, 0.945f),
                Vector2.zero, Vector2.zero);
            var cutawayLabel = cutaway.GetComponentInChildren<Text>();

            Button guide = null;
            if (arMode)
            {
                // Chọn thiên thể đang xem làm mục tiêu của mũi tên điều hướng (W6-L2).
                guide = PillButton("DẪN ĐƯỜNG", root.transform, Primary, OnPrimary, 21);
                SetRect(guide.GetComponent<RectTransform>(), new Vector2(0.665f, 0.865f), new Vector2(0.86f, 0.945f), Vector2.zero, Vector2.zero);
            }

            var close = CircleButton("×", root.transform, SurfaceRaised, TextMain, 46);
            SetPoint(close.GetComponent<RectTransform>(), new Vector2(0.915f, 0.905f), new Vector2(84f, 84f));

            var summary = Text("Mô tả", root.transform, 27, FontStyle.Normal, TextAnchor.UpperLeft, TextMuted);
            summary.resizeTextForBestFit = true;
            summary.resizeTextMinSize = 18;
            summary.resizeTextMaxSize = 27;
            summary.lineSpacing = 1.05f;
            SetRect(summary.rectTransform, new Vector2(0.05f, 0.665f), new Vector2(0.95f, 0.845f), Vector2.zero, Vector2.zero);

            // "Bạn có biết?" – một sự thật thú vị về thiên thể.
            var funFact = Text("Bạn có biết?", root.transform, 25, FontStyle.Italic, TextAnchor.UpperLeft, SunYellow);
            funFact.resizeTextForBestFit = true;
            funFact.resizeTextMinSize = 17;
            funFact.resizeTextMaxSize = 25;
            funFact.supportRichText = true;
            SetRect(funFact.rectTransform, new Vector2(0.05f, 0.535f), new Vector2(0.95f, 0.655f), Vector2.zero, Vector2.zero);

            // 8 ô số liệu: 2 hàng × 4 cột (đặt trong container để chuyển nhanh sang chú thích Mặt cắt).
            var factsRoot = Rect("Facts Grid", root.transform).gameObject;
            SetRect(factsRoot.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            const int columns = 4;
            var values = new Text[FactLabels.Length];
            const float left = 0.04f, right = 0.96f, bottom = 0.035f, top = 0.52f, gap = 0.018f;
            var rows = (FactLabels.Length + columns - 1) / columns;
            var tileWidth = (right - left - gap * (columns - 1)) / columns;
            var tileHeight = (top - bottom - gap * 2f * (rows - 1)) / rows;
            for (var i = 0; i < FactLabels.Length; i++)
            {
                var column = i % columns;
                var row = i / columns;
                var x = left + column * (tileWidth + gap);
                var y = top - (row + 1) * tileHeight - row * gap * 2f;
                var tile = Rounded($"Ô {FactLabels[i]}", factsRoot.transform, SurfaceRaised, 24f);
                SetRect(tile.rectTransform, new Vector2(x, y), new Vector2(x + tileWidth, y + tileHeight), Vector2.zero, Vector2.zero);

                var label = Text(FactLabels[i], tile.transform, 21, FontStyle.Normal, TextAnchor.LowerLeft, TextMuted);
                SetRect(label.rectTransform, new Vector2(0f, 0.54f), Vector2.one, new Vector2(16f, 0f), new Vector2(-8f, -8f));

                values[i] = Text("—", tile.transform, 30, FontStyle.Bold, TextAnchor.UpperLeft, TextMain);
                values[i].resizeTextForBestFit = true;
                values[i].resizeTextMinSize = 17;
                values[i].resizeTextMaxSize = 30;
                SetRect(values[i].rectTransform, Vector2.zero, new Vector2(1f, 0.54f), new Vector2(16f, 8f), new Vector2(-8f, -4f));
            }

            // Bảng chú thích màu các lớp cấu trúc bên trong (hiện khi bấm nút MẶT CẮT).
            var layersCard = Rounded("Layers Legend", root.transform, SurfaceRaised, 26f);
            SetRect(layersCard.rectTransform, new Vector2(left, bottom), new Vector2(right, top), Vector2.zero, Vector2.zero);
            var layersText = Text("Cấu trúc lớp", layersCard.transform, 25, FontStyle.Normal, TextAnchor.UpperLeft, TextMain);
            layersText.supportRichText = true;
            layersText.resizeTextForBestFit = true;
            layersText.resizeTextMinSize = 16;
            layersText.resizeTextMaxSize = 25;
            layersText.lineSpacing = 1.15f;
            SetRect(layersText.rectTransform, Vector2.zero, Vector2.one, new Vector2(24f, 14f), new Vector2(-24f, -14f));
            layersCard.gameObject.SetActive(false);

            var component = root.gameObject.AddComponent<PlanetInfoPanel>();
            component.Configure(root.gameObject, title, summary, values, accent, close, scale, guide, funFact,
                cutaway, cutawayLabel, factsRoot, layersCard.gameObject, layersText);
            root.gameObject.SetActive(false);
            return component;
        }

        // ───────────────────────── HUD ─────────────────────────
        private static DiscoveryProgressController CreateDiscoveryBar(Transform hud, int bodyCount, out Button quizButton)
        {
            var root = Rounded("Discovery Progress", hud, Surface, 32f);
            SetRect(root.rectTransform, new Vector2(0.035f, 0.912f), new Vector2(0.73f, 0.972f), Vector2.zero, Vector2.zero);

            var label = Text($"Đã khám phá 0/{bodyCount}", root.transform, 27, FontStyle.Bold, TextAnchor.MiddleLeft, TextMain);
            SetRect(label.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 1f), new Vector2(30f, -6f), new Vector2(-24f, -4f));

            var sliderObject = new GameObject("Progress", typeof(RectTransform), typeof(Slider));
            sliderObject.transform.SetParent(root.transform, false);
            SetRect(sliderObject.GetComponent<RectTransform>(), new Vector2(0f, 0.2f), new Vector2(1f, 0.38f), new Vector2(30f, 0f), new Vector2(-30f, 0f));
            var background = Rounded("Background", sliderObject.transform, Hex("#1E3D5E"), 20f);
            SetRect(background.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var fillArea = Rect("Fill Area", sliderObject.transform);
            SetRect(fillArea, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var fill = Rounded("Fill", fillArea, Primary, 20f);
            SetRect(fill.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var slider = sliderObject.GetComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.transition = Selectable.Transition.None;
            slider.minValue = 0f; slider.maxValue = 1f; slider.interactable = false;

            quizButton = PillButton("ĐỐ VUI", hud, SunYellow, OnPrimary, 28);
            SetRect(quizButton.GetComponent<RectTransform>(), new Vector2(0.745f, 0.912f), new Vector2(0.965f, 0.972f), Vector2.zero, Vector2.zero);

            var discovery = root.gameObject.AddComponent<DiscoveryProgressController>();
            discovery.Configure(slider, label, bodyCount);
            return discovery;
        }

        private static Text CreateStatusChip(Transform hud, string message)
        {
            var chip = Rounded("Trạng thái", hud, Hex("#0C1F35", 0.82f), 30f);
            chip.raycastTarget = false;
            SetRect(chip.rectTransform, new Vector2(0.06f, 0.845f), new Vector2(0.94f, 0.9f), Vector2.zero, Vector2.zero);
            var text = Text(message, chip.transform, 25, FontStyle.Normal, TextAnchor.MiddleCenter, TextMuted);
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 18;
            text.resizeTextMaxSize = 25;
            SetRect(text.rectTransform, Vector2.zero, Vector2.one, new Vector2(24f, 4f), new Vector2(-24f, -4f));
            return text;
        }

        /// <summary>Thanh điều hướng mũi tên + khoảng cách ARCore (chạm để đổi mục tiêu).</summary>
        public static GameObject CreateNavigationBar(Transform hud, out RectTransform arrow, out Text label, out Button cycleButton)
        {
            var card = Rounded("Navigation Indicator", hud, Hex("#0C1F35", 0.90f), 32f);
            SetRect(card.rectTransform, new Vector2(0.08f, 0.098f), new Vector2(0.92f, 0.162f), Vector2.zero, Vector2.zero);
            cycleButton = MakeButton(card);

            var badge = Circle("Arrow Badge", card.transform, SurfaceRaised);
            badge.raycastTarget = false;
            SetPoint(badge.rectTransform, new Vector2(0.09f, 0.5f), new Vector2(78f, 78f));

            var arrowObject = new GameObject("Arrow Icon", typeof(RectTransform), typeof(Image));
            arrowObject.transform.SetParent(badge.transform, false);
            var arrowImage = arrowObject.GetComponent<Image>();
            arrowImage.sprite = arrowSprite;
            arrowImage.color = Primary;
            arrowImage.raycastTarget = false;
            arrow = arrowImage.rectTransform;
            SetPoint(arrow, new Vector2(0.5f, 0.5f), new Vector2(46f, 46f));

            label = Text("Hướng tới Sao Thủy · 0.4 m", card.transform, 27, FontStyle.Bold, TextAnchor.MiddleLeft, TextMain);
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 18;
            label.resizeTextMaxSize = 27;
            SetRect(label.rectTransform, new Vector2(0.18f, 0.12f), new Vector2(0.82f, 0.88f), Vector2.zero, Vector2.zero);

            var hint = Text("ĐỔI ↻", card.transform, 22, FontStyle.Bold, TextAnchor.MiddleRight, Primary);
            SetRect(hint.rectTransform, new Vector2(0.80f, 0.12f), new Vector2(0.95f, 0.88f), Vector2.zero, Vector2.zero);

            card.gameObject.SetActive(false);
            return card.gameObject;
        }

        /// <summary>Bảng chẩn đoán GPS (Canvas) cho LocationDiagnosticsView.</summary>
        public static GameObject CreateGpsPanel(Transform parent, out Text body, out Button retry, out Button close)
        {
            var card = Rounded("GPS Diagnostics", parent, Surface, 40f);
            SetRect(card.rectTransform, new Vector2(0.05f, 0.42f), new Vector2(0.95f, 0.8f), Vector2.zero, Vector2.zero);
            var heading = Text("CHẨN ĐOÁN GPS", card.transform, 26, FontStyle.Bold, TextAnchor.MiddleLeft, Primary);
            SetRect(heading.rectTransform, new Vector2(0.06f, 0.83f), new Vector2(0.8f, 0.95f), Vector2.zero, Vector2.zero);
            close = CircleButton("×", card.transform, SurfaceRaised, TextMain, 46);
            SetPoint(close.GetComponent<RectTransform>(), new Vector2(0.91f, 0.89f), new Vector2(84f, 84f));
            body = Text("Đang chờ dữ liệu vị trí…", card.transform, 27, FontStyle.Normal, TextAnchor.UpperLeft, TextMain);
            body.resizeTextForBestFit = true;
            body.resizeTextMinSize = 18;
            body.resizeTextMaxSize = 27;
            body.lineSpacing = 1.1f;
            SetRect(body.rectTransform, new Vector2(0.06f, 0.24f), new Vector2(0.94f, 0.8f), Vector2.zero, Vector2.zero);
            retry = PillButton("YÊU CẦU / THỬ LẠI", card.transform, Primary, OnPrimary, 28);
            SetRect(retry.GetComponent<RectTransform>(), new Vector2(0.2f, 0.05f), new Vector2(0.8f, 0.19f), Vector2.zero, Vector2.zero);
            card.gameObject.SetActive(false);
            return card.gameObject;
        }

        // ───────────────────────── Đố vui ─────────────────────────
        private static QuizController CreateQuizPanel(Transform parent)
        {
            var overlay = Image("Quiz Panel", parent, Hex("#020812", 0.78f));
            SetRect(overlay.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var card = Rounded("Quiz Card", overlay.transform, Surface, 40f);
            SetRect(card.rectTransform, new Vector2(0.05f, 0.17f), new Vector2(0.95f, 0.83f), Vector2.zero, Vector2.zero);
            card.gameObject.AddComponent<SafeAreaFitter>();

            var heading = Text("ĐỐ VUI THIÊN VĂN", card.transform, 26, FontStyle.Bold, TextAnchor.MiddleLeft, SunYellow);
            SetRect(heading.rectTransform, new Vector2(0.06f, 0.92f), new Vector2(0.8f, 0.97f), Vector2.zero, Vector2.zero);
            var counter = Text("Câu 1/5", card.transform, 24, FontStyle.Normal, TextAnchor.MiddleLeft, TextMuted);
            SetRect(counter.rectTransform, new Vector2(0.06f, 0.875f), new Vector2(0.8f, 0.92f), Vector2.zero, Vector2.zero);
            var close = CircleButton("×", card.transform, SurfaceRaised, TextMain, 46);
            SetPoint(close.GetComponent<RectTransform>(), new Vector2(0.91f, 0.925f), new Vector2(84f, 84f));

            var question = Text("Câu hỏi", card.transform, 40, FontStyle.Bold, TextAnchor.MiddleLeft, TextMain);
            question.resizeTextForBestFit = true;
            question.resizeTextMinSize = 26;
            question.resizeTextMaxSize = 40;
            question.lineSpacing = 1.1f;
            SetRect(question.rectTransform, new Vector2(0.06f, 0.69f), new Vector2(0.94f, 0.85f), Vector2.zero, Vector2.zero);

            var buttons = new Button[3];
            for (var i = 0; i < buttons.Length; i++)
            {
                buttons[i] = PillButton($"Lựa chọn {i + 1}", card.transform, SurfaceRaised, TextMain, 30, 26f);
                var label = buttons[i].GetComponentInChildren<Text>();
                label.fontStyle = FontStyle.Normal;
                label.alignment = TextAnchor.MiddleLeft;
                label.rectTransform.offsetMin = new Vector2(36f, 4f);
                var top = 0.66f - i * 0.125f;
                SetRect(buttons[i].GetComponent<RectTransform>(), new Vector2(0.06f, top - 0.105f), new Vector2(0.94f, top), Vector2.zero, Vector2.zero);
            }

            var feedback = Text(string.Empty, card.transform, 27, FontStyle.Normal, TextAnchor.MiddleLeft, TextMuted);
            feedback.resizeTextForBestFit = true;
            feedback.resizeTextMinSize = 20;
            feedback.resizeTextMaxSize = 27;
            SetRect(feedback.rectTransform, new Vector2(0.06f, 0.155f), new Vector2(0.94f, 0.29f), Vector2.zero, Vector2.zero);

            var next = PillButton("CÂU TIẾP THEO", card.transform, Primary, OnPrimary, 30);
            SetRect(next.GetComponent<RectTransform>(), new Vector2(0.2f, 0.04f), new Vector2(0.8f, 0.125f), Vector2.zero, Vector2.zero);

            var json = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Data/quiz.vi.json");
            var quiz = overlay.gameObject.AddComponent<QuizController>();
            quiz.Configure(json, question, feedback, counter, buttons, next, close, SurfaceRaised);
            overlay.gameObject.SetActive(false);
            return quiz;
        }

        // ───────────────────────── Menu chính + hướng dẫn ─────────────────────────
        private static void CreateMenuAndTutorial(Transform parent, AppUi ui, Button quizButton, bool arMode)
        {
            var main = Image("Main Menu", parent, Background);
            SetRect(main.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Starfield(main.transform, 11);

            var sunCenter = new Vector2(0.5f, 0.775f);
            Glow(main.transform, sunCenter, SunYellow, 300f);
            DecorPlanet(main.transform, new Vector2(0.22f, 0.86f), Hex("#2E86DE"), 34f);
            DecorPlanet(main.transform, new Vector2(0.80f, 0.70f), Hex("#C1440E"), 26f);
            DecorPlanet(main.transform, new Vector2(0.86f, 0.90f), Hex("#EAD6A0"), 44f);
            DecorPlanet(main.transform, new Vector2(0.14f, 0.66f), Hex("#7DE3F4"), 20f);

            var eyebrow = Text("KHÁM PHÁ NGOÀI ĐỜI THẬT", main.transform, 26, FontStyle.Bold, TextAnchor.MiddleCenter, Primary);
            SetRect(eyebrow.rectTransform, new Vector2(0.08f, 0.605f), new Vector2(0.92f, 0.635f), Vector2.zero, Vector2.zero);
            var title = Text("SOLAR SYSTEM", main.transform, 92, FontStyle.Bold, TextAnchor.MiddleCenter, TextMain);
            SetRect(title.rectTransform, new Vector2(0.04f, 0.54f), new Vector2(0.96f, 0.605f), Vector2.zero, Vector2.zero);
            var arBadge = Rounded("AR Badge", main.transform, Primary, 22f);
            SetPoint(arBadge.rectTransform, new Vector2(0.5f, 0.505f), new Vector2(170f, 74f));
            var arText = Text("AR", arBadge.transform, 46, FontStyle.Bold, TextAnchor.MiddleCenter, OnPrimary);
            SetRect(arText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var subtitle = Text(arMode
                    ? "Xem cả Hệ Mặt Trời ngay trong phòng,\nhoặc đi bộ theo đúng tỉ lệ ngoài sân trường"
                    : "Đi bộ qua Hệ Mặt Trời theo đúng tỉ lệ khoảng cách\nngay trên sân trường của bạn",
                main.transform, 30, FontStyle.Normal, TextAnchor.MiddleCenter, TextMuted);
            subtitle.lineSpacing = 1.15f;
            SetRect(subtitle.rectTransform, new Vector2(0.08f, 0.40f), new Vector2(0.92f, 0.47f), Vector2.zero, Vector2.zero);

            if (arMode)
            {
                // Chọn chế độ tỉ lệ (ScaleModeSelector gắn logic trong ARPlacementSceneSetup).
                ui.ScaleModeButton = PillButton("CHẾ ĐỘ: TRONG PHÒNG  (~3 m)", main.transform, Surface, Primary, 28);
                SetRect(ui.ScaleModeButton.GetComponent<RectTransform>(), new Vector2(0.12f, 0.335f), new Vector2(0.88f, 0.385f), Vector2.zero, Vector2.zero);
                ui.ScaleModeLabel = ui.ScaleModeButton.GetComponentInChildren<Text>();
                ui.ScaleModeHint = Text("Thu gọn để xem cả hệ trong phòng · chạm để đổi sang đi bộ đúng tỉ lệ",
                    main.transform, 21, FontStyle.Normal, TextAnchor.MiddleCenter, TextMuted);
                ui.ScaleModeHint.resizeTextForBestFit = true;
                ui.ScaleModeHint.resizeTextMinSize = 16;
                ui.ScaleModeHint.resizeTextMaxSize = 21;
                SetRect(ui.ScaleModeHint.rectTransform, new Vector2(0.08f, 0.31f), new Vector2(0.92f, 0.333f), Vector2.zero, Vector2.zero);
            }

            var start = PillButton("BẮT ĐẦU", main.transform, Primary, OnPrimary, 34);
            SetRect(start.GetComponent<RectTransform>(), new Vector2(0.12f, 0.235f), new Vector2(0.88f, 0.295f), Vector2.zero, Vector2.zero);
            var skip = PillButton("Bỏ qua hướng dẫn", main.transform, SurfaceRaised, TextMain, 30);
            skip.GetComponentInChildren<Text>().fontStyle = FontStyle.Normal;
            SetRect(skip.GetComponent<RectTransform>(), new Vector2(0.12f, 0.165f), new Vector2(0.88f, 0.225f), Vector2.zero, Vector2.zero);

            var footer = Text("9 thiên thể  ·  Dữ liệu NASA NSSDC  ·  Ảnh Solar System Scope (CC BY 4.0)", main.transform, 21, FontStyle.Normal, TextAnchor.MiddleCenter, Hex("#5F7A99"));
            SetRect(footer.rectTransform, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.08f), Vector2.zero, Vector2.zero);

            var tutorial = Image("Tutorial Panel", parent, Background);
            SetRect(tutorial.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Starfield(tutorial.transform, 23);
            var tutorialEyebrow = Text("HƯỚNG DẪN NHANH", tutorial.transform, 26, FontStyle.Bold, TextAnchor.MiddleCenter, Primary);
            SetRect(tutorialEyebrow.rectTransform, new Vector2(0.08f, 0.84f), new Vector2(0.92f, 0.87f), Vector2.zero, Vector2.zero);
            var tutorialTitle = Text("3 BƯỚC KHÁM PHÁ", tutorial.transform, 60, FontStyle.Bold, TextAnchor.MiddleCenter, TextMain);
            SetRect(tutorialTitle.rectTransform, new Vector2(0.06f, 0.78f), new Vector2(0.94f, 0.84f), Vector2.zero, Vector2.zero);

            var steps = new[]
            {
                ("Quét mặt phẳng", "Di chuyển điện thoại chậm để nhận diện mặt đất, rồi chạm để đặt Mặt Trời."),
                ("Đi theo tỉ lệ", "Hành tinh xếp thẳng hàng theo hướng bạn nhìn: trong phòng cả hệ ~3 m, ngoài trời 1 m = 1 AU. Mũi tên chỉ đường."),
                ("Chạm hoặc đi tới", "Chạm vào thiên thể, hoặc đi tới sát nó, để xem thông tin và mở khóa tiến độ khám phá."),
            };
            for (var i = 0; i < steps.Length; i++)
            {
                var top = 0.73f - i * 0.15f;
                var card = Rounded($"Bước {i + 1}", tutorial.transform, Surface, 36f);
                SetRect(card.rectTransform, new Vector2(0.06f, top - 0.13f), new Vector2(0.94f, top), Vector2.zero, Vector2.zero);
                var badge = Circle("Số", card.transform, Primary);
                SetPoint(badge.rectTransform, new Vector2(0.12f, 0.5f), new Vector2(96f, 96f));
                var number = Text((i + 1).ToString(), badge.transform, 44, FontStyle.Bold, TextAnchor.MiddleCenter, OnPrimary);
                SetRect(number.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                var stepTitle = Text(steps[i].Item1, card.transform, 36, FontStyle.Bold, TextAnchor.LowerLeft, TextMain);
                SetRect(stepTitle.rectTransform, new Vector2(0.235f, 0.56f), new Vector2(0.95f, 0.86f), Vector2.zero, Vector2.zero);
                var stepBody = Text(steps[i].Item2, card.transform, 26, FontStyle.Normal, TextAnchor.UpperLeft, TextMuted);
                stepBody.resizeTextForBestFit = true;
                stepBody.resizeTextMinSize = 20;
                stepBody.resizeTextMaxSize = 26;
                SetRect(stepBody.rectTransform, new Vector2(0.235f, 0.12f), new Vector2(0.95f, 0.52f), Vector2.zero, Vector2.zero);
            }

            // Hướng dẫn an toàn (luồng sử dụng bước 1 trong đặc tả 01).
            var safety = Text("An toàn: chỉ đi ở nơi bằng phẳng, thoáng, không có xe cộ. Dừng lại khi nhìn màn hình, đừng vừa đi vừa nhìn.",
                tutorial.transform, 25, FontStyle.Normal, TextAnchor.MiddleCenter, SunYellow);
            safety.resizeTextForBestFit = true;
            safety.resizeTextMinSize = 18;
            safety.resizeTextMaxSize = 25;
            SetRect(safety.rectTransform, new Vector2(0.08f, 0.238f), new Vector2(0.92f, 0.295f), Vector2.zero, Vector2.zero);

            var continueButton = PillButton("BẮT ĐẦU KHÁM PHÁ", tutorial.transform, Primary, OnPrimary, 34);
            SetRect(continueButton.GetComponent<RectTransform>(), new Vector2(0.12f, 0.165f), new Vector2(0.88f, 0.23f), Vector2.zero, Vector2.zero);
            tutorial.gameObject.SetActive(false);

            ui.MainMenu = main.gameObject;
            ui.Tutorial = tutorial.gameObject;
            ui.Menu = main.gameObject.AddComponent<AppMenuController>();
            ui.Menu.Configure(main.gameObject, tutorial.gameObject, ui.Hud, ui.Quiz, start, skip, continueButton, quizButton);
        }

        private static void Starfield(Transform parent, int seed)
        {
            var random = new System.Random(seed);
            var stars = Rect("Stars", parent);
            SetRect(stars, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            for (var i = 0; i < 70; i++)
            {
                var size = 3f + (float)random.NextDouble() * 5f;
                var star = Circle("Star", stars, new Color(1f, 1f, 1f, 0.15f + (float)random.NextDouble() * 0.55f));
                SetPoint(star.rectTransform, new Vector2((float)random.NextDouble(), (float)random.NextDouble()), new Vector2(size, size));
            }
        }

        private static void Glow(Transform parent, Vector2 center, Color color, float coreSize)
        {
            var halo = Circle("Glow", parent, new Color(color.r, color.g, color.b, 0.55f));
            halo.sprite = glowSprite;
            SetPoint(halo.rectTransform, center, Vector2.one * coreSize * 3.2f);
            var core = Circle("Sun", parent, color);
            SetPoint(core.rectTransform, center, Vector2.one * coreSize);
            var highlight = Circle("Sun Highlight", core.transform, Hex("#FFE08A", 0.8f));
            SetPoint(highlight.rectTransform, new Vector2(0.42f, 0.58f), Vector2.one * coreSize * 0.62f);
        }

        private static void DecorPlanet(Transform parent, Vector2 anchor, Color color, float size)
        {
            var planet = Circle("Planet", parent, color);
            SetPoint(planet.rectTransform, anchor, new Vector2(size, size));
        }

        // ───────────────────────── Helpers ─────────────────────────
        public static Image Image(string name, Transform parent, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            return image;
        }

        /// <param name="radius">Bán kính bo góc, đơn vị canvas (1080 x 1920).</param>
        public static Image Rounded(string name, Transform parent, Color color, float radius)
        {
            EnsureSprites();
            var image = Image(name, parent, color);
            image.sprite = roundedSprite;
            image.type = UnityEngine.UI.Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = RoundedSpriteRadius / radius;
            return image;
        }

        public static Image Circle(string name, Transform parent, Color color)
        {
            EnsureSprites();
            var image = Image(name, parent, color);
            image.sprite = circleSprite;
            image.raycastTarget = false;
            return image;
        }

        public static Text Text(string value, Transform parent, int size, FontStyle style, TextAnchor anchor, Color color)
        {
            var go = new GameObject(value.Replace("\n", " "), typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.fontStyle = style;
            text.alignment = anchor;
            text.color = color;
            text.supportRichText = true;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.raycastTarget = false;
            return text;
        }

        public static Button PillButton(string label, Transform parent, Color color, Color textColor, int fontSize, float radius = 64f)
        {
            var image = Rounded(label + " Button", parent, color, radius);
            var button = MakeButton(image);
            var text = Text(label, image.transform, fontSize, FontStyle.Bold, TextAnchor.MiddleCenter, textColor);
            SetRect(text.rectTransform, Vector2.zero, Vector2.one, new Vector2(16f, 4f), new Vector2(-16f, -4f));
            return button;
        }

        public static Button CircleButton(string label, Transform parent, Color color, Color textColor, int fontSize)
        {
            EnsureSprites();
            var image = Image(label + " Button", parent, color);
            image.sprite = circleSprite;
            var button = MakeButton(image);
            var text = Text(label, image.transform, fontSize, FontStyle.Normal, TextAnchor.MiddleCenter, textColor);
            SetRect(text.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, 4f), Vector2.zero);
            return button;
        }

        private static Button MakeButton(Image image)
        {
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.92f, 0.92f, 0.92f, 1f);
            colors.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = Color.white; // Giữ màu đúng/sai của đáp án sau khi khóa nút.
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            return button;
        }

        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        public static void SetRect(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = min; rect.anchorMax = max;
            rect.offsetMin = offsetMin; rect.offsetMax = offsetMax;
        }

        public static void SetPoint(RectTransform rect, Vector2 anchor, Vector2 size)
        {
            rect.anchorMin = anchor; rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
        }

        public static Color Hex(string hex, float alpha = 1f)
        {
            ColorUtility.TryParseHtmlString(hex, out var color);
            color.a = alpha;
            return color;
        }

        // ───────────────────────── Sprite UI tự sinh ─────────────────────────
        public static void EnsureSprites()
        {
            if (roundedSprite != null && circleSprite != null && glowSprite != null && arrowSprite != null) return;
            if (!AssetDatabase.IsValidFolder(UiSpriteFolder)) AssetDatabase.CreateFolder("Assets/Art", "UI");

            roundedSprite = LoadOrCreateSprite("ui_rounded.png", 128, (x, y, size) =>
            {
                var r = RoundedSpriteRadius;
                var cx = Mathf.Clamp(x, r, size - r);
                var cy = Mathf.Clamp(y, r, size - r);
                return Mathf.Clamp01(r - Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) + 0.5f);
            }, new Vector4(RoundedSpriteRadius + 4, RoundedSpriteRadius + 4, RoundedSpriteRadius + 4, RoundedSpriteRadius + 4));
            circleSprite = LoadOrCreateSprite("ui_circle.png", 256, (x, y, size) =>
            {
                var r = size * 0.5f - 1f;
                return Mathf.Clamp01(r - Vector2.Distance(new Vector2(x, y), new Vector2(size * 0.5f, size * 0.5f)) + 0.5f);
            }, Vector4.zero);
            glowSprite = LoadOrCreateSprite("ui_glow.png", 256, (x, y, size) =>
            {
                var t = Mathf.Clamp01(Vector2.Distance(new Vector2(x, y), new Vector2(size * 0.5f, size * 0.5f)) / (size * 0.5f));
                return Mathf.Pow(1f - t, 2.2f);
            }, Vector4.zero);
            arrowSprite = LoadOrCreateSprite("ui_arrow.png", 128, (x, y, size) =>
            {
                // Mũi tên hướng lên trên (góc 0° = phía trước) có khuyết nhẹ ở đáy.
                var nx = (x / size - 0.5f) * 2f; // -1..1
                var ny = (y / size - 0.5f) * 2f; // -1..1
                var topY = 0.82f;
                var bottomY = -0.72f;
                if (ny > topY || ny < bottomY) return 0f;
                var progress = (topY - ny) / (topY - bottomY); // 0 ở đỉnh, 1 ở đáy
                var halfWidth = progress * 0.78f;
                var notchY = bottomY + (1f - Mathf.Clamp01(Mathf.Abs(nx) / 0.78f)) * 0.34f;
                var edgeSide = (halfWidth - Mathf.Abs(nx)) * size * 0.35f;
                var edgeBottom = (ny - notchY) * size * 0.35f;
                return Mathf.Clamp01(Mathf.Min(edgeSide, edgeBottom));
            }, Vector4.zero);
        }

        private static Sprite LoadOrCreateSprite(string fileName, int size, Func<float, float, int, float> alpha, Vector4 border)
        {
            var path = $"{UiSpriteFolder}/{fileName}";
            var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (existing != null) return existing;

            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var a = alpha(x + 0.5f, y + 0.5f, size);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
            }
            texture.SetPixels32(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = border;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
