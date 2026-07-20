# Cập nhật chức năng ghi nhận vị trí – v1.5.1

## Quét thiết bị

Ô quét chấp nhận `MaThietBi` hoặc `ServiceTag`. Khi máy quét gửi phím Enter, ứng dụng gọi `itam.usp_GhiNhanViTri_FindDevice` và tự động thêm đúng thiết bị vào danh sách.

Thiết bị không được thêm khi:

- Đã có khoa/phòng, phòng, người sử dụng hoặc vị trí hiện tại trong bảng thiết bị.
- Đã tồn tại trong phiếu ghi nhận vị trí trạng thái `NEW`, `CONFIRMED` hoặc `IMPORTED`.
- Đã có trong danh sách thiết bị của phiếu đang nhập.

Khi bị chặn, ứng dụng hiển thị mã, tên, Service Tag, khoa/phòng, tòa nhà, phòng, vị trí, người sử dụng và phiếu ghi nhận gần nhất.

## Dữ liệu bắt buộc

Trước khi lưu phải có:

1. Ngày ghi nhận.
2. Khoa/phòng.
3. Tòa nhà.
4. Phòng.
5. Vị trí lắp máy.
6. Người sử dụng.
7. Nhân viên ghi nhận.
8. Ít nhất một thiết bị.

Quy tắc được kiểm tra ở cả UI, BUS và Stored Procedure.

## In nhãn

Grid thiết bị dùng chế độ checkbox chọn nhiều dòng. Nút `In nhãn đã chọn` tạo `rptNhanThietBi` và in trực tiếp qua `ReportPrinterService` đến máy in nhãn đã cấu hình tại `Hệ thống > Cài đặt máy in`.

## Nâng cấp database

Chạy file sau trong SSMS:

`Database/10_Upgrade_v1.5.0_to_v1.5.1_STANDALONE.sql`

File không dùng `:r`, `:setvar` và không cần SQLCMD Mode.
