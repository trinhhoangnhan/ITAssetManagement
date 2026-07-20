# Hướng dẫn cài đặt IT Asset Management v1.2.0

## Yêu cầu

- Windows 10/11 hoặc Windows Server.
- Visual Studio 2022, workload .NET desktop development.
- .NET Framework 4.8 Developer Pack.
- DevExpress WinForms 23.2 cùng service patch cho tất cả DLL.
- SQL Server 2017 trở lên.

## Cài mới database

Trong SQL Server Management Studio:

1. Mở `Database/00_Install_All_SQLCMD.sql`.
2. Chọn **Query → SQLCMD Mode**.
3. Thực thi script.

## Nâng cấp từ v1.1.1

1. Sao lưu database.
2. Mở `Database/05_Upgrade_v1.1.1_to_v1.2.0_SQLCMD.sql`.
3. Bật SQLCMD Mode.
4. Thực thi script.
5. Chạy `Database/04_Verify_Installation.sql`.

Script nâng cấp tạo hai bảng phiếu, trạng thái `ALLOCATED`/`RETRIEVED` và Stored Procedure mới. Script không thay đổi dữ liệu lịch sử thiết bị hiện có.

## Build source

1. Kiểm tra `Directory.Build.props` trỏ đúng thư mục DevExpress.
2. Chạy `tools/verify_devexpress_references.cmd`.
3. Chạy `reset_designer_cache.cmd`.
4. Mở `ITAssetManagement.sln`.
5. Clean Solution và Rebuild Solution.
6. Đặt `ITAssetManagement.UI` làm Startup Project.

## Máy in nhãn

Driver máy in phải hỗ trợ khổ giấy tùy chỉnh 50 × 25 mm. Tạo hoặc chọn đúng media size trong Printer Preferences. Trong Print Preview, chọn máy in nhãn và kiểm tra Scale là 100%, không bật Fit to page.
