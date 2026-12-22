# Checklist thiết bị, địa điểm và kế hoạch kiểm thử (W1-D3)

Phụ trách: Lê Anh Đức · Cập nhật kỹ thuật: 18/12/2026 · Áp dụng cho APK `v1.0.0-rc.1` (code 10).

> Trạng thái: **mẫu đã soạn, chưa đo**. Các ô "Kết quả" chỉ được điền khi đã kiểm tra thật trên máy / tại địa điểm.
> Không ghi Pass khi chưa đo (quy ước nhóm).

## 1. Thiết bị

| Hạng mục | Yêu cầu tối thiểu | Máy 1 (`3c6e9baa`) | Máy 2 (nếu có) |
|---|---|---|---|
| Model / Android | Android 10 (API 29) trở lên, khớp `AndroidMinSdkVersion` hiện tại | Đã cài được v0.3 (theo `checklist.md`). Điền model + Android: ……… | ……… |
| Hỗ trợ ARCore | Có tên trong danh sách thiết bị ARCore của Google; cài "Google Play Services for AR" | ……… | ……… |
| GPU / API đồ họa | OpenGLES3 (project chỉ build OpenGLES3) | ……… | ……… |
| Camera sau | Lấy nét tự động, không bị nứt kính | ……… | ……… |
| GPS | Có GNSS, bật chế độ "Độ chính xác cao" | ……… | ……… |
| La bàn / IMU | Có cảm biến gia tốc + con quay (ARCore bắt buộc) | ……… | ……… |
| Pin | ≥ 60% trước buổi test (ARCore + GPS tốn pin) | ……… | ……… |
| Dung lượng trống | ≥ 500 MB | ……… | ……… |
| Tỉ lệ màn hình | Ghi lại để đối chiếu ảnh UI (16:9, 20:9, tablet) | ……… | ……… |

Cách lấy nhanh thông tin máy qua ADB:

```powershell
adb devices
adb shell getprop ro.product.model
adb shell getprop ro.build.version.release
adb shell wm size
adb shell dumpsys package com.google.ar.core | Select-String versionName
```

## 2. Địa điểm (tuyến đi 1 m/AU)

Tuyến cần **thẳng, bằng phẳng, ≥ 32 m** (Sao Hải Vương ở 30,07 m + 1–2 m đầu tuyến). Xem đề xuất trong `docs/gps-direction.md`.

| Hạng mục | Tiêu chí | Kết quả |
|---|---|---|
| Chiều dài thẳng | ≥ 32 m, không vật cản | ……… m |
| Mặt đất | Có vân/hoa văn (gạch, cỏ, sân bê tông có vết); tránh nền bóng loáng, nước | ……… |
| Ánh sáng | Ban ngày, không ngược nắng gắt; tránh chiều tối | ……… |
| An toàn | Không có xe cộ, không bậc thang, không hố; có người đi kèm giữ thước | ……… |
| GPS | Trời thoáng, xa tòa nhà cao (> 10 m) để sai số ≤ 10 m | ……… |
| Mốc đo | Đánh dấu mốc 0 (Mặt Trời), 1 m, 5,2 m, 9,5 m, 19,2 m, 30,1 m bằng phấn/cọc | ……… |

## 3. Dụng cụ

- Thước dây ≥ 30 m (hoặc thước 10 m đo 3–4 lần nối tiếp) + phấn/cọc đánh dấu.
- Điện thoại thứ hai để quay video màn hình hoặc bật quay màn hình Android.
- Sổ ghi / bảng `docs/qa/outdoor-test-report.md` in sẵn.

## 4. Kế hoạch kiểm thử

| Đợt | Nội dung | Tài liệu ghi kết quả | Khi nào |
|---|---|---|---|
| 1. Trong nhà | T01–T03, T05–T06, T08–T09; T04 chỉ đo mode Trong phòng nếu cần | `docs/qa/test-cases-T01-T10.md` | Ngay khi có APK RC |
| 2. Ngoài trời | T04 đo bằng thước, T07 (5/10/20/30 m), drift GPS/ARCore, tự khám phá khi đi tới hành tinh | `docs/qa/outdoor-test-report.md` | Ngày nắng, buổi sáng |
| 3. Liên tục | T10: dùng ≥ 15 phút, đặt lại ≥ 5 lần | `docs/qa/test-cases-T01-T10.md` | Sau đợt 2 |
| 4. Hồi quy beta | Lặp lại 1–3 trên 2 máy (nếu có) | Bảng "Hồi quy" trong `test-cases-T01-T10.md` | Trước 18/12 |

Lỗi tìm thấy ghi vào `docs/qa/bug-list.md` theo mẫu có sẵn.
