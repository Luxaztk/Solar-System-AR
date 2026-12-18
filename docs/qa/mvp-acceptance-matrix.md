# Ma trận nghiệm thu MVP01–06 (W5-D3)

Phụ trách: Lê Anh Đức · Cập nhật kỹ thuật: 18/12/2026 · Bản: v1.0.0-rc.1 (code 10).

Cột "Đã có trong code" chỉ xác nhận tính năng đã được hiện thực và nối vào scene. Cột "Nghiệm thu trên máy" là kết luận cuối cùng và chỉ điền sau khi chạy test case tương ứng.

| MVP | Yêu cầu (trang 01 Notion) | Đã có trong code (RC) | Bằng chứng tự động | Test case | Nghiệm thu trên máy |
|---|---|---|---|---|---|
| MVP01 | Mở camera, nhận diện mặt phẳng | Có: AR Foundation + ARCore, `ARPlaneManager` chỉ dò mặt phẳng ngang, trạng thái quét ở HUD | Scene build OK | T01, T02 | v0.3 từng chạy trên thiết bị; **RC chưa test** |
| MVP02 | Đặt Mặt Trời, chọn hướng, đặt lại, không trùng | Có: `ARPlacementManager` (1 Mặt Trời / anchor), hướng theo camera, nút ĐẶT LẠI, sửa race khi reset | – | T03, T06 | Chưa test |
| MVP03 | Đúng tỉ lệ, đúng thứ tự, AU × m/AU | Có hai mode: **Ngoài trời** 1 m/AU; **Trong phòng** nén √AU. T04 phải chọn Ngoài trời. Anchor riêng dùng cho khoảng cách ≥ 4 m | `PlanetDataAndScaleTests`, `ScaleCalculatorTests` | T04 | Chưa test |
| MVP04 | 9 prefab, nhãn, chạm mở đúng bảng | Có: 9 prefab texture thật, nhãn 3D, chọn theo hình chiếu màn hình, `UiPointer` chặn chạm xuyên UI, nút DẪN ĐƯỜNG | `ArPlacementSceneTests.InfoPanel_HasGuideButtonAndArrowIndicator` | T05 | Chưa test |
| MVP05 | Khoảng cách theo toạ độ AR; GPS đọc được và hiện sai số | Có: `DistanceTracker` – khoảng cách ARCore, tự mở bảng khi đi tới, cảnh báo trôi; không giữ fix/cảnh báo cũ khi GPS dừng | `DistanceTrackerTests`, `GeoMathTests`, `RuntimeStateRegressionTests`, scene wiring | T07, T09 | Chưa test |
| MVP06 | Hướng dẫn, thông báo lỗi tracking, đặt lại, APK cài được | Có: menu + hướng dẫn an toàn, cảnh báo tracking, camera target FPS có fallback, APK RC build thành công | `QuizDataTests`, `RuntimeStateRegressionTests`, build APK | T01, T08, T10 | Chưa test |

## Kết luận hiện tại

- 6/6 nhóm MVP **đã có trong code và đã nối vào scene AR**.
- 0/6 nhóm đã nghiệm thu trên thiết bị với RC. Cần buổi test trong nhà + ngoài trời theo `device-checklist-test-plan.md`.
- Các lỗi đã biết: xem `docs/qa/bug-list.md` (không có lỗi S1 đang mở).
