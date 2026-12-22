# Solar System AR - Checklist & Roadmap

Cập nhật gần nhất: **16/12/2026**

## Quy ước trạng thái

- [ ] **Chưa cập nhật**: chưa có kết quả được ghi nhận.
- [ ] **Đang làm**: đang triển khai, chưa hoàn tất.
- [x] **Chờ nghiệm thu**: đã có sản phẩm bàn giao hoặc kết quả chạy thử, đang chờ xác nhận hoàn tất.
- [x] **Hoàn thành**: đã được nghiệm thu.

## Tuần 1

| Xong | Nhiệm vụ | Thành viên | Trạng thái | Hạn | Ưu tiên | Sản phẩm bàn giao |
|---|---|---|---|---|---|---|
| [x] | Tập hợp dữ liệu AU và chọn scale | Lê Anh Đức | Chờ nghiệm thu | 13/11/2026 | MVP | Bảng AU thống nhất (NASA NSSDC, 3 chữ số) trong `docs/hoang/planet-data.md` + đề xuất tuyến đi 31 m (1 m/AU) trong `docs/gps-direction.md`. Chờ Đức xác nhận địa điểm thật. |
| [x] | Tìm hiểu tọa độ Unity và GPS | Lê Anh Đức | Chờ nghiệm thu | 13/11/2026 | MVP | Scene thử + ghi chú GPS |
| [ ] | Kiểm tra điện thoại và địa điểm | Lê Anh Đức | Đang làm | 13/11/2026 | MVP | Đã có checklist thiết bị + địa điểm + kế hoạch test: `docs/qa/device-checklist-test-plan.md`. **Còn:** điền thông số máy và khảo sát tuyến ≥ 32 m thực tế. |
| [x] | Phân tích yêu cầu và user flow | Trần Huy Hoàng | Chờ nghiệm thu | 13/11/2026 | MVP | Yêu cầu + flow + Figma wireframe (`docs/hoang/requirements-user-flow.md`) |
| [x] | Thu thập thông tin 9 thiên thể | Trần Huy Hoàng | Chờ nghiệm thu | 13/11/2026 | MVP | `docs/hoang/planet-data.md` + PlanetData assets |
| [x] | Học Sphere, Material và tìm asset mẫu | Trần Huy Hoàng | Chờ nghiệm thu | 13/11/2026 | MVP | 9 primitive prefabs, không dùng asset ngoài |
| [x] | Thiết lập Unity và Android | Chử Văn Lộc | Chờ nghiệm thu | 13/11/2026 | MVP | Unity project chạy Android |
| [x] | Tạo repo và cấu trúc project | Chử Văn Lộc | Chờ nghiệm thu | 13/11/2026 | MVP | Git repository + README |
| [x] | Cài AR Foundation và chạy thử camera | Chử Văn Lộc | Chờ nghiệm thu | 13/11/2026 | MVP | AR sample APK |

## Tuần 2

| Xong | Nhiệm vụ | Thành viên | Trạng thái | Hạn | Ưu tiên | Sản phẩm bàn giao |
|---|---|---|---|---|---|---|
| [x] | Viết ScaleCalculator | Lê Anh Đức | Chờ nghiệm thu | 20/11/2026 | MVP | `ScaleCalculator.cs` |
| [x] | Tạo test scene khoảng cách | Lê Anh Đức | Chờ nghiệm thu | 20/11/2026 | MVP | ScaleTestScene + kết quả |
| [x] | Thử đọc GPS bằng LocationService | Lê Anh Đức | Chờ nghiệm thu | 20/11/2026 | MVP | `LocationServiceController.cs` |
| [x] | Tạo bộ 9 prefab cơ bản | Trần Huy Hoàng | Chờ nghiệm thu | 20/11/2026 | MVP | `Assets/Prefabs/Planets/` |
| [x] | Chuẩn hóa dữ liệu hành tinh | Trần Huy Hoàng | Chờ nghiệm thu | 20/11/2026 | MVP | `PlanetData.cs` + 9 ScriptableObjects |
| [x] | Làm bảng thông tin mẫu | Trần Huy Hoàng | Chờ nghiệm thu | 20/11/2026 | MVP | Planet Info Panel trong scene demo |
| [x] | Nhận diện mặt phẳng và AR Raycast | Chử Văn Lộc | Hoàn thành | 20/11/2026 | MVP | Scene AR Placement |
| [x] | Đặt Mặt Trời, Anchor và reset | Chử Văn Lộc | Hoàn thành | 20/11/2026 | MVP | `ARPlacementManager.cs` |
| [x] | Build prototype v0.1 | Chử Văn Lộc | Hoàn thành | 20/11/2026 | MVP | APK v0.1 |

## Tuần 3

| Xong | Nhiệm vụ | Thành viên | Trạng thái | Hạn | Ưu tiên | Sản phẩm bàn giao |
|---|---|---|---|---|---|---|
| [x] | Kết nối scale với hệ tọa độ AR | Lê Anh Đức | Chờ nghiệm thu | 27/11/2026 | MVP | `ScaleCalculator.cs` đã được dùng thật: `SolarSystemManager` gọi `CalculatePosition`, `SolarSystemScale` gọi `AuToMeters`. Chờ test trên máy. |
| [x] | Tính khoảng cách từ người dùng | Lê Anh Đức | Chờ nghiệm thu | 27/11/2026 | MVP | `Assets/Scripts/AR/DistanceTracker.cs` + `GeoMath.cs`: khoảng cách tới Mặt Trời theo ARCore, tự khám phá khi đi tới, đối chiếu GPS; hiển thị ở bảng GPS. Có EditMode test. Chờ đo T07. |
| [ ] | QA lần đầu và bug log | Lê Anh Đức | Đang làm | 27/11/2026 | MVP | Bug list B01–B09 từ rà soát mã: `docs/qa/bug-list.md`. **Còn:** tracking test log trên máy (`docs/qa/outdoor-test-report.md` mục 4). |
| [x] | Làm Start Menu và hướng dẫn | Trần Huy Hoàng | Chờ nghiệm thu | 27/11/2026 | MVP | Main Menu + Tutorial Panel |
| [x] | Bảng thông tin động và nhãn 3D | Trần Huy Hoàng | Chờ nghiệm thu | 27/11/2026 | MVP | `PlanetInfoPanel.cs` + 9 labels |
| [x] | Rà soát prefab và nội dung | Trần Huy Hoàng | Chờ nghiệm thu | 27/11/2026 | MVP | `docs/hoang/asset-content-audit.md` |
| [x] | Khởi tạo hệ hành tinh từ Mặt Trời | Chử Văn Lộc | Chờ nghiệm thu | 27/11/2026 | MVP | `Assets/Scripts/AR/SolarSystemManager.cs`: sinh 8 hành tinh dưới anchor Mặt Trời, vị trí theo `ScaleCalculator` + `SolarSystemScale` (1 m/AU). Đã merge vào `main`; chờ Lộc review + test trên máy. |
| [x] | Tích hợp chọn hành tinh và panel | Chử Văn Lộc | Chờ nghiệm thu | 27/11/2026 | MVP | ĐỔI: `PlanetPreviewSelector` chọn hành tinh theo hình chiếu màn hình (bán kính chạm tối thiểu 28 dp) + `UiPointer` chặn chạm xuyên UI, thay cho `PlanetInteraction.cs` dùng `Physics.Raycast`. Chạm trúng ngay cả Mặt Trời và hành tinh nhỏ. |
| [x] | Build bản tích hợp v0.2 | Chử Văn Lộc | Chờ nghiệm thu | 27/11/2026 | MVP | `Builds/Android/Solar-System-AR-v0.2.apk` (v0.2.0, code 4) build ngày 12/12. Chưa cài/test trên thiết bị thật. |

## Tuần 4

| Xong | Nhiệm vụ | Thành viên | Trạng thái | Hạn | Ưu tiên | Sản phẩm bàn giao |
|---|---|---|---|---|---|---|
| [ ] | Khảo sát và kiểm thử đường đi ngoài trời | Lê Anh Đức | Đang làm | 04/12/2026 | MVP | Mẫu báo cáo sẵn sàng: `docs/qa/outdoor-test-report.md`. **Còn:** đo thực địa. |
| [x] | Đánh giá GPS và Geospatial | Lê Anh Đức | Chờ nghiệm thu | 04/12/2026 | MVP | ĐỔI: `docs/gps-direction.md` — GPS chỉ để đối chiếu (cảnh báo trôi trong `DistanceTracker`), không đặt hành tinh; khoảng cách dùng ARCore. Geospatial/VPS: **bỏ khỏi beta** (`docs/qa/optional-features-evaluation.md`). |
| [ ] | Regression và báo cáo lỗi cuối tuần | Lê Anh Đức | Đang làm | 04/12/2026 | MVP | Test case T01–T10 + kết quả EditMode test: `docs/qa/test-cases-T01-T10.md`; backlog trong `bug-list.md`. **Còn:** chạy T01–T10 trên máy. |
| [x] | Tinh chỉnh giao diện và mô hình | Trần Huy Hoàng | Chờ nghiệm thu | 04/12/2026 | MVP | ĐỔI: 9 prefab đúng tỉ lệ (Root→Tilt→Body), texture Solar System Scope 2K (CC BY 4.0), trục nghiêng thật, vành Sao Thổ riêng. Sinh lại bằng `HoangContentSetup`. |
| [ ] | Thử nghiệm người dùng, cập nhật Figma | Trần Huy Hoàng | Đang làm | 04/12/2026 | MVP | Mẫu `docs/hoang/usability-review.md` + ảnh UI v0.9. **Còn:** 3–5 người dùng thử thật; Figma (nhóm dùng wireframe ASCII + ảnh chụp thay thế). |
| [x] | Chuẩn bị quiz và tiến độ khám phá | Trần Huy Hoàng | Chờ nghiệm thu | 04/12/2026 | Bổ sung | Quiz dataset + Discovery UI |
| [x] | Ổn định anchor và trạng thái AR | Chử Văn Lộc | Chờ nghiệm thu | 04/12/2026 | MVP | `SolarSystemManager.cs` tạo anchor riêng khi khoảng cách mô hình ≥ 4 m (mode Ngoài trời: Sao Mộc → Sao Hải Vương; mode Trong phòng: dùng chung anchor Mặt Trời) + cảnh báo tracking. |
| [x] | Sửa lỗi, tối ưu và tích hợp v0.3 | Chử Văn Lộc | Chờ nghiệm thu | 04/12/2026 | MVP | `Builds/Android/Solar-System-AR-v0.3.apk` (v0.3.0, code 5) build ngày 13/12. Chờ cài/test trên thiết bị thật. |
| [x] | Thử mũi tên điều hướng | Chử Văn Lộc | Chờ nghiệm thu | 04/12/2026 | Bổ sung | `Assets/Scripts/UI/ArrowIndicator.cs` + thanh điều hướng Canvas trong `SolarUiKit` (`ui_arrow.png`). |

## Tuần 5

| Xong | Nhiệm vụ | Thành viên | Trạng thái | Hạn | Ưu tiên | Sản phẩm bàn giao |
|---|---|---|---|---|---|---|
| [x] | Hoàn thiện scale và GPS tích hợp | Lê Anh Đức | Chờ nghiệm thu | 11/12/2026 | MVP | `ScaleCalculator` + `DistanceTracker` nối vào scene AR; xin quyền vị trí Android tường minh, chỉ khi đặt Mặt Trời; GPS status hiện khoảng cách ARCore + GPS + cảnh báo trôi. |
| [ ] | Đo tracking và kiểm thử khoảng cách MVP | Lê Anh Đức | Đang làm | 11/12/2026 | MVP | Bảng số đo sẵn (`docs/qa/outdoor-test-report.md` mục 2–3). **Còn:** đo thật với v0.9. |
| [ ] | Nghiệm thu 6 nhóm MVP | Lê Anh Đức | Đang làm | 11/12/2026 | MVP | `docs/qa/mvp-acceptance-matrix.md`: 6/6 có trong code, 0/6 nghiệm thu trên máy. **Còn:** chạy test case. |
| [x] | Hoàn thiện giao diện và trải nghiệm MVP | Trần Huy Hoàng | Chờ nghiệm thu | 11/12/2026 | MVP | ĐỔI: UI Canvas thống nhất (`SolarUiKit`) trong cảnh AR — HUD, Info Panel, Quiz, Menu/Tutorial, trạng thái AR, bảng GPS. Bỏ hoàn toàn OnGUI của Lộc/Đức. |
| [x] | Rà soát mô hình và nội dung giáo dục | Trần Huy Hoàng | Chờ nghiệm thu | 11/12/2026 | MVP | Texture thật + trục nghiêng + fact sheet có nguồn (NASA NSSDC) trong `docs/hoang/planet-data.md`. |
| [ ] | Kiểm tra UI trên máy và sửa vấn đề usability | Trần Huy Hoàng | Đang làm | 11/12/2026 | MVP | Đã sửa: vùng an toàn, nút DẪN ĐƯỜNG, dòng an toàn, tiêu đề co chữ; ảnh 9:16 / 20:9 / tablet: `docs/hoang/ui-checklist-v0.9.md`. **Còn:** kiểm tra trên máy thật. |
| [x] | Sửa lỗi AR chặn MVP | Chử Văn Lộc | Chờ nghiệm thu | 11/12/2026 | MVP | `ARPlacementManager.cs` (sửa race condition khi reset lúc đang tạo anchor, kiểm tra `ARSessionState.SessionTracking`) + `ApplicationManager.cs` ổn định. |
| [x] | Hoàn tất tích hợp MVP01–06 | Chử Văn Lộc | Chờ nghiệm thu | 11/12/2026 | MVP | Scene `ARPlacement.unity` tích hợp hai scale, anchor theo ngưỡng mét, tự quay + vuốt xoay, `ArrowIndicator`, `SolarUiKit`, `DistanceTracker` và GPS chẩn đoán. |
| [x] | Build và bàn giao APK MVP v0.4 | Chử Văn Lộc | Chờ nghiệm thu | 11/12/2026 | MVP | `Builds/Android/Solar-System-AR-v0.4.apk` (v0.4.0, code 7) build ngày 13/12 + commit & push lên `main`. |

## Tuần 6

| Xong | Nhiệm vụ | Thành viên | Trạng thái | Hạn | Ưu tiên | Sản phẩm bàn giao |
|---|---|---|---|---|---|---|
| [ ] | Regression beta trên thiết bị thật | Lê Anh Đức | Đang làm | 18/12/2026 | MVP | Bảng hồi quy nhiều lượt: `docs/qa/test-cases-T01-T10.md` mục 3. **Còn:** chạy trên máy. |
| [ ] | Kiểm thử và đánh giá tính năng mở rộng | Lê Anh Đức | Đang làm | 18/12/2026 | Bổ sung | Quyết định giữ / bỏ đã có: `docs/qa/optional-features-evaluation.md`. **Còn:** kết quả test trên máy. |
| [ ] | Nghiệm thu đóng băng MVP | Lê Anh Đức | Đang làm | 18/12/2026 | MVP | Biên bản + 8 giới hạn kỹ thuật: `docs/qa/qa-v0.9-freeze.md`. **Còn:** kết quả máy thật + chữ ký 3 thành viên. |
| [x] | Tinh chỉnh UX và mô hình cho beta | Trần Huy Hoàng | Chờ nghiệm thu | 18/12/2026 | MVP | UI v0.9 trong `SolarUiKit` (SafeAreaFitter, DẪN ĐƯỜNG, hướng dẫn an toàn); prefab giữ thang v0.4 đã chốt. |
| [x] | Quiz, phản tư tỉ lệ và bộ đếm khám phá | Trần Huy Hoàng | Chờ nghiệm thu | 18/12/2026 | Bổ sung | `QuizController` + 8 câu; cuối lượt hiện điểm và hai câu phản tư về tỉ lệ; “LÀM LẠI TỪ ĐẦU” reset câu/điểm; bộ đếm khám phá tăng cả khi đi tới hành tinh. |
| [x] | Chốt nội dung final và minh chứng UI | Trần Huy Hoàng | Chờ nghiệm thu | 18/12/2026 | MVP | `docs/hoang/credits-and-final-content.md` + `planet-data.md` + ảnh beta trong `docs/hoang/screenshots/`. |
| [ ] | Ổn định bản beta và xử lý lỗi nghiêm trọng | Chử Văn Lộc | Đang làm | 18/12/2026 | MVP | Đã sửa GPS fix/cảnh báo drift stale, chọn camera FPS, build pipeline và nhận diện plane (lọc plane ngang đang tracking, hướng dẫn quét, không để depth che lưới); 42/42 test + APK Android build đạt. **Còn:** cài lại và chụp xác minh T02 trên máy thật. |
| [x] | Điều hướng hành tinh có điều kiện | Chử Văn Lộc | Chờ nghiệm thu | 18/12/2026 | Bổ sung | `ArrowIndicator.cs` tự chọn thiên thể chưa khám phá kế tiếp theo AU + chạm thanh điều hướng (`ĐỔI ↻`) để đổi mục tiêu thủ công. |
| [x] | Đóng băng tính năng ngày 18/12 | Chử Văn Lộc | Hoàn thành | 18/12/2026 | MVP | Tag annotated `v0.9-beta` tại commit merge PR #5 (`381d73b`); release notes + checklist RC đã có; commit/tag đã đồng bộ `origin`. |

## Tuần 7

| Xong | Nhiệm vụ | Thành viên | Trạng thái | Hạn | Ưu tiên | Sản phẩm bàn giao |
|---|---|---|---|---|---|---|
| [ ] | Kiểm thử RC và hoàn thiện số liệu | Lê Anh Đức | Chưa cập nhật | 25/12/2026 | MVP | Final test report dự thảo |
| [ ] | Quay và biên tập video demo | Lê Anh Đức | Chưa cập nhật | 25/12/2026 | MVP | Video demo draft |
| [ ] | Rà soát minh chứng và đóng góp từng người | Lê Anh Đức | Chưa cập nhật | 25/12/2026 | MVP | Bảng minh chứng + bug closure |
| [ ] | Soạn phần báo cáo nội dung và thiết kế | Trần Huy Hoàng | Chưa cập nhật | 25/12/2026 | MVP | Báo cáo draft + minh họa |
| [ ] | Thiết kế slide và lời thuyết trình | Trần Huy Hoàng | Chưa cập nhật | 25/12/2026 | MVP | Slide 10–15 trang + phân vai |
| [ ] | Hoàn thiện kịch bản và hình ảnh demo | Trần Huy Hoàng | Chưa cập nhật | 25/12/2026 | MVP | Storyboard + user guide |
| [x] | Tạo bản Release Candidate | Chử Văn Lộc | Hoàn thành | 25/12/2026 | MVP | APK `v1.0.0-rc.1` (code 10), ARM64, 40/40 test, tag annotated `v1.0.0-rc.1`; SHA-256 trong release notes; source/tag đã đồng bộ `origin`. Test thiết bị vẫn mở. |
| [x] | Viết tài liệu kỹ thuật và README | Chử Văn Lộc | Hoàn thành | 25/12/2026 | MVP | `README.md` + `docs/technical-architecture.md` (sơ đồ module, build, release gate). |
| [x] | Chuẩn bị phần demo lập trình và backup | Chử Văn Lộc | Hoàn thành | 25/12/2026 | MVP | `docs/demo-technical-script.md`: luồng demo, logcat, lỗi thường gặp và APK dự phòng. |

## Tuần 8

| Xong | Nhiệm vụ | Thành viên | Trạng thái | Hạn | Ưu tiên | Sản phẩm bàn giao |
|---|---|---|---|---|---|---|
| [ ] | Kiểm tra cài đặt sạch và hồi quy final | Lê Anh Đức | Chưa cập nhật | 30/12/2026 | MVP | Final test report v1.0 |
| [ ] | Kiểm tra gói bàn giao và video cuối | Lê Anh Đức | Chưa cập nhật | 30/12/2026 | MVP | Checklist nộp + video final |
| [ ] | Tổng duyệt QA và câu hỏi bảo vệ | Lê Anh Đức | Chưa cập nhật | 30/12/2026 | MVP | Biên bản tổng duyệt + Q&A |
| [ ] | Chốt báo cáo chính thức | Trần Huy Hoàng | Chưa cập nhật | 30/12/2026 | MVP | Báo cáo final Word/PDF |
| [ ] | Chốt slide, hướng dẫn và nguồn tài nguyên | Trần Huy Hoàng | Chưa cập nhật | 30/12/2026 | MVP | Slides final + asset credits + user guide |
| [ ] | Tập thuyết trình và tổng duyệt kịch bản | Trần Huy Hoàng | Chưa cập nhật | 30/12/2026 | MVP | Kịch bản bảo vệ + câu hỏi dự kiến |
| [ ] | Build final và khóa source code | Chử Văn Lộc | Chờ QA + keystore | 30/12/2026 | MVP | Pipeline final v1.0.0 (code 11) có release gate; chỉ build/tag `v1.0` sau T01–T10, chữ ký nhóm và custom keystore. |
| [ ] | Đóng gói source, README và bộ nộp | Chử Văn Lộc | Hoàn thành RC, chờ final | 30/12/2026 | MVP | Gói RC gồm APK, source ZIP, build log và SHA-256 đã tạo bằng `scripts/package-release.ps1`; gói final chờ release gate. |
| [x] | Hỗ trợ nộp và chuẩn bị phương án demo | Chử Văn Lộc | Hoàn thành | 31/12/2026 | MVP | `docs/demo-technical-script.md` có phương án thiết bị, GPS, tracking và APK dự phòng. |

## Kết quả đã xác minh trên thiết bị

- [x] APK Android build và cài đặt thành công (v0.1).
- [x] AR Foundation và Google ARCore khởi tạo thành công.
- [x] Camera sau hiển thị đúng bằng OpenGLES3.
- [x] ARCore nhận diện và hiển thị mặt phẳng.
- [x] Bản `Builds/Android/Solar-System-AR-v0.3.apk` (v0.3.0, code 5) đã cài và kiểm tra trên thiết bị Android (`3c6e9baa`).
- [ ] Bản `Builds/Android/Solar-System-AR-v0.4.apk` (v0.4.0, code 7) đã build thành công ngày 13/12 (gồm anchor riêng `>= 5 AU`, cảnh báo tracking, `ArrowIndicator`, tự quay chuẩn Tây → Đông + nút `QUAY 1×` + vuốt xoay tay, UI Canvas `SolarUiKit`, GPS); chờ chạy nghiệm thu MVP01–06.
- [ ] Bản `Builds/Android/Solar-System-AR-v0.9.apk` (v0.9.0, code 8) build thành công 16/12 (có `DistanceTracker`, nút DẪN ĐƯỜNG, SafeAreaFitter, quiz 8 câu); 26/26 EditMode test đạt. **Chưa cài trên thiết bị.**
- [ ] Bản RC `v1.0.0-rc.1` (code 10) build thành công 18/12; 40/40 EditMode test, package/ARM64/checksum đạt. **Chưa có thiết bị để cài T01–T10; final còn thiếu release keystore.**
