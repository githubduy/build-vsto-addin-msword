# Hướng dẫn cài đặt cho người mới

Thư mục này có hai file giúp bạn chuẩn bị một máy Windows để build plugin Word:

| File | Làm gì | Khi nào cần |
|---|---|---|
| `install-vs.cmd` | Cài Visual Studio 2022 (có công cụ làm Office add-in) | Làm trước |
| `install-runner.cmd` | Cài "người máy" của GitHub để tự build plugin | Làm sau, khi đã có Visual Studio |

Bạn không cần biết lập trình để làm theo. Chỉ cần làm đúng từng bước, theo thứ tự.

---

## Trước khi bắt đầu

Bạn cần có:

1. **Máy tính chạy Windows 10 hoặc Windows 11** (64-bit).
2. **Kết nối internet ổn định.** Cài Visual Studio tải khoảng vài GB.
3. **Ít nhất 30 GB dung lượng trống** trên ổ C.
4. **Tài khoản quản trị (Administrator)** trên máy. Nếu máy là máy công ty, hãy nhờ bộ phận IT.
5. **Tài khoản GitHub** có quyền quản lý repo `githubduy/build-vsto-addin-msword`.
6. **Microsoft Word 2016 hoặc 2019 đã được cài sẵn** trên máy. Để kiểm tra: mở Word, vào **File > Account > About Word** và xem số phiên bản.

---

## Bước 1: Tải thư mục này về máy

1. Mở trình duyệt, vào trang repo trên GitHub.
2. Vào thư mục `scripts`.
3. Bấm vào từng file `install-vs.cmd` và `install-runner.cmd`, rồi bấm nút **Download raw file** (biểu tượng mũi tên xuống). Lưu vào thư mục dễ tìm, ví dụ `C:\Setup`.

Hoặc, nếu bạn đã cài Git, mở cửa sổ lệnh và gõ:

```
git clone https://github.com/githubduy/build-vsto-addin-msword C:\Setup\build-vsto-addin-msword
```

---

## Bước 2: Mở cửa sổ lệnh với quyền Administrator

Hai file cài đặt cần quyền Administrator. Làm như sau:

1. Bấm phím **Windows**, gõ `cmd`.
2. Chuột phải vào **Command Prompt**, chọn **Run as administrator** (Chạy với quyền quản trị viên).
3. Bấm **Yes** nếu Windows hỏi.

Cửa sổ đen hiện ra, có tiêu đề "Administrator". Giữ cửa sổ này mở trong suốt quá trình cài.

---

## Bước 3: Cài Visual Studio

1. Trong cửa sổ lệnh, chuyển đến thư mục đã tải về. Ví dụ:

   ```
   cd C:\Setup
   ```

   Nếu bạn clone từ Git, dùng:

   ```
   cd C:\Setup\build-vsto-addin-msword\scripts
   ```

2. Chạy script:

   ```
   install-vs.cmd
   ```

3. Chờ đến khi thấy dòng `[OK] Da cai workload Office` hoặc thông báo cài đặt hoàn tất. Quá trình này thường mất **30 đến 60 phút**. Đừng tắt máy hay đóng cửa sổ.

**Nếu thấy lỗi `[LOI] Khong tim thay winget`:**
Mở **Microsoft Store**, tìm **App Installer**, bấm **Cập nhật** hoặc **Cài đặt**, rồi chạy lại script.

**Nếu thấy lỗi `[LOI] Cai Visual Studio that bai`:**
Chạy lại script. Nếu vẫn lỗi, gửi cho người hỗ trợ file log trong thư mục `%TEMP%` (gõ `%TEMP%` vào thanh địa chỉ File Explorer để mở).

---

## Bước 4: Lấy token để đăng ký runner

Token là một chuỗi ký tự dùng để xác nhận máy của bạn được phép nhận việc build từ GitHub. Token **chỉ dùng được trong khoảng 1 giờ**, nên lấy ngay trước khi chạy Bước 5.

1. Đăng nhập GitHub, vào repo `githubduy/build-vsto-addin-msword`.
2. Bấm **Settings** (Cài đặt). Nếu không thấy, bạn không có quyền quản lý repo.
3. Ở cột bên trái, bấm **Actions**, rồi **Runners**.
4. Bấm **New self-hosted runner**.
5. Chọn hệ điều hành **Windows**.
6. Trong phần **Configure**, tìm dòng có `--token`. Sao chép chuỗi ký tự ngay sau `--token`. Đây là token.

**Lưu ý:** Không gửi token cho người khác và không đưa vào file nào trong repo.

---

## Bước 5: Cài runner

1. Trong cửa sổ lệnh Administrator (đã mở ở Bước 2), chạy:

   ```
   install-runner.cmd DAN_TOKEN_VAO_DAY
   ```

   Thay `DAN_TOKEN_VAO_DAY` bằng token vừa lấy ở Bước 4. Ví dụ:

   ```
   install-runner.cmd ABCDEF1234567890
   ```

2. Chờ đến khi thấy dòng `[OK] Runner ... da chay`.

Sau đó kiểm tra trên GitHub: vào **Settings > Actions > Runners**. Tên máy của bạn phải có chấm xanh (Idle) hoặc chữ **Online**.

**Nếu thấy lỗi `[LOI] Can chay cmd voi quyen Administrator`:**
Đóng cửa sổ và mở lại theo Bước 2.

**Nếu thấy lỗi `[LOI] Dang ky that bai`:**
Token có thể đã hết hạn. Quay lại Bước 4, lấy token mới, rồi chạy lại Bước 5.

---

## Kiểm tra cuối cùng

- Visual Studio: mở **Start menu**, tìm **Visual Studio 2022**. Nếu mở được và thấy mục **Office/SharePoint** trong phần tạo project mới, thì đã cài đúng.
- Runner: trên GitHub có tên máy màu xanh là đã sẵn sàng.

---

## Những điều cần biết

- **Word cần có sẵn để test plugin.** Việc build không cần mở Word, nhưng để chạy thử plugin trên Word 2016 và Word 2019 thì máy phải có Word. Office cần có bản quyền hợp lệ.
- **Máy phải bật khi cần build.** Runner chạy như một dịch vụ Windows. Nếu tắt máy, GitHub sẽ không build được.
- **Không dùng runner cho repo công khai.** Repo này là repo riêng tư, nên an toàn.
- **Gỡ runner khi không dùng nữa:** vào `C:\actions-runner`, mở cửa sổ lệnh Administrator, chạy `svc.cmd stop`, rồi `svc.cmd uninstall`, sau đó `config.cmd remove --token TOKEN_MOI`.

---

## Gặp vấn đề?

Ghi lại:
1. Bước nào bị lỗi.
2. Chữ hiện trên màn hình (chụp ảnh màn hình là tốt nhất).

Gửi cho người hỗ trợ kỹ thuật trong nhóm.
