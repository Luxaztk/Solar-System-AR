# Nội dung final và nguồn tài nguyên (W6-H3)

Phụ trách: Trần Huy Hoàng · Chốt nội dung cho beta v0.9: 16/12/2026.

## 1. Nguồn tài nguyên (dùng cho báo cáo, slide, footer app)

| Tài nguyên | Nguồn | Giấy phép | Ghi nguồn ở đâu |
|---|---|---|---|
| Texture 8 hành tinh, Mặt Trời, vành Sao Thổ (`Assets/Art/Textures/Planets/`) | Solar System Scope – <https://www.solarsystemscope.com/textures/> | CC BY 4.0 (bắt buộc ghi nguồn) | Footer menu chính trong app; báo cáo; slide cuối |
| Số liệu thiên thể | NASA NSSDC Planetary Fact Sheet – <https://nssdc.gsfc.nasa.gov/planetary/factsheet/> | Thông tin công khai của NASA | `docs/hoang/planet-data.md`; báo cáo |
| Số vệ tinh, thông tin bổ sung | NASA Science – <https://science.nasa.gov/solar-system/> | Thông tin công khai của NASA | `docs/hoang/planet-data.md` |
| Mesh cầu | Sphere primitive của Unity | Thuộc Unity Editor | – |
| Mesh vành Sao Thổ, icon UI (`ui_arrow.png`, …) | Nhóm tự sinh bằng code | Của nhóm | – |
| Font | LegacyRuntime (đi kèm Unity) | Theo giấy phép Unity | – |
| AR Foundation, ARCore XR Plugin, Input System, URP | Unity Technologies / Google | Unity Companion License / Google APIs ToS | Báo cáo (mục công nghệ) |

Không dùng âm thanh, model 3D hay hình ảnh nào khác từ bên ngoài.

## 2. Fact sheet đã chốt

Bảng số liệu đầy đủ ở `docs/hoang/planet-data.md` (9 thiên thể, AU 3 chữ số, bán kính, chu kỳ, trục nghiêng, số vệ tinh, vành đai). Các điểm đã rà lại cho bản final:

- Khoảng cách dùng bán trục lớn (NASA NSSDC): Sao Thủy 0,387 · Sao Kim 0,723 · Trái Đất 1 · Sao Hỏa 1,524 · Sao Mộc 5,203 · Sao Thổ 9,537 · Sao Thiên Vương 19,191 · Sao Hải Vương 30,069 AU. Có EditMode test khoá các giá trị này.
- Số vệ tinh đã xác nhận: Sao Mộc 95, Sao Thổ 146, Sao Thiên Vương 27, Sao Hải Vương 14 (con số có thể tăng theo thời gian – ghi "tính đến 2025" trong báo cáo).
- Sao Kim: tự quay 5.832,5 giờ (~243 ngày) > chu kỳ quỹ đạo 224,7 ngày (dùng trong câu quiz số 7).
- Sao Thiên Vương: trục nghiêng 97,77°.
- Quiz: 8 câu (`Assets/Data/quiz.vi.json`), đều có giải thích; nội dung khớp fact sheet.

## 3. Minh chứng UI beta

Ảnh trong `docs/hoang/screenshots/` (danh sách và tiêu chí ở `docs/hoang/ui-checklist-v0.9.md`). Ảnh chụp trên máy thật (camera thật) cần bổ sung sau buổi test ngoài trời.
