# Release Candidate v1.0.0-rc.1

Phụ trách kỹ thuật: Chử Văn Lộc · Ngày chuẩn bị: 18/12/2026.

## Trạng thái tự động/local

| Hạng mục | Kết quả |
|---|---|
| Branch | `main` |
| Unity | `6000.6.0f1` |
| EditMode test | 40/40 đạt (18/12/2026) |
| Compiler | Không có C# error/warning |
| Package | `com.solarsystemar.app` |
| Version | `1.0.0-rc.1` / code `10` |
| APK | `Builds/Android/Solar-System-AR-v1.0.0-rc.1.apk` |
| Kiến trúc | ARM64 / IL2CPP |
| Kích thước | 47,445,703 byte |
| SHA-256 | `E944C2121580DBF2BECDCD03C590D9D0F0CF33A355853DBA87FEA576F0165C59` |
| Chữ ký | Android Debug certificate; RC nội bộ, chưa phải release key |
| Git | Commit/tag annotated `v1.0.0-rc.1` tạo local; chưa push |

## Sửa ổn định đưa vào RC

- Không giữ `HasLocationFix` khi location service chuyển sang `Stopped` hoặc `Initializing`.
- Xóa cảnh báo drift cũ khi GPS mất fix; không so sánh với tọa độ stale.
- Camera ưu tiên đúng target FPS trước độ phân giải; thử tối đa ba lần khi ARCore chưa trả cấu hình.
- Có test hồi quy cho trạng thái GPS và lựa chọn camera FPS.

## Kiểm tra thiết bị bắt buộc

Các mục dưới đây để trống cho đến khi có thiết bị; không suy diễn từ EditMode test:

- [ ] Cài sạch/cập nhật APK RC thành công.
- [ ] T01–T10 có kết quả trong `docs/qa/test-cases-T01-T10.md`.
- [ ] Ba lượt đặt/reset, không còn object/anchor cũ.
- [ ] Từ chối quyền GPS, tắt/bật GPS và **Thử lại** không treo app.
- [ ] Camera/tracking recovery được quan sát; ghi rõ FPS/depth có được thiết bị hỗ trợ hay không.
- [ ] UI trên notch/20:9 không bị che.
- [ ] Không còn lỗi S1/S2 mở.
- [ ] Nhóm quyết định/tạo release keystore cho APK final hoặc ghi rõ chỉ sideload nội bộ.

## Quy tắc tag

- `v0.9-beta`: mốc feature freeze beta.
- `v1.0.0-rc.1`: chỉ tạo sau khi APK RC build và kiểm tra metadata đạt.
- `v1.0`: chỉ tạo sau khi kiểm tra thiết bị và chữ ký nhóm hoàn tất.
- Push commit/tag là bước riêng; kiểm tra remote và dùng lệnh rõ ràng, không push ngầm.

## Đóng gói artifact

Sau khi build và tạo tag, chạy từ thư mục repository:

```powershell
.\scripts\package-release.ps1 `
  -VersionTag v1.0.0-rc.1 `
  -ApkPath .\Builds\Android\Solar-System-AR-v1.0.0-rc.1.apk `
  -BuildLogPath .\Logs\build-v1.0.0-rc.1-final.log
```

Script tạo source ZIP từ đúng tag, sao chép APK/log và sinh `SHA256SUMS.txt` trong
`Builds/Delivery/<tag>`. Thư mục này bị Git ignore; phải upload riêng lên kho bàn giao.
