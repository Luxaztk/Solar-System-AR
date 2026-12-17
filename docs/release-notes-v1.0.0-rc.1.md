# Solar System AR – Release Candidate v1.0.0-rc.1

Ngày build: 18/12/2026 · package `com.solarsystemar.app` · versionCode `10`.

## Thay đổi so với beta v0.9.1

- Xóa location fix cũ khi GPS chuyển sang `Stopped`/`Initializing`.
- Xóa cảnh báo drift khỏi HUD khi GPS mất dữ liệu; không tiếp tục so với tọa độ stale.
- Camera ưu tiên đúng target FPS trước độ phân giải; tránh chọn 90/120 fps khi target là 60 fps.
- Thử lấy cấu hình camera tối đa ba frame trước khi giữ mặc định.
- Build RC/final dùng version/path cố định và không tự tái sinh scene hoặc ghi đè ảnh UI.
- Bổ sung README kỹ thuật, kiến trúc module, release gate và kịch bản demo/fallback.

## Kết quả local

- Unity `6000.6.0f1`: EditMode **40/40 passed**.
- Android build: **Success**, IL2CPP, ARM64, OpenGLES3.
- APK: `Builds/Android/Solar-System-AR-v1.0.0-rc.1.apk`.
- Kích thước: `47,445,703` byte.
- SHA-256: `E944C2121580DBF2BECDCD03C590D9D0F0CF33A355853DBA87FEA576F0165C59`.
- Manifest: min SDK 29, target SDK 36, `versionName=1.0.0-rc.1`, `versionCode=10`.
- ABI: `arm64-v8a` (`libil2cpp.so`, `libunity.so`).

## Release gate còn mở

- Chưa có thiết bị kết nối tại thời điểm build; chưa cài/chạy T01–T10.
- APK dùng Android Debug certificate, chỉ phù hợp RC nội bộ/sideload. Final cần quyết định khóa ký phát hành của nhóm.
- Chưa có chữ ký đóng băng của ba thành viên.
- Vì vậy chưa được gắn tag `v1.0` hoặc gọi là bản final.
