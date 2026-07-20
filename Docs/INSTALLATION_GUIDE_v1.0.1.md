# Hướng dẫn cài đặt IT Asset Management v1.0.1

## 1. Yêu cầu máy phát triển

- Windows 10/11 hoặc Windows Server có .NET Framework 4.8.
- Visual Studio 2022 với workload **.NET desktop development**.
- DevExpress WinForms 23.2 đã được cài và có bản quyền hợp lệ.
- SQL Server 2017 trở lên và SQL Server Management Studio.

## 2. Cài database

Mở SSMS bằng tài khoản có quyền tạo database. Chạy theo thứ tự:

1. `Database/01_Database_Schema.sql`
2. `Database/02_Initial_Data.sql`
3. `Database/03_Stored_Procedures_v1.0.1.sql`
4. `Database/04_Verify_Installation.sql`

Có thể chạy `00_Install_All_SQLCMD.sql` khi đã bật **Query > SQLCMD Mode** và thư mục hiện hành là thư mục `Database`.

Kết quả mong đợi từ script kiểm tra:

- Database `ITAssetManagement` tồn tại.
- Schema `itam` có đủ bảng, view và stored procedure.
- Dữ liệu tòa nhà, đơn vị, phòng, nhân viên và thiết bị có số lượng lớn hơn 0.

## 3. Cấu hình DevExpress

Mặc định solution tìm DLL tại:

```text
C:\Program Files\DevExpress 23.2\Components\Bin\Framework
```

Nếu máy cài ở vị trí khác, sửa `DevExpressBin` trong `Directory.Build.props`, hoặc build bằng tham số:

```bat
msbuild ITAssetManagement.sln /p:DevExpressBin="D:\DevExpress\23.2\Bin\Framework"
```

Không chép hoặc phát hành file font. Khi triển khai DLL DevExpress, thực hiện theo điều khoản bản quyền DevExpress của đơn vị.

## 4. Build source

1. Mở `ITAssetManagement.sln` bằng Visual Studio 2022.
2. Chọn `ITAssetManagement.UI` làm Startup Project.
3. Chọn `Debug | Any CPU`.
4. Chọn **Build > Rebuild Solution**.
5. Nếu Visual Studio báo thiếu reference DevExpress, kiểm tra lại `DevExpressBin` và phiên bản phải đúng `23.2`.

## 5. Cấu hình kết nối

Lần đầu chạy, hệ thống tự mở màn hình **Cấu hình kết nối cơ sở dữ liệu**.

Nhập:

- Máy chủ SQL, ví dụ `SERVER01` hoặc `SERVER01\MSSQLSERVER`.
- Database: `ITAssetManagement`.
- Windows Authentication hoặc SQL Server Authentication.
- Chọn `Trust server certificate` khi chứng thư SQL Server chưa được máy trạm tin cậy.

Nhấn **Kiểm tra**, sau đó **Lưu kết nối**. Connection string được ghi vào file `ITAssetManagement.exe.config`, mục `connectionStrings/ITAssetDb`.

Ứng dụng cần quyền ghi vào thư mục chứa file `.exe.config`. Không nên cài vào thư mục bị khóa ghi như `Program Files` nếu người dùng không có quyền sửa. Có thể cấp quyền Modify cho thư mục ứng dụng hoặc chạy cấu hình lần đầu bằng tài khoản quản trị.

Ưu tiên Windows Authentication. Khi dùng SQL Authentication, mật khẩu nằm trong connection string của file cấu hình; cần giới hạn quyền đọc file và dùng tài khoản SQL chỉ có quyền cần thiết trên database `ITAssetManagement`.

## 6. Quyền SQL đề xuất

Tạo login/user riêng cho ứng dụng và cấp:

- `CONNECT` database.
- `EXECUTE` trên schema `itam`.
- `SELECT` trên view cần hiển thị nếu có truy cập trực tiếp trong báo cáo sau này.

Phiên bản source hiện tại chỉ gọi stored procedure, vì vậy không cần cấp trực tiếp `INSERT/UPDATE/DELETE` cho các bảng nếu stored procedure dùng ownership chaining bình thường.

Ví dụ:

```sql
USE ITAssetManagement;
CREATE USER [DOMAIN\ITAssetUser] FOR LOGIN [DOMAIN\ITAssetUser];
GRANT EXECUTE ON SCHEMA::itam TO [DOMAIN\ITAssetUser];
GRANT SELECT ON SCHEMA::itam TO [DOMAIN\ITAssetUser];
```

## 7. Kiểm tra vận hành

- Mở danh mục Tòa nhà, Đơn vị, Phòng và Nhân viên; dữ liệu import phải hiển thị.
- Mở Danh sách thiết bị và tìm theo mã/serial.
- Thử thêm một thiết bị test, lưu, đóng form và mở lại.
- Mở hai máy trạm cùng sửa một thiết bị; máy lưu sau phải nhận cảnh báo dữ liệu đã thay đổi do kiểm soát `rowversion`.

## 8. Giới hạn phiên bản 1.0.1

Chưa có các màn hình và bảng giao dịch lịch sử cho bàn giao, điều chuyển, mượn trả, sửa chữa, bảo trì, kiểm kê và thanh lý. Không nên dùng trường vị trí hiện tại để thay thế lịch sử giao dịch; các chức năng này sẽ được thiết kế ở phiên bản tiếp theo.


## Khắc phục lỗi WinForms Designer

1. Đóng Visual Studio.
2. Xóa các thư mục `.vs`, `bin` và `obj` trong solution.
3. Kiểm tra `DevExpressBin` trong `Directory.Build.props`.
4. Mở solution, chọn **Build > Rebuild Solution**.
5. Mở `frmThietBi.cs` bằng **View Designer**.

Không thêm `DevExpress.Design.v23.2.dll` vào project. DLL thiết kế được Visual Studio/DevExpress Extension quản lý. Nếu các reference runtime đều hợp lệ nhưng toolbox hoặc designer DevExpress vẫn không tải, chạy DevExpress Installer và chọn **Repair / Visual Studio Integration** cho Visual Studio đang sử dụng.
