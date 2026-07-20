# Hướng dẫn cài đặt IT Asset Management v1.0.2

## 1. Yêu cầu

- Windows 10/11 hoặc Windows Server phù hợp.
- Visual Studio 2022 có workload **.NET desktop development**.
- .NET Framework 4.8 Developer Pack.
- DevExpress WinForms 23.2 và Visual Studio Integration.
- SQL Server 2017 trở lên.

## 2. Cài database

Chạy theo thứ tự:

1. `Database/01_Database_Schema.sql`
2. `Database/02_Initial_Data.sql`
3. `Database/03_Stored_Procedures_v1.0.0.sql`
4. `Database/04_Verify_Installation.sql`

Có thể dùng `Database/00_Install_All_SQLCMD.sql` khi SSMS đã bật SQLCMD Mode.

## 3. Cấu hình DevExpress

Mở `Directory.Build.props` và kiểm tra:

```xml
<DevExpressBin>C:\Program Files\DevExpress 23.2\Components\Bin\Framework</DevExpressBin>
```

Thư mục phải có tối thiểu các DLL được liệt kê trong `Docs/DESIGNER_FIX_v1.0.2.md`.
Không cần `DevExpress.Printing.Core.v23.2.dll` hoặc `DevExpress.XtraTab.v23.2.dll` cho phiên bản này; `XtraTabControl` nằm trong `DevExpress.XtraEditors.v23.2.dll`.

## 4. Làm sạch cache khi nâng cấp

Đóng Visual Studio rồi chạy:

```text
reset_designer_cache.cmd
```

Script chỉ xóa `.vs`, `bin` và `obj`; không xóa source hoặc database.

## 5. Build

1. Mở `ITAssetManagement.sln`.
2. Chọn `Debug | Any CPU`.
3. Đảm bảo cả 4 project được chọn Build trong Configuration Manager.
4. Chọn **Rebuild Solution**.
5. Đặt `ITAssetManagement.UI` làm Startup Project.

## 6. Kết nối database

1. Chạy chương trình.
2. Chọn **Hệ thống → Kết nối database**.
3. Nhập server, database và kiểu xác thực.
4. Nhấn **Kiểm tra**.
5. Nhấn **Lưu kết nối**.

Chuỗi kết nối được ghi vào file `.exe.config` của ứng dụng. Thư mục cài đặt cần quyền ghi khi người dùng thay đổi cấu hình.

## 7. Mở Designer

Chỉ mở Designer sau khi solution đã Rebuild thành công. Các form có thể mở trực tiếp gồm:

- `frmCrudBase.cs`
- `frmDatabaseConnection.cs`
- `frmThietBi.cs`
- toàn bộ các form danh mục kế thừa `frmCrudBase`

Khi Designer còn dùng cache cũ, đóng Visual Studio và chạy lại `reset_designer_cache.cmd`.
