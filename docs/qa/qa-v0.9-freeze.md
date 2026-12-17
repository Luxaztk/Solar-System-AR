# Biên bản QA đóng băng beta v0.9 (W6-D3)

Phụ trách: Lê Anh Đức · Soạn: 16/12/2026 · Hạn đóng băng: 18/12/2026.

## 1. Phạm vi bản v0.9

- APK: `Builds/Android/Solar-System-AR-v0.9.apk`, version `0.9.0`, code `8`, package `com.solarsystemar.app`.
- Thay đổi so với v0.4: xem `docs/release-notes-v0.9.md`.
- Tính năng giữ / bỏ: xem `docs/qa/optional-features-evaluation.md`.

## 2. Điều kiện đóng băng

| Điều kiện | Trạng thái |
|---|---|
| Biên dịch không lỗi, sinh lại scene bằng `SolarBuildAll` | Đạt (16/12) |
| EditMode test đều đạt | Đạt 26/26 (16/12) |
| Build APK thành công | Đạt (16/12) |
| Không còn lỗi S1 mở | Đạt theo rà soát (bug list không có S1) – **cần xác nhận lại sau test máy** |
| T01–T10 chạy ít nhất 1 lượt trên máy thật | **Chưa** |
| Đo ngoài trời (T04, T07) | **Chưa** |
| Sau 18/12 chỉ sửa lỗi, không thêm tính năng | Cam kết của nhóm |

## 3. Giới hạn kỹ thuật đã biết (ghi vào báo cáo)

1. **Kích thước không cùng tỉ lệ với khoảng cách; chế độ "Trong phòng" (v0.9.1) còn nén cả khoảng cách theo √AU** – chỉ chế độ "Ngoài trời" đúng tỉ lệ khoảng cách. Khoảng cách đúng 1 m/AU; kích thước dùng thang khám phá (Trái Đất 8 cm, mũ 0,65, tối thiểu 5 cm) và Mặt Trời thu còn 0,6 m. Ở 1 m/AU, Trái Đất thật chỉ 0,09 mm. App ghi rõ điều này trong bảng thông tin.
2. **ARCore trôi theo quãng đi.** Đi 30 m, sai số tích luỹ có thể vài phần trăm, nhất là trên nền trơn. Hành tinh ≥ 5 AU có anchor riêng để giảm lệch, nhưng không loại bỏ hoàn toàn.
3. **GPS chỉ để đối chiếu.** Sai số GPS điện thoại thường 3–10 m, lớn hơn khoảng cách giữa 4 hành tinh trong (≤ 1,5 m), nên GPS không dùng để đặt hay dịch hành tinh. App chỉ cảnh báo khi ARCore và GPS lệch nhau quá max(8 m, 2 × sai số).
4. **Cần tuyến thẳng ≥ 32 m**, bằng phẳng, đủ sáng, mặt đất có vân. Trong nhà chỉ xem được tới Sao Mộc / Sao Thổ.
5. **Chỉ Android có ARCore**, đồ hoạ OpenGLES3; chưa build iOS.
6. **Không có Geospatial / VPS**: hệ không "nhớ" vị trí giữa các lần mở app; mỗi lần mở phải đặt lại Mặt Trời.
7. **Phát hiện "đã tới"** dùng khoảng cách ngang trong toạ độ AR với bán kính 0,15–0,6 m; người đi lệch tuyến > 0,6 m sẽ không tự mở bảng (vẫn chạm được).
8. **Font LegacyRuntime** của Unity UI có thể thiếu một số ký tự đặc biệt (B09).

## 4. Kết quả build / test tự động

| Bước | Lệnh / log | Kết quả |
|---|---|---|
| Sinh lại scene + prefab | `SolarBuildAll.Run` | Đạt (16/12, không lỗi biên dịch) |
| EditMode test | `-runTests -testPlatform EditMode` | Đạt 26/26 (16/12) |
| Build APK v0.9 | `ARPlacementSceneSetup.BuildAndroidTestApk` | Đạt (16/12, `Solar-System-AR-v0.9.apk`, 33,3 MB) – chưa cài trên máy |

## 5. Ký nghiệm thu

| Vai trò | Người | Ngày | Ý kiến |
|---|---|---|---|
| QA | Lê Anh Đức | | |
| AR / tích hợp | Chử Văn Lộc | | |
| Nội dung / UI | Trần Huy Hoàng | | |
