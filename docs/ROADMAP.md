# Lộ trình (Roadmap)

Các mốc được sắp theo thứ tự phụ thuộc. Mốc sau chỉ bắt đầu khi mốc trước đạt tiêu chí hoàn thành.
Trạng thái cập nhật lần cuối khi viết file này.

| Mốc | Nội dung | Trạng thái |
|---|---|---|
| M1 | Lõi kiểm tra thể thức (`WordAddin.Core`) | Đang làm |
| M2 | Test tự động và CI cho lõi | Xong |
| M3 | Đọc tài liệu Word vào `DocumentModel` | Chưa bắt đầu |
| M4 | Task pane tiếng Việt, gợi ý Sửa / Bỏ qua | Chưa bắt đầu |
| M5 | Nạp mẫu tài liệu | Chưa bắt đầu |
| M6 | Phát hành ClickOnce, cập nhật khi có mạng | Chưa bắt đầu |
| M7 | Kiểm thử trên Word 2016 và Word 2019 | Chưa bắt đầu |

---

## M1: Lõi kiểm tra thể thức

**Mục tiêu:** kiểm tra tài liệu theo Nghị định 30/2020/NĐ-CP, Phụ lục I, và trả về danh sách lỗi kèm gợi ý sửa.

**Đã có:**
- Lề trang (trên, dưới, trái, phải).
- Font Times New Roman cho từng đoạn không rỗng.

**Còn thiếu:**
- [ ] Kiểm tra khổ giấy A4 (`DecreeSpec.PaperWidthMm`, `PaperHeightMm` đã khai báo nhưng chưa dùng).
- [ ] Kiểm tra cỡ chữ nội dung 13–14 pt (`BodyFontMinPt`, `BodyFontMaxPt` đã khai báo nhưng chưa dùng). Cần cách phân biệt đoạn nội dung với tiêu đề và quốc hiệu, nên cần thêm trường vai trò cho đoạn.
- [ ] Kiểm tra căn đều hai lề cho đoạn nội dung.
- [ ] Dùng `Severity = Warning` cho các lỗi không bắt buộc.
- [ ] Kiểm tra thứ tự và thành phần thể thức (quốc hiệu, tiêu ngữ, số ký hiệu, địa danh, ngày tháng, trích yếu, chữ ký, nơi nhận).

**Tiêu chí hoàn thành:** mỗi quy tắc có ít nhất một test trong `WordAddin.Core.Tests` và được ghi trong `docs/FUNCTION_MAP.md`.

**Điều kiện trước:** xác minh hiệu lực Nghị định 30/2020 và các thông số trong `DecreeSpec` với Công báo hoặc vanban.chinhphu.vn.

---

## M2: Test tự động và CI cho lõi

**Mục tiêu:** mọi thay đổi trong lõi được kiểm tra tự động.

**Đã có:**
- Project `WordAddin.Core.Tests` (chạy bằng console, không cần NuGet).
- Workflow `ci.yml` chạy trên `push` vào `main` và mọi `pull_request`, chỉ dùng runner GitHub-hosted.

**Tiêu chí hoàn thành:** CI xanh trên `main`.

---

## M3: Đọc tài liệu Word vào `DocumentModel`

**Mục tiêu:** đưa nội dung và định dạng từ tài liệu Word đang mở vào `DocumentModel`.

**Việc cần làm:**
- Đọc `PageSetup` từ `Document.PageSetup`.
- Duyệt `Document.Paragraphs`, đọc `Range.Font.Name`, `Range.Font.Size`, `Range.Text`, `ParagraphFormat.Alignment`.
- Gán `Index` bằng vị trí đoạn, để khớp với hành động sửa.

**Phụ thuộc:** project VSTO hoàn chỉnh từ Visual Studio (xem `docs/BUILD_ERRORS.md`, mục CS1061 và CS7036).

**Tiêu chí hoàn thành:** một tài liệu mẫu đọc ra đúng số đoạn, font và lề so với Word.

---

## M4: Task pane tiếng Việt

**Mục tiêu:** người dùng thấy danh sách lỗi và chọn **Sửa** hoặc **Bỏ qua** cho từng lỗi.

**Việc cần làm:**
- Task pane (WinForms hoặc WPF trong VSTO) hiển thị `FormatIssue.MessageVi` và `FixLabelVi`.
- Nút **Sửa** gọi `Fix` trên mô hình, rồi áp dụng thay đổi vào Word.
- Nút **Bỏ qua** đánh dấu lỗi và không hỏi lại trong phiên làm việc.
- Toàn bộ chữ trên giao diện là tiếng Việt, đặt trong tài nguyên để dễ sửa.

**Tiêu chí hoàn thành:** sửa một lề và một font trong Word bằng nút, kiểm tra lại không còn lỗi.

---

## M5: Nạp mẫu tài liệu

**Mục tiêu:** chọn nhanh mẫu văn bản đã đúng thể thức.

**Việc cần làm:**
- Lưu mẫu dạng `.dotx` trong thư mục cài đặt, không dùng internet.
- Danh sách mẫu hiển thị trong task pane và mở bằng `Documents.Add`.

**Điều kiện trước:** người dùng cung cấp các mẫu cần có.

---

## M6: Phát hành ClickOnce

**Mục tiêu:** một file cài đặt, cập nhật tự động khi có mạng, vẫn chạy khi offline.

**Việc cần làm:**
- Ký số bản phát hành bằng chứng chỉ (hiện `SignManifests` = `false`, xem `docs/BUILD_ERRORS.md`).
- Bật cập nhật trong csproj và kiểm tra hành vi khi mất mạng.
- Workflow `release.yml` tạo Release khi có tag `v*`.

**Điều kiện trước:** M3 và M4 xong. Có chứng chỉ ký số.

---

## M7: Kiểm thử trên Word 2016 và Word 2019

**Mục tiêu:** cài và chạy đúng trên cả hai phiên bản.

**Việc cần làm:**
- Trên mỗi máy, kiểm tra ribbon, task pane, sửa lỗi và nạp mẫu.
- Ghi kết quả vào `docs/TEST_REPORT.md`.

**Điều kiện trước:** máy có Word 2016 và Word 2019 (xem `scripts/README.md`).

---

## Việc đã biết là chưa làm

- Chưa kiểm chứng `ThisAddIn` và `Ribbon` trên CI, vì project VSTO chưa được tạo từ Visual Studio.
- Chưa có chữ ký số cho bản phát hành.
- Chưa xác minh Nghị định 30/2020 còn hiệu lực hay đã bị thay thế.
