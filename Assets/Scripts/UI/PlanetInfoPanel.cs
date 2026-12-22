using System;
using System.Globalization;
using System.Text;
using SolarSystemAR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SolarSystemAR.UI
{
    public sealed class PlanetInfoPanel : MonoBehaviour
    {
        private const int FactCount = 8;

        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text titleText;
        [SerializeField] private Text summaryText;
        [Tooltip("Khoảng cách, bán kính, quỹ đạo, tự quay, nhiệt độ, trọng lực, vệ tinh, vành đai.")]
        [SerializeField] private Text[] factValueTexts = new Text[FactCount];
        [SerializeField] private Image accentImage;
        [SerializeField] private Button closeButton;
        [Tooltip("Nút \"Dẫn đường\" (chỉ có trong scene AR): chọn thiên thể này làm mục tiêu của mũi tên.")]
        [SerializeField] private Button guideButton;
        [Tooltip("Nút bật/tắt chế độ Mặt cắt lớp cấu trúc bên trong thiên thể.")]
        [SerializeField] private Button cutawayButton;
        [SerializeField] private Text cutawayButtonLabel;
        [SerializeField] private GameObject factsGridRoot;
        [SerializeField] private GameObject layersLegendRoot;
        [SerializeField] private Text layersLegendText;
        [Tooltip("Nếu có: thêm dòng khoảng cách trong mô hình AR và ghi chú Mặt Trời đã thu nhỏ.")]
        [SerializeField] private SolarSystemScale scale;
        [Tooltip("Dòng \"Bạn có biết?\" (tuỳ chọn). Nếu trống thì nối vào cuối mô tả.")]
        [SerializeField] private Text funFactText;

        /// <summary>Thiên thể đang hiển thị; null khi panel đóng.</summary>
        public PlanetData CurrentData { get; private set; }

        /// <summary>True khi đang bật chế độ Mặt cắt lớp cho thiên thể đang xem.</summary>
        public bool IsCutawayShown { get; private set; }

        /// <summary>Người dùng bấm "Dẫn đường" cho thiên thể đang xem.</summary>
        public event Action<PlanetData> GuideRequested;

        /// <summary>Người dùng bật/tắt chế độ Mặt cắt lớp.</summary>
        public event Action<bool> CutawayToggled;

        private void Awake()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Hide);
            }

            if (guideButton != null)
            {
                guideButton.onClick.AddListener(RequestGuide);
            }

            if (cutawayButton != null)
            {
                cutawayButton.onClick.AddListener(ToggleCutaway);
            }
        }

        private void RequestGuide()
        {
            var data = CurrentData;
            if (data == null) return;
            Hide();
            GuideRequested?.Invoke(data);
        }

        public void ToggleCutaway()
        {
            if (CurrentData == null) return;
            SetCutawayState(!IsCutawayShown, notify: true);
        }

        public void Show(PlanetData data)
        {
            if (data == null)
            {
                return;
            }

            var isSameBodyOpen = CurrentData == data && panelRoot != null && panelRoot.activeSelf;
            var isSwitchingBody = CurrentData != null && CurrentData != data;
            if (isSwitchingBody && IsCutawayShown)
            {
                SetCutawayState(false, notify: true);
            }

            CurrentData = data;
            titleText.text = data.DisplayName;
            summaryText.text = data.Summary + ScaleNote(data);
            var fact = string.IsNullOrEmpty(data.FunFact) ? string.Empty : $"<b>Bạn có biết?</b> {data.FunFact}";
            if (funFactText != null)
            {
                funFactText.text = fact;
            }
            else if (fact.Length > 0)
            {
                summaryText.text += "\n" + fact;
            }

            var values = BuildFactValues(data);
            for (var i = 0; i < factValueTexts.Length && i < values.Length; i++)
            {
                if (factValueTexts[i] != null)
                {
                    factValueTexts[i].text = values[i];
                }
            }

            if (layersLegendText != null)
            {
                layersLegendText.text = BuildLayersLegend(data);
            }

            accentImage.color = data.DisplayColor;
            if (!isSameBodyOpen)
            {
                SetCutawayState(false, notify: false);
            }

            panelRoot.SetActive(true);
        }

        public void Hide()
        {
            if (IsCutawayShown)
            {
                SetCutawayState(false, notify: true);
            }

            CurrentData = null;
            panelRoot.SetActive(false);
        }

        /// <summary>Đổi thang khi người dùng chọn chế độ khác (ghi chú trong bảng đổi theo).</summary>
        public void SetScale(SolarSystemScale scaleSettings)
        {
            scale = scaleSettings;
            if (CurrentData != null) Show(CurrentData);
        }

        private void SetCutawayState(bool active, bool notify)
        {
            IsCutawayShown = active;
            if (factsGridRoot != null) factsGridRoot.SetActive(!active);
            if (layersLegendRoot != null) layersLegendRoot.SetActive(active);
            if (cutawayButtonLabel != null)
            {
                cutawayButtonLabel.text = active ? "THÔNG SỐ" : "MẶT CẮT";
            }

            if (notify)
            {
                CutawayToggled?.Invoke(active);
            }
        }

        private static string BuildLayersLegend(PlanetData data)
        {
            if (data == null || data.InternalLayers == null || data.InternalLayers.Count == 0)
            {
                return "Chưa có dữ liệu cấu trúc lớp cho thiên thể này.";
            }

            var sb = new StringBuilder();
            sb.AppendLine("<b>CẤU TRÚC BÊN TRONG (từ ngoài vào trong)</b>");
            for (var i = 0; i < data.InternalLayers.Count; i++)
            {
                var layer = data.InternalLayers[i];
                var hex = ColorUtility.ToHtmlStringRGB(layer.color);
                var percent = Mathf.RoundToInt(layer.outerRadiusRatio * 100f);
                sb.Append($"<color=#{hex}>●</color> <b>{layer.name}</b> ({percent}% bán kính)");
                if (!string.IsNullOrEmpty(layer.description))
                {
                    sb.Append($": {layer.description}");
                }

                if (i < data.InternalLayers.Count - 1) sb.AppendLine();
            }

            sb.Append("\n<color=#9FB4CC><i>Mẹo: vuốt ngang phía trên bảng để xoay mặt cắt 360°.</i></color>");
            return sb.ToString();
        }

        private string ScaleNote(PlanetData data)
        {
            if (scale == null) return string.Empty;
            var culture = CultureInfo.GetCultureInfo("vi-VN");
            if (data.IsStar)
            {
                var percent = scale.SunShrinkFactor(data) * 100f;
                return $"\n<color=#FDB813>Mô hình: Mặt Trời được thu nhỏ còn {percent.ToString("0", culture)}% " +
                       "để không che quỹ đạo Sao Thủy; kích thước hành tinh được tối ưu để dễ khám phá.</color>";
            }

            var diameterCentimetres = scale.DiameterMetres(data) * 100f;
            var distance = scale.DistanceMetres(data).ToString("0.##", culture);
            var diameter = diameterCentimetres.ToString("0.#", culture);
            return scale.IsTrueToScale
                ? $"\n<color=#22C3F0>Trong mô hình: đường kính {diameter} cm; cách Mặt Trời {distance} m " +
                  $"(1 AU = {scale.MetresPerAU.ToString("0.##", culture)} m, đúng tỉ lệ khoảng cách).</color>"
                : $"\n<color=#22C3F0>{scale.DisplayName}: đường kính {diameter} cm; cách Mặt Trời {distance} m " +
                  "(khoảng cách đã thu gọn để xem trọn quỹ đạo).</color>";
        }

        private static string[] BuildFactValues(PlanetData data)
        {
            var culture = CultureInfo.GetCultureInfo("vi-VN");
            var isStar = data.DistanceFromSunAu <= 0f;
            return new[]
            {
                isStar ? "Trung tâm" : $"{data.DistanceFromSunAu.ToString("0.###", culture)} AU",
                $"{data.MeanRadiusKm.ToString("N0", culture)} km",
                data.OrbitalPeriodDays <= 0f ? "—" : $"{data.OrbitalPeriodDays.ToString("N1", culture)} ngày",
                $"{data.RotationPeriodHours.ToString("N1", culture)} giờ",
                $"{data.MeanTemperatureC.ToString("N0", culture)} °C",
                data.SurfaceGravity <= 0f ? "—" : $"{data.SurfaceGravity.ToString("0.#", culture)} m/s²",
                data.KnownMoons.ToString(culture),
                data.HasRings ? "Có" : "Không",
            };
        }

#if UNITY_EDITOR
        public void Configure(
            GameObject root,
            Text title,
            Text summary,
            Text[] factValues,
            Image accent,
            Button close,
            SolarSystemScale scaleSettings = null,
            Button guide = null,
            Text funFact = null,
            Button cutaway = null,
            Text cutawayLabel = null,
            GameObject factsRoot = null,
            GameObject layersRoot = null,
            Text layersText = null)
        {
            scale = scaleSettings;
            funFactText = funFact;
            guideButton = guide;
            cutawayButton = cutaway;
            cutawayButtonLabel = cutawayLabel;
            factsGridRoot = factsRoot;
            layersLegendRoot = layersRoot;
            layersLegendText = layersText;
            panelRoot = root;
            titleText = title;
            summaryText = summary;
            factValueTexts = factValues;
            accentImage = accent;
            closeButton = close;
        }
#endif
    }
}
