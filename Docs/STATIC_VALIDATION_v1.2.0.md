# Kết quả kiểm tra tĩnh v1.2.0

Ngày kiểm tra: 15/07/2026.

## Kết quả

- 7 file project/config/targets/props hợp lệ về cấu trúc XML.
- 62 file C# cân bằng khối lệnh sau khi loại chuỗi và comment.
- 18 file Designer có event handler tương ứng.
- Không có `FocusedRowChanged` trong file Designer.
- Không có `TableLayoutPanel` trong source.
- 15 file Designer có khai báo cột GridView; tổng cộng 20 lệnh `Columns.AddRange`.
- 57 tên Stored Procedure được gọi trong DAO khớp đúng 57 Stored Procedure trong script v1.2.0.
- Không phát hiện câu `SELECT`, `INSERT`, `UPDATE`, `DELETE` hoặc `MERGE` viết trực tiếp trong C#.
- Không còn source/database liên quan tài khoản người dùng, FaceID hoặc ZKTeco.
- Connection string vẫn được bảo vệ bằng `ProtectSection`/DPAPI.
- Có kiểm tra trạng thái `ALLOCATED`, `RETRIEVED`, khóa `DRAFT/CONFIRMED` và `RowVersion`.
- Nhãn xác nhận đúng cấu hình 50 × 25 mm, padding 1 mm và viền 2 px trong source.
- Các file được khai báo trong `.csproj` đều tồn tại.
- BeginInit/EndInit trong Designer cân bằng.

## Giới hạn kiểm tra

Môi trường tạo source không có Windows, Visual Studio 2022, SQL Server và bộ DevExpress WinForms 23.2 có bản quyền, vì vậy chưa thể:

- Rebuild thực tế bằng MSBuild/.NET Framework 4.8.
- Mở WinForms Designer thực tế.
- Thực thi Stored Procedure trên SQL Server.
- In thử bằng driver máy in nhãn thực tế.

Cần thực hiện Clean/Rebuild và kiểm thử nghiệp vụ trên máy phát triển trước khi triển khai chính thức.
