# Static validation v1.9.2

## Phạm vi kiểm tra

- Parse 7 file project/config/targets bằng XML parser.
- Rà 109 file C# và kiểm tra cân bằng dấu ngoặc.
- Đối chiếu toàn bộ file `.cs` với các mục `Compile` trong 4 project.
- Đối chiếu event handler được khai báo trong Designer với phương thức xử lý.
- Đối chiếu 88 lời gọi Stored Procedure với 88 định nghĩa SP.
- Kiểm tra 22 file SVG đều có `EmbeddedResource` và `LogicalName`.
- Kiểm tra đủ 26 khai báo SVG trong `frmITAsset_Management.Designer.cs`.
- Xác nhận không còn `typeof(frmITAsset_Management).Assembly`.
- Xác nhận `DevExpress.Charts.v23.2.Core` và `DevExpress.XtraCharts.v23.2` được khai báo trực tiếp đúng một lần trong project UI.
- Xác nhận targets vẫn kiểm tra sự tồn tại và service patch của hai DLL Chart.

## Kết quả

Tất cả kiểm tra tĩnh đều đạt.

Môi trường đóng gói không có Visual Studio, DevExpress 23.2 có bản quyền và Windows Forms Designer nên không thực hiện được Rebuild/Designer runtime thực tế.
