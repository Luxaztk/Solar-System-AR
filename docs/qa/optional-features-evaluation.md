# Đánh giá tính năng mở rộng – giữ / bỏ cho beta v0.9 (W6-D2)

Phụ trách: Lê Anh Đức (đánh giá), Hoàng + Lộc (hiện thực) · Cập nhật: 16/12/2026.

Danh sách lấy từ mục "Tính năng tùy chọn" ở trang 01 Notion. Quyết định dựa trên: đã hoàn thiện chưa, rủi ro với MVP, chi phí kiểm thử trong thời gian còn lại (đóng băng 18/12).

| Tính năng | Tình trạng v0.9 | Rủi ro với MVP | Quyết định | Cần kiểm tra trên máy |
|---|---|---|---|---|
| Mũi tên chỉ hướng + khoảng cách còn lại | Có: `ArrowIndicator` tự chọn thiên thể chưa khám phá kế tiếp; "ĐỔI" để chọn tay; nút DẪN ĐƯỜNG trong bảng thông tin | Thấp: chỉ là UI, không đụng anchor | **Giữ** | Mũi tên đúng hướng khi xoay người; khoảng cách giảm dần khi đi tới |
| Bộ đếm khám phá | Có: thanh tiến độ 0/9; tự tăng khi chạm hoặc đi tới thiên thể | Thấp | **Giữ** | Đếm đúng, không đếm trùng khi đặt lại |
| Quiz 5–8 câu | Có: 8 câu tiếng Việt, có giải thích (`Assets/Data/quiz.vi.json`) | Thấp | **Giữ** | Đọc được hết chữ trên màn nhỏ |
| Chọn tỉ lệ 0,5 / 1 / 2 m mỗi AU | Chưa có giao diện chọn; code hỗ trợ qua `SolarSystemScale.metresPerAU` | Trung bình: 2 m/AU cần tuyến 61 m, đổi tỉ lệ giữa chừng phải đặt lại hệ | **Bỏ khỏi beta**, để sau v1.0 | – |
| Tự quay / vành đai / ánh sáng | Có: tự quay chuẩn Tây → Đông, nút tốc độ 1× / 2× / 0,5× / dừng, vuốt xoay tay, vành Sao Thổ | Thấp | **Giữ** | FPS khi bật 2×; vuốt không bị nhầm thành chạm đặt |
| Âm thanh | Chưa có | – | **Bỏ** (không đủ thời gian lấy asset có giấy phép) | – |
| Geospatial / VPS | Chỉ nghiên cứu (`docs/gps-direction.md`); cần API key Google Cloud và vùng có VPS | Cao: thêm phụ thuộc mạng + khoá API | **Bỏ khỏi beta**, giữ ở mức báo cáo | – |
| Đối chiếu GPS – ARCore, cảnh báo trôi | Có (thuộc MVP05, mới ở v0.9) | Thấp: chỉ cảnh báo, không dịch hành tinh | **Giữ** | Ngưỡng 8 m có báo nhầm khi GPS kém không |
| Tự khám phá khi đi tới hành tinh | Có (mới ở v0.9) | Thấp | **Giữ** | Bán kính tới (0,15–0,6 m) có quá nhỏ với người đi thật không |

Kết quả kiểm thử thật của từng tính năng "Giữ" ghi vào `docs/qa/test-cases-T01-T10.md` (lượt hồi quy) khi chạy trên máy.
