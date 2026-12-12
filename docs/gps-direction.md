# Định hướng phần định vị (GPS, ARCore, Geospatial)

Cập nhật: 11/12/2026. Liên quan tới các nhiệm vụ W3-D2, W4-D2, W5-D1 (Đức) và W4-L1 (Lộc).

## Kết luận ngắn

1. **Không dùng GPS để đặt hay dịch chuyển hành tinh.** GPS điện thoại sai số 3–10 m, trong khi 4 hành tinh trong cùng nằm trong bán kính 1,5 m quanh Mặt Trời (ở 1 m/AU).
2. **Khoảng cách người dùng ↔ thiên thể tính bằng tư thế camera ARCore** so với anchor Mặt Trời. Sai số chỉ cỡ cm–dm trên quãng 30 m nếu tracking tốt.
3. **GPS chỉ làm 3 việc:**
   - chẩn đoán (bảng GPS đã có);
   - phát hiện tracking bị trôi khi đi xa;
   - ghi số liệu kiểm thử ngoài trời.
4. **Geospatial API chỉ đánh giá thử (spike).** Chỉ tích hợp nếu sân trường có VPS **và** nhóm muốn thang lớn hơn 30 m.

## Vì sao

| Nguồn vị trí | Sai số điển hình | Phù hợp cho |
|---|---|---|
| ARCore world tracking (camera pose) | cm–dm trong vài chục mét; trôi ~1–2% quãng đường | Đặt hệ hành tinh, đo khoảng cách người dùng, MVP |
| GPS (`Input.location`) | 3–10 m, kém hơn gần nhà cao tầng | Chẩn đoán, kiểm tra trôi, log kiểm thử |
| ARCore Geospatial (VPS) | ~1–5 m, hướng ~2–5° (nếu khu vực có VPS) | Neo hệ hành tinh vào toạ độ thật ở thang > 50 m |

Thang hiện tại là 1 m/AU, nên Sao Hải Vương cách 30 m, nằm trọn trong vùng ARCore làm tốt.

## Việc cần làm (theo thứ tự)

### 1. `DistanceTracker` dùng ARCore (W3-D2 / W5-D1, Đức)
- Mỗi frame: `d = Vector3.Distance(camera.position, planet.position)` cho từng thiên thể trong `SolarSystemManager.Bodies`.
- HUD hiển thị "Còn X m tới Sao Hỏa". Hành tinh kế tiếp được tính theo thứ tự AU, chưa khám phá.
- Khi `d` nhỏ hơn 1,5 m: tự gọi `DiscoveryProgressController.MarkDiscovered` (khám phá bằng cách **đi tới**, không chỉ chạm).
- Lấy số liệu từ `PlanetData` và `SolarSystemScale`; không tự gõ AU.

### 2. Giảm trôi khi đi xa (W4-L1, Lộc)
- Hiện cả 8 hành tinh đều gắn vào **một** anchor Mặt Trời, nên sai lệch góc nhỏ ở gốc thành lệch lớn ở 30 m.
- Đề xuất: trong `SolarSystemManager`, tạo **anchor riêng** cho từng hành tinh từ 5 AU trở ra (Sao Mộc → Sao Hải Vương) bằng `ARAnchorManager.TryAddAnchorAsync(pose)` tại vị trí tính từ `ScaleCalculator`.
- Khi tracking về `Limited`/`None`: hiện thông báo "Giữ máy ổn định, quét lại xung quanh" trên dòng trạng thái (`ARStatusView`).

### 3. GPS làm "lưới an toàn" (W5-D1, Đức)
- Lưu toạ độ GPS lúc đặt Mặt Trời.
- Khi người dùng đã đi hơn 15 m theo ARCore: so quãng đường ARCore với quãng đường GPS (haversine). Nếu lệch hơn `max(8 m, 2 × horizontalAccuracy)` thì cảnh báo nhẹ và gợi ý "Đặt lại".
- **Không** tự sửa vị trí hành tinh theo GPS.

### 4. Quyền vị trí và Input System (Đức, cần kiểm tra trên máy)
- Project đặt `activeInputHandler: 1` (chỉ dùng Input System mới), nhưng `LocationServiceController` dùng `Input.location` kiểu cũ. **Phải xác nhận trên Android thật** là `Input.location` vẫn chạy. Nếu không chạy, chuyển project sang chế độ *Both* hoặc dùng Android LocationManager qua plugin.
- Gọi `Permission.RequestUserPermission(Permission.FineLocation)` một cách tường minh trước `Input.location.Start`.
- Chỉ xin quyền khi người dùng mở bảng GPS hoặc vào chế độ ngoài trời, không xin ngay lúc mở app. Muốn vậy, đặt `m_RequestOnStart = false` sau khi đã thử xong trên máy.

### 5. Đánh giá Geospatial (W4-D2, Đức, khoảng 1 buổi)
- Dùng `AREarthManager.CheckVpsAvailabilityAsync(lat, lon)` tại sân trường để kiểm tra có VPS không.
- Có VPS, và nhóm muốn thang 3–10 m/AU (90–300 m): làm thử Geospatial anchor cho Mặt Trời. Cần API key Google Cloud và bật ARCore API.
- Không có VPS hoặc không đủ thời gian: **giữ 1 m/AU, chỉ dùng ARCore**, và ghi quyết định này vào "Tài liệu & quyết định" trên Notion.

## Kiểm thử ngoài trời (W4-D1)

1. Đo bằng thước dây một đoạn thẳng 31 m. Đánh dấu vị trí 8 hành tinh theo bảng AU × 1 m.
2. Đặt Mặt Trời tại mốc 0, nhìn dọc theo thước. Đi tới từng mốc và ghi:
   - khoảng cách app báo;
   - độ lệch giữa hành tinh AR và mốc thật;
   - `horizontalAccuracy` của GPS.
3. Lặp lại 3 lần, trong đó có 1 lần đi nhanh và 1 lần ở chỗ nhiều bóng râm. Ghi kết quả vào Outdoor Test Report.
