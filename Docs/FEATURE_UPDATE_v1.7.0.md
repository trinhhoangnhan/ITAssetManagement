# Cập nhật chức năng v1.7.0

## 1. Màn hình danh mục

Mười hai màn hình danh mục sử dụng chung `frmCrudBase` và được bố trí thành ba vùng:

```text
┌──────────────────────────────────────────────┐
│ Khu vực nhập liệu — chiều cao cố định        │
├──────────────────────────────────────────────┤
│ GridView danh sách — chiếm phần còn lại      │
├──────────────────────────────────────────────┤
│ Thanh nút thao tác — cố định dưới cùng       │
└──────────────────────────────────────────────┘
```

Các nút:

- **Thêm mới:** xóa dữ liệu nhập và chuyển sang chế độ tạo mới.
- **Lưu:** chỉ dùng khi đang tạo bản ghi mới.
- **Cập nhật:** chỉ dùng khi đã chọn một dòng.
- **Xóa:** xóa liên kết hoặc ngừng sử dụng tùy loại danh mục.
- **Reload:** tải lại dữ liệu.
- **Xuất template:** tạo file XLSX mẫu.
- **Import Excel:** import/upsert dữ liệu.
- **Export dữ liệu:** xuất dữ liệu hiện có.
- **Thoát:** đóng màn hình.

Các màn hình được hỗ trợ:

1. Tòa nhà/tầng.
2. Khoa/phòng.
3. Phòng/vị trí.
4. Nhân viên.
5. Chủng loại thiết bị.
6. Hãng sản xuất.
7. Model thiết bị.
8. Trạng thái thiết bị.
9. Tình trạng thiết bị.
10. Hạng mục cấu hình.
11. Đơn vị–tòa nhà.
12. Nhân viên–đơn vị.

## 2. Import và export danh mục

`SimpleXlsxService` đọc/ghi `.xlsx` trực tiếp bằng Open XML package, không yêu cầu cài Microsoft Office và không bổ sung thư viện Excel bên ngoài.

Mọi dòng import đi qua:

```text
UI → CatalogTransferBUS → BUS danh mục hiện có → DAO → Stored Procedure Save
```

Do đó các kiểm tra nghiệp vụ hiện có vẫn được áp dụng. Mã đã tồn tại sẽ được cập nhật; mã chưa có sẽ được thêm mới. Lỗi từng dòng được ghi vào file `*.import-errors.txt` cạnh file import.

## 3. Vector icon cho Ribbon

Các menu chính dùng SVG được tạo nội bộ bởi `SvgIconProvider`. Không cần phân phối file PNG/JPG rời và icon vẫn rõ khi thay đổi DPI.

## 4. Báo cáo

Màn hình `frmBaoCaoThietBi` gồm:

- Thiết bị theo khoa/phòng.
- Thiết bị theo vị trí lắp.
- Thiết bị theo người nhận/người dùng.
- Thiết bị toàn viện theo chủng loại.
- Thiết bị theo trạng thái, gom nhóm theo chủng loại.

Các GridView có cột khai báo trong Designer và chỉ đọc.

## 5. Dashboard

Dashboard hiển thị:

- Tổng thiết bị.
- Thiết bị đang sử dụng.
- Thiết bị tồn kho.
- Thiết bị đến hạn bảo trì.
- Biểu đồ thiết bị theo trạng thái.
- Biểu đồ thiết bị theo chủng loại.
- Ba mươi hoạt động gần nhất, gồm cấp phát/thu hồi, ghi nhận vị trí, bảo trì, sự cố và thanh lý.

## 6. Database

Các đối tượng mới:

- `itam.usp_DanhMuc_Export`.
- `itam.usp_BaoCao_ThietBiTheoKhoa`.
- `itam.usp_BaoCao_ThietBiTheoViTri`.
- `itam.usp_BaoCao_ThietBiTheoNguoiDung`.
- `itam.usp_BaoCao_ThietBiTheoChungLoai`.
- `itam.usp_BaoCao_ThietBiTheoTrangThai`.
- `itam.usp_Dashboard_ThietBi`.

Không thêm hoặc xóa bảng trong v1.7.0.
