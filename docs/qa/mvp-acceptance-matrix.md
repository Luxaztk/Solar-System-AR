# Ma trận nghiệm thu MVP01–06 (W5-D3)

Phụ trách: Lê Anh Đức · Cập nhật: 16/12/2026 · Bản: v0.9.0 (code 8).

Cột "Đã có trong code" chỉ xác nhận tính năng đã được hiện thực và nối vào scene. Cột "Nghiệm thu trên máy" là kết luận cuối cùng và chỉ điền sau khi chạy test case tương ứng.

| MVP | Yêu cầu (trang 01 Notion) | Đã có trong code (v0.9) | Bằng chứng tự động | Test case | Nghiệm thu trên máy |
|---|---|---|---|---|---|
| MVP01 | Mở camera, nhận diện mặt phẳng | Có: AR Foundation + ARCore, `ARPlaneManager` (ngang + dọc), trạng thái quét ở HUD | Scene build OK | T01, T02 | v0.3 đã chạy trên `3c6e9baa`; **v0.9 chưa test** |
| MVP02 | Đặt Mặt Trời, chọn hướng, đặt lại, không trùng | Có: `ARPlacementManager` (1 Mặt Trời / anchor), hướng theo camera, nút ĐẶT LẠI, sửa race khi reset | – | T03, T06 | Chưa test |
| MVP03 | Đúng tỉ lệ, đúng thứ tự, AU × m/AU | Có: `SolarSystemManager` + `ScaleCalculator` + `SolarSystemScale` (1 m/AU), anchor riêng ≥ 5 AU | `PlanetDataAndScaleTests`, `ScaleCalculatorTests` | T04 | Chưa test |
| MVP04 | 9 prefab, nhãn, chạm mở đúng bảng | Có: 9 prefab texture thật, nhãn 3D, chọn theo hình chiếu màn hình, `UiPointer` chặn chạm xuyên UI, nút DẪN ĐƯỜNG | `ArPlacementSceneTests.InfoPanel_HasGuideButtonAndArrowIndicator` | T05 | Chưa test |
| MVP05 | Khoảng cách theo toạ độ AR; GPS đọc được và hiện sai số | Có (mới ở v0.9): `DistanceTracker` – khoảng cách tới Mặt Trời theo ARCore, tự mở bảng khi đi tới hành tinh, đối chiếu GPS + cảnh báo trôi; xin quyền vị trí Android tường minh | `DistanceTrackerTests`, `GeoMathTests`, `ArPlacementSceneTests.DistanceTracker_IsWired` | T07, T09 | Chưa test |
| MVP06 | Hướng dẫn, thông báo lỗi tracking, đặt lại, APK cài được | Có: menu + 3 bước hướng dẫn + dòng an toàn, cảnh báo tracking (`ApplicationManager`), APK v0.9 | `QuizDataTests` (nội dung), build APK | T01, T08, T10 | Chưa test |

## Kết luận hiện tại

- 6/6 nhóm MVP **đã có trong code và đã nối vào scene AR**.
- 0/6 nhóm đã nghiệm thu trên thiết bị với v0.9. Cần buổi test trong nhà + ngoài trời theo `device-checklist-test-plan.md`.
- Các lỗi đã biết: xem `docs/qa/bug-list.md` (không có lỗi S1 đang mở).
