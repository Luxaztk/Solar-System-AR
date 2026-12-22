# Test case T01–T10 và hồi quy RC (W4-D3, W6-D1)

Phụ trách: Lê Anh Đức · Cập nhật kỹ thuật: 18/12/2026 · Bản kiểm thử: APK `v1.0.0-rc.1` (code 10).

Có hai lớp kiểm thử:

1. **Tự động (EditMode, chạy trong Unity)**: kiểm tra phép tính và cấu hình scene. Chạy được không cần điện thoại. Kết quả thật ở mục 2.
2. **Trên thiết bị**: T01–T10 theo trang 03 Notion. **Chưa chạy trên RC**: cột kết quả để "Chưa test" cho tới khi đo thật.

> T04 và T07 bắt buộc chọn **CHẾ ĐỘ: NGOÀI TRỜI (~30 m)** trước khi đặt Mặt Trời.
> Chế độ mặc định **Trong phòng** nén khoảng cách theo √AU nên không thể so với mốc 1 m/AU.

## 1. Danh sách test case

| ID | Mục tiêu | Các bước chính | Kết quả mong đợi | MVP | Tự động hỗ trợ | Kết quả trên máy |
|---|---|---|---|---|---|---|
| T01 | Cài app, cấp / từ chối quyền camera | Cài APK sạch → mở → chọn "Từ chối" camera → mở lại → "Cho phép" | Từ chối: có thông báo rõ, không crash. Cho phép: thấy hình camera | MVP06 | – | Chưa test |
| T02 | Nhận diện mặt phẳng ngang | Hướng máy xuống sàn/mặt bàn có chi tiết ở khoảng cách 0,5–1,5 m; quét chậm theo vòng cung 5–30 s; lặp lại trên nền trơn/tối để kiểm tra hướng dẫn | Plane ngang đang tracking mới được tính là hợp lệ; lưới hiện rõ trên bề mặt và không bị Environment Depth cắt/chìm; trạng thái chuyển "Chạm để đặt Mặt Trời". Nếu chưa thấy plane, hướng dẫn lần lượt nhắc khoảng cách/chuyển động rồi ánh sáng/hoa văn; không đặt nhầm lên tường | MVP01 | `PlaneDetectionGuidanceTests`, scene wiring | Chưa test |
| T03 | Chạm nhiều lần chỉ có 1 Mặt Trời | Chạm 5 lần liên tiếp lên mặt phẳng | Đúng 1 Mặt Trời + 8 hành tinh | MVP02 | – | Chưa test |
| T04 | Vị trí 8 hành tinh | Ở menu chọn **Ngoài trời** → đặt Mặt Trời → đo bằng thước từ tâm Mặt Trời | Trái Đất 1,00 m · Sao Mộc 5,20 m · Sao Hải Vương 30,07 m (sai số ≤ 5%) | MVP03 | `PlanetDataAndScaleTests`, `ScaleCalculatorTests` | Chưa test |
| T05 | Chạm vào từng hành tinh; chạm trên UI không đặt | Chạm từng thiên thể; chạm vào nút/bảng | Mở đúng bảng thông tin; chạm UI không đặt / không đổi Mặt Trời | MVP04 | – | Chưa test |
| T06 | Đặt lại | Bấm "ĐẶT LẠI" → đặt lại ở chỗ khác | Hệ cũ biến mất hoàn toàn, đặt được hệ mới, không có hai Mặt Trời | MVP02, MVP06 | – | Chưa test |
| T07 | Đi bộ 5 / 10 / 20 / 30 m | Chọn **Ngoài trời** trước khi đặt → đi thẳng theo tuyến → đọc "Cách Mặt Trời (ARCore)" ở bảng GPS và so thước | Sai lệch ≤ 5% hoặc ≤ 0,5 m; tới gần hành tinh thì bảng thông tin tự mở | MVP05 | `DistanceTrackerTests`, `GeoMathTests` | Chưa test |
| T08 | Thiếu sáng / che camera | Che camera 5 s, vào chỗ tối | Hiện cảnh báo tracking, bỏ che thì hệ vẫn đúng chỗ | MVP06 | – | Chưa test |
| T09 | Bật / tắt GPS, từ chối quyền vị trí | Đặt Mặt Trời → từ chối vị trí; thử lại và cấp quyền; tạo cảnh báo nếu có thể → tắt Location → bật lại + "Thử lại" | App không treo; hành tinh không bị dịch; khi mất fix không giữ tọa độ/cảnh báo drift cũ; khi bật lại nhận fix mới | MVP05 | `RuntimeStateRegressionTests`, `ArPlacementSceneTests.LocationService_DoesNotRequestOnStart` | Chưa test |
| T10 | Dùng liên tục + hoàn thành học tập | Dùng ≥ 15 phút, đặt lại ≥ 5 lần, hoàn thành quiz, đọc/trả lời phần phản tư rồi chọn “LÀM LẠI TỪ ĐẦU” | Không crash, không giật nặng, máy không quá nóng; có điểm + hai câu phản tư về tỉ lệ; quiz trở về câu 1 và điểm 0 | MVP06 | `QuizDataTests.Quiz_AfterLastQuestion_RestartsFromBeginning` | Chưa test |

## 2. Kết quả kiểm thử tự động (EditMode)

File test: `Assets/Editor/Tests/SolarSystemEditModeTests.cs`. Lệnh chạy (đóng Unity Editor trước):

```powershell
& "K:\Unity\Editors\6000.6.0f1\Editor\Unity.exe" -batchmode -nographics `
  -projectPath "K:\AR\Solar-System-AR" -runTests -testPlatform EditMode `
  -testResults "$env:TEMP\solar-system-ar-editmode.xml" `
  -logFile "$env:TEMP\solar-system-ar-editmode.log"
```

**Lần chạy 18/12/2026 (Unity 6000.6.0f1, batchmode): 40/40 test đạt, 0 lỗi, 0 bỏ qua.**

**Lần chạy 20/12/2026 sau cải thiện nhận diện plane: 42/42 test đạt, 0 lỗi, 0 bỏ qua.**

**Lần chạy 22/12/2026 sau hoàn thiện topic, quiz/phản tư, scale 5,5 m và ARKit: 44/44 test đạt, 0 lỗi, 0 bỏ qua.**

| Nhóm test | Kiểm tra | Kết quả |
|---|---|---|
| ScaleCalculatorTests | AU → m, nhân tuyến tính 0,5 / 2 m/AU, chặn đầu vào sai, vị trí nằm ngang | Đạt |
| PlanetDataAndScaleTests | 9 thiên thể đúng AU + thứ tự, 1 m/AU, kích thước giữ thứ tự, Mặt Trời + Sao Thủy không chạm | Đạt |
| GeoMathTests | Haversine 0,001° vĩ ≈ 111,19 m, kinh độ co theo vĩ độ, ngưỡng drift | Đạt |
| DistanceTrackerTests | Bán kính "đã tới", không chồng vùng, chọn đúng hành tinh dưới camera, so drift | Đạt |
| SafeAreaTests | Ánh xạ anchor vào vùng an toàn | Đạt |
| QuizDataTests | 5–8 câu, đáp án hợp lệ, có giải thích; hoàn thành có phản tư và làm lại từ câu 1/điểm 0 | Đạt |
| ArPlacementSceneTests | Scene AR là scene build đầu tiên, `DistanceTracker` + nút "DẪN ĐƯỜNG" + `SafeAreaFitter` được gán, không xin vị trí khi khởi động | Đạt |
| RuntimeStateRegressionTests | GPS fix chỉ hợp lệ khi service đang chạy; camera ưu tiên đúng target FPS | Đạt |
| PlaneDetectionGuidanceTests | Chỉ chấp nhận bề mặt ngang hướng lên; hướng dẫn quét chuyển theo thời gian từ chuyển động/khoảng cách sang ánh sáng/hoa văn | Đạt |
| PlatformConfigurationTests | iOS có ARKit loader, bundle ID và purpose string cho Camera/Location; tên app đúng topic | Đạt |

## 3. Hồi quy RC trên thiết bị (W6-D1)

Mỗi lượt chạy lại T01–T10. Ghi `P` (đạt) / `F` (lỗi, kèm ID bug) / `–` (không chạy).

| Lượt | Ngày | Máy | APK | T01 | T02 | T03 | T04 | T05 | T06 | T07 | T08 | T09 | T10 | Ghi chú |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | | | v1.0.0-rc.1 (10) | | | | | | | | | | | |
| 2 | | | v1.0.0-rc.1 (10) | | | | | | | | | | | |
| 3 | | | v1.0.0-rc.1 (10) | | | | | | | | | | | |
