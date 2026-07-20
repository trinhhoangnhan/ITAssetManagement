# Static validation v1.5.5

- 86 file C# được kiểm tra cân bằng dấu ngoặc.
- 7 file XML project/config/targets/props hợp lệ.
- 78 lời gọi Stored Procedure trong C# khớp 78 Stored Procedure trong `03_Stored_Procedures_v1.5.5.sql`.
- `viewMain.OptionsBehavior.AutoPopulateColumns = false`.
- Danh sách phiếu chỉ hiển thị 5 cột được khai báo trong Designer.
- `usp_GhiNhanViTri_ImportAllocation` luôn truyền `SoPhieu` NOT NULL khi INSERT.
- Stored Procedure có transaction, rollback, kiểm tra RowVersion và chống chuyển cấp phát trùng.

Môi trường hiện tại không có SQL Server/Visual Studio/DevExpress nên chưa thể compile và chạy thực tế.
