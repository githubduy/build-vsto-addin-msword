# Bản đồ hàm (Function Map)

Bản đồ mọi lớp và hàm trong repo. Cập nhật file này khi thêm, đổi tên hoặc xóa hàm.
Mô tả dùng tiếng Việt. Tên hàm dùng tiếng Anh như trong code.

## WordAddin.Core (không phụ thuộc Office)

### `WordAddin.Core/Model/DocumentModel.cs`
Mô hình tài liệu trung lập. Add-in đưa dữ liệu Word vào đây.

| Thành phần | Loại | Mô tả |
|---|---|---|
| `TextAlign` | enum | Căn lề đoạn: `Left`, `Center`, `Right`, `Justify`. |
| `PageSetup` | class | Khổ giấy và bốn lề (mm). Mặc định A4, lề 20/20/30/15. Không có hàm. |
| `ParagraphInfo` | class | Thông tin một đoạn: `Index`, `Text`, `FontName`, `FontSize`, `Bold`, `Italic`, `Alignment`. Không có hàm. |
| `DocumentModel` | class | Gồm `Page` và `Paragraphs`. Không có hàm ngoài constructor mặc định. |

### `WordAddin.Core/Rules/DecreeSpec.cs`
| Thành phần | Mô tả |
|---|---|
| `SourceNote` | Tên văn bản nguồn, hiển thị trong thông báo. |
| `PaperWidthMm`, `PaperHeightMm` | Khổ A4 (210 x 297 mm). |
| `TopMinMm`, `TopMaxMm`, `BottomMinMm`, `BottomMaxMm`, `LeftMinMm`, `LeftMaxMm`, `RightMinMm`, `RightMaxMm` | Khoảng lề cho phép (mm). |
| `FontName` | Font bắt buộc: Times New Roman. |
| `BodyFontMinPt`, `BodyFontMaxPt` | Cỡ chữ nội dung cho phép (pt). |

Lớp chỉ chứa hằng số, không có hàm.

### `WordAddin.Core/Rules/FormatChecker.cs`
| Thành phần | Chữ ký | Mô tả |
|---|---|---|
| `IssueSeverity` | enum | `Warning`, `Error`. |
| `FormatIssue` | class | Một lỗi: `Code`, `Severity`, `MessageVi`, `FixLabelVi`, `Fix`. |
| `FormatChecker.Check` | `List<FormatIssue> Check(DocumentModel doc)` | Kiểm tra bốn lề và font của đoạn không rỗng. Trả về danh sách lỗi, không bao giờ null. Ném `ArgumentNullException` nếu `doc` là null. |
| `FormatChecker.SetFontByIndex` (private) | `void SetFontByIndex(DocumentModel doc, int index, string fontName)` | Đổi font của đoạn có `Index` khớp, tìm theo Index chứ không theo vị trí. Không làm gì nếu không tìm thấy. |
| `FormatChecker.CheckMargin` (private) | `void CheckMargin(List<FormatIssue>, string code, double value, double min, double max, string label, Action<DocumentModel,double> setter)` | Thêm lỗi nếu một lề ngoài khoảng. Gợi ý sửa là giá trị giữa khoảng. |

## WordAddin (VSTO, cần Visual Studio để build đầy đủ)

### `WordAddin/Globals.cs`
| Thành phần | Mô tả |
|---|---|
| `Globals.ThisAddIn` | Instance add-in đang chạy. Null khi chưa khởi động hoặc đã tắt. |

### `WordAddin/ThisAddIn.cs`
| Hàm | Chữ ký | Mô tả |
|---|---|---|
| `ThisAddIn_Startup` (private) | `void ThisAddIn_Startup(object sender, EventArgs e)` | Gán `Globals.ThisAddIn` khi Word khởi động. |
| `ThisAddIn_Shutdown` (private) | `void ThisAddIn_Shutdown(object sender, EventArgs e)` | Đặt `Globals.ThisAddIn` về null khi tắt. |

### `WordAddin/ThisAddIn.Designer.cs`
| Hàm | Chữ ký | Mô tả |
|---|---|---|
| `InternalStartup` (private) | `void InternalStartup()` | Gắn sự kiện Startup và Shutdown. Được sinh bởi Visual Studio trong project thật. |

### `WordAddin/Ribbon.cs`
| Hàm | Chữ ký | Mô tả |
|---|---|---|
| `Ribbon` (constructor) | `Ribbon()` | Tạo ribbon, không làm gì thêm. |
| `GetCustomUI` | `string GetCustomUI(string ribbonID)` | Trả về XML ribbon từ tài nguyên `WordAddin.Ribbon.xml`. |
| `Ribbon_Load` | `void Ribbon_Load(IRibbonUI ribbonUI)` | Lưu tham chiếu ribbon khi nạp. |
| `OnHelloClicked` | `void OnHelloClicked(IRibbonControl control)` | Callback nút "Hello". Chèn một dòng chữ vào con trỏ Word. |
| `GetResourceText` (private) | `string GetResourceText(string resourceName)` | Đọc tài nguyên nhúng trong assembly thành chuỗi. |

## WordAddin.Core.Tests (console, không cần NuGet)

### `WordAddin.Core.Tests/Program.cs`
| Hàm | Chữ ký | Mô tả |
|---|---|---|
| `Main` | `int Main(string[] args)` | Chạy mọi test, in PASS/FAIL, trả về 0 nếu đạt hết, 1 nếu có lỗi. |

### `WordAddin.Core.Tests/FormatCheckerTests.cs`
| Hàm | Chữ ký | Mô tả |
|---|---|---|
| `All` | `Action[] All()` | Liệt kê các test cần chạy. |
| `NoIssuesWhenCompliant` | `void ()` | Tài liệu đúng không có lỗi. |
| `TopMarginTooSmallIsReportedAndFixable` | `void ()` | Lề trên 10 mm báo `MARGIN_TOP` và sửa về 22,5 mm. |
| `FontNameWrongIsReportedAndFixable` | `void ()` | Font Arial báo `FONT_NAME` và sửa về Times New Roman. |
| `EmptyParagraphIsIgnored` | `void ()` | Đoạn rỗng không bị kiểm tra font. |
| `FixTargetsParagraphByIndexNotPosition` | `void ()` | Hành động sửa đúng đoạn theo Index. |
| `NullDocumentThrows` | `void ()` | Truyền null ném `ArgumentNullException`. |
| `Compliant` (private) | `DocumentModel Compliant()` | Tạo tài liệu mẫu đúng quy định. |
| `Single` (private) | `FormatIssue Single(List<FormatIssue>)` | Lấy đúng một lỗi, báo lỗi nếu số lượng khác 1. |
| `Assert` (private) | `void Assert(bool, string)` | Ném lỗi nếu điều kiện sai. |

## Chưa có (kế hoạch)
- Đọc tài liệu Word vào `DocumentModel` (cần project VSTO hoàn chỉnh).
- Task pane tiếng Việt với nút "Sửa" / "Bỏ qua".
- Nạp mẫu tài liệu.
- Kiểm tra khổ giấy, cỡ chữ và căn lề (xem `docs/ROADMAP.md`, M1).
