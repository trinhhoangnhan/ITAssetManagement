# Static validation v1.8.0

- VersionInfo và Assembly version: `1.8.0`.
- 98 file C#; 29 file Designer.
- Các file `.csproj`, `App.config`, `Directory.Build.props` và targets hợp lệ về XML.
- Mọi file Compile trong project đều tồn tại.
- 85 lời gọi Stored Procedure trong C# khớp 85 Stored Procedure trong `03_Stored_Procedures_v1.8.0.sql`.
- Dashboard Stored Procedure trả 8 result set theo hợp đồng với UI.
- Không có helper tùy biến được gọi trong `InitializeComponent()` của các Designer mới.
- Các cột SearchLookUpEdit, GridView chi tiết và GridView hoạt động được khai báo trong Designer.
- Không bổ sung DLL DevExpress mới ngoài Charts đã có từ v1.7.0.
- Script nâng cấp `16_Upgrade_v1.7.1_to_v1.8.0_STANDALONE.sql` không dùng `:r`, `:setvar` hoặc SQLCMD Mode.

Môi trường tạo source không có Visual Studio 2022, DevExpress 23.2 và SQL Server nên chưa thể Rebuild hoặc thực thi Stored Procedure thực tế.
