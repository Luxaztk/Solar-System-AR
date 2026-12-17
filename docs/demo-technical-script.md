# Kịch bản demo kỹ thuật và phương án dự phòng

Phụ trách: Chử Văn Lộc · Bản RC: `v1.0.0-rc.1`.

## Chuẩn bị trước buổi demo

- Sạc thiết bị trên 60%, tắt tiết kiệm pin và bật Location.
- Lau camera, kiểm tra Google Play Services for AR và cấp quyền Camera.
- Cài APK RC bằng `adb install -r Builds/Android/Solar-System-AR-v1.0.0-rc.1.apk`.
- Mở app một lần, xác nhận package `com.solarsystemar.app` và version hiển thị đúng.
- Chuẩn bị mặt bàn/sàn có chi tiết, đủ sáng; dọn tuyến đi và không demo gần xe cộ/cầu thang.
- Chép APK RC và APK dự phòng `v0.9.1` vào laptop + một kho lưu trữ ngoại tuyến.

## Demo chính (5–7 phút)

1. Giới thiệu kiến trúc: AR Foundation/ARCore, anchor Mặt Trời, dữ liệu `PlanetData`, hai scale.
2. Chọn **Trong phòng**, bỏ qua hướng dẫn và quét chậm mặt phẳng ngang.
3. Chạm đặt Mặt Trời; chỉ ra 8 hành tinh sinh theo hướng nhìn và tiến độ 0/9.
4. Chạm một hành tinh, trình bày nhiệt độ/trọng lực/fun fact và nút **DẪN ĐƯỜNG**.
5. Dùng thanh điều hướng, đổi mục tiêu và minh họa tự quay/điều chỉnh tốc độ.
6. Mở bảng GPS: giải thích GPS chỉ chẩn đoán, không dịch chuyển hành tinh.
7. Bấm **ĐẶT LẠI**, đặt lần hai để chứng minh lifecycle anchor sạch.
8. Trở lại phần giải thích scale: chế độ ngoài trời là 1 m/AU; không đi ngoài trời nếu khu vực demo không an toàn.

## Câu lệnh chẩn đoán nhanh

```powershell
adb devices -l
adb shell dumpsys package com.solarsystemar.app | Select-String 'versionName|versionCode'
$pid = adb shell pidof -s com.solarsystemar.app
adb logcat --pid=$pid -v time
```

Các log quan trọng: `[ARPlacement]`, `[SolarSystem]`, `[ApplicationManager]`, `[LocationService]`.

## Phương án dự phòng

- Không có plane sau 20–30 giây: tăng ánh sáng, hướng camera vào bề mặt có chi tiết, di chuyển chậm và thử lại.
- Không có Depth/60 fps: app giữ cấu hình mặc định; tiếp tục demo và nêu giới hạn thiết bị.
- GPS bị từ chối: tiếp tục demo AR; mở bảng GPS để chứng minh app không phụ thuộc GPS.
- Thiết bị không kết nối: dùng APK đã cài sẵn, ảnh trong `docs/hoang/screenshots/` và scene `HoangFeatureDemo`.
- RC gặp lỗi chặn: cài lại APK dự phòng `v0.9.1`; không tự nhận bản dự phòng là final.

## Không được tuyên bố khi chưa có bằng chứng

- Không nói tracking ngoài trời/GPS đã đạt nếu báo cáo T01–T10 chưa có số đo.
- Không nói mọi thiết bị đều có depth occlusion hoặc camera 60 fps.
- Không gọi bản RC là `v1.0 final` trước khi release gate và chữ ký hoàn tất.
