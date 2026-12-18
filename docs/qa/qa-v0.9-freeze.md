# Biên bản QA đóng băng beta / RC (W6-D3)

Phụ trách: Lê Anh Đức · Cập nhật kỹ thuật: 18/12/2026 · Hạn đóng băng: chờ test thiết bị và chữ ký.

## 1. Phạm vi hiện tại

- Beta đã gắn tag local `v0.9-beta`; RC hiện tại là `v1.0.0-rc.1`, code `10`, package `com.solarsystemar.app`.
- APK RC: `Builds/Android/Solar-System-AR-v1.0.0-rc.1.apk`.
- Thay đổi RC: xem `docs/release-notes-v1.0.0-rc.1.md`.
- Tính năng giữ / bỏ: xem `docs/qa/optional-features-evaluation.md`.

## 2. Điều kiện đóng băng

| Điều kiện | Trạng thái |
|---|---|
| Biên dịch không lỗi, scene release là scene build đầu tiên | Đạt (18/12) |
| EditMode test đều đạt | Đạt 40/40 (18/12) |
| Build APK RC thành công | Đạt (18/12), metadata/package/ARM64 đã kiểm tra |
| Không còn lỗi S1 mở | Đạt theo rà soát (bug list không có S1) – **cần xác nhận lại sau test máy** |
| T01–T10 chạy ít nhất 1 lượt trên máy thật | **Chưa** |
| Đo ngoài trời (T04, T07) | **Chưa** |
| Release keystore cho final | **Chưa** – RC hiện ký bằng Android Debug certificate |
| Sau 18/12 chỉ sửa lỗi, không thêm tính năng | Cam kết của nhóm |

## 3. Giới hạn kỹ thuật đã biết (ghi vào báo cáo)

1. **Kích thước không cùng tỉ lệ với khoảng cách; chế độ "Trong phòng" (v0.9.1) còn nén cả khoảng cách theo √AU** – chỉ chế độ "Ngoài trời" đúng tỉ lệ khoảng cách. Khoảng cách đúng 1 m/AU; kích thước dùng thang khám phá (Trái Đất 8 cm, mũ 0,65, tối thiểu 5 cm) và Mặt Trời thu còn 0,6 m. Ở 1 m/AU, Trái Đất thật chỉ 0,09 mm. App ghi rõ điều này trong bảng thông tin.
2. **ARCore trôi theo quãng đi.** Đi 30 m, sai số tích luỹ có thể vài phần trăm, nhất là trên nền trơn. Ở mode Ngoài trời, hành tinh cách Mặt Trời ≥ 4 m có anchor riêng để giảm lệch, nhưng không loại bỏ hoàn toàn.
3. **GPS chỉ để đối chiếu.** Sai số GPS điện thoại thường 3–10 m, lớn hơn khoảng cách giữa 4 hành tinh trong (≤ 1,5 m), nên GPS không dùng để đặt hay dịch hành tinh. App chỉ cảnh báo khi ARCore và GPS lệch nhau quá max(8 m, 2 × sai số).
4. **Cần tuyến thẳng ≥ 32 m**, bằng phẳng, đủ sáng, mặt đất có vân. Trong nhà chỉ xem được tới Sao Mộc / Sao Thổ.
5. **Chỉ Android có ARCore**, đồ hoạ OpenGLES3; chưa build iOS.
6. **Không có Geospatial / VPS**: hệ không "nhớ" vị trí giữa các lần mở app; mỗi lần mở phải đặt lại Mặt Trời.
7. **Phát hiện "đã tới"** dùng khoảng cách ngang trong toạ độ AR với bán kính 0,15–0,6 m; người đi lệch tuyến > 0,6 m sẽ không tự mở bảng (vẫn chạm được).
8. **Font LegacyRuntime** của Unity UI có thể thiếu một số ký tự đặc biệt (B09).

## 4. Kết quả build / test tự động

| Bước | Lệnh / log | Kết quả |
|---|---|---|
| EditMode test | `-runTests -testPlatform EditMode` | Đạt 40/40 (18/12) |
| Build APK RC | `ARPlacementSceneSetup.BuildAndroidReleaseCandidate` | Đạt; `Solar-System-AR-v1.0.0-rc.1.apk`, 47.445.703 byte – chưa cài trên máy |
| Kiểm tra APK | `aapt dump badging` + `apksigner verify` | Đúng package/versionCode/ARM64; chữ ký Debug, chưa phải final key |

## 5. Ký nghiệm thu

| Vai trò | Người | Ngày | Ý kiến |
|---|---|---|---|
| QA | Lê Anh Đức | | |
| AR / tích hợp | Chử Văn Lộc | | |
| Nội dung / UI | Trần Huy Hoàng | | |
