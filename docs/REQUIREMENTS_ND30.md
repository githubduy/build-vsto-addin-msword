# Yêu cầu thể thức văn bản theo Nghị định 30/2020/NĐ-CP

Tài liệu này tổng hợp quy định thể thức và kỹ thuật trình bày văn bản hành chính, để làm cơ sở cho bộ kiểm tra của plugin.
Dữ liệu có cấu trúc (dùng bởi code) nằm trong `docs/spec/nd30_template.json`.

## Nguồn và độ tin cậy

| Hạng mục | Nội dung |
|---|---|
| Văn bản gốc | Nghị định 30/2020/NĐ-CP ngày 05/3/2020, Phụ lục I "Thể thức, kỹ thuật trình bày văn bản hành chính và bản sao văn bản". |
| Nguồn đã trích xuất | Bản PDF Phụ lục I trên trang VCCI (`vanban.vcci.com.vn`), trích bằng pdftotext. |
| Chưa đối chiếu | vanban.chinhphu.vn, Công báo. |
| Không đọc được | Bản PDF thuvienphapluat.vn. |
| Chưa tra cứu | Thông tư 01/2011/TT-BNV. |
| Cần kiểm tra | Hiệu lực hiện hành. Kết quả tìm kiếm có nhắc Luật Ban hành văn bản quy phạm pháp luật 2025 và Nghị định 78/2025/NĐ-CP. Chưa xác minh có sửa đổi hay thay thế Nghị định 30/2020 hay không. |

Độ tin cậy về nội dung trích xuất: cao. Các mục đánh dấu "chưa xác minh" dưới đây cần kiểm tra trước khi phát hành.

## 1. Khổ giấy, lề và hướng trang (Phần I, mục I.1–I.3)

| Nội dung | Quy định |
|---|---|
| Khổ giấy | A4 (210 x 297 mm). |
| Hướng trang | Theo chiều dài A4. Bảng, biểu không làm phụ lục riêng có thể trình bày theo chiều rộng. |
| Lề trên, lề dưới | 20–25 mm. |
| Lề trái | 30–35 mm. |
| Lề phải | 15–20 mm. |

Phụ lục chỉ ghi khoảng, không ghi giá trị cố định. Các giá trị như 20/20/30/20 mm là cách làm của bài hướng dẫn thứ cấp, không phải quy định.

## 2. Font, cỡ chữ và giãn dòng (mục I.4–I.5, Mục V)

- **Font:** Times New Roman, bộ mã Unicode theo TCVN 6909:2001, màu đen.
- **Nội dung văn bản (mục II.6.e):** canh đều hai lề. Chữ đầu dòng lùi vào 1 cm hoặc 1,27 cm. Khoảng cách giữa các đoạn tối thiểu 6 pt. Giãn dòng từ dòng đơn đến tối đa 1,5.
- **Đường kẻ:**
  - Dưới Tiêu ngữ: nét liền, dài bằng dòng chữ (mục II.1.b).
  - Dưới tên cơ quan ban hành: nét liền, dài 1/3 đến 1/2 dòng chữ (mục II.2.b).
  - Dưới trích yếu: nét liền, dài 1/3 đến 1/2 dòng chữ (mục II.5.b).
- **Cỡ chữ theo thành phần:** xem bảng trong `docs/spec/nd30_template.json`.
- **Nhất quán:** cỡ chữ trong cùng một văn bản phải thống nhất. Ví dụ: Quốc hiệu 13, Tiêu ngữ 14, địa danh và ngày 14. Hoặc: Quốc hiệu 12, Tiêu ngữ 13, địa danh và ngày 13 (chú thích 1 của Mục V).

## 3. Các thành phần thể thức (Phần I, mục II–III)

| # | Thành phần | Vị trí và định dạng | Bắt buộc |
|---|---|---|---|
| 1 | Quốc hiệu, Tiêu ngữ | Trang đầu, góc trên bên phải (ô 1). Hai dòng cách nhau dòng đơn. Tiêu ngữ canh giữa, dưới Quốc hiệu, có đường kẻ. | Có |
| 2 | Tên cơ quan chủ quản và cơ quan ban hành | Canh giữa. Chủ quản ở trên (in hoa, đứng). Cơ quan ban hành dưới (in hoa, đậm), có đường kẻ (ô 2). | Có |
| 3 | Số, ký hiệu | Canh giữa, dưới tên cơ quan. "Số:" thường, cỡ 13, có dấu hai chấm. Số dưới 10 thêm số 0 đứng trước. Số và ký hiệu cách nhau bằng "/". Các nhóm trong ký hiệu cách nhau bằng "-" (ô 3). | Có |
| 4 | Địa danh, ngày tháng | Cùng dòng với số, ký hiệu (ô 4). Nghiêng, có dấu phẩy sau địa danh. Ngày và tháng viết đầy đủ. Ngày nhỏ hơn 10 và tháng 1–2 thêm số 0. | Có |
| 5a | Tên loại văn bản và trích yếu | Canh giữa. Tên loại in hoa đậm. Trích yếu in thường đậm, có đường kẻ dưới (ô 5a). | Có |
| 5b | Trích yếu công văn | "V/v" in thường, cỡ 12–13, canh giữa dưới số, ký hiệu, cách 6 pt (ô 5b). | Có với công văn |
| 6 | Nội dung | Căn cứ ban hành: nghiêng, mỗi căn cứ một dòng, kết bằng ";", dòng cuối kết bằng ".". Nội dung theo mục II.6.e (ô 6). | Có |
| 7 | Chức vụ, chữ ký, họ tên người ký | Chức vụ in hoa đậm (7a, 7b). Họ tên canh giữa dưới chức vụ (7b). Chữ ký đặt giữa chức vụ và họ tên (7c). | Có |
| 8 | Dấu cơ quan | Màu đỏ, kích thước thật, file .png nền trong suốt. Đè khoảng 1/3 chữ ký về bên trái (ô 8). | Có với văn bản có dấu |
| 9a | "Kính gửi" | Dùng cho tờ trình, báo cáo, công văn. Thường, cỡ 13–14, có dấu ":" sau. | Có điều kiện |
| 9b | Nơi nhận | "Nơi nhận:" nghiêng, đậm, cỡ 12, đứng hàng với chức vụ người ký, sát lề trái. Danh sách cỡ 11, gạch đầu dòng sát lề trái. Dòng cuối "Lưu: VT, ..." (ô 9b). | Có |
| 10 | Độ mật, độ khẩn | Độ mật đóng ô 10a. Độ khẩn (HỎA TỐC, THƯỢNG KHẨN, KHẨN) đóng ô 10b bằng mực đỏ tươi, khung chữ nhật viền đơn, kích thước 30x8, 40x8 hoặc 20x8 mm, cỡ 13–14 đậm. | Có điều kiện |
| 11 | Phạm vi lưu hành | "XEM XONG TRẢ LẠI", "LƯU HÀNH NỘI BỘ" in hoa đậm trong khung viền đơn (ô 11). | Có điều kiện |
| 12 | Ký hiệu người soạn, số bản | Ký hiệu in hoa, số bản Ả Rập, cỡ 11 (ô 12). | Có điều kiện |
| 13 | Địa chỉ, email, website, điện thoại | Trang đầu, cỡ 11–12, dưới phần này (ô 13). | Có điều kiện |

### Phụ lục (mục III.1)
- Phải có chỉ dẫn trong văn bản.
- Từ "Phụ lục" và số thứ tự: cỡ 14, đậm, canh giữa, dòng riêng.
- Tên phụ lục: in hoa đậm, cỡ 13–14.
- Chỉ dẫn "Kèm theo văn bản số... ngày... tháng... năm...": nghiêng, cỡ 13–14. Chỉ ghi đầy đủ với văn bản giấy.
- Số trang phụ lục đánh riêng.
- Đặt tên phụ lục bằng chữ La Mã nếu có từ hai phụ lục trở lên.

## 4. Đánh số trang (mục I.7)
- Số Ả Rập, bắt đầu từ 1, cỡ 13–14, đứng.
- Canh giữa theo chiều ngang, trong phần lề trên.
- Không hiển thị số trang ở trang đầu.

## 5. Chữ ký, dấu và chức danh
- **Chữ ký** người có thẩm quyền: ảnh màu xanh, file .png nền trong suốt (mục II.7.d).
- **Dấu:** màu đỏ, kích thước thật, file .png nền trong suốt, đè khoảng 1/3 chữ ký số về bên trái (mục II.8.a).
- **Chữ ký số của cơ quan** không hiện hình ảnh. Thông tin ký số (số ký hiệu, thời gian ký theo ISO 8601) cỡ 10, Times New Roman, đứng, màu đen, đặt góc trên bên phải trang đầu (mục II.8.b).
- **Độ khẩn:** con dấu khắc sẵn 30x8, 40x8, 20x8 mm, mực đỏ tươi (mục III.2.b).
- **Chức danh:** không ghi học hàm, học vị trước họ tên người ký (mục II.7.c).
- **Quyền hạn ký:** TM. (ký thay mặt tập thể), Q. (quyền cấp trưởng), KT. (ký thay người đứng đầu), TL. (thừa lệnh), TUQ. (thừa ủy quyền) (mục II.7.b).

## Chưa xác minh

- **Tọa độ các ô 1–13:** nằm trong sơ đồ hình ảnh tại Mục IV Phần I. Chỉ đọc được mô tả chữ, không đọc được hình.
- **Nơi nhận "Lưu VT" và số bản:** cỡ 11 là theo bảng mẫu, cần xác nhận lại trong bản gốc.
- **Thông tư 01/2011/TT-BNV:** chưa tra cứu.
- **Hiệu lực hiện hành:** chưa xác minh Nghị định 30/2020 có văn bản sửa đổi hoặc thay thế hay không.
- **Lề cố định:** các giá trị 20/20/30/20 mm hoặc 2/2/3/2 cm là cách làm của bài hướng dẫn thứ cấp, không phải quy định.
