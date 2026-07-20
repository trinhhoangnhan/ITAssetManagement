# Kiểm tra tĩnh source v1.0.2

Ngày kiểm tra: 2026-07-15

## Kết quả

- 4 file project `.csproj` đọc được bằng XML parser.
- 56 file C# cân bằng dấu ngoặc sau khi loại trừ chuỗi và comment.
- 18 file WinForms Designer, mỗi file có đúng một `InitializeComponent()` và một `Dispose()`.
- Không còn các mẫu mã không phù hợp trong Designer:
  - vòng lặp `for`/`foreach`;
  - expression-bodied member;
  - object initializer tạo control;
  - helper `BuildGeneralLayout`, `BuildComputerLayout`, `BuildDisplayLayout`;
  - nhiều câu lệnh control trên cùng một dòng;
  - `LayoutControlGroup.AddItem()` trong `InitializeComponent()`.
- Tất cả event handler được đăng ký trong Designer đều tồn tại trong file code xử lý.
- Không còn tham chiếu source tới `DevExpress.XtraLayout`, `DevExpress.Printing` hoặc `DevExpress.XtraPrinting`.
- Không còn file C# có BOM lặp.
- Phiên bản Assembly/DTO đã đồng bộ thành `1.0.2`.

## Giới hạn kiểm tra

Môi trường tạo bản vá không có Visual Studio 2022, .NET Framework 4.8 Developer Pack và bộ assembly DevExpress 23.2 có giấy phép, nên chưa thể thực hiện compile và mở WinForms Designer thực tế. Cần chạy `Rebuild Solution` trên máy phát triển sau khi giải nén.
