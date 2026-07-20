# Static validation v1.6.0

- 86 file C#.
- 27 file Designer.
- 78 lời gọi Stored Procedure khớp 78 Stored Procedure.
- 1 SQL function dùng chung để định dạng số phiếu thiết bị.
- Không còn cơ chế reflection để gán `PaperSource`.
- `PaperSource` được áp dụng trong `PrintingSystem.StartPrint` trên `PrintDocument` thật của driver.
- `usp_GhiNhanViTri_Search` tìm theo số phiếu, mã thiết bị và Service Tag.
- Không có event phân cấp lookup trong file Designer.
- Các file `.csproj`, `App.config`, targets và props hợp lệ về XML.

Môi trường tạo source không có Visual Studio, DevExpress 23.2, SQL Server và driver máy in Windows nên chưa thể Rebuild hoặc in thử vật lý.
