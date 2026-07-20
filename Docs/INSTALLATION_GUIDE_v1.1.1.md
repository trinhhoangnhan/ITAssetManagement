# Cài đặt IT Asset Management v1.1.1

1. Cài Visual Studio 2022, .NET Framework 4.8 Developer Pack và DevExpress WinForms 23.2.
2. Cài mới: chạy `Database/00_Install_All_SQLCMD.sql` trong SSMS với SQLCMD Mode.
3. Nâng cấp từ v1.0.3: sao lưu database rồi chạy `Database/05_Upgrade_v1.0.3_to_v1.1.1_SQLCMD.sql`.
4. Kiểm tra `Directory.Build.props` trỏ đúng thư mục DLL DevExpress.
5. Xóa `.vs`, `bin`, `obj`, sau đó Rebuild Solution.
6. Chạy ứng dụng, mở **Hệ thống > Kết nối database**, kiểm tra và lưu kết nối.

## Mã hóa kết nối
Sau khi lưu, section `connectionStrings` trong file `ITAssetManagement.exe.config` được mã hóa bằng Windows DPAPI (`DataProtectionConfigurationProvider`). File config không còn hiển thị server, user và password dạng rõ. Cấu hình đã mã hóa gắn với máy Windows lưu cấu hình; khi chuyển ứng dụng sang máy khác phải cấu hình lại kết nối.

## Quyền ghi file cấu hình

Ứng dụng ghi kết nối vào file `ITAssetManagement.exe.config` tại thư mục chạy chương trình. Tài khoản Windows chạy ứng dụng cần quyền Modify đối với thư mục này. Khi chạy trong Visual Studio, file được cập nhật là file config trong `bin\Debug` hoặc `bin\Release`, không phải `App.config` ở thư mục source.

## Lưu ý khi nâng cấp database

Script nâng cấp xóa vĩnh viễn dữ liệu trong `itam.TaiKhoanNguoiDung`, `itam.DangKySinhTracHoc` và cột `itam.ChiTietMayTinh.TaiKhoanDangNhapID`. Phải sao lưu database trước khi chạy.


## Kiểm tra DevExpress trước khi build

Chạy `tools\verify_devexpress_references.cmd`. Project hiện yêu cầu thêm `DevExpress.Printing.v23.2.Core.dll` do GridControl triển khai IBasePrintable. Toàn bộ reference nằm tại `Build\DevExpress.WinForms23.2.targets`.
