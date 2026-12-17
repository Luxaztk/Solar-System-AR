using System;
using SolarSystemAR.AR;
using SolarSystemAR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SolarSystemAR.UI
{
    /// <summary>
    /// Nút chọn chế độ tỉ lệ trên menu chính:
    /// <list type="bullet">
    /// <item><b>Trong phòng</b> (mặc định): khoảng cách nén √AU, cả hệ ~3 m, chuẩn bị cho quỹ đạo quay.</item>
    /// <item><b>Ngoài trời</b>: đúng tỉ lệ 1 m = 1 AU, Sao Hải Vương ~30 m, để đi bộ khám phá.</item>
    /// </list>
    /// Lựa chọn được nhớ giữa các lần mở app (PlayerPrefs). Đổi chế độ khi hệ đang hiển thị sẽ
    /// đặt lại để người dùng đặt Mặt Trời mới theo thang mới.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ScaleModeSelector : MonoBehaviour
    {
        private const string PrefsKey = "SolarSystemAR.ScaleMode";

        [SerializeField] private SolarSystemManager solarSystem;
        [SerializeField] private PlanetInfoPanel infoPanel;
        [SerializeField] private SolarSystemScale roomScale;
        [SerializeField] private SolarSystemScale walkScale;
        [SerializeField] private Button toggleButton;
        [SerializeField] private Text label;
        [Tooltip("Mô tả ngắn dưới nút (tuỳ chọn).")]
        [SerializeField] private Text hint;

        public SolarSystemScale Current { get; private set; }
        public bool IsRoomMode => Current == roomScale;

        public event Action<SolarSystemScale> ModeChanged;

        private void Awake()
        {
            if (toggleButton != null) toggleButton.onClick.AddListener(Toggle);
            var savedRoom = PlayerPrefs.GetInt(PrefsKey, 0) == 0;
            Apply(savedRoom || walkScale == null ? roomScale : walkScale, save: false);
        }

        private void OnDestroy()
        {
            if (toggleButton != null) toggleButton.onClick.RemoveListener(Toggle);
        }

        public void Toggle()
        {
            Apply(IsRoomMode ? walkScale : roomScale, save: true);
        }

        public void SetRoomMode(bool room)
        {
            Apply(room ? roomScale : walkScale, save: true);
        }

        private void Apply(SolarSystemScale scale, bool save)
        {
            if (scale == null) scale = roomScale != null ? roomScale : walkScale;
            if (scale == null) return;

            Current = scale;
            if (solarSystem != null) solarSystem.SetScale(scale);
            if (infoPanel != null) infoPanel.SetScale(scale);
            if (save)
            {
                PlayerPrefs.SetInt(PrefsKey, scale == roomScale ? 0 : 1);
                PlayerPrefs.Save();
            }

            RefreshLabel();
            ModeChanged?.Invoke(scale);
        }

        private void RefreshLabel()
        {
            if (label != null)
            {
                label.text = IsRoomMode ? "CHẾ ĐỘ: TRONG PHÒNG  (~3 m)" : "CHẾ ĐỘ: NGOÀI TRỜI  (~30 m)";
            }

            if (hint != null)
            {
                hint.text = IsRoomMode
                    ? "Thu gọn để xem cả hệ trong phòng · chạm để đổi sang đi bộ đúng tỉ lệ"
                    : "Đúng tỉ lệ 1 m = 1 AU, cần sân rộng · chạm để đổi sang trong phòng";
            }
        }

#if UNITY_EDITOR
        public void Configure(SolarSystemManager system, PlanetInfoPanel panel, SolarSystemScale room,
            SolarSystemScale walk, Button button, Text buttonLabel, Text hintText)
        {
            solarSystem = system;
            infoPanel = panel;
            roomScale = room;
            walkScale = walk;
            toggleButton = button;
            label = buttonLabel;
            hint = hintText;
        }
#endif
    }
}
