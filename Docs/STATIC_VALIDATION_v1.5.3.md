# Static validation v1.5.3

- 86 file C# được kiểm tra cân bằng dấu ngoặc cơ bản.
- 27 file Designer.
- 78 lời gọi Stored Procedure khớp 78 Stored Procedure trong script hiện hành.
- Không còn `TableLayoutPanel`.
- Không đăng ký `FocusedRowChanged` trong `.Designer.cs`; sự kiện được đăng ký runtime trong constructor.
- `frmGhiNhanViTri` có hai SplitContainer: trái/phải và trên/dưới.
- Danh sách phiếu mặc định chiếm 385/1280, xấp xỉ 30% chiều rộng.
- Thanh nút Dock Bottom và chiếm toàn bộ chiều rộng form.
- `usp_GhiNhanViTri_GetById` trả đủ header, danh sách thiết bị và `NgayNhapKho`.
- Các file `.csproj` và `App.config` hợp lệ về XML.

Chưa thể Rebuild thực tế vì môi trường tạo source không có Visual Studio và DevExpress WinForms 23.2.
