# Cập nhật chức năng ghi nhận vị trí v1.5.3

## Chế độ màn hình

Màn hình có hai chế độ tách biệt:

1. **Tạo phiếu mới**
   - Các trường nhập liệu được mở.
   - Cho phép quét và thêm thiết bị.
   - Nút Lưu phiếu được bật.
   - Nút Xác nhận và Chuyển phiếu cấp phát bị khóa cho đến khi phiếu được lưu.

2. **Xem phiếu đã lưu**
   - Các trường thông tin ở chế độ chỉ đọc.
   - Danh sách thiết bị được tải từ phiếu đã chọn.
   - Phiếu `NEW` được bật nút Xác nhận.
   - Phiếu `CONFIRMED` được bật nút Chuyển phiếu cấp phát.
   - Phiếu `IMPORTED` không được xác nhận hoặc import lại.

## Bố cục

- SplitContainer ngoài chia danh sách phiếu bên trái và nội dung bên phải.
- Danh sách phiếu mặc định chiếm khoảng 30% chiều rộng.
- SplitContainer bên phải chia thông tin phiếu phía trên và danh sách thiết bị phía dưới.
- Hai splitter đều cho phép người dùng kéo thay đổi kích thước.
- Thanh chức năng nằm dưới cùng và chiếm toàn bộ chiều rộng.

## Database

`itam.usp_GhiNhanViTri_GetById` trả thêm `NgayNhapKho` của thiết bị để hỗ trợ in nhãn khi xem phiếu cũ.
