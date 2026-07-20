# Hướng dẫn cài đặt v1.9.0

## Yêu cầu

- Windows 10/11 hoặc Windows Server.
- Visual Studio 2022 với .NET desktop development.
- .NET Framework 4.8 Developer Pack.
- DevExpress WinForms 23.2 cùng service patch.
- SQL Server 2017 trở lên.
- Máy chủ FTP/FTPS có thể truy cập từ máy chạy ứng dụng.

## Nâng cấp source

1. Sao lưu source v1.8.1.
2. Đóng Visual Studio.
3. Chép đè patch v1.9.0.
4. Xóa `.vs`, `bin`, `obj` của bốn project.
5. Chạy công cụ kiểm tra reference.
6. Build theo thứ tự DTO → DAO → BUS → UI.

## Nâng cấp database

1. Sao lưu database.
2. Mở `Database\17_Upgrade_v1.8.1_to_v1.9.0_STANDALONE.sql`.
3. Kiểm tra dòng `USE [ITAssetManagement]` đúng tên database.
4. Nhấn F5 trong SSMS.
5. Chạy `Database\04_Verify_Installation.sql`.

Không cần SQLCMD Mode.

## Cấu hình FTP

1. Khởi động chương trình.
2. Mở **Hệ thống → Cấu hình FTP**.
3. Nhập thông tin.
4. Nhấn **Kiểm tra kết nối**.
5. Nhấn **Lưu cấu hình**.

Thư mục cài ứng dụng phải cho phép người dùng ghi file `ITAssetManagement.exe.config`, tương tự chức năng lưu connection string và máy in.

## Kiểm thử tối thiểu

- Lưu mới một phiếu bảo trì rồi upload ảnh.
- Xem ảnh trực tiếp và tải về.
- Xác nhận phiếu, sau đó thử tải thêm bản scan.
- Kiểm tra nút xóa bị khóa trên phiếu đã xác nhận.
- Thử upload/view trên sự cố và thanh lý.
- Lưu cấu hình nhắc bảo trì rồi gắn tài liệu hướng dẫn nếu cần.
