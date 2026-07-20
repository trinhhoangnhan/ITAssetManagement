# Kiểm tra tĩnh source v1.7.0

Ngày kiểm tra: 17/07/2026.

## Kết quả

- 96 file C#.
- 28 file `.Designer.cs`.
- 85 lời gọi Stored Procedure trong C#.
- 85 Stored Procedure trong script v1.7.0.
- Không thiếu Stored Procedure được source gọi.
- 12 màn hình danh mục có `CatalogKey`.
- 12 cấu hình template tương ứng.
- 25 menu Ribbon được gán SVG vector.
- 6 Stored Procedure báo cáo/dashboard và 1 Stored Procedure export danh mục.
- 235 khai báo `GridColumn` trong các file Designer.
- Không có `TableLayoutPanel`.
- Không đăng ký `FocusedRowChanged` trong file Designer.
- Tất cả file `.csproj`, `.config`, `.targets`, `.props` hợp lệ về XML.
- Không thiếu file được khai báo Compile trong project.
- Không có file C# nằm ngoài danh sách Compile của project.
- Script nâng cấp độc lập không dùng `:r` hoặc `:setvar`.
- Cấu trúc Open XML dùng cho file template đã được kiểm tra bằng cách tạo package XLSX tương đương và mở lại bằng thư viện đọc XLSX.

## Reference mới

Bản v1.7.0 bổ sung:

```text
DevExpress.Charts.v23.2.Core.dll
DevExpress.XtraCharts.v23.2.dll
```

Hai DLL phải cùng service patch với toàn bộ DLL DevExpress khác. Chạy:

```text
tools\verify_devexpress_references.cmd
```

## Giới hạn kiểm tra

Môi trường tạo source không có Visual Studio 2022, .NET Framework 4.8 Developer Pack, SQL Server và bộ DevExpress 23.2 có bản quyền. Vì vậy chưa thể thực hiện Rebuild thực tế, mở WinForms Designer, chạy Stored Procedure trên database thật hoặc kiểm thử giao diện runtime.
