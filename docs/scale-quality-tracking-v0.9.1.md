# v0.9.1 – Tỉ lệ 2 chế độ, độ nét và tracking

Cập nhật: 17/12/2026 · Lý do: phản hồi sau khi thử v0.9 trên điện thoại. Hành tinh cách nhau quá xa (đi nửa phòng mới hết hệ), ít thông tin, hơi mờ; tracking chậm khi có vật cản.

## 1. Tỉ lệ: hai chế độ

Chọn ở menu chính, nút **CHẾ ĐỘ**. App nhớ lựa chọn cho lần mở sau; mặc định là *Trong phòng*. Nếu đổi chế độ khi hệ đang hiển thị, app tự đặt lại.

| | Trong phòng (mặc định) | Ngoài trời |
|---|---|---|
| Asset | `Assets/Data/SolarSystemScale_Room.asset` | `Assets/Data/SolarSystemScale.asset` |
| Công thức khoảng cách | √AU × 0,5 m (nén) | AU × 1 m (đúng tỉ lệ) |
| Sao Thủy / Trái Đất / Sao Mộc / Sao Hải Vương | 0,31 / 0,50 / 1,14 / 2,74 m | 0,39 / 1,00 / 5,20 / 30,07 m |
| Mặt Trời / Trái Đất / Sao Mộc (đường kính) | 30 cm / 6 cm / ~20 cm | 60 cm / 8 cm / ~39 cm |
| Bán kính "đã tới" | 0,05–0,25 m | 0,15–0,6 m |
| Anchor riêng | Không (cả hệ gắn anchor Mặt Trời) | Hành tinh từ 4 m (Sao Mộc trở ra) |

**Vì sao không thu nhỏ tuyến tính (ví dụ 0,1 m/AU)?** Khi đó Sao Thủy chỉ cách Mặt Trời 3,9 cm, Sao Kim 7,2 cm, Trái Đất 10 cm. Mặt Trời và các hành tinh trong sẽ chồng lên nhau. Nén theo căn bậc hai vẫn giữ đúng thứ tự, giãn các hành tinh trong ra (cách nhau ≥ 7,5 cm) và thu cả hệ về ~2,7 m. Đổi lại, **khoảng cách tương đối không còn đúng tỉ lệ**. Bảng thông tin ghi rõ "khoảng cách đã thu gọn, không đúng tỉ lệ".

**Chuẩn bị cho quỹ đạo quay:** ở chế độ trong phòng, mọi hành tinh là con của anchor Mặt Trời. Muốn làm quỹ đạo, chỉ cần quay vị trí từng hành tinh quanh Mặt Trời theo góc `2π·t / chu kỳ`, với bán kính `scale.DistanceMetres(data)` (đã có trong code). Vòng ngoài cùng có đường kính ~5,5 m.

Test tự động khoá các điều kiện: Sao Hải Vương ≤ 3 m; các thiên thể liền kề (tính cả vành Sao Thổ) không chạm nhau; Mặt Trời không chạm Sao Thủy (`RoomScaleTests`).

## 2. Độ nét ("Nét cao")

| Nguyên nhân mờ | Trước | Sau |
|---|---|---|
| Texture Android | 1024 px, ASTC 6×6 | **2048 px, ASTC 4×4**, chất lượng nén 100 |
| Lọc texture | aniso 2, bilinear | **aniso 8, trilinear** |
| Độ phân giải render (URP Mobile) | Render Scale **0,8** (phóng to ảnh nhỏ) | **1,0** |
| Khử răng cưa | MSAA tắt | **MSAA 4×** |
| Lưới cầu | Sphere mặc định của Unity (515 đỉnh, gãy cạnh khi nhìn gần) | **Cầu UV 96×48 (4.753 đỉnh)** |
| Nhãn 3D | fontSize 48 | **fontSize 96** (cùng kích thước, chữ nét gấp đôi) |

Thông tin thêm trong bảng: **nhiệt độ**, **trọng lực** (NASA NSSDC) và dòng **"Bạn có biết?"** cho cả 9 thiên thể. Bảng có 8 ô số liệu, xếp 4 × 2.

Chi phí: APK nặng hơn (xem release notes) và GPU làm việc nhiều hơn. Nếu máy yếu bị giật, giảm MSAA xuống 2× trong `Mobile_RPAsset` (menu *Solar System AR → Configure Mobile Quality*).

## 3. Tracking chậm khi có vật cản

Sau khi rà lại code, có một điểm cần đính chính so với nhận định trước: **dò mặt phẳng ĐÃ được tắt sau khi đặt Mặt Trời** (`ARPlacementManager.SetPlaneVisualization(false)`), nên đây không phải nguyên nhân.

| Nguyên nhân (giả thuyết, cần đo trên máy) | Sửa trong v0.9.1 |
|---|---|
| Android mặc định 30 fps → camera và hành tinh trông trễ, giật khi di chuyển | `Application.targetFrameRate = 60`; tự chọn cấu hình camera ARCore **60 fps** nếu máy hỗ trợ (`ApplicationManager`) |
| Khi vật cản che camera, ARCore mất điểm đặc trưng và phải **định vị lại** (1–3 s) – đây là giới hạn của ARCore | Cảnh báo rõ hơn: "Đang định vị lại sau khi bị che. Đứng yên 1–2 giây, hướng camera vào chỗ cũ." |
| Hành tinh vẽ đè lên vật thật nằm trước nó → trông như hệ bị lệch | Bật **che khuất theo độ sâu** (`AROcclusionManager`, Environment Depth *Fastest*). Máy không hỗ trợ ARCore Depth thì tự bỏ qua |
| Dò cả mặt phẳng dọc khi quét → quét chậm hơn, dễ đặt nhầm lên tường | Chỉ dò **mặt phẳng ngang** |

### Cách kiểm chứng trên máy (điền kết quả)

| Kiểm tra | Cách làm | Kết quả |
|---|---|---|
| Camera target 60 fps | `adb logcat -s Unity` → tìm dòng `[ApplicationManager] Camera ARCore:` và xác nhận cấu hình gần target 60 fps; nếu không có thì app giữ mặc định | Chưa test |
| Hết giật khi đi | So v0.9 và v0.9.1, cùng đường đi | Chưa test |
| Che khuất | Đặt hệ sau một cái ghế: hành tinh phía sau ghế phải bị che | Chưa test |
| Thời gian hồi phục | Che camera 3 s rồi bỏ ra, bấm giờ tới khi hết cảnh báo | Chưa test |
| Nhiệt / pin | Dùng 15 phút, ghi nhiệt độ máy (MSAA 4× + depth + 60 fps tốn pin hơn) | Chưa test |
