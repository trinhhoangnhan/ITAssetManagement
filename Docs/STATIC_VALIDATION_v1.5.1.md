# Kiểm tra tĩnh v1.5.1

- Phiên bản source: 1.5.1.
- Project XML và App.config đọc được bằng XML parser.
- 78 lời gọi Stored Procedure trong C# khớp 78 Stored Procedure trong `03_Stored_Procedures_v1.5.1.sql`.
- Không thiếu hoặc dư Stored Procedure so với lời gọi DAO.
- `itam.usp_GhiNhanViTri_FindDevice` đã được bổ sung và gọi qua DAO/BUS.
- `itam.usp_GhiNhanViTri_Save` kiểm tra đầy đủ trường bắt buộc và chống ghi nhận trùng thiết bị.
- `frmGhiNhanViTri.Designer.cs` có 25 cặp `BeginInit/EndInit` cân bằng.
- Các file C# không mất cân bằng dấu ngoặc nhọn.
- Không sử dụng `TableLayoutPanel`.
- Grid thiết bị và grid phiếu có cột khai báo trong Designer.
- Các SearchLookUpEdit có popup GridView và cột khai báo trong Designer.
- Nút in nhãn sử dụng `rptNhanThietBi` và `ReportPrinterService` với profile máy in nhãn.

Môi trường tạo source không có Visual Studio, DevExpress 23.2, SQL Server và driver máy in Windows nên chưa thể Rebuild, chạy Stored Procedure hoặc in nhãn vật lý.
