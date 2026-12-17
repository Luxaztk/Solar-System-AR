using System.Globalization;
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
        [Tooltip("Nếu có: thêm dòng khoảng cách trong mô hình AR và ghi chú Mặt Trời đã thu nhỏ.")]
        [SerializeField] private SolarSystemScale scale;
        [Tooltip("Dòng \"Bạn có biết?\" (tuỳ chọn). Nếu trống thì nối vào cuối mô tả.")]
        [SerializeField] private Text funFactText;

        /// <summary>Thiên thể đang hiển thị; null khi panel đóng.</summary>
        public PlanetData CurrentData { get; private set; }

        /// <summary>Người dùng bấm "Dẫn đường" cho thiên thể đang xem.</summary>
        public event System.Action<PlanetData> GuideRequested;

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
        }

        private void RequestGuide()
        {
            var data = CurrentData;
            if (data == null) return;
            Hide();
            GuideRequested?.Invoke(data);
        }

        public void Show(PlanetData data)
        {
            if (data == null)
            {
                return;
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

            accentImage.color = data.DisplayColor;
            panelRoot.SetActive(true);
        }

        public void Hide()
        {
            CurrentData = null;
            panelRoot.SetActive(false);
        }

        /// <summary>Đổi thang khi người dùng chọn chế độ khác (ghi chú trong bảng đổi theo).</summary>
        public void SetScale(SolarSystemScale scaleSettings)
        {
            scale = scaleSettings;
            if (CurrentData != null) Show(CurrentData);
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
                : $"\n<color=#22C3F0>Mô hình trong phòng: đường kính {diameter} cm; cách Mặt Trời {distance} m " +
                  "(khoảng cách đã thu gọn, không đúng tỉ lệ).</color>";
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
            Text funFact = null)
        {
            scale = scaleSettings;
            funFactText = funFact;
            guideButton = guide;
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
