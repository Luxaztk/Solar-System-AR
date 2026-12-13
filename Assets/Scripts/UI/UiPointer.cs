using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace SolarSystemAR.UI
{
    /// <summary>
    /// Tiện ích dùng chung cho mọi nơi đọc chạm "xuyên" xuống thế giới AR.
    /// </summary>
    public static class UiPointer
    {
        private static readonly List<RaycastResult> Results = new();
        private static PointerEventData pointerData;

        /// <summary>
        /// Có phần tử UI (Image/Button có raycastTarget) nằm dưới điểm chạm không.
        /// Raycast UI trực tiếp nên đúng ngay trong frame bắt đầu chạm; khác với
        /// IsPointerOverGameObject() vốn có thể trả về trạng thái của frame trước.
        /// </summary>
        public static bool IsOverUi(Vector2 screenPosition)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null) return false;

            pointerData ??= new PointerEventData(eventSystem);
            pointerData.Reset();
            pointerData.position = screenPosition;
            Results.Clear();
            eventSystem.RaycastAll(pointerData, Results);
            return Results.Count > 0;
        }

        /// <summary>Lấy vị trí của lần chạm/click vừa bắt đầu trong frame này.</summary>
        public static bool TryGetPressThisFrame(out Vector2 position)
        {
            var touchscreen = Touchscreen.current;
            if (touchscreen != null && touchscreen.primaryTouch.press.wasPressedThisFrame)
            {
                position = touchscreen.primaryTouch.position.ReadValue();
                return true;
            }

            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                position = mouse.position.ReadValue();
                return true;
            }

            position = default;
            return false;
        }

        /// <summary>Đọc trạng thái nhấn/giữ và độ dịch chuyển của con trỏ chính (chạm hoặc chuột trái).</summary>
        public static bool TryGetActivePointer(out bool pressedThisFrame, out Vector2 position, out Vector2 delta)
        {
            var touchscreen = Touchscreen.current;
            if (touchscreen != null && touchscreen.primaryTouch.press.isPressed)
            {
                pressedThisFrame = touchscreen.primaryTouch.press.wasPressedThisFrame;
                position = touchscreen.primaryTouch.position.ReadValue();
                delta = touchscreen.primaryTouch.delta.ReadValue();
                return true;
            }

            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.isPressed)
            {
                pressedThisFrame = mouse.leftButton.wasPressedThisFrame;
                position = mouse.position.ReadValue();
                delta = mouse.delta.ReadValue();
                return true;
            }

            pressedThisFrame = false;
            position = default;
            delta = default;
            return false;
        }
    }
}
