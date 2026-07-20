# Kết quả kiểm tra tĩnh v1.3.0

## Cấu trúc source

- 65 file C#.
- 19 file `.Designer.cs`, gồm report designer mới.
- XML hợp lệ cho toàn bộ `.csproj`, `.config`, `.targets`, `.resx`.
- Không phát hiện mất cân bằng dấu ngoặc hoặc field Designer trùng tên.
- Số cặp `BeginInit/EndInit` trong Designer cân bằng.

## Database

- 57 lời gọi Stored Procedure trong C#.
- 57 Stored Procedure trong `03_Stored_Procedures_v1.3.0.sql`.
- Không thiếu hoặc dư tên SP giữa DAO và SQL.
- Tìm thiết bị cấp phát có điều kiện `MaTrangThai='STOCK'`.
- Xác nhận cấp phát kiểm tra lại thiết bị vẫn ở trạng thái `STOCK`.

## SearchLookUpEdit

- 6 control SearchLookUpEdit trên màn hình phiếu: người sử dụng, nhân viên thực hiện, đơn vị, tòa nhà, phòng, thiết bị.
- 6 GridView popup có cột khai báo trực tiếp trong Designer.
- Không dùng `PopulateColumns()` cho 5 lookup mới, tránh ghi đè thiết kế cột.

## Report

- `rptPhieuThietBi` có 6 band: TopMargin, BottomMargin, ReportHeader, PageHeader, Detail, ReportFooter.
- Có `.cs`, `.Designer.cs`, `.resx` và khai báo đầy đủ trong `.csproj`.
- `InitializeComponent()` không gọi helper layout tự viết.
- Preview sử dụng `ReportPrintTool`.

## Connection string

- App.config chứa entry `connectionStrings/ITAssetDb`.
- Không còn khóa `ITAssetDb.Encrypted` trong App.config mẫu.
- Không có lời gọi `ProtectSection()` trong source chạy ứng dụng.
- DPAPI ciphertext được lưu trong chính thuộc tính `connectionString`.

## Giới hạn kiểm tra

Môi trường tạo source không có Visual Studio, .NET Framework 4.8 và DevExpress 23.2 có bản quyền, nên chưa thể Rebuild và mở Report Designer thực tế. Cần chạy `tools/verify_devexpress_references.cmd`, Rebuild Solution và kiểm thử trên máy Windows của dự án.
