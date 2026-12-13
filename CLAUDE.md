# CLAUDE.md — Hướng dẫn cho Claude khi làm việc trong repo này

## Dự án
Plugin Microsoft Word (VSTO, .NET Framework 4.8) dùng để:
1. Nạp nhanh các mẫu tài liệu.
2. Kiểm tra thể thức văn bản theo **Nghị định 30/2020/NĐ-CP, Phụ lục I**.
3. Gợi ý sửa lỗi, người dùng chọn **Sửa** hoặc **Bỏ qua**.
4. Giao diện **tiếng Việt**.

## Ràng buộc bắt buộc
- **Word 2016 và Word 2019** (Office 16.0). Dùng PIA `Microsoft.Office.Interop.Word` 15.0.4797.1004. Không dùng API chỉ có trong phiên bản mới hơn 2019.
- **Chạy offline hoàn toàn.** Được phép kiểm tra và tải bản cập nhật khi có mạng (ClickOnce). Không được phụ thuộc internet lúc chạy.
- **Không dùng CDN** cho script hay font. Mọi tài nguyên đóng gói trong assembly hoặc trong thư mục cài đặt.
- **Không đưa thông tin cá nhân** (tên, email, đường dẫn máy cá nhân) vào code, log hay tài liệu gửi ra ngoài.
- **Không đưa tên model AI** vào commit message, code comment hay tài liệu repo. Commit message dùng dòng `Co-Authored-By` và `Claude-Session` theo quy định của phiên làm việc.

## Cấu trúc repo
| Đường dẫn | Vai trò |
|---|---|
| `WordAddin.Core/` | Lõi kiểm tra thể thức. Không phụ thuộc Office. Build và test được trên CI. |
| `WordAddin/` | Add-in VSTO: `ThisAddIn`, `Ribbon`, `Globals`. Cần lớp sinh từ Visual Studio. |
| `.github/workflows/release.yml` | Build Core, build và publish VSTO, tạo Release khi có tag `v*`. |
| `docs/FUNCTION_MAP.md` | Bản đồ mọi lớp và hàm, kèm mô tả. Phải cập nhật khi thêm hoặc đổi hàm. |
| `docs/BUILD_ERRORS.md` | Các lỗi build hay gặp và cách sửa, gồm các giá trị hardcode. |

## Quy ước viết code
1. **Mọi lớp, hàm, thuộc tính public và internal đều có XML doc comment** (`/// <summary>`). Phần mô tả và tham số viết bằng tiếng Việt. Tên identifier dùng tiếng Anh.
2. **Mỗi file có một đoạn mô tả** ở đầu lớp hoặc ngay trên khai báo chính, nói rõ file làm gì và phụ thuộc vào đâu.
3. **Không sửa tay** file do Visual Studio sinh ra (ví dụ `ThisAddIn.Designer.cs` trong project thật). Ghi chú nếu cần thay đổi.
4. **Giá trị thể thức chỉ nằm trong** `WordAddin.Core/Rules/DecreeSpec.cs`. Không hardcode số lề, cỡ chữ ở chỗ khác.
5. **Hàm kiểm tra phải thuần** (không gọi Word, không đọc file). Phần gọi Word nằm trong `WordAddin/`.
6. **Thông báo lỗi người dùng** dùng tiếng Việt, và mỗi lỗi có `Code` ổn định (ví dụ `MARGIN_TOP`, `FONT_NAME`).
7. Không thêm thư viện bên ngoài nếu chưa cần. Mỗi thư viện thêm vào phải có lý do và ghi vào `packages.config`.

## Quy trình khi thay đổi code
- Sau khi sửa hàm, cập nhật `docs/FUNCTION_MAP.md` cùng commit.
- Nếu gặp lỗi build mới và đã biết cách sửa, thêm vào `docs/BUILD_ERRORS.md`.
- Chạy build Core trước: `msbuild WordAddin.Core/WordAddin.Core.csproj /p:Configuration=Release`.
- Chỉ push khi người dùng yêu cầu. Không tạo Pull Request nếu chưa được yêu cầu.

## Nguồn quy định
- Nghị định 30/2020/NĐ-CP, Phụ lục I. Bản đã trích xuất: bản PDF trên VCCI, chưa đối chiếu với Công báo.
- Cần kiểm tra hiệu lực (có văn bản sửa đổi hay thay thế không) trước khi phát hành.
- Thông tư 01/2011/TT-BNV: chưa tra cứu.
