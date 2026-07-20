# Kiểm tra tĩnh source v1.9.0

## Kết quả

- 110 file C#.
- 32 file `.Designer.cs` trong project UI.
- 7 file project/config/targets được parse XML thành công.
- Không thiếu file được khai báo trong `.csproj`.
- Không có file C# chưa được đưa vào `.csproj`.
- Không phát hiện mất cân bằng dấu ngoặc trong C#.
- Không thiếu event handler được đăng ký trong Designer.
- 88 lời gọi Stored Procedure trong C# khớp 88 Stored Procedure trong script đầy đủ.
- Script nâng cấp v1.9.0 chứa 11 Stored Procedure cần cập nhật, không có tên bị định nghĩa trùng.
- Không phát hiện câu `SELECT/INSERT/UPDATE/DELETE` trực tiếp trong C#.
- Không sử dụng `TableLayoutPanel`.
- `App.config` có đủ tám khóa FTP.
- Bốn màn hình nghiệp vụ đều gắn `uctTepDinhKem` với đúng loại hồ sơ.

## Nội dung đã kiểm tra thêm

- Mật khẩu FTP sử dụng `ProtectedData` và `DataProtectionScope.LocalMachine`.
- File upload được xóa khỏi FTP nếu việc ghi metadata vào database thất bại.
- Stored Procedure kiểm tra hồ sơ đích tồn tại trước khi insert metadata.
- Xóa metadata sử dụng `RowVersion` để tránh xung đột cập nhật.
- Ảnh được clone vào bộ nhớ khi xem để không giữ khóa file tạm.
- Hồ sơ đã xác nhận được tải thêm bản scan nhưng không được xóa file cũ.

## Giới hạn kiểm tra

Môi trường tạo source không có:

- Visual Studio 2022.
- .NET Framework 4.8 compiler/MSBuild.
- DevExpress WinForms 23.2.
- SQL Server.
- Máy chủ FTP thực tế.

Vì vậy vẫn cần thực hiện `Clean/Rebuild Solution`, chạy script nâng cấp và kiểm thử upload/download trên môi trường Windows thật trước khi triển khai chính thức.
