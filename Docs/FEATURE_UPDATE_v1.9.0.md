# Cập nhật chức năng v1.9.0

## 1. Màn hình bảo trì thiết bị

Thông tin nhập liệu gồm:

- Thiết bị (*).
- Ngày bảo trì (*).
- Nhân viên bảo trì (*).
- Tình trạng trước bảo trì.
- Tình trạng sau bảo trì (*).
- Ngày bảo trì tiếp theo.
- Nội dung bảo trì (*).
- Ghi chú.

Khi chọn một phiếu trên GridView, toàn bộ dữ liệu được nạp lại vào control. Phiếu `NEW` được chỉnh sửa/xác nhận; phiếu đã xác nhận chỉ xem và tải thêm bản scan.

## 2. Màn hình sự cố – hư hỏng

Đã tách riêng hai trường nhân sự:

- Người báo sự cố (*).
- Nhân viên tiếp nhận (*).

Các trường còn lại gồm thiết bị, ngày sự cố, hướng xử trí, mô tả sự cố, kết quả xử lý và ghi chú. Trạng thái thiết bị chỉ được cập nhật khi xác nhận phiếu theo Stored Procedure.

## 3. Màn hình chuyển thanh lý

Thông tin bắt buộc:

- Thiết bị.
- Ngày đề xuất.
- Nhân viên đề xuất.
- Lý do thanh lý.

Phiếu đã xác nhận bị khóa dữ liệu, nhưng vẫn có thể tải thêm hình ảnh/file biên bản ký nhận.

## 4. Màn hình nhắc bảo trì

- Chọn thiết bị bằng SearchLookUpEdit thay vì nhập ID.
- Cấu hình chu kỳ tháng, ngày bảo trì gần nhất, ngày kế tiếp, số ngày nhắc trước và trạng thái áp dụng.
- Tự tính ngày kế tiếp khi thay đổi ngày gần nhất hoặc chu kỳ.
- Cho phép lưu mới và cập nhật lại cấu hình hiện có.

## 5. Tệp đính kèm

Mỗi màn hình có vùng tệp riêng với các chức năng:

- Tải lên nhiều file/hình ảnh.
- Nhập mô tả chung cho lần tải.
- Xem ảnh trực tiếp.
- Mở file bằng ứng dụng mặc định.
- Tải file về máy.
- Xóa file khi hồ sơ chưa khóa.
- Reload danh sách.

Metadata lưu tại SQL Server; nội dung file lưu trên FTP.

## 6. Phân lớp kỹ thuật

```text
UI: uctTepDinhKem, frmFtpSettings, frmFileViewer
  ↓
BUS: FtpBUS, AttachmentBUS
  ↓
DAO: FtpConfigurationDAO, FtpStorageDAO, AttachmentDAO
  ↓
SQL Server: itam.TepDinhKem + Stored Procedures
FTP Server: nội dung file/hình ảnh
```
