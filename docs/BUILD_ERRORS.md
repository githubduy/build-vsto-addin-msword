# Lỗi build hay gặp và cách sửa

Tài liệu này ghi lại các lỗi đã gặp khi build trên GitHub Actions (`windows-latest`) và cách xử lý.
Phần **Giá trị hardcode** liệt kê các giá trị phải giữ cố định. Đổi chúng có thể làm build hỏng.

## 1. Lỗi C# (CS)

### CS1061 — `ThisAddIn` không có `Startup` / `Shutdown`
- **Nguyên nhân:** lớp `ThisAddIn` không kế thừa lớp cơ sở do Visual Studio sinh ra.
- **Cách sửa:** tạo project bằng template "Word VSTO Add-in" trong Visual Studio. Không viết tay phần này.
- **Trạng thái:** chưa sửa được khi viết tài liệu. Đây là điểm chặn chính của VSTO.

### CS7036 — Thiếu tham số `factory` của `AddInBase`
- **Nguyên nhân:** `AddInBase` cần constructor có `Microsoft.Office.Tools.Factory`, `IServiceProvider` và tên add-in. Code viết tay không có.
- **Cách sửa:** lấy constructor và `Globals` từ project Visual Studio sinh ra.
- **Trạng thái:** chưa sửa được. Cùng nguyên nhân với CS1061.

### CS1061 — `ThisAddIn` không có `Application`
- **Nguyên nhân:** `Ribbon.cs` gọi `Globals.ThisAddIn.Application`, nhưng thuộc tính này do lớp sinh ra cung cấp.
- **Cách sửa:** dùng thuộc tính `Application` từ project VSTO thật.

### CS0103 — Tên `Globals` không tồn tại
- **Nguyên nhân:** `Globals.cs` không có trong danh sách `<Compile>` của csproj.
- **Cách sửa:** thêm `<Compile Include="Globals.cs" />` vào `WordAddin.csproj`.
- **Trạng thái:** đã sửa.

## 2. Lỗi MSBuild (MSB / Microsoft.Common.CurrentVersion.targets)

### "The BaseOutputPath/OutputPath property is not set for project"
- **Nguyên nhân:** csproj kiểu classic không có `OutputPath` cho cấu hình Debug hoặc Release.
- **Cách sửa:** thêm `PropertyGroup` với `<OutputPath>bin\Debug\</OutputPath>` và `bin\Release\`.
- **Trạng thái:** đã sửa trong `WordAddin.Core.csproj`.

### Lỗi "Project ... FAILED" nhưng restore thành công
- **Nguyên nhân:** lỗi biên dịch nằm ở bước sau restore. Xem phần `error CS` trong log.

## 3. Lỗi script PowerShell trong workflow

### "Cannot convert 'System.Object[]' to the type 'System.String' required by parameter 'Filter'"
- **Nguyên nhân:** `Get-ChildItem -Filter` không nhận mảng.
- **Cách sửa:** dùng `-Path` kèm `-Include` và `-File`.
- **Trạng thái:** đã sửa (bước chẩn đoán đã được gỡ bỏ sau đó).

### "ReflectionOnly loading is not supported on this platform"
- **Nguyên nhân:** `pwsh` (PowerShell 7, .NET Core) không hỗ trợ `ReflectionOnlyLoadFrom`.
- **Cách sửa:** dùng `shell: powershell` (Windows PowerShell 5.1, .NET Framework).

### "Cannot resolve dependency to assembly 'System.Windows.Forms'"
- **Nguyên nhân:** khi tải DLL bằng `LoadFrom`, các assembly phụ thuộc chưa được nạp.
- **Cách sửa:** nạp trước `System.Windows.Forms` và `System.Core`, rồi đăng ký `AssemblyResolve`.

## 4. Lỗi Git và GitHub

### "You appear to have cloned an empty repository"
- **Nguyên nhân:** repo chưa có commit nào.
- **Cách sửa:** commit và push lên nhánh `main`. Cảnh báo này không gây lỗi.

### "push negotiation failed; proceeding anyway"
- **Nguyên nhân:** cảnh báo của git khi đẩy từ bản clone nông (shallow). Không phải lỗi.
- **Cách kiểm tra:** `git ls-remote origin` để xác nhận commit đã lên remote.

### "GitHub GraphQL is not available from Claude Code sessions"
- **Nguyên nhân:** `gh pr` và `gh repo view` dùng GraphQL, bị chặn trong phiên.
- **Cách sửa:** dùng REST: `gh api repos/{owner}/{repo}/...`.

### HTTP 429 khi clone hoặc fetch
- **Nguyên nhân:** giới hạn số kết nối đồng thời của phiên.
- **Cách sửa:** đợi 5 giây rồi thử lại đúng một lần. Không chạy nhiều tiến trình song song.

## 5. Giá trị hardcode (không đổi nếu không hiểu rõ)

| Giá trị | Vị trí | Lý do |
|---|---|---|
| `{6C1F3B2A-8E4D-4F7A-9B1C-2D3E4F5A6B7C}` | `WordAddin.sln`, `WordAddin.csproj` | GUID của project VSTO. Phải giống nhau ở cả hai file. |
| `{8A1C2B3D-4E5F-4A6B-8C7D-9E0F1A2B3C4D}` | `WordAddin.sln`, `WordAddin.csproj` (ProjectReference), `WordAddin.Core.csproj` | GUID của project Core. Phải khớp với ProjectReference. |
| `TargetFrameworkVersion` = `v4.8` | Cả hai csproj | VSTO và Word 2016/2019 dùng .NET Framework. |
| `Microsoft.Office.Interop.Word` = `15.0.4797.1004` | `packages.config` | PIA 15.0 dùng được cho Word 2016 và 2019. Không đổi sang 16.0 nếu chưa kiểm thử. |
| `Version=10.0.0.0`, `PublicKeyToken=b03f5f7f11d50a3a` | Các `<Reference>` VSTO trong csproj | Khóa định danh của VSTO Runtime. Đổi sẽ làm không tìm thấy assembly. |
| `ToolsVersion="15.0"` | Cả hai csproj | Định dạng csproj classic. |
| `WordAddin.Ribbon.xml` | `Ribbon.cs` và tài nguyên nhúng | Tên tài nguyên = namespace + tên file. Đổi file phải đổi chuỗi trong `GetCustomUI`. |
| `OnHelloClicked` | `Ribbon.cs` và `Ribbon.xml` (`onAction`) | Tên callback phải khớp giữa code và XML. |
| `SignManifests` = `false` | `WordAddin.csproj` | Build không có chứng chỉ ký. Khi phát hành thật phải ký. |
| `windows-latest` | `release.yml` | Runner có MSBuild và Visual Studio. Đổi nhãn có thể làm mất công cụ. |
| `ApplicationVersion=1.0.0.${{ github.run_number }}` | `release.yml` | ClickOnce yêu cầu số phiên bản 4 phần. |
| Khoảng lề và font trong `DecreeSpec` | `WordAddin.Core/Rules/DecreeSpec.cs` | Lấy từ Nghị định 30/2020, Phụ lục I. Chỉ sửa khi quy định thay đổi. |
