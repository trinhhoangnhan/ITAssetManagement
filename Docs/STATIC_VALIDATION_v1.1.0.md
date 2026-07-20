# Kết quả kiểm tra tĩnh v1.1.0

Ngày kiểm tra: 2026-07-15

## Kết quả

- 52 file C# được kiểm tra cân bằng dấu ngoặc và chuỗi/comment cơ bản.
- 16 file `.Designer.cs` có code-behind tương ứng.
- 12 màn hình danh mục có `GridColumn` khai báo trong Designer.
- `frmThietBi` có cột Designer cho 4 GridView.
- Không còn `TableLayoutPanel` trong source.
- Không còn `FocusedRowChanged` trong `.Designer.cs`.
- Không còn DTO/DAO/BUS/UI liên quan tài khoản người dùng hoặc FaceID/ZKTeco.
- Schema cài mới, dữ liệu ban đầu và SP không còn các bảng/cột đã loại bỏ.
- 49 lời gọi stored procedure trong C# khớp 49 stored procedure trong script v1.1.0.
- Không phát hiện câu SELECT/INSERT/UPDATE/DELETE trực tiếp trong C#.
- Các file project/config/props hợp lệ về cấu trúc XML.
- Phiên bản DTO, DAO, BUS và UI đồng nhất 1.1.0.

## Giới hạn kiểm tra

Môi trường tạo source không có Windows, Visual Studio 2022, .NET Framework 4.8 Developer Pack và DevExpress WinForms 23.2, vì vậy chưa thể chạy Rebuild hoặc mở Designer thực tế. Cần thực hiện Rebuild trên máy phát triển đã cài đúng DevExpress.
