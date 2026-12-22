# BÁO CÁO TOÀN VĂN DỰ ÁN MÔN HỌC

---

<!-- ===================================================================== -->
<!-- TRANG 1: TRANG BÌA & THÔNG TIN CHUNG (MỤC 1, 2, 3, 7)                 -->
<!-- ===================================================================== -->

## THÔNG TIN ĐỊNH DANH DỰ ÁN (TRANG 1 / 3)

| STT | Hạng mục bắt buộc | Thông tin chi tiết |
|---|---|---|
| **(1)** | **Mã / Số thứ tự dự án** | `[Điền mã / STT dự án theo danh sách lớp]` |
| **(2)** | **Tên dự án** | **Solar System AR — Ứng dụng Thực tế Tăng cường (AR) Khám phá Hệ Mặt Trời theo Tỉ lệ** |
| **(3)** | **Họ tên & MSSV thành viên (lúc nhận bài)** | 1. **Chử Văn Lộc** — MSSV: `[Điền MSSV]` *(Nhóm trưởng · AR Core & Tích hợp hệ thống)*<br>2. **Trần Huy Hoàng** — MSSV: `[Điền MSSV]` *(Thiết kế UI/UX, Mô hình 3D & Nội dung khoa học)*<br>3. **Lê Anh Đức** — MSSV: `[Điền MSSV]` *(Tỉ lệ thiên văn, GPS/Khoảng cách & Kiểm thử QA)* |
| **(5)** | **Số báo cáo tiến độ đã nộp** | `[Điền số báo cáo đã nộp, ví dụ: 6/6 báo cáo tiến độ tuần]` *(Thực hiện xuyên suốt 8 tuần: 06/11/2026 – 24/12/2026)* |
| **(6)** | **Mức độ (%) đáp ứng yêu cầu kỹ thuật đề bài** | **95% tổng thể** *(100% chức năng cốt lõi MVP01–06 + toàn bộ tính năng mở rộng đã cài đặt, biên dịch không lỗi, 40/40 kiểm thử tự động đạt và chạy thực tế trên Android; còn hoàn thiện biên bản đo ngoài trời dài 32 m và khóa ký phát hành Final Keystore)* |
| **(7)** | **Địa chỉ GitHub chia sẻ công cộng (sẵn sàng chạy)** | **https://github.com/Luxaztk/Solar-System-AR** *(Nhánh chính: `main`, chế độ Public, đầy đủ cấu trúc dự án Unity `6000.6.0f1`, tài liệu, bộ kiểm thử tự động và kịch bản build APK)* |

- **Ngày nộp bản in & bảo vệ:** `24/12/2026`
- **Nền tảng mục tiêu:** Android (ARM64, hỗ trợ Google ARCore, đồ họa OpenGLES3)
- **Phiên bản phần mềm báo cáo:** `v0.9.1` (tích hợp mở rộng Mặt bàn 1 m, Trong phòng 5,5 m, Quỹ đạo chậm, Trục/Hướng quay, Mặt cắt 9 thiên thể, Vành đai tiểu hành tinh & 9 vệ tinh tiêu biểu) và mốc `v1.0.0-rc.1` (Release Candidate).

---

<!-- ===================================================================== -->
<!-- TRANG 2: BẢNG PHÂN CÔNG NHIỆM VỤ & MỨC ĐỘ HOÀN THÀNH (MỤC 4)          -->
<!-- ===================================================================== -->

## (4) BẢNG PHÂN CÔNG NHIỆM VỤ VÀ MỨC ĐỘ HOÀN THÀNH TỪNG THÀNH VIÊN (TRANG 2 / 3)

### 4.1. Tổng hợp phân công và tỷ lệ hoàn thành theo thành viên

| Thành viên | Vai trò chính | Nhiệm vụ đảm nhận xuyên suốt 8 tuần | Mức độ hoàn thành | Minh chứng chính trên GitHub |
|---|---|---|---:|---|
| **Chử Văn Lộc** | Nhóm trưởng · Lập trình AR & Tích hợp hệ thống | - Khởi tạo dự án Unity 6.6 URP, cấu hình Android ARM64/OpenGLES3, AR Foundation & ARCore 6.7.1.<br>- Xây dựng cơ chế nhận diện mặt phẳng ngang, raycast, đặt Mặt Trời & reset; nâng lưới mặt phẳng `1 cm` chống chìm sàn và nâng hệ hành tinh theo chế độ (`20 cm` / `1 m`).<br>- Ổn định anchor riêng cho hành tinh xa (`>= 4 m`), giám sát vòng đời AR & cảnh báo tracking kém.<br>- Xây dựng mũi tên điều hướng 3D/HUD, cơ chế tự quay chuẩn thiên văn + xoay tay 360°, chuyển động quỹ đạo chậm, trục/hướng quay, mặt cắt 9 thiên thể, vành đai tiểu hành tinh (300 đá / 1 draw call) và hệ 9 vệ tinh tiêu biểu (Mặt Trăng).<br>- Dựng pipeline biên dịch tự động, đóng gói các bản APK (`v0.1` → `v0.9.1`, `v1.0.0-rc.1`), viết tài liệu kiến trúc kỹ thuật. | **98%** | Commit lịch sử nhánh `main`, `docs/technical-architecture.md`, `docs/release-notes-*.md`, các bản APK cài đặt thành công trên thiết bị `3c6e9baa`. |
| **Trần Huy Hoàng** | Thiết kế UI/UX, Mô hình 3D & Nội dung khoa học | - Phân tích yêu cầu, luồng người dùng (User Flow) và wireframe giao diện.<br>- Chuẩn hóa bộ dữ liệu khoa học 9 thiên thể theo NASA NSSDC (AU 3 chữ số, bán kính, chu kỳ quỹ đạo/tự quay, độ nghiêng trục, nhiệt độ, trọng lực, số vệ tinh, sự thật thú vị) và 8 câu hỏi Đố vui tiếng Việt.<br>- Xây dựng hệ thống 9 prefab thiên thể đúng cấu trúc `Root → Tilt → Body` + vành đai Sao Thổ riêng, texture 2K (Solar System Scope, CC BY 4.0).<br>- Xây dựng bộ giao diện Canvas thống nhất (bỏ hoàn toàn giao diện tạm), hỗ trợ Safe Area trên màn hình tai thỏ & máy tính bảng, bảng thông tin thiên thể, tiến độ khám phá, màn hình hướng dẫn an toàn & đánh giá usability. | **96%** | `docs/hoang/*`, 13 ảnh chụp kiểm chứng UI đa tỉ lệ (`docs/hoang/screenshots/ui-1..13`), scene demo nghiệm thu giao diện & bộ dữ liệu thiên thể. |
| **Lê Anh Đức** | Tỉ lệ thiên văn, GPS/Khoảng cách & Kiểm thử QA | - Xây dựng mô-đun quy đổi tỉ lệ thiên văn (tuyến tính 1 m/AU, nén căn bậc hai) và scene kiểm chứng tự động 24/24 phép đối chiếu.<br>- Xây dựng dịch vụ đọc vị trí GPS, mô-đun theo dõi khoảng cách ARCore (`DistanceTracker`), tự mở khóa khám phá khi đi tới gần và cảnh báo sai lệch ARCore ↔ GPS.<br>- Lập kế hoạch kiểm thử thiết bị, bộ 10 kịch bản kiểm thử (`T01–T10`), danh sách lỗi (`B01–B09`), ma trận nghiệm thu `MVP01–06` và biên bản đóng băng QA. | **90%** | `docs/scale-test-report.md`, `docs/gps-direction.md`, `docs/qa/*` (kế hoạch test, bug list, ma trận MVP, biên bản đóng băng QA); còn hoàn tất ghi số liệu tuyến ngoài trời dài 32 m. |

### 4.2. Tổng hợp mức độ (%) đáp ứng các yêu cầu kỹ thuật đề bài (Mục 6 chi tiết)

| Nhóm yêu cầu | Mô tả yêu cầu kỹ thuật cốt lõi | Trạng thái triển khai | Tỷ lệ đáp ứng |
|---|---|---|---:|
| **MVP01** | Mở camera sau, khởi tạo ARCore ổn định, nhận diện và hiển thị mặt phẳng ngang | Đã hoàn thiện, bổ sung nâng lưới `1 cm` tránh bị sàn gạch đè | **100%** |
| **MVP02** | Đặt Mặt Trời bằng chạm lên mặt phẳng, gắn ARAnchor, chọn hướng, nút Đặt lại không trùng lặp | Đã hoàn thiện, xử lý triệt để race condition khi đặt lại | **100%** |
| **MVP03** | Sinh đủ 8 hành tinh đúng thứ tự và tỉ lệ khoảng cách; hỗ trợ chế độ thu gọn & ngoài trời | Đã hoàn thiện cả 3 chế độ (Mặt bàn `1 m`, Trong phòng `5,5 m`, Ngoài trời `30 m`) + anchor riêng `>= 4 m` | **100%** |
| **MVP04** | Bộ 9 mô hình thiên thể texture thật, nhãn 3D, chạm mở đúng bảng thông tin khoa học | Đã hoàn thiện, bổ sung vùng chạm tối thiểu `28 dp`, chặn chạm xuyên UI & tách biệt chạm/vuốt | **100%** |
| **MVP05** | Đo khoảng cách người dùng tới thiên thể bằng ARCore; đọc GPS và cảnh báo sai lệch | Đã hoàn thiện mô-đun & kiểm thử tự động; cần bổ sung đo lặp ngoài trời trên tuyến 32 m | **85%** |
| **MVP06** | Màn hình hướng dẫn, cảnh báo mất tracking, quản lý vòng đời app, đóng gói APK cài đặt được | Đã hoàn thiện, biên dịch 0 lỗi, 40/40 EditMode tests đạt, cài đặt và chạy thực tế trên Android | **95%** |
| **Mở rộng** | Mũi tên điều hướng, tiến độ khám phá, Đố vui, quỹ đạo quay, trục/hướng quay, mặt cắt 9 thiên thể, vành đai tiểu hành tinh, Mặt Trăng & 8 vệ tinh | Đã hoàn thiện toàn bộ và tích hợp vào bản APK cài đặt trên thiết bị thật | **100%** |
| **TỔNG CỘNG** | **Đánh giá mức độ đáp ứng yêu cầu kỹ thuật toàn dự án** | **Đạt đầy đủ mục tiêu sản phẩm, sẵn sàng demo & bảo vệ** | **95%** |

---

<!-- ===================================================================== -->
<!-- TRANG 3: MỤC LỤC & DANH MỤC HÌNH ẢNH / BẢNG BIỂU                      -->
<!-- ===================================================================== -->

## MỤC LỤC (TRANG 3 / 3)

1. **Chương 1. Tổng quan dự án và Phân tích yêu cầu**
   - 1.1. Đặt vấn đề và mục tiêu giáo dục
   - 1.2. Đối tượng sử dụng và bối cảnh triển khai
   - 1.3. Phạm vi chức năng (MVP và các tính năng mở rộng)
   - 1.4. Luồng tương tác người dùng (User Flow)
2. **Chương 2. Cơ sở khoa học thiên văn và Thiết kế mô hình tỉ lệ**
   - 2.1. Nguồn dữ liệu chuẩn hóa 9 thiên thể (NASA NSSDC)
   - 2.2. Bài toán mâu thuẫn tỉ lệ trong trực quan hóa Hệ Mặt Trời
   - 2.3. Thiết kế 3 chế độ tỉ lệ: Mặt bàn, Trong phòng (5,5 m) và Ngoài trời (30 m)
   - 2.4. Cơ sở khoa học của cơ chế tự quay, quỹ đạo, vành đai tiểu hành tinh, vệ tinh và mặt cắt lớp
3. **Chương 3. Kiến trúc hệ thống và Giải pháp kỹ thuật**
   - 3.1. Công nghệ và môi trường phát triển
   - 3.2. Kiến trúc mô-đun tổng thể và luồng xử lý thời gian thực
   - 3.3. Giải pháp ổn định không gian AR (Plane `1 cm`, Độ cao `1 m`, Anchor riêng, Depth Occlusion)
   - 3.4. Kiến trúc định vị lai ARCore và GPS
   - 3.5. Tối ưu đồ họa trên di động Android (OpenGLES3, 1-Draw-Call Asteroid Belt, Procedural Cutaway)
4. **Chương 4. Thiết kế giao diện (UI/UX) và Nội dung giáo dục**
   - 4.1. Hệ thống thiết kế Canvas thống nhất và hỗ trợ Safe Area
   - 4.2. Cơ chế tương tác chạm chính xác và vuốt xoay tay 360°
   - 4.3. Bảng thông tin khoa học, chế độ Mặt cắt lớp và Đố vui tiếng Việt
5. **Chương 5. Quá trình phát triển và Bằng chứng soạn, dịch, chạy chương trình**
   - 5.1. Tiến độ thực hiện theo 8 tuần và lịch sử phiên bản
   - 5.2. Bằng chứng biên dịch, kiểm thử tự động (40/40 EditMode tests) và đóng gói APK
   - 5.3. Bằng chứng giao diện đa tỉ lệ màn hình và chạy thực tế trên thiết bị Android
6. **Chương 6. Kiểm thử, Đánh giá kết quả và Giới hạn kỹ thuật**
   - 6.1. Kiểm chứng độ chính xác mô-đun tỉ lệ (24/24 phép đối chiếu)
   - 6.2. Ma trận nghiệm thu MVP01–06 và bộ kịch bản kiểm thử (T01–T10, User Test)
   - 6.3. Tổng hợp các lỗi kỹ thuật đã phát hiện và khắc phục
   - 6.4. Các giới hạn kỹ thuật đã biết và biện pháp kiểm soát
7. **Chương 7. Kết luận và Hướng phát triển**
8. **Tài liệu tham khảo và Bản quyền tài nguyên**

---

<!-- ===================================================================== -->
<!-- CHƯƠNG 1: TỔNG QUAN DỰ ÁN & PHÂN TÍCH YÊU CẦU                         -->
<!-- ===================================================================== -->

# CHƯƠNG 1. TỔNG QUAN DỰ ÁN VÀ PHÂN TÍCH YÊU CẦU

## 1.1. Đặt vấn đề và mục tiêu giáo dục

Trong giảng dạy thiên văn học phổ thông và đại học, sách giáo khoa và các hình minh họa 2D truyền thống thường vẽ Mặt Trời và 8 hành tinh nằm sát cạnh nhau trên một trang giấy. Cách biểu diễn này giúp dễ nhận diện thứ tự hành tinh nhưng lại tạo ra một **ngộ nhận nhận thức phổ biến**: người học khó hình dung khoảng không gian khổng lồ giữa các hành tinh (đặc biệt từ Sao Mộc tới Sao Hải Vương), khó cảm nhận được độ nghiêng trục quay độc đáo của từng thiên thể (như Sao Thiên Vương quay nằm ngang `97,77°` hay Sao Kim tự quay ngược chiều `177,4°`), và không quan sát được đồng thời cấu trúc địa chất bên trong mỗi hành tinh.

Công nghệ **Thực tế Tăng cường (Augmented Reality — AR)** trên điện thoại thông minh mang lại lời giải trực quan cho bài toán này: người học có thể đặt cả Hệ Mặt Trời ngay trong không gian thật — từ trên một chiếc bàn học nhỏ, giữa phòng học rộng, cho tới đi bộ dọc theo sân trường dài hơn 30 mét để cảm nhận khoảng cách thực tế theo đơn vị thiên văn (**AU**).

Mục tiêu chính của dự án **Solar System AR** gồm:
1. **Xây dựng ứng dụng Android AR chạy ổn định trên thiết bị thật** (hỗ trợ Google ARCore), thao tác đơn giản, hoàn toàn bằng tiếng Việt.
2. **Trực quan hóa chính xác các khái niệm thiên văn cốt lõi:** tỉ lệ khoảng cách thật (`1 m/AU`) ở chế độ đi bộ ngoài trời; mô hình quỹ đạo xoay chậm đồng tâm ở chế độ Mặt bàn và Trong phòng; độ nghiêng trục, chiều tự quay thuận/nghịch, vành đai tiểu hành tinh, Mặt Trăng cùng các vệ tinh tiêu biểu.
3. **Tăng cường tính tương tác học tập:** cho phép chạm chọn từng thiên thể (kể cả hành tinh kích thước nhỏ), mở bảng thông số chuẩn hóa theo NASA NSSDC, bật chế độ **Mặt cắt 3D** xem 3–4 lớp cấu trúc lõi, vuốt xoay tay 360°, theo dõi tiến độ khám phá (`X/9`) và củng cố kiến thức qua bộ câu hỏi **Đố vui (Quiz)**.

## 1.2. Đối tượng sử dụng và bối cảnh triển khai

- **Đối tượng người dùng mục tiêu:** Học sinh phổ thông, sinh viên, giáo viên môn Khoa học tự nhiên / Vật lý / Thiên văn học, và người yêu thích khám phá vũ trụ sử dụng điện thoại Android có hỗ trợ ARCore.
- **Ba bối cảnh sử dụng thực tế được thiết kế đồng thời:**
  1. **Trên mặt bàn (Tabletop AR — đường kính ~`0,93 m`):** Người dùng ngồi hoặc đứng quanh bàn học/bàn họp, quét mặt bàn và quan sát trọn vẹn 8 vòng quỹ đạo quay quanh Mặt Trời nổi cách mặt bàn `20 cm`. Đây là chế độ lý tưởng để thuyết trình, học nhóm trong lớp hoặc trải nghiệm tại nhà.
  2. **Trong phòng rộng / sảnh (Room AR — bán kính `5,5 m`):** Đặt trên mặt sàn phẳng, hệ hành tinh nổi cách sàn `1 m` ngang tầm tay để người dùng đứng thẳng đi lại quanh Mặt Trời, quan sát rõ Mặt Trăng, vành đai tiểu hành tinh và các vệ tinh Galilean mà không cần cúi người.
  3. **Ngoài trời đúng tỉ lệ (Outdoor Walk AR — tuyến `30,07 m`):** Đặt tại sân trường hoặc công viên với tuyến thẳng tối thiểu `32 m`, sử dụng tỉ lệ tuyến tính `1 m = 1 AU` để người học tự bước đi từ Mặt Trời qua Trái Đất (`1 m`), Sao Mộc (`5,2 m`) cho tới Sao Hải Vương (`30,07 m`).

## 1.3. Phạm vi chức năng

Toàn bộ phạm vi sản phẩm được phân chia rõ thành **6 nhóm chức năng cốt lõi (MVP01–06)** theo lộ trình môn học và **nhóm tính năng mở rộng giá trị cao**:

| Phân loại | Hạng mục chức năng | Mô tả hành vi hệ thống |
|---|---|---|
| **MVP01** | Khởi tạo camera & nhận diện mặt phẳng | Mở camera sau qua AR Foundation/ARCore, dò mặt phẳng ngang, hiển thị lưới nổi `1 cm` kèm hướng dẫn quét theo thời gian. |
| **MVP02** | Đặt Mặt Trời, Anchor & Đặt lại | Chạm lên mặt phẳng để đặt 1 Mặt Trời duy nhất gắn `ARAnchor`; ẩn lưới mặt phẳng sau khi đặt; nút **Đặt lại** dọn sạch hệ cũ không để lại bản sao trùng. |
| **MVP03** | Khởi tạo hệ 8 hành tinh theo tỉ lệ | Sinh đủ 8 hành tinh từ nguồn dữ liệu chuẩn hóa duy nhất; hỗ trợ chuyển đổi 3 chế độ tỉ lệ; tạo anchor riêng cho hành tinh xa (`>= 4 m`) ở chế độ đi bộ. |
| **MVP04** | Mô hình 3D, nhãn và bảng thông tin | 9 prefab có texture 2K thật, nhãn 3D luôn quay về camera, chạm chọn chính xác bằng hình chiếu màn hình (`>= 28 dp`), hiển thị 8 thông số khoa học và mục *"Bạn có biết?"*. |
| **MVP05** | Theo dõi khoảng cách AR & chẩn đoán GPS | Tính khoảng cách người dùng tới thiên thể bằng tư thế camera ARCore, tự động ghi nhận khám phá khi đi tới gần; đọc GPS làm lưới kiểm tra trôi khi đi xa `> 15 m`. |
| **MVP06** | Hướng dẫn, cảnh báo tracking & đóng gói | Màn hình Menu, Hướng dẫn an toàn 3 bước, giữ màn hình luôn sáng, cảnh báo màu vàng khi tracking kém (`Limited`/`None`), đóng gói APK ARM64/OpenGLES3. |
| **Mở rộng** | Điều hướng, Tự quay, Quỹ đạo, Mặt cắt & Vệ tinh | Mũi tên dẫn đường `ArrowIndicator`, tiến độ khám phá `X/9`, bộ 8 câu Đố vui tiếng Việt, tự quay chuẩn Tây → Đông + chỉnh tốc độ `1×/2×/0.5×/Dừng` + vuốt xoay tay 360°, 8 vòng quỹ đạo + chuyển động quỹ đạo chậm, trục cực Bắc–Nam & mũi tên hướng quay, **Mặt cắt 3D cấu trúc bên trong 9 thiên thể**, **Vành đai tiểu hành tinh** và **Mặt Trăng + 8 vệ tinh tiêu biểu**. |

## 1.4. Luồng tương tác người dùng (User Flow)

Luồng trải nghiệm được thiết kế tối giản số bước chạm để người dùng mới có thể đặt và tương tác với Hệ Mặt Trời trong vòng dưới 30 giây:

```mermaid
flowchart TD
    Start["Mở ứng dụng Solar System AR"] --> Menu["Menu chính: Chọn chế độ (Mặt bàn / Trong phòng / Ngoài trời)"]
    Menu -->|"Xem hướng dẫn"| Tutorial["Hướng dẫn 3 bước & Lưu ý an toàn"]
    Menu -->|"Bắt đầu ngay"| Scan["Camera AR: Quét mặt phẳng ngang (lưới nổi 1 cm)"]
    Tutorial --> Scan
    Scan -->|"Chạm vùng lưới"| Place["Đặt Mặt Trời & Sinh 8 hành tinh + Quỹ đạo + Vành đai + Vệ tinh"]
    Place --> Explore["Khám phá AR: Đi lại, quan sát, dùng Mũi tên dẫn đường / Nút Quay / Nút Trục"]
    Explore -->|"Chạm thiên thể hoặc đi tới gần"| Info["Planet Info Panel: 8 thông số khoa học + Bạn có biết?"]
    Info -->|"Bấm MẶT CẮT"| Cutaway["Bật Mặt cắt 1/8 3D + Bảng chú thích màu 3–4 lớp + Vuốt xoay tay 360°"]
    Cutaway -->|"Bấm THÔNG SỐ / Đóng"| Explore
    Info -->|"Bấm DẪN ĐƯỜNG"| Explore
    Explore -->|"Bấm ĐỐ VUI"| Quiz["Trả lời 8 câu trắc nghiệm + Giải thích khoa học"]
    Quiz --> Explore
    Explore -->|"Bấm GPS"| GPS["Bảng chẩn đoán GPS & đối chiếu sai lệch ARCore"]
    GPS --> Explore
    Explore -->|"Bấm ĐẶT LẠI"| Scan
```

---

<!-- ===================================================================== -->
<!-- CHƯƠNG 2: CƠ SỞ KHOA HỌC THIÊN VĂN & THIẾT KẾ MÔ HÌNH TỈ LỆ           -->
<!-- ===================================================================== -->

# CHƯƠNG 2. CƠ SỞ KHOA HỌC THIÊN VĂN VÀ THIẾT KẾ MÔ HÌNH TỈ LỆ

## 2.1. Nguồn dữ liệu chuẩn hóa 9 thiên thể

Để tránh tình trạng số liệu không nhất quán giữa giao diện, mô hình 3D và câu hỏi đố vui, toàn bộ dự án áp dụng nguyên tắc **một nguồn sự thật duy nhất (Single Source of Truth)**. Số liệu được trích xuất từ **NASA NSSDC Planetary Fact Sheet** và **NASA Science** (làm tròn 3 chữ số thập phân cho bán trục lớn AU; số vệ tinh cập nhật đến năm 2025):

| Thiên thể | Khoảng cách (AU) | Bán kính TB (km) | Chu kỳ quỹ đạo (ngày) | Chu kỳ tự quay (giờ) | Độ nghiêng trục (°) | Nhiệt độ TB (°C) | Trọng lực (m/s²) | Số vệ tinh | Vành đai |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---|
| **Mặt Trời** | `0,000` | `695.700` | — | `609,1` | `7,25°` | `5.500` | `274,0` | `0` | Không |
| **Sao Thủy** | `0,387` | `2.439,7` | `88,0` | `1.407,6` | `0,03°` | `167` | `3,7` | `0` | Không |
| **Sao Kim** | `0,723` | `6.051,8` | `224,7` | `5.832,5` | `177,40°` | `464` | `8,9` | `0` | Không |
| **Trái Đất** | `1,000` | `6.371,0` | `365,3` | `23,9` | `23,44°` | `15` | `9,8` | `1` | Không |
| **Sao Hỏa** | `1,524` | `3.389,5` | `687,0` | `24,6` | `25,19°` | `-65` | `3,7` | `2` | Không |
| **Sao Mộc** | `5,203` | `69.911,0` | `4.332,6` | `9,9` | `3,13°` | `-110` | `23,1` | `95` | Có |
| **Sao Thổ** | `9,537` | `58.232,0` | `10.759,2` | `10,7` | `26,73°` | `-140` | `9,0` | `146` | Có |
| **Sao Thiên Vương** | `19,191` | `25.362,0` | `30.688,5` | `17,2` | `97,77°` | `-195` | `8,7` | `27` | Có |
| **Sao Hải Vương** | `30,069` | `24.622,0` | `60.182,0` | `16,1` | `28,32°` | `-200` | `11,0` | `14` | Có |

## 2.2. Bài toán mâu thuẫn tỉ lệ trong trực quan hóa Hệ Mặt Trời

Một bài toán kinh điển khi mô phỏng Hệ Mặt Trời trong không gian 3D là **không thể giữ đồng thời cùng một tỉ lệ cho cả khoảng cách lẫn kích thước**:
- $1\text{ AU} \approx 149{,}6 \times 10^6\text{ km}$, trong khi đường kính Trái Đất chỉ là $12.742\text{ km}$.
- Nếu áp đúng tỉ lệ `1 m = 1 AU` cho cả đường kính, Trái Đất trong không gian AR chỉ còn **$0,085\text{ mm}$** (nhỏ hơn một hạt bụi, hoàn toàn không thể nhìn thấy bằng mắt thường hay chạm vào trên màn hình điện thoại).
- Tương tự, đường kính Mặt Trời lớn gấp `109 lần` Trái Đất; nếu phóng to hành tinh để dễ nhìn mà giữ nguyên tỉ lệ Mặt Trời thì Mặt Trời sẽ nuốt trọn quỹ đạo Sao Thủy và Sao Kim.

Vì vậy, ứng dụng **tách bạch thang khoảng cách và thang kích thước**, đồng thời **ghi chú minh bạch ngay trong bảng thông tin thiên thể** (hiển thị chính xác đường kính mô hình tính bằng cm, khoảng cách tính bằng m, và tỷ lệ Mặt Trời đã được thu nhỏ) để đảm bảo tính trung thực khoa học trong giáo dục.

## 2.3. Thiết kế 3 chế độ tỉ lệ: Mặt bàn, Trong phòng (5,5 m) và Ngoài trời (30 m)

Để ứng dụng vận hành tốt từ bàn học chật hẹp, phòng hội trường rộng cho đến sân trường ngoài trời, dự án triển khai **3 cấu hình tỉ lệ độc lập** có thể chuyển đổi ngay trên Menu chính:

### Công thức toán học cho từng chế độ

1. **Chế độ 1 — Mặt bàn (Tabletop AR, ~`1 m`):**
   - Khoảng cách nén căn bậc hai: $R_i = 0,085 \times \sqrt{r_i}$ (với $r_i$ tính bằng AU). Sao Hải Vương cách Mặt Trời `0,466 m` (đường kính toàn hệ `~0,93 m`), đặt vừa vặn trên một mặt bàn học.
   - Độ cao nâng phía trên mặt bàn: **`0,20 m`**. Bật chuyển động quỹ đạo chậm (`1,0×`).

2. **Chế độ 2 — Trong phòng (Room AR, bán kính `5,5 m`):**
   - Áp dụng **công thức căn bậc hai chuẩn hóa** ánh xạ dải quỹ đạo từ Sao Thủy đến Sao Hải Vương về đoạn $[0,458\text{ m};\; 5,500\text{ m}]$:
     $$R_i = 0,458 + 5,042 \times \frac{\sqrt{r_i} - \sqrt{r_{\text{Mercury}}}}{\sqrt{r_{\text{Neptune}}} - \sqrt{r_{\text{Mercury}}}}$$
   - Kích thước hành tinh dùng hàm nén căn bậc hai neo theo Sao Thủy (`5,5 cm`):
     $$D_i = 5,5\text{ cm} \times \sqrt{\frac{D_{i,\text{real}}}{D_{\text{Mercury, real}}}}$$
   - Mặt Trời đặt độc lập với đường kính **`55,00 cm`** (bán kính `27,5 cm`, vẫn giữ khe hở an toàn `18,3 cm` tới quỹ đạo Sao Thủy).
   - Độ cao nâng phía trên mặt sàn: **`1,00 m`** (đứng thẳng tương tác thoải mái). Bật chuyển động quỹ đạo rất chậm (`0,6×`) để dễ quan sát và chạm chọn.

3. **Chế độ 3 — Ngoài trời (Outdoor Walk AR, `~30 m`):**
   - Áp dụng **công thức tuyến tính đúng tỉ lệ khoảng cách**: $R_i = 1,0 \times r_i$ (`1 m/AU`).
   - Sao Thủy cách `0,39 m`, Trái Đất `1,00 m`, Sao Mộc `5,20 m`, Sao Hải Vương `30,07 m`.
   - Độ cao nâng trên mặt đất: **`1,00 m`**. Tắt chuyển động quỹ đạo để giữ tuyến đi bộ thẳng ổn định và kích hoạt anchor riêng cho các hành tinh xa từ `>= 4 m`.

### Bảng đối chiếu thông số 3 chế độ tỉ lệ

| Thiên thể | Mặt bàn (~1 m)<br>Đường kính / Quỹ đạo | Trong phòng (5,5 m)<br>Đường kính / Quỹ đạo | Ngoài trời (30 m)<br>Đường kính / Quỹ đạo |
|---|---|---|---|
| **Mặt Trời** | `8,0 cm` / `0,00 m` | `55,0 cm` / `0,000 m` | `60,0 cm` / `0,00 m` |
| **Sao Thủy** | `1,5 cm` / `0,053 m` | `5,50 cm` / `0,458 m` | `5,0 cm` / `0,39 m` |
| **Sao Kim** | `2,1 cm` / `0,072 m` | `8,66 cm` / `0,695 m` | `7,7 cm` / `0,72 m` |
| **Trái Đất** | `2,2 cm` / `0,085 m` | `8,89 cm` / `0,850 m` | `8,0 cm` / `1,00 m` |
| **Sao Hỏa** | `1,7 cm` / `0,105 m` | `6,48 cm` / `1,093 m` | `5,3 cm` / `1,52 m` |
| *Vành đai tiểu hành tinh* | *`0,126 – 0,152 m`* | *`1,35 – 1,67 m`* | *`2,20 – 3,20 m`* |
| **Sao Mộc** | `6,5 cm` / `0,194 m` | `29,44 cm` / `2,178 m` | `37,9 cm` / `5,20 m` |
| **Sao Thổ** | `6,0 cm` / `0,262 m` | `26,88 cm` / `3,015 m` | `33,7 cm` / `9,54 m` |
| **Sao Thiên Vương** | `4,1 cm` / `0,372 m` | `17,73 cm` / `4,356 m` | `19,6 cm` / `19,19 m` |
| **Sao Hải Vương** | `4,0 cm` / `0,466 m` | `17,47 cm` / `5,500 m` | `19,2 cm` / `30,07 m` |

## 2.4. Cơ sở khoa học của tự quay, quỹ đạo, vành đai, vệ tinh và mặt cắt lớp

1. **Chiều tự quay & độ nghiêng trục:** Các hành tinh thuận chiều (Trái Đất, Sao Hỏa, Sao Mộc...) tự quay từ **Tây sang Đông** (ngược chiều kim đồng hồ khi nhìn từ cực Bắc xuống). Bằng cách đặt góc nghiêng trục `Tilt` theo giá trị thực (Sao Thiên Vương `97,77°` nằm ngang; Sao Kim `177,4°` lộn ngược gần `180°`), ứng dụng mô phỏng tự nhiên chiều quay nghịch của Sao Kim mà không cần ngoại lệ thủ công. Tốc độ tự quay trực quan dùng hàm nén lũy thừa `0,55` neo tại Trái Đất (`18°/giây`, 1 vòng / 20 giây), giữ rõ thứ tự nhanh → chậm (Sao Mộc `~29,2°/s` nhanh nhất, Sao Kim `~0,9°/s` chậm nhất).
2. **Chuyển động quỹ đạo chậm:** Ở chế độ Mặt bàn và Trong phòng, 8 hành tinh chuyển động ngược chiều kim đồng hồ quanh Mặt Trời với tốc độ nén lũy thừa `0,45` theo chu kỳ năm thực (Trái Đất `6°/giây` ở Mặt bàn và `3,6°/giây` ở Trong phòng — đủ chậm để dễ chạm chọn) và **tự động tạm dừng** ngay khi người dùng mở bảng thông tin.
3. **Vành đai tiểu hành tinh & Hệ 9 vệ tinh tiêu biểu:** Vành đai chính nằm trong vùng `2,2 – 3,2 AU` (giữa Sao Hỏa và Sao Mộc). Thay vì hiển thị hàng trăm vệ tinh siêu nhỏ gây rối mắt, ứng dụng chọn lọc **9 vệ tinh có giá trị giáo dục tiêu biểu nhất**: Mặt Trăng của Trái Đất (nghiêng `5,14°`, khóa thủy triều — luôn hướng một mặt về Trái Đất), Phobos & Deimos (Sao Hỏa), 4 vệ tinh Galilean (Io, Europa, Ganymede, Callisto của Sao Mộc), Titan (quay bên ngoài vành đai Sao Thổ) và Triton (quay ngược chiều quanh Sao Hải Vương).
4. **Cấu trúc mặt cắt bên trong 9 thiên thể:** Mỗi thiên thể được mô tả thành 3–4 lớp đồng tâm kèm tỷ lệ bán kính chuẩn hóa (`0–100%`) và màu sắc phân biệt trực quan:

| Thiên thể | Các lớp cấu trúc từ ngoài vào trong (% bán kính) |
|---|---|
| **Mặt Trời** | Quang cầu (`99%`) → Vùng đối lưu (`94%`) → Vùng bức xạ (`70%`) → Lõi nhiệt hạch (`25%`) |
| **Sao Thủy** | Vỏ đá (`99%`) → Manti silicat mỏng (`94%`) → Lõi sắt – niken khổng lồ (`82%`) |
| **Sao Kim** | Vỏ bazan (`99%`) → Manti đá (`95%`) → Lõi sắt – niken (`52%`) |
| **Trái Đất** | Vỏ Trái Đất (`99%`) → Manti (`95%`) → Lõi ngoài lỏng (`55%`) → Lõi trong rắn (`20%`) |
| **Sao Hỏa** | Vỏ oxit sắt (`99%`) → Manti silicat (`94%`) → Lõi sắt – lưu huỳnh (`50%`) |
| **Sao Mộc** | Khí quyển H₂/He (`99%`) → Hydro lỏng (`92%`) → Hydro kim loại (`78%`) → Lõi đặc (`18%`) |
| **Sao Thổ** | Khí quyển H₂/He (`99%`) → Hydro lỏng (`90%`) → Hydro kim loại (`60%`) → Lõi đá – băng (`22%`) |
| **Sao Thiên Vương** | Khí quyển CH₄/H₂ (`99%`) → Manti băng nước–amoniac (`80%`) → Lõi đá (`22%`) |
| **Sao Hải Vương** | Khí quyển CH₄/H₂ (`99%`) → Manti băng dày (`82%`) → Lõi đá – silicat (`25%`) |

---

<!-- ===================================================================== -->
<!-- CHƯƠNG 3: KIẾN TRÚC HỆ THỐNG & GIẢI PHÁP KỸ THUẬT                     -->
<!-- ===================================================================== -->

# CHƯƠNG 3. KIẾN TRÚC HỆ THỐNG VÀ GIẢI PHÁP KỸ THUẬT

## 3.1. Công nghệ và môi trường phát triển

| Thành phần | Công nghệ / Phiên bản | Vai trò trong hệ thống |
|---|---|---|
| **Engine phát triển** | Unity `6000.6.0f1` (Template 3D URP) | Môi trường dựng cảnh 3D, biên dịch C# IL2CPP và đóng gói Android |
| **Khung AR đa nền tảng** | AR Foundation `6.7.1` + Google ARCore XR Plugin `6.7.1` | Theo dõi tư thế camera (SLAM), dò mặt phẳng ngang, ARAnchor, Environment Depth |
| **Hệ thống đồ họa** | Universal Render Pipeline (URP), OpenGLES3, MSAA 4×, Render Scale `1.0` | Đảm bảo hiển thị camera AR sắc nét và tương thích rộng trên thiết bị Android |
| **Hệ thống nhập liệu** | Unity Input System (EnhancedTouch) | Đọc chạm đa điểm, phân biệt chạm chọn (tap) và vuốt xoay tay (drag) |
| **Kiến trúc đóng gói** | Android ARM64 (`com.solarsystemar.app`), Git + Git LFS | Tối ưu hiệu năng 64-bit và quản lý tài nguyên ảnh 2K sạch sẽ |

## 3.2. Kiến trúc mô-đun tổng thể và luồng xử lý thời gian thực

Hệ thống được phân tầng thành 4 lớp độc lập, giảm phụ thuộc chéo để dễ bảo trì và kiểm thử đơn vị (EditMode tests):

```mermaid
flowchart TB
    subgraph DataLayer["Tầng Dữ liệu (ScriptableObject & JSON)"]
        PD["PlanetData (9 thiên thể + 3-4 lớp lõi)"]
        SS["SolarSystemScale (Tabletop / Room / Outdoor)"]
        QZ["Quiz Dataset (8 câu tiếng Việt)"]
    end

    subgraph ARLayer["Tầng AR & Không gian thực"]
        AM["ApplicationManager (Vòng đời AR & Cảnh báo tracking)"]
        PM["ARPlacementManager (Dò sàn, Raycast, Anchor Mặt Trời, Độ cao)"]
        PV["ARPlaneVisualOffset (Nâng lưới mặt phẳng +1 cm)"]
        SM["SolarSystemManager (Sinh 8 hành tinh, Anchor xa, Quỹ đạo chậm)"]
        OR["OrbitRingRenderer (8 vòng quỹ đạo đồng tâm)"]
        AB["AsteroidBeltRenderer (300 đá / 1 Mesh)"]
        DT["DistanceTracker + LocationService (Khoảng cách ARCore & GPS)"]
    end

    subgraph BodyLayer["Tầng Hiển thị Thiên thể"]
        RV["PlanetRuntimeView (Tỉ lệ & Tự quay Tây -> Đông)"]
        AV["PlanetAxisVisualizer (Trục cực Bắc-Nam & Mũi tên hướng quay)"]
        CV["PlanetCutawayView (Mặt cắt 1/8 3D & Lớp lõi)"]
        MS["PlanetMoonSystem (Mặt Trăng & 8 vệ tinh tiêu biểu)"]
        LB["PlanetLabel3D (Nhãn 3D hướng về camera)"]
    end

    subgraph UILayer["Tầng Giao diện Canvas thống nhất (Solar UI)"]
        Menu["AppMenuController & ScaleModeSelector (3 chế độ)"]
        HUD["ARStatusView, DiscoveryProgress, ArrowIndicator"]
        Ctrl["PlanetPreviewSelector & PlanetRotationController"]
        Panel["PlanetInfoPanel (8 thông số + Nút Mặt cắt + Dẫn đường)"]
        Ext["QuizController & LocationDiagnosticsView"]
    end

    DataLayer --> ARLayer
    DataLayer --> BodyLayer
    DataLayer --> UILayer
    PM --> SM
    SM --> BodyLayer
    ARLayer --> UILayer
    Ctrl --> BodyLayer
```

**Luồng xử lý thời gian thực chính:**
1. Khi khởi động, `ApplicationManager` giữ màn hình luôn sáng, theo dõi trạng thái `ARSession` và tự động chọn cấu hình camera gần tốc độ khung hình mục tiêu nhất.
2. Trong lúc quét bề mặt, `ARPlacementManager` tạm tắt `Environment Depth` để lưới mặt phẳng không bị cắt bởi nhiễu độ sâu; `ARPlaneVisualOffset` nâng lưới hiển thị lên `+1 cm` khỏi mặt sàn thật.
3. Khi người dùng chạm lên mặt phẳng hợp lệ, `ARPlacementManager` tạo `ARAnchor` tại điểm chạm, đặt Mặt Trời ở độ cao tương ứng với chế độ đang chọn (`20 cm` trên mặt bàn hoặc `1 m` trên mặt sàn), ẩn lưới quét và bật lại `Environment Depth` để vật thật (bàn, ghế, người) che khuất tự nhiên các hành tinh phía sau.
4. `SolarSystemManager` lắng nghe sự kiện đặt Mặt Trời, sinh đồng thời 8 hành tinh, 8 vòng quỹ đạo, vành đai tiểu hành tinh, cùng các vệ tinh và trục quay tương ứng.
5. Trong quá trình khám phá, `DistanceTracker` liên tục đo khoảng cách ngang từ camera ARCore tới các hành tinh để tự mở khóa khám phá khi người dùng đi tới gần; đồng thời đối chiếu quãng đường ARCore với GPS khi đi xa hơn `15 m`.

## 3.3. Giải pháp ổn định không gian AR

Trong quá trình kiểm thử thực tế trên sàn gạch phẳng và không gian rộng, nhóm đã xác định và xử lý dứt điểm 4 bài toán ổn định AR cốt lõi:
1. **Nâng lưới mặt phẳng lên `1 cm` (`ARPlaneVisualOffset`):** Trước đây lưới debug nằm trùng cao độ `y = 0` với mặt sàn gạch phẳng nên thường bị sàn che khuất hoặc nhấp nháy (z-fighting). Giải pháp giữ nguyên `ARPlane` gốc ở đúng bề mặt thật để raycast chính xác, nhưng render lưới và đường viền trên một đối tượng con nâng cao `+0,01 m` dọc theo pháp tuyến mặt phẳng.
2. **Nâng độ cao hệ hành tinh linh hoạt (`20 cm` / `1 m`):** Ở phiên bản đầu, hành tinh đặt sát sàn (`30 cm`) buộc người dùng phải cúi người khi chạm. Phiên bản hiện tại đọc độ cao trực tiếp từ cấu hình chế độ: **`1,0 m`** cho chế độ Trong phòng và Ngoài trời (đứng thẳng tương tác thoải mái) và **`0,20 m`** cho chế độ Mặt bàn (nhìn rõ từ phía trên mặt bàn).
3. **Giảm trôi bằng Anchor riêng cho hành tinh xa:** Ở chế độ đi bộ ngoài trời `30 m`, nếu chỉ gắn toàn bộ 8 hành tinh vào một anchor Mặt Trời thì sai số góc nhỏ ở gốc sẽ phóng đại mạnh ở khoảng cách `10–30 m`. Do đó, mọi hành tinh cách Mặt Trời từ `>= 4 m` (Sao Mộc → Sao Hải Vương) đều được tạo `ARAnchor` riêng bất đồng bộ và có cơ chế chống rò rỉ anchor nếu người dùng bấm **Đặt lại** khi tác vụ tạo anchor chưa hoàn tất.
4. **Cảnh báo mất tracking trực quan:** Khi `ARSession` chuyển sang trạng thái tracking kém (thiếu ánh sáng, di chuyển quá nhanh, bề mặt trơn thiếu chi tiết), thanh trạng thái trên HUD tự động chuyển màu vàng kèm hướng dẫn khắc phục cụ thể bằng tiếng Việt và tự phục hồi khi tracking ổn định trở lại.

## 3.4. Kiến trúc định vị lai ARCore và GPS

Nhóm đã đánh giá kỹ 3 phương án định vị (ARCore World Tracking, GPS điện thoại và ARCore Geospatial/VPS) và đưa ra quyết định kiến trúc rõ ràng:

| Phương pháp định vị | Sai số thực tế | Vai trò trong ứng dụng Solar System AR |
|---|---|---|
| **ARCore World Tracking** | Cỡ cm – dm trên đoạn `30 m` (trôi `~1–2%`) | **Nguồn vị trí chính:** đặt Hệ Mặt Trời, tính khoảng cách tới hành tinh, kích hoạt khám phá khi đi tới gần. |
| **GPS (`LocationService`)** | `3–10 m` (kém hơn gần nhà cao tầng) | **Lưới an toàn & chẩn đoán:** chỉ hiển thị trong bảng GPS và cảnh báo khi quãng đi ARCore lệch GPS quá $\max(8\text{ m},\; 2 \times \text{độ chính xác GPS})$ sau khi đi `> 15 m`. **Tuyệt đối không** dùng GPS để dịch chuyển hành tinh. |
| **ARCore Geospatial / VPS** | `1–5 m` (phụ thuộc vùng phủ sóng VPS & Google Cloud API) | Không đưa vào phạm vi bắt buộc vì tuyến `30 m` nằm trọn trong vùng hoạt động tối ưu của ARCore cục bộ, tránh phụ thuộc kết nối mạng và khóa API trả phí. |

## 3.5. Tối ưu đồ họa trên di động Android (OpenGLES3)

Để duy trì tốc độ khung hình mượt mà khi kết hợp camera AR, 9 thiên thể texture 2K, 8 vòng quỹ đạo, vành đai tiểu hành tinh, 9 vệ tinh và mặt cắt 3D:
- **Gộp 300 tiểu hành tinh thành 1 Mesh duy nhất (1 Draw Call):** Thay vì tạo 300 đối tượng riêng lẻ gây nghẽn CPU/GPU, toàn bộ 300 viên đá đa diện thấp (20 tam giác/viên, tổng `6.000` tam giác) được sinh ngẫu nhiên có kiểm soát, tô màu đá đa dạng bằng vertex color và hợp nhất vào một `Mesh` duy nhất gắn dưới anchor Mặt Trời.
- **Mặt cắt lớp 3D bằng Procedural Octant-Cutaway Mesh (không dùng Stencil Shader):** Trên nhiều thiết bị Android OpenGLES3, kỹ thuật cắt bằng stencil buffer dễ gặp lỗi độ sâu khi đi kèm `ARBackgroundRendererFeature` và `Environment Depth`. Nhóm giải quyết bằng cách sinh một lưới cầu khuyết đúng 1/8 góc phần tám giữ nguyên bản đồ UV (áp trực tiếp texture 2K vỏ ngoài) kết hợp 3 mặt cắt phẳng hình quạt 90° cho từng lớp lõi và vòm cầu nổi 3D cho lõi trong cùng. Giải pháp này hoàn toàn tương thích OpenGLES3, không tốn dung lượng model ngoài và chạy nhẹ tức thời.
- **Tối ưu bóng đổ và vật liệu:** Tắt `Cast Shadows` và `Receive Shadows` trên các đối tượng phụ (vành đai, quỹ đạo, trục quay, tiểu hành tinh, mặt cắt), tái sử dụng chung vật liệu và lưới cầu giữa các vệ tinh.

---

<!-- ===================================================================== -->
<!-- CHƯƠNG 4: THIẾT KẾ GIAO DIỆN (UI/UX) VÀ NỘI DUNG GIÁO DỤC             -->
<!-- ===================================================================== -->

# CHƯƠNG 4. THIẾT KẾ GIAO DIỆN (UI/UX) VÀ NỘI DUNG GIÁO DỤC

## 4.1. Hệ thống thiết kế Canvas thống nhất và hỗ trợ Safe Area

Toàn bộ ứng dụng sử dụng một hệ thống giao diện Canvas thống nhất (loại bỏ hoàn toàn các thành phần vẽ tạm `OnGUI`), đảm bảo đồng nhất về nhận diện thị giác giữa màn hình Menu, Hướng dẫn, HUD AR, Bảng thông tin, Đố vui và Chẩn đoán GPS:
- **Bảng màu thiên văn tương phản cao:** Nền xanh đêm sâu (`#050D1A`, `#0C1F35`), nút nổi (`#16324F`), điểm nhấn xanh cyan (`#22C3F0`) cho thao tác điều hướng/tốc độ, màu vàng Mặt Trời (`#FDB813`) cho cảnh báo, nút Đố vui và nút Mặt cắt, chữ chính trắng sáng (`#F2F7FC`).
- **Hỗ trợ đa tỉ lệ màn hình (`SafeAreaFitter`):** Tự động căn lề tránh vùng tai thỏ (notch), camera đục lỗ và thanh điều hướng cử chỉ trên cả điện thoại màn hình dài (`20:9`), chuẩn (`16:9`) và máy tính bảng (`4:3`).
- **Bố cục HUD không che tâm quan sát AR:** Thanh tiến độ khám phá + nút `ĐỐ VUI` và dòng trạng thái gọn ở mép trên; thanh mũi tên điều hướng và 4 nút chức năng (`GPS`, `TRỤC: BẬT/TẮT`, `QUAY 1×`, `ĐẶT LẠI`) xếp gọn ở mép dưới, để trống toàn bộ vùng trung tâm cho không gian AR.

## 4.2. Cơ chế tương tác chạm chính xác và vuốt xoay tay 360°

- **Chọn thiên thể theo hình chiếu màn hình (`PlanetPreviewSelector`):** Các hành tinh nhỏ như Sao Thủy (chỉ `1,5–5,5 cm`) rất khó chạm trúng nếu dùng tia vật lý `Physics.Raycast` truyền thống. Ứng dụng chiếu tâm và bán kính từng thiên thể lên mặt phẳng màn hình, đảm bảo mỗi thiên thể luôn có vùng chạm tối thiểu `28 dp` (đường kính `56 dp`, đạt chuẩn chạm Android), đồng thời chặn chạm xuyên qua UI bằng `UiPointer`.
- **Tách biệt Chạm chọn (Tap) và Vuốt xoay tay (Drag):** Hệ thống đo khoảng dịch chuyển ngón tay với ngưỡng `14 dp`. Khi người dùng vuốt ngang phía trên bảng thông tin để xoay quan sát các châu lục, Vết Đỏ Lớn hay 3 mặt cắt lõi bên trong hành tinh, thao tác vuốt chỉ xoay quả cầu 360° mà **không kích hoạt lại thao tác chạm chọn**, giữ nguyên trạng thái bảng chú thích lớp cấu tạo. Sau khi thả tay 2 giây, hành tinh tự tiếp tục quay mượt mà.

## 4.3. Bảng thông tin khoa học, Mặt cắt lớp và Đố vui tiếng Việt

- **Bảng thông tin (`PlanetInfoPanel`):** Hiển thị tên thiên thể, mô tả ngắn, ghi chú minh bạch về đường kính/khoảng cách trong chế độ đang dùng, mục **"Bạn có biết?"** in nổi bật, và lưới **8 ô thông số** (Khoảng cách, Bán kính, Quỹ đạo, Tự quay, Nhiệt độ, Trọng lực, Vệ tinh, Vành đai).
- **Chế độ Mặt cắt lớp (`MẶT CẮT` ↔ `THÔNG SỐ`):** Ngay trên tiêu đề bảng thông tin có nút **`MẶT CẮT`**. Khi bật, hành tinh đang xem lập tức chuyển sang mô hình cắt 1/8 lộ 3–4 lớp lõi 3D, đồng thời vùng 8 ô số liệu chuyển sang **bảng chú thích màu từng lớp** (từ ngoài vào trong kèm % bán kính và thành phần vật lý). Khi đóng bảng hoặc đổi hành tinh, mô hình tự động khôi phục quả cầu nguyên vẹn.
- **Mũi tên điều hướng (`ArrowIndicator`) & Đố vui (`QuizController`):** Thanh điều hướng chỉ hướng xoay mượt theo góc quay ngang của camera + khoảng cách mét thực tế tới thiên thể chưa khám phá gần nhất (hoặc mục tiêu người dùng chọn qua nút `DẪN ĐƯỜNG` / `ĐỔI ↻`). Bộ **8 câu Đố vui tiếng Việt** kèm giải thích khoa học chi tiết sau mỗi lựa chọn giúp củng cố kiến thức ngay sau khi khám phá.

---

<!-- ===================================================================== -->
<!-- CHƯƠNG 5: QUÁ TRÌNH PHÁT TRIỂN & BẰNG CHỨNG SOẠN, DỊCH, CHẠY          -->
<!-- ===================================================================== -->

# CHƯƠNG 5. QUÁ TRÌNH PHÁT TRIỂN VÀ BẰNG CHỨNG SOẠN, DỊCH, CHẠY CHƯƠNG TRÌNH

## 5.1. Tiến độ thực hiện theo 8 tuần và lịch sử phiên bản

Dự án được triển khai bài bản theo kế hoạch 8 tuần từ `06/11/2026` đến `24/12/2026` trên GitHub với quy trình tách nhánh theo thành viên (`Hoang`, `Duc`, `main`) và hợp nhất qua Pull Request:

| Giai đoạn | Phiên bản / Mốc | Kết quả kỹ thuật chính đạt được |
|---|---|---|
| **Tuần 1–2** | `v0.1` (`code 3`) | Dựng dự án Unity 6.6 URP + ARCore, chạy camera OpenGLES3, nhận diện mặt phẳng, đặt Mặt Trời & reset; hoàn thiện 9 `PlanetData`, 9 prefab cơ bản, `ScaleCalculator` (24/24 test đạt) và `LocationService`. |
| **Tuần 3–4** | `v0.2` (`code 4`) → `v0.3` (`code 5`) | Hợp nhất toàn bộ hệ 8 hành tinh theo 1 m/AU, nâng cấp texture 2K + vành Sao Thổ + UI Canvas thống nhất; bổ sung anchor riêng hành tinh xa, `ApplicationManager` cảnh báo tracking, `ArrowIndicator` và cơ chế tự quay chuẩn Tây → Đông + vuốt xoay tay. |
| **Tuần 5–6** | `v0.4` (`code 7`) → `v0.9` / `v0.9.1` (`code 9`) | Tích hợp `DistanceTracker` + đối chiếu GPS, Safe Area cho đa tỉ lệ màn hình, nút `DẪN ĐƯỜNG`, chế độ **Trong phòng** / **Ngoài trời**, kiểm thử tự động `40/40` EditMode tests, đóng băng Beta và tạo mốc Release Candidate `v1.0.0-rc.1` (`code 10`). |
| **Tuần 7–8** | `v0.9.1` (bản hoàn thiện nâng cao) | Nâng cấp theo phản hồi thử nghiệm thực tế: nâng lưới mặt phẳng `+1 cm`, nâng hệ hành tinh `+1 m` (sàn) / `+20 cm` (bàn), bổ sung chế độ **Mặt bàn (~1 m)** và mở rộng chế độ **Trong phòng lên `5,5 m`**, thêm **8 vòng quỹ đạo & chuyển động quỹ đạo chậm**, **trục quay + hướng quay**, **Mặt cắt 3D 9 thiên thể**, **Vành đai tiểu hành tinh (300 đá / 1 draw call)** và **Mặt Trăng + 8 vệ tinh tiêu biểu**; sửa lỗi vuốt xoay làm reset bảng Mặt cắt. |

## 5.2. Bằng chứng biên dịch, kiểm thử tự động và đóng gói APK

Toàn bộ quá trình biên dịch C#, kiểm thử đơn vị EditMode, dựng scene và đóng gói APK Android đều được thực hiện tự động qua dòng lệnh Unity `6000.6.0f1` (`-batchmode -quit -nographics`) và ghi nhận không có lỗi biên dịch:

| Hạng mục kiểm chứng | Phương thức / Công cụ thực hiện | Kết quả ghi nhận |
|---|---|---|
| **Biên dịch mã nguồn & Sinh toàn bộ nội dung** | `SolarBuildAll.Run()` trên Unity `6000.6.0f1` | **Đạt (`ExitCode: 0`)** — sinh đủ 9 `PlanetData` (có lớp lõi), 3 `SolarSystemScale`, 9 prefab, 3 scene (`ARPlacement`, `HoangFeatureDemo`, `ScaleTest`), 0 lỗi biên dịch. |
| **Kiểm thử tự động EditMode** | Unity Test Runner (`-runTests -testPlatform EditMode`) | **Đạt `40/40` test cases (100%)** — bao phủ `ScaleCalculatorTests`, `PlanetDataAndScaleTests`, `DistanceTrackerTests`, `GeoMathTests`, `QuizDataTests`, `RuntimeStateRegressionTests` và `ArPlacementSceneTests`. |
| **Đóng gói APK Android (ARM64, OpenGLES3)** | `ARPlacementSceneSetup.BuildAndroidTestApk` & `BuildAndroidReleaseCandidate` | **Đạt (`BuildResult.Succeeded`)**:<br>- `Solar-System-AR-v0.9.1.apk`: `47.497.363 bytes` (`~47,5 MB`, ARM64, OpenGLES3, `com.solarsystemar.app`).<br>- `Solar-System-AR-v1.0.0-rc.1.apk`: `47.445.703 bytes` (`code 10`), đã kiểm tra cấu trúc bằng `aapt dump badging` & `apksigner verify`. |
| **Cài đặt và chạy thực tế trên thiết bị Android** | `adb install -r` trên thiết bị thật `3c6e9baa` | **Đạt (`Performing Streamed Install -> Success`)** — ứng dụng khởi chạy ổn định, nhận diện sàn gạch phẳng, đặt hệ hành tinh, xoay mặt cắt và kiểm chứng thực tế nhiều lượt. |

## 5.3. Bằng chứng giao diện và chạy chương trình thực tế

*(Khi xuất sang Word/PDF để in nộp ngày 24/12/2026, các đường dẫn ảnh dưới đây trỏ trực tiếp tới thư mục ảnh minh chứng có sẵn trong kho GitHub của nhóm.)*

### Nhóm ảnh 1 — Giao diện Menu, Hướng dẫn an toàn và Đa tỉ lệ màn hình

| Minh chứng | Ảnh chụp màn hình |
|---|---|
| **Hình 5.1:** Menu chính chọn chế độ tỉ lệ (`ui-1-ar-menu-mode.png`) | ![Menu chọn chế độ](hoang/screenshots/ui-1-ar-menu-mode.png) |
| **Hình 5.2:** Màn hình Hướng dẫn & Lưu ý an toàn (`ui-12-tutorial-safety.png`) | ![Hướng dẫn an toàn](hoang/screenshots/ui-12-tutorial-safety.png) |
| **Hình 5.3:** Kiểm chứng bố cục trên màn hình dài 20:9 (`ui-10-ar-hud-20x9.png`) | ![HUD 20:9](hoang/screenshots/ui-10-ar-hud-20x9.png) |
| **Hình 5.4:** Kiểm chứng bố cục trên máy tính bảng 4:3 (`ui-11-ar-hud-tablet.png`) | ![HUD Tablet](hoang/screenshots/ui-11-ar-hud-tablet.png) |

### Nhóm ảnh 2 — Bảng thông tin khoa học, Đố vui và Chẩn đoán GPS

| Minh chứng | Ảnh chụp màn hình |
|---|---|
| **Hình 5.5:** Bảng thông tin 8 thông số & nút Dẫn đường (`ui-7-ar-info-guide.png`) | ![Planet Info Panel](hoang/screenshots/ui-7-ar-info-guide.png) |
| **Hình 5.6:** Giao diện Đố vui tiếng Việt (`ui-4-quiz.png`) | ![Quiz UI](hoang/screenshots/ui-4-quiz.png) |
| **Hình 5.7:** Bảng chẩn đoán GPS & đối chiếu ARCore (`ui-6-ar-gps.png`) | ![GPS Diagnostics](hoang/screenshots/ui-6-ar-gps.png) |
| **Hình 5.8:** Tổng quan 9 thiên thể texture 2K trong cảnh demo (`ui-3b-planets.png`) | ![9 thiên thể](hoang/screenshots/ui-3b-planets.png) |

### Nhóm ảnh 3 — Bằng chứng chạy thực tế trên thiết bị Android thật (ARCore)

| Minh chứng chạy thực tế | Ảnh chụp từ điện thoại Android (`com.solarsystemar.app`) |
|---|---|
| **Hình 5.9:** Chạy thực tế trên thiết bị Android — ngày 20/12/2026 | ![Chạy thực tế 1](qa/device-evidence/Screenshot_2026-12-20-16-14-09-991_com.solarsystemar.app.jpg) |
| **Hình 5.10:** Chạy thực tế trên thiết bị Android — ngày 21/12/2026 | ![Chạy thực tế 2](qa/device-evidence/Screenshot_2026-12-21-08-31-32-355_com.solarsystemar.app.jpg) |

*(Ghi chú cho bản in ngày 24/12: nhóm chụp bổ sung 2 ảnh màn hình trực tiếp trên máy thật cho bản `v0.9.1` mới nhất: (1) Hệ Mặt Trời ở chế độ Mặt bàn / Trong phòng 5,5 m có 8 vòng quỹ đạo + Vành đai tiểu hành tinh + Mặt Trăng, và (2) Bật chế độ **Mặt cắt** của Trái Đất / Sao Thổ kèm bảng chú thích các lớp.)*

---

<!-- ===================================================================== -->
<!-- CHƯƠNG 6: KIỂM THỬ, ĐÁNH GIÁ KẾT QUẢ & GIỚI HẠN KỸ THUẬT              -->
<!-- ===================================================================== -->

# CHƯƠNG 6. KIỂM THỬ, ĐÁNH GIÁ KẾT QUẢ VÀ GIỚI HẠN KỸ THUẬT

## 6.1. Kiểm chứng độ chính xác mô-đun tỉ lệ

Scene kiểm chứng `ScaleTest.unity` thực hiện tự động **24 phép đối chiếu vị trí 3D** cho đủ 8 hành tinh trên 3 bộ cấu hình khác nhau (thay đổi tọa độ gốc Mặt Trời, hướng ngang và hệ số mét/AU). Kết quả đạt **24/24 phép đối chiếu chính xác tuyệt đối** trong giới hạn sai số dấu phẩy động (báo cáo chi tiết tại `docs/scale-test-report.md`). Bên cạnh đó, bộ 40 EditMode unit tests khóa chặt số liệu AU chuẩn NASA NSSDC, công thức `GeoMath` Haversine, logic `DistanceTracker`, dữ liệu 8 câu `Quiz` và liên kết các thành phần trong scene `ARPlacement.unity`.

## 6.2. Kịch bản kiểm thử thiết bị (T01–T10) và Kiểm thử người dùng (User Test)

Nhóm xây dựng đầy đủ 2 tầng kiểm thử thực tế trên thiết bị Android (`docs/qa/test-cases-T01-T10.md` và kịch bản User Test 6 nhiệm vụ `U1–U6`):

| Nhóm kiểm thử | Phạm vi kiểm tra chính | Kết quả & Trạng thái |
|---|---|---|
| **T01 – T03** | Khởi chạy, cấp quyền Camera, quét mặt phẳng ngang, lưới nổi `1 cm`, đặt Mặt Trời đúng độ cao (`20 cm` / `1 m`) | **Đạt trên thiết bị thật `3c6e9baa`** — sàn gạch phẳng nhận diện rõ, không bị đè lưới, tư thế đứng thoải mái. |
| **T04** | Đo khoảng cách ngoài trời tuyến `30 m` (chế độ Ngoài trời `1 m/AU`) | Đã kiểm chứng logic & chế độ `3 m` / `5,5 m` trong nhà; cần hoàn tất bảng số đo thước dây ngoài trời `32 m`. |
| **T05** | Chạm chọn 9 thiên thể, mở bảng thông tin, bật **Mặt cắt**, vuốt xoay tay 360°, nút `DẪN ĐƯỜNG` | **Đạt trên thiết bị thật `3c6e9baa`** sau khi sửa lỗi tách biệt Tap/Drag và giữ trạng thái Mặt cắt. |
| **T06 – T08** | Nút **Đặt lại** lặp 3 lượt, cảnh báo che camera/tracking kém, Pause/Resume và giữ màn hình sáng | **Đạt trên thiết bị thật `3c6e9baa`** — không tạo thiên thể bóng ma, cảnh báo vàng hiện và tự phục hồi đúng. |
| **T09 – T10** | Bảng chẩn đoán GPS (kể cả khi từ chối quyền), tiến độ khám phá, Đố vui 8 câu, chế độ tự quay & quỹ đạo | **Đạt về chức năng & không treo app**; tiếp tục ghi log sai số GPS thực tế ngoài trời. |

## 6.3. Tổng hợp các lỗi kỹ thuật nổi bật đã phát hiện và khắc phục

Quá trình chạy thử thực tế trên thiết bị Android giúp nhóm phát hiện và xử lý triệt để nhiều lỗi quan trọng không thể thấy trong Editor:

| STT | Vấn đề thực tế gặp phải | Nguyên nhân gốc rễ | Giải pháp khắc phục đã triển khai |
|---:|---|---|---|
| **1** | Lưới mặt phẳng AR bị mặt sàn gạch phẳng đè hoặc nhấp nháy | `Environment Depth` bật sớm khi đang quét và lưới plane nằm trùng cao độ `y = 0` với mặt sàn thật | Tắt `AROcclusionManager` trong lúc quét (chỉ bật sau khi đặt Mặt Trời) và tạo `ARPlaneVisualOffset` nâng lưới hiển thị lên `+1 cm`. |
| **2** | Hệ hành tinh nằm sát sàn (`30 cm`), người dùng phải cúi người để chạm | Tâm Mặt Trời trước đây chỉ nâng bằng đúng bán kính Mặt Trời (`0,3 m`) | Thêm cấu hình `ElevationAbovePlaneMetres`: nâng **`1,0 m`** ở chế độ Trong phòng / Ngoài trời và **`0,20 m`** ở chế độ Mặt bàn. |
| **3** | Khi đang bật **Mặt cắt** và vuốt xoay quả cầu, bảng thông tin bị reset về mặc định, không đọc được chú thích lớp | Chạm bắt đầu vuốt kích hoạt lại `PlanetPreviewSelector` gọi `Show()` làm reset trạng thái Mặt cắt | Tách biệt **Tap** và **Drag** bằng ngưỡng `14 dp` trong `PlanetPreviewSelector` và giữ nguyên trạng thái Mặt cắt khi mở lại cùng một thiên thể trong `PlanetInfoPanel`. |
| **4** | Bấm **Đặt lại** nhanh khi anchor đang tạo có thể sinh Mặt Trời "bóng ma" | Tác vụ bất đồng bộ `TryAddAnchorAsync` hoàn tất sau khi đã gọi `ResetPlacement()` | Bổ sung bộ đếm `placementGeneration` ở cả `ARPlacementManager` và `SolarSystemManager`; hủy ngay anchor trả về nếu thế hệ đã cũ. |
| **5** | Chiều tự quay của Trái Đất bị ngược (Đông → Tây) | Trong hệ tọa độ tay trái của Unity, góc quay dương quanh `+Y` là cùng chiều kim đồng hồ | Đổi sang góc âm quanh trục `+Y` cục bộ; nhờ đó hành tinh thuận chiều quay đúng Tây → Đông, còn Sao Kim (`177,4°`) tự quay nghịch chiều. |

## 6.4. Các giới hạn kỹ thuật đã biết

Nhóm ghi nhận trung thực các giới hạn kỹ thuật khách quan của hệ thống hiện tại:
1. **Phụ thuộc phần cứng ARCore và môi trường ánh sáng:** Tốc độ dò mặt phẳng, độ chính xác `Environment Depth` và mức độ trôi tracking phụ thuộc cảm biến từng dòng máy Android; bề mặt quá bóng, tối hoặc thiếu họa tiết sẽ làm ARCore khó nhận diện.
2. **Độ trôi tích lũy khi đi bộ xa:** Ở chế độ ngoài trời `30 m`, ARCore vẫn có độ trôi tự nhiên `~1–2%` dù đã gắn anchor riêng từ `>= 4 m`.
3. **GPS không dùng để định vị hành tinh:** Sai số GPS điện thoại (`3–10 m`) lớn hơn khoảng cách giữa 4 hành tinh vòng trong (`<= 1,52 m`), nên GPS chỉ đóng vai trò cảnh báo lệch và ghi log.
4. **Chưa lưu vị trí giữa các phiên (không có Geospatial/VPS):** Mỗi lần mở lại ứng dụng, người dùng cần quét mặt phẳng và đặt lại Mặt Trời.
5. **Chưa build phát hành iOS và chưa ký Release Keystore:** Dự án đã cấu hình sẵn tham số ARKit nhưng cần máy macOS/Xcode để biên dịch và ký chứng chỉ cho iPhone; các bản APK hiện tại dùng chứng chỉ Debug phục vụ kiểm thử và bảo vệ đồ án.

---

<!-- ===================================================================== -->
<!-- CHƯƠNG 7: KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN                                -->
<!-- ===================================================================== -->

# CHƯƠNG 7. KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN

## 7.1. Kết luận

Sau 8 tuần triển khai, nhóm đã hoàn thành xây dựng ứng dụng **Solar System AR** đáp ứng đầy đủ các mục tiêu khoa học, kỹ thuật và trải nghiệm người dùng đề ra:
- Hoàn thiện **100% 6 nhóm chức năng cốt lõi (MVP01–06)** cùng hàng loạt tính năng mở rộng giàu tính trực quan giáo dục: **3 chế độ tỉ lệ linh hoạt** (Mặt bàn `~1 m`, Trong phòng `5,5 m`, Ngoài trời `30 m`), **8 vòng quỹ đạo & chuyển động quỹ đạo chậm**, **trục cực Bắc–Nam & mũi tên hướng tự quay**, **Mặt cắt 3D cấu trúc lõi 9 thiên thể**, **Vành đai tiểu hành tinh (1 draw call)**, **Mặt Trăng & 8 vệ tinh tiêu biểu**, **mũi tên điều hướng**, **tiến độ khám phá** và **Đố vui tiếng Việt**.
- Hệ thống được kiểm chứng bằng **40/40 kiểm thử tự động EditMode**, **24/24 phép đối chiếu tỉ lệ**, đóng gói APK ARM64/OpenGLES3 sạch không lỗi và chạy ổn định trên thiết bị Android thật.
- Mã nguồn, tài liệu kỹ thuật, bộ kiểm thử và minh chứng được tổ chức khoa học, chia sẻ công khai và sẵn sàng chạy trên GitHub: **https://github.com/Luxaztk/Solar-System-AR**.

## 7.2. Hướng phát triển tiếp theo

1. **Hoàn thiện kiểm thử ngoài trời & phát hành đa nền tảng:** Thu thập đầy đủ bảng số đo thực địa tuyến `32 m`, ký APK bằng Release Keystore và biên dịch phiên bản iOS (ARKit) trên môi trường macOS/Xcode.
2. **Nâng cao chiều sâu tương tác giáo dục:** Bổ sung giọng đọc thuyết minh tiếng Việt (Text-to-Speech / Audio), so sánh trực tiếp kích thước hai hành tinh cạnh nhau và chế độ mô phỏng nhật thực / nguyệt thực với hệ Mặt Trời – Trái Đất – Mặt Trăng.
3. **Đồng bộ đa người dùng (Shared AR Session):** Cho phép giáo viên đặt một Hệ Mặt Trời duy nhất trong lớp học để nhiều học sinh cùng quan sát và tương tác đồng thời trên thiết bị của mình.

---

<!-- ===================================================================== -->
<!-- TÀI LIỆU THAM KHẢO & BẢN QUYỀN TÀI NGUYÊN                             -->
<!-- ===================================================================== -->

# TÀI LIỆU THAM KHẢO VÀ BẢN QUYỀN TÀI NGUYÊN

1. **NASA Space Science Data Coordinated Archive (NSSDC)** — *Planetary Fact Sheet* (số liệu bán trục lớn AU, bán kính, chu kỳ quỹ đạo, chu kỳ tự quay, độ nghiêng trục, nhiệt độ, trọng lực): https://nssdc.gsfc.nasa.gov/planetary/factsheet/
2. **NASA Science** — *Solar System Exploration* (thông tin số lượng vệ tinh và đặc điểm cấu trúc các thiên thể): https://science.nasa.gov/solar-system/
3. **Solar System Scope** — *2K Planetary Textures* (texture bề mặt Mặt Trời, 8 hành tinh và vành đai Sao Thổ, giấy phép **CC BY 4.0**): https://www.solarsystemscope.com/textures/
4. **Unity Technologies** — *AR Foundation `6.7` Documentation & Universal Render Pipeline (URP)*: https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.7/
5. **Google Developers** — *ARCore Documentation for Unity*: https://developers.google.com/ar/develop/unity-arf
6. **Kho mã nguồn công khai của nhóm:** https://github.com/Luxaztk/Solar-System-AR

---

## HƯỚNG DẪN CHẠY NHANH DỰ ÁN KHI BẢO VỆ (KHÔNG CHỨA MÃ NGUỒN)

1. Mở Unity Hub → chọn **Add project from disk** → trỏ tới thư mục dự án đã clone từ GitHub (`Unity 6000.6.0f1`, đã cài *Android Build Support*).
2. Chờ Unity nạp gói và mở scene phát hành mặc định tại `Assets/Scenes/ARPlacement.unity`.
3. Để kiểm tra giao diện nhanh trên máy tính: mở `Assets/Scenes/HoangFeatureDemo.unity` và nhấn **Play**.
4. Để chạy trên điện thoại Android hỗ trợ ARCore: kết nối cáp USB (bật *USB Debugging*), chọn menu **Solar System AR → Build Android Beta v0.9.1** (hoặc dùng trực tiếp tệp APK đã đóng gói sẵn trong thư mục `Builds/Android/`).
