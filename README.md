# Solar System at Scale — Solar System AR

Ứng dụng AR Foundation dùng mô hình tỉ lệ khoảng cách để đặt và khám phá Hệ Mặt Trời trong không gian thực.

## Trạng thái hiện tại

- Beta hiện tại: **v0.9.1**; pipeline RC: **v1.0.0-rc.1**.
- Unity **6000.6.0f1**, AR Foundation/ARCore **6.7.1**, URP, IL2CPP/ARM64/OpenGLES3.
- Package Android: `com.solarsystemar.app`, min SDK 29.
- Android dùng ARCore; cấu hình iOS dùng ARKit, bundle `com.solarsystemar.app`, iOS 15 trở lên.
- Scene phát hành `Assets/Scenes/ARPlacement.unity`: plane ngang, raycast, anchor/reset,
  ba chế độ tỉ lệ, điều hướng, khám phá, quiz/phản tư và chẩn đoán GPS.
- EditMode test kiểm tra phép tính, dữ liệu và wiring scene. Tracking/GPS/UI trên thiết bị
  vẫn phải chạy theo `docs/qa/test-cases-T01-T10.md`.

## Yêu cầu

- Unity Hub
- Unity Editor `6000.6.0f1`
- Android Build Support gồm SDK, NDK và OpenJDK
- Thiết bị Android hỗ trợ ARCore, bật USB debugging
- Để build iOS: macOS, Xcode và iPhone/iPad hỗ trợ ARKit; bản iOS vẫn phải nghiệm thu trên thiết bị thật
- Git LFS

## Mở dự án lần đầu

1. Clone repository và chạy `git lfs pull`.
2. Trong Unity Hub, chọn **Add > Add project from disk** và mở thư mục repository.
3. Chờ Unity khôi phục package và import asset.
4. Mở **Edit > Project Settings > XR Plug-in Management > Android** và bật **ARCore**.
5. Chuyển build target sang Android trong **File > Build Profiles**.
6. Kết nối thiết bị ARCore rồi dùng **Build And Run** để xác nhận camera.

> Không commit các thư mục sinh tự động như `Library`, `Temp`, `Logs`, `Obj`, `Build` và `UserSettings`.

## Cấu trúc thư mục

```text
Assets/
├── Art/
│   ├── Materials/
│   ├── Models/
│   └── Textures/
├── Audio/
├── Prefabs/
├── Scenes/
├── Scripts/
│   ├── AR/
│   ├── Core/
│   └── UI/
└── Settings/
Packages/
ProjectSettings/
```

Kiến trúc module và release gate: [`docs/technical-architecture.md`](docs/technical-architecture.md).

## Chạy test và build

Trong Unity:

- **Window → General → Test Runner → EditMode → Run All**.
- **Solar System AR → Build Android Beta v0.9.1**.
- **Solar System AR → Build Android Release Candidate v1.0.0-rc.1**.
- Chỉ dùng **Build Android Final v1.0.0** sau khi release gate đạt.

Batch mode và câu lệnh đầy đủ nằm trong [`docs/technical-architecture.md`](docs/technical-architecture.md).
Kịch bản trình diễn và phương án APK dự phòng nằm trong
[`docs/demo-technical-script.md`](docs/demo-technical-script.md).

Đóng gói APK, source theo tag, build log và SHA-256:

```powershell
.\scripts\package-release.ps1 -VersionTag v1.0.0-rc.1 `
  -ApkPath .\Builds\Android\Solar-System-AR-v1.0.0-rc.1.apk `
  -BuildLogPath .\Logs\build-v1.0.0-rc.1-final.log
```

Build final yêu cầu custom keystore. Batch mode còn yêu cầu biến
`SOLAR_SYSTEM_AR_FINAL_APPROVED=1`, chỉ đặt sau khi T01–T10 và chữ ký nhóm hoàn tất.

## Lộ trình MVP

1. Thiết lập Unity, Android, repository và camera AR.
2. Nhận diện mặt phẳng, AR Raycast, đặt Mặt Trời, anchor và reset.
3. Khởi tạo hệ hành tinh, chọn hành tinh và hiển thị panel thông tin.
4. Ổn định anchor/trạng thái, sửa lỗi, tối ưu và thử chỉ dẫn hướng.

Roadmap chi tiết và phân công: [`docs/checklist.md`](docs/checklist.md).

## Nội dung nhánh Hoang (tuần 1–4)

- Scene nghiệm thu: `Assets/Scenes/HoangFeatureDemo.unity`.
- Dữ liệu chuẩn hóa: `Assets/Data/Planets/` và `Assets/Data/quiz.vi.json`.
- Bộ 9 prefab: `Assets/Prefabs/Planets/`.
- UI: Start Menu, Tutorial, Planet Info Panel, nhãn 3D, Discovery Progress và Quiz.
- Tài liệu yêu cầu, user flow, dữ liệu, asset audit và usability review: `docs/hoang/`.

Mở scene demo và bấm Play để thử menu; sau khi bỏ qua hướng dẫn, chạm vào một hành tinh để mở panel thông tin. Có thể tái tạo toàn bộ asset bằng menu **Solar System AR > Generate Hoang Week 1-4 Content**.

## Quy ước Git

- Nhánh chính: `main`
- Nhánh tính năng: `feature/<ten-tinh-nang>`
- Commit ngắn gọn, ví dụ: `feat: add AR placement scene`
- Asset nhị phân lớn được quản lý bằng Git LFS.

## Nội Dung nhánh Đức tuần 2

- Hoàn thiện [`ScaleCalculator.cs`](Assets/Scripts/Core/ScaleCalculator.cs): đổi AU sang mét và tính vị trí theo hướng ngang đã chuẩn hóa.
- Tạo scene [`ScaleTest.unity`](Assets/Scenes/ScaleTest.unity) với 8 hành tinh trên cùng trục; báo cáo [`scale-test-report.md`](docs/scale-test-report.md) ghi nhận 24/24 phép đối chiếu `Transform.position` đạt với gốc, hướng và scale khác nhau.
- Hoàn thiện [`LocationServiceController.cs`](Assets/Scripts/Core/LocationServiceController.cs): yêu cầu quyền vị trí và hiển thị trạng thái, lat/lon, accuracy, timeout cùng thông báo lỗi. Kiểm thử GPS trên điện thoại vẫn chờ thiết bị Android.
