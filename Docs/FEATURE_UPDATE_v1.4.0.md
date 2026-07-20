# Chức năng v1.4.0

- Thu hồi chọn hướng xử trí từ `TrangThaiThietBi`, mặc định `RETRIEVED`.
- Lưu phiếu cấp phát chuyển `ALLOCATED`; xác nhận chuyển `IN_USE`.
- `rptNhanThietBi` là XtraReport có Designer, khổ 50x25 mm.
- Màn hình in nhãn tự tìm và chọn tất cả dòng sau khi ô nhập được validate.
- Phiếu ghi nhận vị trí: quét mã/service tag, cảnh báo vị trí đã có thiết bị, xác nhận và chuyển thành phiếu cấp phát nguồn `IMPORT`.
- Bảo trì: lưu phiếu chuyển trạng thái `MAINTENANCE`, xác nhận tình trạng sau và in phiếu.
- Sự cố: hướng xử trí theo trạng thái `REPAIR`, `RETIRED`, `LIQUIDATION_PENDING` hoặc trạng thái khác.
- Thanh lý: xác nhận chuyển `LIQUIDATION_PENDING`.
- Cấu hình chu kỳ và danh sách nhắc bảo trì.
