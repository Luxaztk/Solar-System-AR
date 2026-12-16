# Checklist UI và usability cho beta v0.9 (W5-H3, W6-H1)

Phụ trách: Trần Huy Hoàng · Cập nhật: 16/12/2026.

Ảnh do `ARPlacementSceneSetup` tự chụp khi sinh lại scene (nền tối thay cho camera): `docs/hoang/screenshots/`.

## 1. Thay đổi UX trong v0.9

| Vấn đề (v0.4) | Sửa trong v0.9 | File |
|---|---|---|
| Nút góc trên / Info Panel có thể bị tai thỏ, lỗ camera, thanh cử chỉ che | `SafeAreaFitter` cho HUD, Info Panel, thẻ Quiz | `Assets/Scripts/UI/SafeAreaFitter.cs`, `SolarUiKit` |
| Không chọn được hành tinh đang xem làm điểm đến | Nút **DẪN ĐƯỜNG** trong Info Panel (chỉ ở AR) → mũi tên trỏ tới hành tinh đó | `PlanetInfoPanel`, `ArrowIndicator` |
| Phải chạm trúng hành tinh nhỏ mới khám phá được | Đi tới sát hành tinh thì bảng thông tin tự mở và được tính khám phá | `DistanceTracker` |
| Hướng dẫn không nhắc an toàn | Dòng "An toàn: …" màu vàng trên màn hướng dẫn | `SolarUiKit.CreateMenuAndTutorial` |
| Bước 2–3 hướng dẫn chưa nói 1 m = 1 AU và mũi tên | Viết lại bước 2, 3 | như trên |
| Hộp thoại quyền vị trí bật ngay khi mở app | Chỉ hỏi khi đặt Mặt Trời / bấm Thử lại | `LocationServiceController` |
| Không biết mình đã đi bao xa | Bảng GPS hiện "Cách Mặt Trời (ARCore): X m" + so với GPS | `LocationDiagnosticsView` |
| Tên dài (Sao Thiên Vương) có thể tràn khi thêm nút | Tiêu đề tự co cỡ chữ 32–46 | `SolarUiKit.CreateInfoPanel` |

## 2. Kiểm tra bố cục theo tỉ lệ màn hình (ảnh tự chụp)

| Màn hình | 9:16 (720×1280) | 20:9 (720×1600) | Tablet 3:4 (1200×1600) |
|---|---|---|---|
| HUD AR | `ui-5-ar-hud.png` | `ui-10-ar-hud-20x9.png` | `ui-11-ar-hud-tablet.png` |
| Bảng GPS | `ui-6-ar-gps.png` | – | – |
| Info Panel + DẪN ĐƯỜNG | `ui-7-ar-info-guide.png` | `ui-8-ar-info-20x9.png` | `ui-9-ar-info-tablet.png` |
| Hướng dẫn + an toàn | `ui-12-tutorial-safety.png` | `ui-13-tutorial-20x9.png` | – |

Tiêu chí cho từng ảnh: không chữ nào bị cắt; nút không chồng nhau; nút chạm ≥ 48 dp; chữ trên nền có độ tương phản tốt.
Kết quả xem ảnh: xem mục 4.

## 3. Kiểm tra trên máy thật (chưa thực hiện)

| Hạng mục | Kết quả |
|---|---|
| Chữ đọc được ngoài trời nắng | Chưa test |
| Nút góc trên không bị tai thỏ che (máy có notch) | Chưa test |
| Ký tự "↻" hiển thị đúng (B09) | Chưa test |
| Bảng thông tin tự mở khi đi tới hành tinh, không mở lặp lại | Chưa test |
| Nút DẪN ĐƯỜNG đổi mục tiêu mũi tên đúng | Chưa test |
| Vuốt xoay hành tinh không làm đặt lại Mặt Trời | Chưa test |

Thử nghiệm người dùng (W4-H2) vẫn theo mẫu `docs/hoang/usability-review.md`; cần 3–5 bạn dùng thử thật.

## 4. Kết quả xem ảnh tự chụp

Sinh lại ngày 16/12/2026, đã xem từng ảnh:

- `ui-5`, `ui-6`: HUD và bảng GPS hiện đầy đủ (không còn xám trơn – B01 đóng).
- `ui-7`, `ui-8`, `ui-9`: nút DẪN ĐƯỜNG nằm giữa tên và nút ×, không chồng; ở 20:9 phần mô tả xuống 2 dòng vẫn vừa khung; tablet hiển thị cân đối.
- `ui-12`, `ui-13`: dòng an toàn màu vàng đọc được, không đè nút BẮT ĐẦU KHÁM PHÁ.
- Chưa thấy chữ bị cắt hay nút chồng nhau ở cả ba tỉ lệ.
- Lưu ý: ảnh dùng nền tối thay camera và Screen.safeArea của Editor (= toàn màn hình), nên chưa kiểm được tai thỏ – vẫn cần máy thật.
