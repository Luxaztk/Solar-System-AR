using System;
using SolarSystemAR.AR;
using SolarSystemAR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SolarSystemAR.UI
{
    /// <summary>
    /// Nút chọn 3 chế độ tỉ lệ trên menu chính:
    /// <list type="bullet">
    /// <item><b>Mặt bàn</b> (mặc định mới): thu gọn ~1 m, nâng 20 cm trên mặt bàn, có quỹ đạo quay.</item>
    /// <item><b>Trong phòng</b>: nén √AU, cả hệ ~5,5 m, nâng 1 m, quỹ đạo quay rất chậm.</item>
    /// <item><b>Ngoài trời</b>: đúng tỉ lệ 1 m = 1 AU, tuyến đi bộ ~30 m, nâng 1 m.</item>
    /// </list>
    /// Lựa chọn được nhớ giữa các lần mở app (PlayerPrefs).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ScaleModeSelector : MonoBehaviour
    {
        private const string PrefsKey = "SolarSystemAR.ScaleModeV2";

        [SerializeField] private SolarSystemManager solarSystem;
        [SerializeField] private PlanetInfoPanel infoPanel;
        [SerializeField] private SolarSystemScale tabletopScale;
        [SerializeField] private SolarSystemScale roomScale;
        [SerializeField] private SolarSystemScale walkScale;
        [SerializeField] private Button toggleButton;
        [SerializeField] private Text label;
        [Tooltip("Mô tả ngắn dưới nút (tuỳ chọn).")]
        [SerializeField] private Text hint;

        private int currentIndex;

        public SolarSystemScale Current { get; private set; }
        public bool IsTabletopMode => Current == tabletopScale && tabletopScale != null;
        public bool IsRoomMode => Current == roomScale && roomScale != null;
        public bool IsOutdoorMode => Current == walkScale && walkScale != null;

        public event Action<SolarSystemScale> ModeChanged;

        private void Awake()
        {
            if (toggleButton != null) toggleButton.onClick.AddListener(Toggle);
            var savedIndex = PlayerPrefs.GetInt(PrefsKey, 0);
            ApplyIndex(savedIndex, save: false);
        }

        private void OnDestroy()
        {
            if (toggleButton != null) toggleButton.onClick.RemoveListener(Toggle);
        }

        public void Toggle()
        {
            ApplyIndex((currentIndex + 1) % 3, save: true);
        }

        public void SetRoomMode(bool room)
        {
            ApplyIndex(room ? 1 : 2, save: true);
        }

        private void ApplyIndex(int index, bool save)
        {
            var modes = new[] { tabletopScale, roomScale, walkScale };
            var normalized = ((index % 3) + 3) % 3;
            SolarSystemScale chosen = null;
            for (var step = 0; step < 3; step++)
            {
                var candidateIndex = (normalized + step) % 3;
                if (modes[candidateIndex] != null)
                {
                    normalized = candidateIndex;
                    chosen = modes[candidateIndex];
                    break;
                }
            }

            if (chosen == null) return;

            currentIndex = normalized;
            Current = chosen;
            if (solarSystem != null) solarSystem.SetScale(chosen);
            if (infoPanel != null) infoPanel.SetScale(chosen);
            if (save)
            {
                PlayerPrefs.SetInt(PrefsKey, currentIndex);
                PlayerPrefs.Save();
            }

            RefreshLabel();
            ModeChanged?.Invoke(chosen);
        }

        private void RefreshLabel()
        {
            if (label != null)
            {
                label.text = currentIndex switch
                {
                    0 => "CHẾ ĐỘ: MẶT BÀN  (~1 m)",
                    1 => "CHẾ ĐỘ: TRONG PHÒNG  (5,5 m)",
                    _ => "CHẾ ĐỘ: NGOÀI TRỜI  (~30 m)",
                };
            }

            if (hint != null)
            {
                hint.text = currentIndex switch
                {
                    0 => "Quét mặt bàn, xem trọn 8 quỹ đạo quay · chạm để đổi chế độ",
                    1 => "Đứng trong phòng (cao 1 m), hành tinh quay chậm · chạm để đổi chế độ",
                    _ => "Đi bộ đúng tỉ lệ 1 m = 1 AU (sân rộng) · chạm để đổi chế độ",
                };
            }
        }

#if UNITY_EDITOR
        public void Configure(SolarSystemManager system, PlanetInfoPanel panel,
            SolarSystemScale tabletop, SolarSystemScale room, SolarSystemScale walk,
            Button button, Text buttonLabel, Text hintText)
        {
            solarSystem = system;
            infoPanel = panel;
            tabletopScale = tabletop;
            roomScale = room;
            walkScale = walk;
            toggleButton = button;
            label = buttonLabel;
            hint = hintText;
        }
#endif
    }
}
