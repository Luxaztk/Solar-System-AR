# Báo cáo kiểm thử ngoài trời (W4-D1, W5-D2)

Phụ trách: Lê Anh Đức · Mẫu soạn: 16/12/2026 · **Trạng thái: chưa đo**. Điền sau buổi test; không ghi số liệu ước đoán.

Chuẩn bị theo `docs/qa/device-checklist-test-plan.md` (mục 2–3).

## 1. Thông tin buổi test

| Mục | Giá trị |
|---|---|
| Ngày, giờ | |
| Địa điểm (mô tả, không cần toạ độ chính xác) | |
| Thời tiết / ánh sáng | |
| Mặt đất | |
| Máy (model, Android, ARCore) | |
| APK | v1.0.0-rc.1 (code 10) |
| Người cầm máy / người đo | |

## 2. Vị trí hành tinh so với thước (T04)

Trên menu chọn **CHẾ ĐỘ: NGOÀI TRỜI (~30 m)** trước khi đặt. Đặt Mặt Trời ở mốc 0, chọn hướng dọc tuyến. Đứng ngay trên từng hành tinh (khi bảng thông tin tự mở), đo từ mốc 0 tới chân người cầm máy.

| Thiên thể | Lý thuyết (1 m/AU) | Thước đo | Đọc trên app "Cách Mặt Trời (ARCore)" | Sai lệch (m / %) | Tự mở bảng? |
|---|---|---|---|---|---|
| Sao Thủy | 0,39 m | | | | |
| Sao Kim | 0,72 m | | | | |
| Trái Đất | 1,00 m | | | | |
| Sao Hỏa | 1,52 m | | | | |
| Sao Mộc | 5,20 m | | | | |
| Sao Thổ | 9,54 m | | | | |
| Sao Thiên Vương | 19,19 m | | | | |
| Sao Hải Vương | 30,07 m | | | | |

Tiêu chí đạt: sai lệch ≤ 5% (≥ 1 m) hoặc ≤ 0,1 m (< 1 m).

## 3. Đi bộ 5 / 10 / 20 / 30 m (T07) và độ trôi ARCore

Giữ chế độ **Ngoài trời**. Đi thẳng từ mốc 0, dừng ở từng mốc thước. Mở bảng GPS (nút ở góc HUD) để đọc các dòng do `DistanceTracker` hiển thị.

| Mốc thước | ARCore (m) | GPS (m) | Sai số GPS (±m) | Cảnh báo trôi? | Hành tinh còn đúng mốc thước? | Ghi chú |
|---|---|---|---|---|---|---|
| 5 m | | | | | | |
| 10 m | | | | | | |
| 20 m | | | | | | |
| 30 m | | | | | | |
| Quay về mốc 0 | | | | | | |

Cách app quyết định "trôi": khi đã đi ≥ 15 m, nếu |ARCore − GPS| > max(8 m, 2 × sai số GPS) thì hiện cảnh báo và gợi ý "ĐẶT LẠI". GPS **không** dùng để dịch hành tinh.

## 4. Tracking và môi trường (T08)

| Tình huống | Có cảnh báo? | Hệ còn đúng chỗ sau khi hồi phục? | Ghi chú |
|---|---|---|---|
| Che camera 5 s | | | |
| Đi qua vùng nền trơn / bóng | | | |
| Người đi cắt ngang trước camera | | | |
| Quay 360° tại chỗ | | | |

## 5. Kết luận

- Độ chính xác khoảng cách: ……
- Tuyến đi có đủ dùng cho demo không: ……
- Lỗi mới (ghi ID vào `docs/qa/bug-list.md`): ……
