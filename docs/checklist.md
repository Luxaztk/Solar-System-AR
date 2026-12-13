# Solar System AR - Checklist & Roadmap

Cập nhật gần nhất: **13/12/2026**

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
| [ ] | Kiểm tra điện thoại và địa điểm | Lê Anh Đức | Đang làm | 13/11/2026 | MVP | Checklist thiết bị + test plan |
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
| [ ] | Tính khoảng cách từ người dùng | Lê Anh Đức | Chưa cập nhật | 27/11/2026 | MVP | `DistanceTracker.cs` + GPS Status |
| [ ] | QA lần đầu và bug log | Lê Anh Đức | Chưa cập nhật | 27/11/2026 | MVP | Tracking Test Log + bug list |
| [x] | Làm Start Menu và hướng dẫn | Trần Huy Hoàng | Chờ nghiệm thu | 27/11/2026 | MVP | Main Menu + Tutorial Panel |
| [x] | Bảng thông tin động và nhãn 3D | Trần Huy Hoàng | Chờ nghiệm thu | 27/11/2026 | MVP | `PlanetInfoPanel.cs` + 9 labels |
| [x] | Rà soát prefab và nội dung | Trần Huy Hoàng | Chờ nghiệm thu | 27/11/2026 | MVP | `docs/hoang/asset-content-audit.md` |
| [x] | Khởi tạo hệ hành tinh từ Mặt Trời | Chử Văn Lộc | Chờ nghiệm thu | 27/11/2026 | MVP | `Assets/Scripts/AR/SolarSystemManager.cs`: sinh 8 hành tinh dưới anchor Mặt Trời, vị trí theo `ScaleCalculator` + `SolarSystemScale` (1 m/AU). Đã merge vào `main`; chờ Lộc review + test trên máy. |
| [x] | Tích hợp chọn hành tinh và panel | Chử Văn Lộc | Chờ nghiệm thu | 27/11/2026 | MVP | ĐỔI: `PlanetPreviewSelector` chọn hành tinh theo hình chiếu màn hình (bán kính chạm tối thiểu 28 dp) + `UiPointer` chặn chạm xuyên UI, thay cho `PlanetInteraction.cs` dùng `Physics.Raycast`. Chạm trúng ngay cả Mặt Trời và hành tinh nhỏ. |
| [x] | Build bản tích hợp v0.2 | Chử Văn Lộc | Chờ nghiệm thu | 27/11/2026 | MVP | `Builds/Android/Solar-System-AR-v0.2.apk` (v0.2.0, code 4) build ngày 12/12. Chưa cài/test trên thiết bị thật. |

## Tuần 4

| Xong | Nhiệm vụ | Thành viên | Trạng thái | Hạn | Ưu tiên | Sản phẩm bàn giao |
|---|---|---|---|---|---|---|
| [ ] | Khảo sát và kiểm thử đường đi ngoài trời | Lê Anh Đức | Chưa cập nhật | 04/12/2026 | MVP | Outdoor Test Report |
| [ ] | Đánh giá GPS và Geospatial | Lê Anh Đức | Đang làm | 04/12/2026 | MVP | ĐỔI: `docs/gps-direction.md` — GPS chỉ để hiển thị/kiểm tra vị trí, không đặt hành tinh; khoảng cách dùng ARCore; Geospatial/VPS chỉ làm spike. Còn kiểm tra VPS tại địa điểm. |
| [ ] | Regression và báo cáo lỗi cuối tuần | Lê Anh Đức | Chưa cập nhật | 04/12/2026 | MVP | Test Case Report + backlog fix |
| [x] | Tinh chỉnh giao diện và mô hình | Trần Huy Hoàng | Chờ nghiệm thu | 04/12/2026 | MVP | ĐỔI: 9 prefab đúng tỉ lệ (Root→Tilt→Body), texture Solar System Scope 2K (CC BY 4.0), trục nghiêng thật, vành Sao Thổ riêng. Sinh lại bằng `HoangContentSetup`. |
| [ ] | Thử nghiệm người dùng, cập nhật Figma | Trần Huy Hoàng | Đang làm | 04/12/2026 | MVP | Usability feedback + screenshot |
| [x] | Chuẩn bị quiz và tiến độ khám phá | Trần Huy Hoàng | Chờ nghiệm thu | 04/12/2026 | Bổ sung | Quiz dataset + Discovery UI |
| [x] | Ổn định anchor và trạng thái AR | Chử Văn Lộc | Chờ nghiệm thu | 04/12/2026 | MVP | `SolarSystemManager.cs` tạo `ARAnchor` riêng cho hành tinh `>= 5 AU` (Sao Mộc → Sao Hải Vương) + `ApplicationManager.cs` & `ARStatusView.cs` cảnh báo khi tracking kém và giữ màn hình sáng. |
| [x] | Sửa lỗi, tối ưu và tích hợp v0.3 | Chử Văn Lộc | Chờ nghiệm thu | 04/12/2026 | MVP | `Builds/Android/Solar-System-AR-v0.3.apk` (v0.3.0, code 5) build ngày 13/12. Chờ cài/test trên thiết bị thật. |
| [x] | Thử mũi tên điều hướng | Chử Văn Lộc | Chờ nghiệm thu | 04/12/2026 | Bổ sung | `Assets/Scripts/UI/ArrowIndicator.cs` + thanh điều hướng Canvas trong `SolarUiKit` (`ui_arrow.png`). |

## Tuần 5

| Xong | Nhiệm vụ | Thành viên | Trạng thái | Hạn | Ưu tiên | Sản phẩm bàn giao |
|---|---|---|---|---|---|---|
| [ ] | Hoàn thiện scale và GPS tích hợp | Lê Anh Đức | Chưa cập nhật | 11/12/2026 | MVP | `ScaleCalculator` / `DistanceTracker` / GPS status |
| [ ] | Đo tracking và kiểm thử khoảng cách MVP | Lê Anh Đức | Chưa cập nhật | 11/12/2026 | MVP | Bảng số đo + test log v0.4 |
| [ ] | Nghiệm thu 6 nhóm MVP | Lê Anh Đức | Chưa cập nhật | 11/12/2026 | MVP | Ma trận MVP01–06 + bug list |
| [x] | Hoàn thiện giao diện và trải nghiệm MVP | Trần Huy Hoàng | Chờ nghiệm thu | 11/12/2026 | MVP | ĐỔI: UI Canvas thống nhất (`SolarUiKit`) trong cảnh AR — HUD, Info Panel, Quiz, Menu/Tutorial, trạng thái AR, bảng GPS. Bỏ hoàn toàn OnGUI của Lộc/Đức. |
| [x] | Rà soát mô hình và nội dung giáo dục | Trần Huy Hoàng | Chờ nghiệm thu | 11/12/2026 | MVP | Texture thật + trục nghiêng + fact sheet có nguồn (NASA NSSDC) trong `docs/hoang/planet-data.md`. |
| [ ] | Kiểm tra UI trên máy và sửa vấn đề usability | Trần Huy Hoàng | Chưa cập nhật | 11/12/2026 | MVP | Checklist UI + bản cập nhật |
| [x] | Sửa lỗi AR chặn MVP | Chử Văn Lộc | Chờ nghiệm thu | 11/12/2026 | MVP | `ARPlacementManager.cs` (sửa race condition khi reset lúc đang tạo anchor, kiểm tra `ARSessionState.SessionTracking`) + `ApplicationManager.cs` ổn định. |
| [x] | Hoàn tất tích hợp MVP01–06 | Chử Văn Lộc | Chờ nghiệm thu | 11/12/2026 | MVP | Scene `ARPlacement.unity` tích hợp AR 1 m/AU, anchor riêng `>= 5 AU`, tự quay chuẩn Tây → Đông + nút `QUAY 1×` + vuốt xoay tay, `ArrowIndicator`, `SolarUiKit`, GPS. (Chờ Đức bổ sung `DistanceTracker.cs`.) |
| [x] | Build và bàn giao APK MVP v0.4 | Chử Văn Lộc | Chờ nghiệm thu | 11/12/2026 | MVP | `Builds/Android/Solar-System-AR-v0.4.apk` (v0.4.0, code 7) build ngày 13/12 + commit & push lên `main`. |

## Tuần 6

| Xong | Nhiệm vụ | Thành viên | Trạng thái | Hạn | Ưu tiên | Sản phẩm bàn giao |
|---|---|---|---|---|---|---|
| [ ] | Regression beta trên thiết bị thật | Lê Anh Đức | Chưa cập nhật | 18/12/2026 | MVP | Regression log nhiều lượt |
| [ ] | Kiểm thử và đánh giá tính năng mở rộng | Lê Anh Đức | Chưa cập nhật | 18/12/2026 | Bổ sung | Kết quả test optional / quyết định giữ bỏ |
| [ ] | Nghiệm thu đóng băng MVP | Lê Anh Đức | Chưa cập nhật | 18/12/2026 | MVP | Biên bản QA v0.9 + giới hạn kỹ thuật |
| [ ] | Tinh chỉnh UX và mô hình cho beta | Trần Huy Hoàng | Chưa cập nhật | 18/12/2026 | MVP | UI/Prefabs v0.9 |
| [x] | Quiz và bộ đếm khám phá nếu đủ thời gian | Trần Huy Hoàng | Chờ nghiệm thu | 18/12/2026 | Bổ sung | `QuizManager` + câu hỏi + UI tiến độ |
| [ ] | Chốt nội dung final và minh chứng UI | Trần Huy Hoàng | Đang làm | 18/12/2026 | MVP | Fact sheet + asset credits + screenshot beta |
| [ ] | Ổn định bản beta và xử lý lỗi nghiêm trọng | Chử Văn Lộc | Chưa cập nhật | 18/12/2026 | MVP | APK beta v0.9 (core) |
| [x] | Điều hướng hành tinh có điều kiện | Chử Văn Lộc | Chờ nghiệm thu | 18/12/2026 | Bổ sung | `ArrowIndicator.cs` tự chọn thiên thể chưa khám phá kế tiếp theo AU + chạm thanh điều hướng (`ĐỔI ↻`) để đổi mục tiêu thủ công. |
| [ ] | Đóng băng tính năng ngày 18/12 | Chử Văn Lộc | Chưa cập nhật | 18/12/2026 | MVP | Tag beta v0.9 + release notes |

## Tuần 7

| Xong | Nhiệm vụ | Thành viên | Trạng thái | Hạn | Ưu tiên | Sản phẩm bàn giao |
|---|---|---|---|---|---|---|
| [ ] | Kiểm thử RC và hoàn thiện số liệu | Lê Anh Đức | Chưa cập nhật | 25/12/2026 | MVP | Final test report dự thảo |
| [ ] | Quay và biên tập video demo | Lê Anh Đức | Chưa cập nhật | 25/12/2026 | MVP | Video demo draft |
| [ ] | Rà soát minh chứng và đóng góp từng người | Lê Anh Đức | Chưa cập nhật | 25/12/2026 | MVP | Bảng minh chứng + bug closure |
| [ ] | Soạn phần báo cáo nội dung và thiết kế | Trần Huy Hoàng | Chưa cập nhật | 25/12/2026 | MVP | Báo cáo draft + minh họa |
| [ ] | Thiết kế slide và lời thuyết trình | Trần Huy Hoàng | Chưa cập nhật | 25/12/2026 | MVP | Slide 10–15 trang + phân vai |
| [ ] | Hoàn thiện kịch bản và hình ảnh demo | Trần Huy Hoàng | Chưa cập nhật | 25/12/2026 | MVP | Storyboard + user guide |
| [ ] | Tạo bản Release Candidate | Chử Văn Lộc | Chưa cập nhật | 25/12/2026 | MVP | APK RC + Git tag |
| [ ] | Viết tài liệu kỹ thuật và README | Chử Văn Lộc | Chưa cập nhật | 25/12/2026 | MVP | README + sơ đồ module |
| [ ] | Chuẩn bị phần demo lập trình và backup | Chử Văn Lộc | Chưa cập nhật | 25/12/2026 | MVP | Kịch bản demo kỹ thuật + APK dự phòng |

## Tuần 8

| Xong | Nhiệm vụ | Thành viên | Trạng thái | Hạn | Ưu tiên | Sản phẩm bàn giao |
|---|---|---|---|---|---|---|
| [ ] | Kiểm tra cài đặt sạch và hồi quy final | Lê Anh Đức | Chưa cập nhật | 30/12/2026 | MVP | Final test report v1.0 |
| [ ] | Kiểm tra gói bàn giao và video cuối | Lê Anh Đức | Chưa cập nhật | 30/12/2026 | MVP | Checklist nộp + video final |
| [ ] | Tổng duyệt QA và câu hỏi bảo vệ | Lê Anh Đức | Chưa cập nhật | 30/12/2026 | MVP | Biên bản tổng duyệt + Q&A |
| [ ] | Chốt báo cáo chính thức | Trần Huy Hoàng | Chưa cập nhật | 30/12/2026 | MVP | Báo cáo final Word/PDF |
| [ ] | Chốt slide, hướng dẫn và nguồn tài nguyên | Trần Huy Hoàng | Chưa cập nhật | 30/12/2026 | MVP | Slides final + asset credits + user guide |
| [ ] | Tập thuyết trình và tổng duyệt kịch bản | Trần Huy Hoàng | Chưa cập nhật | 30/12/2026 | MVP | Kịch bản bảo vệ + câu hỏi dự kiến |
| [ ] | Build final và khóa source code | Chử Văn Lộc | Chưa cập nhật | 30/12/2026 | MVP | APK final + tag v1.0 |
| [ ] | Đóng gói source, README và bộ nộp | Chử Văn Lộc | Chưa cập nhật | 30/12/2026 | MVP | Thư mục bàn giao kỹ thuật |
| [ ] | Hỗ trợ nộp và chuẩn bị phương án demo | Chử Văn Lộc | Chưa cập nhật | 31/12/2026 | MVP | Checklist nộp và demo dự phòng |

## Kết quả đã xác minh trên thiết bị

- [x] APK Android build và cài đặt thành công (v0.1).
- [x] AR Foundation và Google ARCore khởi tạo thành công.
- [x] Camera sau hiển thị đúng bằng OpenGLES3.
- [x] ARCore nhận diện và hiển thị mặt phẳng.
- [x] Bản `Builds/Android/Solar-System-AR-v0.3.apk` (v0.3.0, code 5) đã cài và kiểm tra trên thiết bị Android (`3c6e9baa`).
- [ ] Bản `Builds/Android/Solar-System-AR-v0.4.apk` (v0.4.0, code 7) đã build thành công ngày 13/12 (gồm anchor riêng `>= 5 AU`, cảnh báo tracking, `ArrowIndicator`, tự quay chuẩn Tây → Đông + nút `QUAY 1×` + vuốt xoay tay, UI Canvas `SolarUiKit`, GPS); chờ Đức tích hợp `DistanceTracker.cs` và chạy nghiệm thu MVP01–06.
