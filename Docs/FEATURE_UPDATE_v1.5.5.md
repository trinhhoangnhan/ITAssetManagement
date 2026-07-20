# Cập nhật v1.5.5

## Danh sách phiếu

GridView bên trái chỉ hiển thị: Số phiếu, Ngày ghi nhận, Khoa/phòng, Phòng và Trạng thái. Các cột Tòa nhà, Vị trí, Người sử dụng và Nhân viên ghi nhận vẫn có thể được dùng trong dữ liệu nhưng bị ẩn trong Designer. `AutoPopulateColumns` được tắt để GridView không tự tạo cột ngoài thiết kế.

## Sửa lỗi SoPhieu NULL

Cột `itam.PhieuThietBi.SoPhieu` là NOT NULL. Stored Procedure cũ insert không có số phiếu rồi mới update sau, nên insert thất bại. Stored Procedure mới tạo số tạm duy nhất `TMP-<GUID>`, insert phiếu, lấy `PhieuID`, sau đó cập nhật thành `CP-00000001`. Toàn bộ thao tác chạy trong transaction và rollback khi lỗi.

## Nâng cấp

Chạy `Database/13_Upgrade_v1.5.4_to_v1.5.5_STANDALONE.sql` trực tiếp trong SSMS.
