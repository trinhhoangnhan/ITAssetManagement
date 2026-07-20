# Hướng dẫn cài đặt IT Asset Management v1.3.0

## Yêu cầu

- Visual Studio 2022 với .NET desktop development.
- .NET Framework 4.8 Developer Pack.
- DevExpress WinForms Controls và Reporting 23.2 cùng service patch.
- SQL Server 2017 trở lên.

## Cài mới database

1. Mở SSMS.
2. Bật **Query → SQLCMD Mode**.
3. Chạy `Database/00_Install_All_SQLCMD.sql`.
4. Chạy `Database/04_Verify_Installation.sql` nếu cần kiểm tra lại.

## Nâng cấp từ v1.2.1

1. Sao lưu database và source.
2. Chép đè patch v1.3.0.
3. Bật SQLCMD Mode và chạy `Database/07_Upgrade_v1.2.1_to_v1.3.0_SQLCMD.sql`.
4. Chạy `tools/verify_devexpress_references.cmd`.
5. Chạy `reset_designer_cache.cmd`.
6. Clean và Rebuild Solution.

## Cấu hình database

Ứng dụng đọc `connectionStrings/ITAssetDb` trong file exe.config trước. Nếu trống hoặc không kết nối được, màn hình kết nối sẽ mở. Khi lưu, chuỗi kết nối được mã hóa DPAPI theo máy Windows và ghi lại vào thuộc tính `connectionString`.

## Report Designer

Mở `src/ITAssetManagement.UI/Reports/rptPhieuThietBi.cs`, chọn **View Designer**. Nếu Designer không mở, Repair DevExpress Reporting 23.2 và kiểm tra đủ các DLL trong `Build/DevExpress.WinForms23.2.targets`.
