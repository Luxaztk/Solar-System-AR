# Kiến trúc kỹ thuật Solar System AR

Phụ trách: Chử Văn Lộc · Phiên bản tài liệu: 18/12/2026 · Áp dụng từ `v1.0.0-rc.1`.

## 1. Kiến trúc module

```text
ARSession / XROrigin
├─ ApplicationManager
│  ├─ theo dõi trạng thái ARCore / ARKit qua AR Foundation
│  └─ chọn camera FPS phù hợp
├─ ARPlacementManager
│  ├─ raycast mặt phẳng ngang
│  ├─ tạo anchor Mặt Trời
│  └─ reset placement
├─ SolarSystemManager
│  ├─ sinh 8 hành tinh từ PlanetData
│  ├─ áp dụng SolarSystemScale
│  └─ quản lý anchor riêng cho hành tinh xa
└─ DistanceTracker
   ├─ khoảng cách camera ↔ thiên thể theo ARCore
   ├─ khám phá bằng cách đi tới
   └─ đối chiếu ARCore với GPS

PlanetData + SolarSystemScale
├─ ScaleCalculator / GeoMath
├─ PlanetRuntimeView
└─ PlanetInfoPanel

Solar UI
├─ AppMenuController / ScaleModeSelector
├─ ARStatusView / ArrowIndicator
├─ PlanetPreviewSelector / PlanetRotationController
├─ DiscoveryProgressController / QuizController
└─ LocationDiagnosticsView / SafeAreaFitter
```

## 2. Luồng runtime chính

1. `ApplicationManager` giữ màn hình sáng, theo dõi ARSession và chọn cấu hình camera gần FPS mục tiêu nhất.
2. `ARPlacementManager` dò mặt phẳng ngang và nhận chạm trong polygon của plane.
3. Anchor Mặt Trời được tạo; `SolarSystemManager` nhận `SunPlaced`, sinh hệ hành tinh theo hướng nhìn ngang của camera.
4. `SolarSystemScale` quyết định chế độ trong phòng (nén căn bậc hai) hoặc ngoài trời (1 m/AU).
5. `PlanetPreviewSelector` mở bảng thông tin khi chạm; `DistanceTracker` gọi cùng luồng chọn khi người dùng đi tới thiên thể.
6. GPS chỉ là chẩn đoán sai lệch. GPS không thay đổi transform hoặc anchor của hành tinh.
7. Reset hoặc đổi chế độ tỉ lệ hủy hệ hiện tại và yêu cầu đặt Mặt Trời lại.

## 3. Dữ liệu và nguồn sự thật

- `Assets/Data/Planets/*.asset`: dữ liệu 9 thiên thể.
- `Assets/Data/SolarSystemScale*.asset`: kích thước, khoảng cách, bán kính khám phá và ngưỡng anchor.
- `Assets/Data/quiz.vi.json`: bộ câu hỏi.
- `Assets/Scenes/ARPlacement.unity`: scene Android đầu tiên và scene phát hành.
- Không ghi lại AU hoặc kích thước hành tinh trong controller/UI.

## 4. Build và kiểm thử

Editor bắt buộc: Unity `6000.6.0f1`, Android Build Support, ARM64, OpenGLES3.

```powershell
# EditMode test
& 'K:\Unity\Editors\6000.6.0f1\Editor\Unity.exe' `
  -batchmode -nographics -projectPath 'K:\AR\Solar-System-AR' `
  -runTests -testPlatform EditMode `
  -testResults "$env:TEMP\solar-system-ar-editmode.xml" `
  -logFile "$env:TEMP\solar-system-ar-editmode.log"

# Release Candidate
& 'K:\Unity\Editors\6000.6.0f1\Editor\Unity.exe' `
  -batchmode -nographics -quit -projectPath 'K:\AR\Solar-System-AR' `
  -executeMethod SolarSystemAR.Editor.ARPlacementSceneSetup.BuildAndroidReleaseCandidate `
  -logFile 'Logs\build-v1.0.0-rc.1.log'
```

Final dùng menu **Solar System AR → Build Android Final v1.0.0** hoặc method
`SolarSystemAR.Editor.ARPlacementSceneSetup.BuildAndroidFinal` sau khi release gate đạt.
Final build sẽ từ chối chạy nếu chưa cấu hình custom keystore/key alias. Với batch mode,
đặt `SOLAR_SYSTEM_AR_FINAL_APPROVED=1` chỉ sau khi T01–T10 đạt và ba thành viên ký.

## 5. Release gate

Không gắn tag `v1.0` nếu thiếu một trong các điều kiện:

- EditMode test đạt 100%, không có compiler error.
- APK RC build thành công; package/version/ARM64 được kiểm tra bằng `apkanalyzer` hoặc `aapt`.
- T01–T10 đã chạy trên thiết bị ARCore thật và không còn lỗi S1/S2 mở.
- GPS bị từ chối/tắt không làm app treo hoặc dùng fix cũ.
- Scene đặt/reset được ít nhất ba lượt; tracking recovery và safe area đã quan sát trực tiếp.
- Ba thành viên ký biên bản đóng băng trong `docs/qa/qa-v0.9-freeze.md` (hoặc biên bản final thay thế).

## 6. Giới hạn kỹ thuật

- Plane detection, depth occlusion, camera FPS và GPS phụ thuộc khả năng thiết bị/ARCore.
- EditMode test không chứng minh tracking, quyền Android, UI notch hoặc hành vi ngoài trời.
- Android dùng ARCore 6.7.1; iOS dùng ARKit 6.7.1, iOS 15+, bundle `com.solarsystemar.app`. Cấu hình Editor trên Windows không thay thế build Xcode, ký ứng dụng và nghiệm thu trên iPhone thật theo `docs/qa/ios-device-test-plan.md`.
- Chế độ trong phòng nén khoảng cách, không đúng tỉ lệ tương đối.
- Chế độ ngoài trời cần tuyến an toàn khoảng 32 m và người hỗ trợ quan sát.
