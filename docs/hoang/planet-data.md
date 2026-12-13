# Bảng dữ liệu 9 thiên thể

Đây là **nguồn số liệu duy nhất** của dự án. Giá trị nằm trong các asset `Assets/Data/Planets/*.asset` (`PlanetData`), được sinh từ `HoangContentSetup.Definitions`. `ScaleCalculator`, `SolarSystemManager`, Info Panel và `ScaleTestSceneBuilder` đều đọc từ đây; không gõ lại AU ở nơi khác.

AU là **bán trục lớn** (khoảng cách trung bình tới Mặt Trời), không phải khoảng cách tức thời. Giá trị theo NASA NSSDC, làm tròn 3 chữ số thập phân.

| ID | Tên hiển thị | AU | Bán kính (km) | Chu kỳ quỹ đạo (ngày) | Tự quay (giờ) | Nghiêng trục (°) | Vệ tinh* | Vành đai |
|---|---|---:|---:|---:|---:|---:|---:|---|
| sun | Mặt Trời | 0 | 695700 | 0 | 609.1 | 7.25 | 0 | Không |
| mercury | Sao Thủy | 0.387 | 2439.7 | 88.0 | 1407.6 | 0.03 | 0 | Không |
| venus | Sao Kim | 0.723 | 6051.8 | 224.7 | 5832.5 | 177.4 | 0 | Không |
| earth | Trái Đất | 1.000 | 6371.0 | 365.26 | 23.93 | 23.44 | 1 | Không |
| mars | Sao Hỏa | 1.524 | 3389.5 | 687.0 | 24.62 | 25.19 | 2 | Không |
| jupiter | Sao Mộc | 5.203 | 69911 | 4332.6 | 9.93 | 3.13 | 95 | Có |
| saturn | Sao Thổ | 9.537 | 58232 | 10759.2 | 10.7 | 26.73 | 146 | Có |
| uranus | Sao Thiên Vương | 19.191 | 25362 | 30688.5 | 17.24 | 97.77 | 27 | Có |
| neptune | Sao Hải Vương | 30.069 | 24622 | 60182 | 16.11 | 28.32 | 14 | Có |

\* Số vệ tinh có thể thay đổi khi có phát hiện mới; nên rà soát lại trước bản phát hành.

Nghiêng trục trên 90° nghĩa là hành tinh tự quay ngược chiều (Sao Kim, Sao Thiên Vương). Prefab dùng đúng góc này nên không cần lưu dấu âm cho chu kỳ tự quay.

## Quyết định thống nhất số liệu AU (11/12/2026)

Trước đây có hai bộ số lệch nhau:

| Hành tinh | `PlanetData` (Hoàng) | `ScaleTestSceneBuilder` (Đức) |
|---|---:|---:|
| Sao Thổ | 9.537 | 9.58 |
| Sao Thiên Vương | 19.191 | 19.20 |
| Sao Hải Vương | 30.069 | 30.05 |

**Chốt dùng bộ `PlanetData`** vì ba lý do:
- Có nguồn rõ ràng: bán trục lớn trong NASA NSSDC fact sheet của từng hành tinh.
- Có 3 chữ số thập phân.
- Đã được dùng cho UI.

`ScaleTestSceneBuilder` giờ đọc AU từ `PlanetData`; báo cáo `docs/scale-test-report.md` được sinh lại và vẫn đạt 24/24.

## Thang tỉ lệ (`Assets/Data/SolarSystemScale.asset`)

| Thông số | Giá trị | Ý nghĩa |
|---|---:|---|
| `metresPerAU` | 1 m | Khoảng cách đúng tỉ lệ: Sao Hải Vương cách Mặt Trời ~30 m |
| `earthDiameterMetres` | 0,08 m | Đường kính hiển thị của Trái Đất, đủ lớn để quan sát và chọn trong AR |
| `minimumPlanetDiameterMetres` | 0,05 m | Giữ Sao Thủy và Sao Hỏa ở kích thước tối thiểu 5 cm |
| `planetSizeCurveExponent` | 0,65 | Nén chênh lệch kích thước: vẫn giữ thứ tự tương đối nhưng không để hành tinh đá quá nhỏ |
| `sunDiameterMetres` | 0,6 m | Mặt Trời thu nhỏ để không che quỹ đạo Sao Thủy và Sao Kim |

Khoảng cách quỹ đạo vẫn dùng đúng tỉ lệ 1 m/AU. Kích thước thiên thể dùng thang khám phá phi tuyến: Sao Thủy 5 cm, Trái Đất 8 cm, Sao Mộc khoảng 39 cm. App hiển thị đường kính mô hình trong Info Panel để tránh nhầm với tỉ lệ kích thước thật. Có thể chỉnh năm thông số trong Inspector; `OnValidate` chặn Mặt Trời lớn hơn quỹ đạo Sao Thủy.

## Nguồn và giấy phép

- Số liệu: NASA NSSDC, Planetary Fact Sheet: <https://nssdc.gsfc.nasa.gov/planetary/factsheet/>
- NASA Science, Solar System Facts: <https://science.nasa.gov/solar-system/solar-system-facts/>
- **Texture hành tinh, Mặt Trời và vành đai Sao Thổ** (`Assets/Art/Textures/Planets/`, bản 2K, Android giới hạn 1K): Solar System Scope, <https://www.solarsystemscope.com/textures/>, giấy phép **CC BY 4.0**. Bắt buộc ghi nguồn; đã ghi ở footer menu chính và cần ghi vào báo cáo và slide.
- Mesh: sphere primitive của Unity. Mesh vành đai được sinh bằng code (`HoangContentSetup.CreateRingMesh`).
