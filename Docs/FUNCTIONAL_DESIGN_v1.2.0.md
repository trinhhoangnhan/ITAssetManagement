# Thiết kế nghiệp vụ v1.2.0

## 1. Mô hình phiếu

Hệ thống dùng chung hai bảng:

- `itam.PhieuThietBi`: thông tin đầu phiếu.
- `itam.PhieuThietBiChiTiet`: danh sách thiết bị và dữ liệu snapshot tại thời điểm lập phiếu.

`LoaiPhieu`:

- `CAP_PHAT`: cấp phát.
- `THU_HOI`: thu hồi.

`TrangThaiPhieu`:

- `DRAFT`: phiếu nháp, được sửa/xóa.
- `CONFIRMED`: đã xác nhận, không được sửa/xóa.

## 2. Cấp phát thiết bị

Thông tin bắt buộc:

- Người nhận.
- Khoa/phòng.
- Tòa nhà.
- Phòng lắp máy.
- Nhân viên giao.
- Ít nhất một thiết bị.

Thiết bị được tìm theo mã thiết bị, serial hoặc service tag. Khi xác nhận:

- Trạng thái thiết bị thành `ALLOCATED`.
- Cập nhật `NhanVienHienTaiID`, `DonViHienTaiID`, `PhongHienTaiID`.
- Cập nhật `ViTriHienTaiText` và `NgayBanGiaoHienTai`.
- Cập nhật tình trạng sau giao nếu người dùng khai báo.

## 3. Thu hồi thiết bị

Người dùng chọn người đang sử dụng trước. Danh sách thiết bị chỉ tải các thiết bị đang thuộc người đó. Khi xác nhận:

- Kiểm tra lại người sử dụng, đơn vị và phòng hiện tại để tránh thu hồi nhầm.
- Các thiết bị khác phòng phải lập phiếu riêng.
- Trạng thái thiết bị thành `RETRIEVED`.
- Xóa người dùng, đơn vị, phòng, vị trí và ngày bàn giao hiện tại.
- Cập nhật tình trạng sau thu hồi nếu có.

## 4. Vòng đời phiếu

1. Nhấn **Thêm mới** để nhập phiếu mới.
2. Nhấn **Lưu** để tạo phiếu nháp và cấp số phiếu tự động.
3. Chọn phiếu nháp rồi nhấn **Sửa** để cập nhật.
4. Nhấn **Xác nhận giao/thu hồi** sau khi kiểm tra dữ liệu.
5. Sau xác nhận, các chức năng sửa, xóa, thêm và bỏ thiết bị bị khóa.
6. Phiếu đã lưu có thể in; trạng thái nháp hoặc đã xác nhận được thể hiện trên bản in.

Số phiếu:

- Cấp phát: `CPyyyyMMdd-0001`.
- Thu hồi: `THyyyyMMdd-0001`.

## 5. Kiểm soát đồng thời

Mỗi phiếu có `RowVersion`. Stored Procedure chỉ sửa, xóa hoặc xác nhận khi RowVersion gửi từ ứng dụng còn khớp với database. Nếu người khác đã thay đổi phiếu, thao tác hiện tại bị từ chối và transaction được rollback.

## 6. In nhãn thiết bị

- Kích thước giấy: 50 mm × 25 mm.
- Padding: 1 mm mỗi cạnh.
- Khung: nét 2 px.
- Vùng tên thiết bị: 55% chiều cao vùng nội dung.
- Vùng barcode Code 128-B: 25% chiều cao.
- Vùng ngày nhập hàng: 20% chiều cao.
- Dữ liệu barcode là tên thiết bị; ký tự tiếng Việt được bỏ dấu để tương thích Code 128-B và máy quét thông dụng.
