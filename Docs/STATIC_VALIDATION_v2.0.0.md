# Kiểm tra tĩnh IT Asset Management WinForms v2.0.0

## Phạm vi

Kiểm tra được thực hiện trên toàn bộ source .NET Framework 4.8 / DevExpress 23.2 sau đợt chuẩn hóa coding conventions và UX/UI.

## Kết quả

- 116 file C# phân tích cú pháp thành công bằng C# syntax parser.
- 32 file XML/project/config/RESX/SVG có cấu trúc XML hợp lệ.
- 4 project cũ kiểu MSBuild đều tham chiếu đầy đủ các file Compile và EmbeddedResource.
- 32 file Designer có event handler tương ứng trong partial class.
- 88 lời gọi Stored Procedure khớp 88 Stored Procedure được định nghĩa trong thư mục `Database`.
- Không có private field vi phạm quy tắc `_camelCase`.
- Không có async method thiếu hậu tố `Async`.
- Không có `catch (Exception)` chung chung.
- Không có `.Result` hoặc `.Wait()`.
- Không sử dụng `MessageBox.Show`; giao diện sử dụng `XtraMessageBox`/thông báo DevExpress.
- Không còn control statement thiếu block `{ }`.
- Không có `DXFont` trong Designer của form thông thường; `DXFont` chỉ được giữ trong XtraReport.
- Không có ảnh raster dùng làm icon UI. Các đuôi JPG/PNG/BMP xuất hiện trong BUS chỉ phục vụ nhận diện file ảnh đính kèm của người dùng.
- Không có `TableLayoutPanel` WinForms.

## Thành phần UX/UI hiện đại

- `LayoutControl`: dùng cho các màn hình cấu hình và khu vực nhập liệu phức tạp.
- `TablePanel`: dùng cho bố cục responsive theo hàng/cột.
- `StackPanel`: dùng cho thanh thao tác và nhóm nút.
- `SvgImageCollection`: dùng cho toàn bộ icon Ribbon.
- `DXValidationProvider`: dùng cho xác thực dữ liệu tại control.
- `OverlaySplashScreen`: dùng cho tác vụ I/O.
- GridView chuẩn hóa Find Panel và Auto Filter Row.
- WXI skin, Per-Monitor DPI và DirectX được bật tại startup.

## Giới hạn kiểm tra

Môi trường tạo source không có Visual Studio 2022, bộ DevExpress 23.2 có bản quyền, SQL Server và Windows printer/FTP driver. Vì vậy chưa thể xác nhận build runtime, mở WinForms Designer hoặc kiểm thử tích hợp thực tế. Trước khi triển khai, cần chạy các công cụ trong thư mục `tools`, sau đó Clean/Rebuild trên máy phát triển Windows.
