# Cập nhật v1.5.2 - Kiểm tra thiết bị đã ghi nhận vị trí

## Quy tắc mới

Khi quét mã thiết bị hoặc Service Tag, hệ thống chỉ từ chối thêm khi thiết bị đã tồn tại trong `itam.PhieuGhiNhanViTriChiTiet` và phiếu tương ứng có trạng thái `NEW`, `CONFIRMED` hoặc `IMPORTED`.

Các trường vị trí hiện tại trên `itam.ThietBi` như `DonViHienTaiID`, `PhongHienTaiID`, `NhanVienHienTaiID` và `ViTriHienTaiText` không còn là điều kiện chặn.

Nếu chưa từng có trong phiếu ghi nhận vị trí, thiết bị được thêm vào danh sách hiện tại.

Thông báo thiết bị đã ghi nhận hiển thị số phiếu, trạng thái, ngày ghi nhận, khoa/phòng, tòa nhà, phòng, vị trí và người sử dụng.
