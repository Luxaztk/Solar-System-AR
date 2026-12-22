# Kế hoạch nghiệm thu iOS / ARKit

Trạng thái: **đã cấu hình trong project, chưa build Xcode và chưa chạy trên iPhone thật**.

## Điều kiện

- macOS và Xcode tương thích với phiên bản Unity đang dùng.
- iPhone/iPad hỗ trợ ARKit, chạy iOS 15 trở lên; ưu tiên kiểm tra cả thiết bị đời thấp nhất nhóm có thể mượn.
- Camera và Location permission descriptions phải xuất hiện đúng mục đích sử dụng.

## Các bước bắt buộc

1. Mở project trên macOS, chạy EditMode test và xác nhận `PlatformConfigurationTests` đạt.
2. Chuyển Build Profile sang iOS, tạo Xcode project và ký bằng Apple Developer Team của nhóm.
3. Cài lên thiết bị thật; chạy T01–T10 tương đương Android, đặc biệt plane, anchor, reset, GPS và UI Safe Area.
4. Chạy chế độ Ngoài trời trên tuyến đo thật; điền số liệu vào `docs/qa/outdoor-test-report.md`.
5. Ghi model, phiên bản iOS, kết quả và bằng chứng ảnh/video; không kết luận “hỗ trợ iPhone” chỉ từ build Editor trên Windows.

## Kết quả

| Thiết bị | iOS | Build/cài | Plane + anchor | GPS | T01–T10 | Ghi chú |
|---|---|---|---|---|---|---|
| Chưa kiểm tra | | | | | | |
