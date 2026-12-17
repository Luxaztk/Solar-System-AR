# Solar System AR – Beta v0.9.1 (17/12/2026)

APK: `Builds/Android/Solar-System-AR-v0.9.1.apk` · version `0.9.1` · code `9`. Sửa theo phản hồi khi thử v0.9 trên điện thoại. Chi tiết trong `docs/scale-quality-tracking-v0.9.1.md`.

- **Hai chế độ tỉ lệ** (nút CHẾ ĐỘ trên menu):
  - *Trong phòng*: mặc định, khoảng cách nén √AU, cả hệ ~2,7 m, chuẩn bị cho quỹ đạo quay.
  - *Ngoài trời*: đúng tỉ lệ 1 m = 1 AU.
- **Nét hơn**: texture 2K ASTC 4×4, render scale 1,0, MSAA 4×, lưới cầu 96×48, nhãn 3D nét gấp đôi.
- **Nhiều thông tin hơn**: thêm nhiệt độ, trọng lực và "Bạn có biết?" cho 9 thiên thể.
- **Tracking**:
  - chạy 60 fps, chọn camera ARCore 60 fps nếu có;
  - che khuất theo độ sâu;
  - chỉ dò mặt phẳng ngang;
  - thông báo định vị lại rõ hơn.
- EditMode test: 38/38 đạt. APK 47,4 MB (v0.9 là 33,3 MB; phần tăng chủ yếu do texture 2K).

---

# Solar System AR – Beta v0.9 (đóng băng tính năng 18/12/2026)

APK: `Builds/Android/Solar-System-AR-v0.9.apk` · version `0.9.0` · code `8` · package `com.solarsystemar.app`
Menu Unity: **Solar System AR → Build Android Beta v0.9**

## Mới

- **Khoảng cách theo ARCore (MVP05)** – `DistanceTracker` tính khoảng cách người dùng ↔ Mặt Trời và thiên thể gần nhất trong toạ độ AR; hiển thị ở bảng GPS.
- **Tự khám phá khi đi tới** – đứng sát một hành tinh (bán kính 0,15–0,6 m tuỳ khoảng cách giữa các hành tinh) thì bảng thông tin tự mở và tiến độ khám phá tăng. Mỗi hành tinh chỉ tự mở một lần cho mỗi lần đặt.
- **Đối chiếu GPS – ARCore** – sau khi đi ≥ 15 m, nếu hai quãng đường lệch quá max(8 m, 2 × sai số GPS) thì HUD cảnh báo hệ có thể đã trôi và gợi ý ĐẶT LẠI. GPS không bao giờ dịch hành tinh.
- **Nút DẪN ĐƯỜNG** trong bảng thông tin (chế độ AR) – chọn hành tinh đang xem làm mục tiêu của mũi tên điều hướng.
- **Vùng an toàn màn hình** – `SafeAreaFitter` cho HUD, bảng thông tin, quiz (máy có tai thỏ / lỗ camera).
- **Hướng dẫn an toàn** trên màn hướng dẫn; bước 2–3 giải thích 1 m = 1 AU, mũi tên và cách khám phá.
- **Quiz 8 câu** (thêm 3 câu: khoảng cách Sao Hải Vương trong mô hình, ngày Sao Kim, thời gian ánh sáng tới Trái Đất).
- **EditMode test** (`Assets/Editor/Tests/SolarSystemEditModeTests.cs`) cho scale, dữ liệu AU, GeoMath, DistanceTracker, quiz và cấu hình scene AR.

## Sửa lỗi

- Không còn xin quyền vị trí ngay khi mở app; trên Android xin `ACCESS_FINE_LOCATION` tường minh, có thông báo khi bị từ chối / "không hỏi lại" (B02, B03).
- Mũi tên quay về chế độ tự chọn sau khi mục tiêu chọn tay đã được khám phá (B05).
- Bảng thông tin mở tự động vẫn vuốt xoay được (B06).
- Ảnh preview HUD AR không còn bị xám trơn (B01).

## Giới hạn đã biết

Xem `docs/qa/qa-v0.9-freeze.md` mục 3.

## Chưa kiểm chứng trên thiết bị

Toàn bộ T01–T10 với v0.9 chưa chạy trên máy thật. Kết quả ghi vào `docs/qa/test-cases-T01-T10.md`.

## Gắn tag (sau khi nhóm đồng ý đóng băng)

```powershell
git tag -a v0.9-beta -m "Beta v0.9 - feature freeze 18/12/2026"
git push origin v0.9-beta
```
