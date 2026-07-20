# Dashboard quản trị thiết bị v1.8.0

## 1. Mục tiêu phân tích

Dashboard mới được thiết kế theo ba lớp thông tin:

1. **Ảnh chụp hiện trạng tài sản:** tổng số thiết bị, đang sử dụng, tồn kho, bảo trì/sửa chữa, thiếu vị trí/người dùng.
2. **Rủi ro cần xử lý:** hết/sắp hết bảo hành, quá hạn bảo trì, sự cố mới và thiết bị chưa có kế hoạch bảo trì.
3. **Hoạt động quản lý:** cấp phát, thu hồi, ghi nhận vị trí, bảo trì, sự cố và thanh lý theo tháng.

Nguồn dữ liệu được tổng hợp từ `ThietBi`, `TrangThaiThietBi`, `ChungLoaiThietBi`, `DonVi`, `Phong`, `ToaNha`, `NhanVien`, `CauHinhBaoTri`, `PhieuThietBi`, `PhieuGhiNhanViTri`, `BaoTriThietBi`, `SuCoThietBi` và `ThanhLyThietBi`.

## 2. Bộ lọc chung

Dashboard có các bộ lọc:

- Khoảng ngày hoạt động.
- Khoa/phòng.
- Tầng/tòa nhà.
- Chủng loại.
- Trạng thái thiết bị.
- Nhóm hạn bảo trì được chọn trực tiếp từ biểu đồ.

Khoảng ngày áp dụng cho biểu đồ hoạt động và danh sách hoạt động gần nhất. Các bộ lọc khoa/phòng, tầng/tòa nhà, chủng loại, trạng thái và bảo trì áp dụng đồng thời cho toàn bộ KPI, biểu đồ và danh sách thiết bị.

## 3. KPI

Tám KPI gồm:

- Tổng thiết bị.
- Đang sử dụng.
- Tồn kho.
- Đang bảo trì/sửa chữa.
- Chưa đủ vị trí hoặc người sử dụng.
- Đã hết hoặc sẽ hết bảo hành trong 30 ngày.
- Quá hạn bảo trì.
- Sự cố mới chưa xử lý.

## 4. Biểu đồ liên kết

Các chart được liên kết theo cơ chế cross-filter:

- Click **Trạng thái**: lọc lại biểu đồ chủng loại, khoa/phòng, bảo trì, KPI và danh sách chi tiết.
- Click **Chủng loại**: lọc lại trạng thái, khoa/phòng và toàn bộ số liệu còn lại.
- Click **Khoa/phòng**: lọc lại trạng thái, chủng loại và danh sách thiết bị của khoa/phòng đó.
- Click **Nhóm bảo trì**: lọc toàn dashboard theo quá hạn, trong 7 ngày, trong 30 ngày, trên 30 ngày hoặc chưa cấu hình.
- Click **một tháng trên biểu đồ hoạt động**: thay đổi khoảng ngày thành đúng tháng được chọn và tải lại dữ liệu hoạt động.

Click lại cùng điểm của biểu đồ trạng thái/chủng loại/khoa phòng sẽ bỏ điều kiện lọc tương ứng. Nút **Xóa lọc** đưa dashboard về 12 tháng gần nhất và phạm vi toàn bệnh viện.

## 5. Tab tổng quan

Tab tổng quan gồm:

- Biểu đồ thiết bị theo trạng thái.
- Biểu đồ thiết bị theo chủng loại.
- Top 15 khoa/phòng theo số lượng thiết bị.

Ba biểu đồ cùng dùng một bộ lọc và cập nhật lẫn nhau khi người dùng click một điểm dữ liệu.

## 6. Tab xu hướng và cảnh báo

- Biểu đồ hoạt động theo tháng gồm cấp phát, thu hồi, ghi nhận vị trí, bảo trì, sự cố và thanh lý.
- Biểu đồ kế hoạch bảo trì chia thành quá hạn, trong 7 ngày, trong 30 ngày, trên 30 ngày và chưa cấu hình.
- Grid hoạt động gần nhất hiển thị số phiếu, loại phiếu, ngày, trạng thái, người liên quan và số lượng thiết bị.

## 7. Tab chi tiết thiết bị

Grid chi tiết hiển thị:

- Mã, tên, Service Tag.
- Chủng loại, trạng thái, tình trạng.
- Khoa/phòng, tầng/tòa nhà, phòng, người sử dụng.
- Ngày nhập, ngày hết bảo hành, ngày bảo trì kế tiếp.
- Số sự cố trong 12 tháng.
- Cảnh báo ưu tiên.

Dòng quá hạn bảo trì hoặc có sự cố được tô màu cảnh báo. Dữ liệu chi tiết có thể xuất trực tiếp ra XLSX.

## 8. Stored Procedure

`itam.usp_Dashboard_ThietBi` nhận các tham số:

```sql
@TuNgay DATE,
@DenNgay DATE,
@DonViID INT,
@ToaNhaID INT,
@ChungLoaiID INT,
@TrangThaiID SMALLINT,
@BaoTriBucket VARCHAR(20)
```

Stored Procedure trả tám result set theo thứ tự:

1. KPI.
2. Trạng thái.
3. Chủng loại.
4. Khoa/phòng.
5. Xu hướng hoạt động theo tháng.
6. Nhóm bảo trì.
7. Chi tiết thiết bị.
8. Hoạt động gần nhất.

## 9. Tối ưu hiệu năng

Bản nâng cấp bổ sung index cho:

- Ngày bảo trì kế tiếp.
- Lịch sử bảo trì theo thiết bị/ngày.
- Sự cố theo thiết bị/ngày.
- Thanh lý theo thiết bị/ngày.
- Chi tiết ghi nhận vị trí theo thiết bị.

Dashboard không tạo thêm bảng dữ liệu nghiệp vụ.
