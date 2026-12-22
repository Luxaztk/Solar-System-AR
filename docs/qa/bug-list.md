# Bug list (W3-D3, cập nhật tới v1.0.0-rc.1)

Cập nhật: 20/12/2026 · Nguồn: rà soát mã + chạy Unity Editor (batchmode) + EditMode test. **Chưa có lỗi nào được ghi từ thiết bị thật trong file này**; khi test trên máy, thêm dòng mới theo mẫu ở cuối.

Mức độ: **S1** chặn MVP / crash · **S2** sai chức năng MVP · **S3** sai hiển thị, có cách tránh · **S4** góp ý.
Trạng thái: Mới → Đang sửa → Đã sửa (chờ xác minh trên máy) → Đóng.

| ID | Mức | Mô tả ngắn | Phát hiện | Bản | Phụ trách | Trạng thái |
|---|---|---|---|---|---|---|
| B01 | S3 | Ảnh `ui-5-ar-hud.png`, `ui-6-ar-gps.png` ra nền xám trơn, không thấy HUD | Rà soát ảnh trong `docs/hoang/screenshots` | v0.4 | Hoàng | Đóng: đã xác minh ảnh sinh lại 16/12 hiển thị đầy đủ HUD |
| B02 | S2 | App xin quyền vị trí ngay khi mở, trước khi người dùng hiểu để làm gì (`m_RequestOnStart = true`) | Rà soát mã `LocationServiceController` | v0.4 | Đức | Đã sửa: chỉ xin khi đặt Mặt Trời hoặc bấm "Thử lại" ở bảng GPS – chờ xác minh trên máy |
| B03 | S2 | Android 6+ không hiện hộp thoại xin `ACCESS_FINE_LOCATION` → `Input.location` không chạy, GPS báo lỗi mãi | Rà soát mã (không gọi `Permission.RequestUserPermission`) | v0.4 | Đức | Đã sửa: xin quyền tường minh, có thông báo "từ chối" và "không hỏi lại" – chờ T09 |
| B04 | S2 | Chưa có `DistanceTracker`: không hiện khoảng cách người dùng ↔ Mặt Trời, không so GPS với ARCore (MVP05) | Đối chiếu checklist W3-D2, W5-D1 | v0.4 | Đức | Đã sửa (v0.9) – chờ đo T07 |
| B05 | S3 | Sau khi chọn tay mục tiêu bằng "ĐỔI ↻" và khám phá xong mục tiêu đó, mũi tên vẫn ở chế độ chọn tay, không tự chuyển sang thiên thể kế tiếp | Rà soát mã `ArrowIndicator` | v0.4 | Lộc | Đã sửa – chờ xác minh trên máy |
| B06 | S3 | Bảng thông tin mở tự động (khi đi tới hành tinh) không vuốt xoay được vì không phát sự kiện `Selected` | Rà soát khi thêm `DistanceTracker` | v0.9 (dev) | Lộc / Hoàng | Đã sửa trước khi phát hành (`PlanetPreviewSelector.Select`) |
| B07 | S3 | Máy có tai thỏ / lỗ camera / thanh cử chỉ có thể che nút góc trên và Info Panel | Rà soát bố cục | v0.4 | Hoàng | Đã sửa bằng `SafeAreaFitter` – **cần kiểm tra trên máy có notch** |
| B08 | S4 | Màn hướng dẫn thiếu lưu ý an toàn khi đi bộ (luồng sử dụng bước 1 ở đặc tả 01) | Đối chiếu đặc tả | v0.4 | Hoàng | Đã sửa (dòng "An toàn" trên màn hướng dẫn) |
| B09 | S4 | Ký tự "↻" ở nút "ĐỔI ↻" có thể không có trong font LegacyRuntime → hiện ô vuông | Rà soát font | v0.4 | Lộc | **Mở** – xem trên máy thật; nếu lỗi thì đổi thành "ĐỔI" |
| B10 | S3 | Khi ARCore chưa đủ feature points, hướng dẫn quét quá chung chung và code có thể coi plane chưa tracking là đã sẵn sàng | Log thiết bị cũ + rà soát `ARPlacementManager` | v1.0.0-rc.1 | Lộc | Đã sửa: chỉ nhận plane ngang hướng lên đang tracking, lọc fallback mặt nghiêng/tường và hướng dẫn theo thời gian – chờ T02 trên máy |
| B11 | S3 | Lưới plane bị Environment Depth che tại chính mặt đường, tạo cảm giác plane chìm dưới bê tông | Screenshot thiết bị 20/12 (`docs/qa/device-evidence/`) | v0.9.1 dev | Lộc | Đã sửa: tắt Environment Depth lúc quét/đặt, bật lại sau khi đặt Mặt Trời – chờ chụp lại T02 |

## Mẫu ghi lỗi mới (theo trang 03 Notion)

```
ID: B__
Mức độ: S1 / S2 / S3 / S4
Các bước tái hiện:
  1.
  2.
Kết quả mong đợi:
Kết quả thực tế:
Thiết bị (model, Android, ARCore):
APK (version, code):
Ảnh / video:
Người phụ trách:
Trạng thái:
```
