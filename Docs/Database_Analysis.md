# Phân tích dữ liệu và thiết kế CSDL IT Asset Management

## 1. Phạm vi đã phân tích

Nguồn dữ liệu gồm:

- `IT ASSET(1).xlsx`: danh sách thiết bị, người dùng, email, phân bổ tài sản, phần mềm laptop và dữ liệu đăng ký sinh trắc học.
- `dm_toa_nha.xlsx`: danh mục tầng/tòa nhà.
- `dm_khoa.xlsx`: danh mục khoa/phòng chức năng.
- `dm_phong.xlsx`: danh mục phòng/vị trí nghiệp vụ.
- `dm_nhan_vien.xlsx`: danh mục nhân viên.

Thiết kế hiện tại chỉ bao gồm **danh mục và trạng thái hiện tại của thiết bị**. Các bảng lịch sử bàn giao, điều chuyển, thu hồi, sửa chữa, bảo trì, kiểm kê và thanh lý được để lại cho giai đoạn tiếp theo.

## 2. Thống kê dữ liệu

### 2.1. Thiết bị vật lý

| Sheet | Số thiết bị |
|---|---:|
| LAPTOP | 26 |
| CPU | 238 |
| MONITOR | 239 |
| QMS MONITOR | 75 |
| TV_MEETING | 8 |
| UPS | 236 |
| BLACK WHITE PRINTER | 69 |
| BARCODE PRINTER | 34 |
| BARCODE SCANNER | 24 |
| OTHER DEVICE | 5 |
| **Tổng cộng** | **954** |

Không phát hiện mã thiết bị hoặc số serial/service tag bị trùng trong các sheet thiết bị vật lý.

### 2.2. Danh mục tổ chức

| Danh mục | Số bản ghi | Có hiệu lực |
|---|---:|---:|
| Tòa/tầng | 12 | 12 |
| Khoa/phòng chức năng | 34 | 31 |
| Phòng/vị trí | 284 | 274 |
| Nhân viên | 369 | 368 |

Các quan hệ mã `Phòng -> Khoa`, `Phòng -> Tòa`, `Khoa -> Tòa` và `Nhân viên -> Khoa` đều đang tham chiếu đúng mã nguồn, không phát hiện mã mồ côi. Có 256 nhân viên được gán nhiều hơn một khoa, vì vậy quan hệ nhân viên-khoa bắt buộc phải là nhiều-nhiều.

## 3. Phân loại sheet đúng bản chất dữ liệu

### Nhóm thiết bị vật lý

`LAPTOP`, `CPU`, `MONITOR`, `QMS MONITOR`, `TV_MEETING`, `UPS`, `BLACK WHITE PRINTER`, `BARCODE PRINTER`, `BARCODE SCANNER`, `OTHER DEVICE`.

### Nhóm cấu hình thiết bị

`LAPTOP SOFTWARE` là danh sách phần mềm và checklist cấu hình theo laptop. Một số cột như `DOMAIN JOIN`, `Create User/Admin`, `Mac Address Collected` không phải phần mềm, nên được thiết kế thành **hạng mục cấu hình/checklist**, không tạo một cột cố định cho từng phần mềm.

### Nhóm người dùng và tài khoản

`USER`, `EMAIL` và một phần `USER ASSET` là dữ liệu người dùng/tài khoản. Danh mục `dm_nhan_vien.xlsx` phải là nguồn nhân viên chính; các sheet trong IT ASSET chỉ dùng để bổ sung email, domain account hoặc đối chiếu dữ liệu.

### Nhóm sinh trắc học

`Access Control ZKteco` và `ACCESS CONTROL FACEID` là danh sách nhân viên đã/chưa đăng ký sinh trắc học, không phải danh sách thiết bị vật lý. Dữ liệu này được tách sang bảng tùy chọn `DangKySinhTracHoc`.

### Nhóm phân bổ hiện tại

`USER ASSET` chứa ảnh chụp trạng thái người dùng đang giữ CPU, màn hình hoặc laptop. Giai đoạn này dữ liệu được cập nhật vào các cột người dùng/vị trí hiện tại của bảng thiết bị. Lịch sử bàn giao sẽ được thiết kế sau.

## 4. Các vấn đề chất lượng dữ liệu cần xử lý trước khi import

1. **Trạng thái và vị trí bị trộn chung**: ví dụ `IN STOCK L5-B-5017`, `IN USE CDHA`, `L8-B` nằm trong cột Status. Cần tách thành trạng thái chuẩn và vị trí/khoa tương ứng.
2. **Không thống nhất chữ hoa/thường**: `STOCK`, `Stock`, `1 Year`, `1 year`, `3 YEARS`.
3. **Ngày đang là số serial của Excel**: phải chuyển sang kiểu `date` trước khi ghi SQL Server.
4. **Tên người dùng không đủ tin cậy để làm khóa**: 11/75 thông tin phân bổ khảo sát không khớp trực tiếp với danh mục nhân viên; có tên trùng như `Nguyễn Ngọc Sơn` xuất hiện với nhiều mã nhân viên. Phải liên kết bằng `MaNhanVien`.
5. **USER ASSET dùng location dạng số** như `501`, `511`, `539`, trong khi file `dm_phong` không cung cấp ID nội bộ tương ứng. Cần xuất thêm bảng ánh xạ ID phòng từ hệ thống nguồn hoặc đối chiếu thủ công.
6. **Cột Administrator trong LAPTOP có dấu hiệu chứa mật khẩu dạng rõ**. Tuyệt đối không import mật khẩu này vào CSDL. Nếu có nhu cầu quản lý tài khoản đặc quyền, nên dùng password vault hoặc dữ liệu được mã hóa độc lập.
7. `dm_nhan_vien` chứa nhiều trường nhạy cảm như mật khẩu ký, tài khoản hóa đơn điện tử. Hệ thống IT Asset chỉ đồng bộ các trường cần thiết: mã nhân viên, họ tên, email, điện thoại, chức danh, khoa và trạng thái.
8. `LAPTOP SOFTWARE` có 22 bản ghi trong khi có 26 laptop; các laptop `LAP23` đến `LAP26` chưa có checklist cấu hình.

## 5. Mô hình dữ liệu đề xuất

### Danh mục tổ chức

- `itam.ToaNha`: mã và tên tầng/tòa.
- `itam.DonVi`: khoa/phòng chức năng.
- `itam.DonViToaNha`: quan hệ nhiều-nhiều giữa đơn vị và tòa.
- `itam.Phong`: phòng/vị trí, liên kết đơn vị và tòa.
- `itam.NhanVien`: bản sao tối giản của danh mục nhân viên.
- `itam.NhanVienDonVi`: quan hệ nhiều-nhiều nhân viên-khoa.
- `itam.TaiKhoanNguoiDung`: domain account, email account, local account; không lưu mật khẩu.

### Danh mục thiết bị

- `itam.ChungLoaiThietBi`: laptop, desktop, monitor, UPS, máy in, scanner...
- `itam.HangSanXuat`: Dell, HP, Brother, Zebra, APC, ViewSonic...
- `itam.ModelThietBi`: model, mô tả, bảo hành mặc định, thông số JSON.
- `itam.TrangThaiThietBi`: tồn kho, đang sử dụng, sửa chữa, thanh lý...
- `itam.TinhTrangThietBi`: mới, tốt, xuống cấp, hư hỏng...

### Thiết bị

- `itam.ThietBi`: bảng trung tâm, chứa mã tài sản, serial/service tag, loại, model, ngày nhập, bảo hành, trạng thái và người/vị trí đang sử dụng.
- `itam.ChiTietMayTinh`: computer name, CPU, RAM, storage, OS, domain.
- `itam.ChiTietManHinh`: kích thước và thông tin màn hình.
- `itam.CardMang`: nhiều card LAN/Wi-Fi và địa chỉ MAC/IP của một thiết bị.
- `itam.ThuocTinhThietBi`: thông số mở rộng cho GPU, converter, UPS hoặc loại thiết bị phát sinh.

### Cấu hình và phần mềm

- `itam.HangMucCauHinh`: danh mục phần mềm/checklist cấu hình.
- `itam.ThietBiHangMucCauHinh`: trạng thái thực hiện từng hạng mục trên từng thiết bị.

### Dữ liệu tùy chọn

- `itam.DangKySinhTracHoc`: trạng thái đăng ký ZKTeco/FaceID của nhân viên.

## 6. Ánh xạ từ sheet sang bảng

| Sheet nguồn | Bảng đích chính |
|---|---|
| LAPTOP | `ThietBi`, `ChiTietMayTinh`, `CardMang` |
| LAPTOP SOFTWARE | `ThietBiHangMucCauHinh` |
| CPU | `ThietBi`, `ChiTietMayTinh` |
| MONITOR | `ThietBi`, `ChiTietManHinh` |
| QMS MONITOR | `ThietBi`, `ChiTietManHinh`; tách vị trí khỏi Status |
| TV_MEETING | `ThietBi`, `ChiTietManHinh` |
| UPS | `ThietBi`, thông số mở rộng nếu cần |
| BLACK WHITE PRINTER | `ThietBi` với chủng loại máy in văn phòng |
| BARCODE PRINTER | `ThietBi` với chủng loại máy in mã vạch |
| BARCODE SCANNER | `ThietBi` với chủng loại scanner |
| OTHER DEVICE | `ThietBi`; phân loại GPU/Converter theo Device Type |
| USER | Đối chiếu `NhanVien`, bổ sung `TaiKhoanNguoiDung` |
| EMAIL | `TaiKhoanNguoiDung` |
| USER ASSET | Cập nhật người dùng/vị trí hiện tại trên `ThietBi` |
| Access Control ZKteco | `DangKySinhTracHoc` |
| ACCESS CONTROL FACEID | `DangKySinhTracHoc` |
| dm_toa_nha | `ToaNha` |
| dm_khoa | `DonVi`, `DonViToaNha` |
| dm_phong | `Phong` |
| dm_nhan_vien | `NhanVien`, `NhanVienDonVi` |

## 7. Nguyên tắc thiết kế

- Không tạo một bảng riêng cho từng sheet thiết bị vì sẽ trùng các trường mã, serial, model, bảo hành, trạng thái và vị trí.
- Dùng một bảng trung tâm `ThietBi`, sau đó mở rộng bằng bảng chi tiết theo nhóm và bảng thuộc tính linh hoạt.
- Tất cả liên kết dùng ID nội bộ; mã nguồn được đặt unique để hỗ trợ import và đồng bộ.
- Tách rõ `TrangThai` vận hành khỏi `TinhTrang` vật lý.
- Lưu cả `NguonSheet` và `DongNguon` để truy vết lỗi import.
- Dùng `rowversion` để tránh hai người cùng sửa một tài sản trên ứng dụng WinForms.
- Dữ liệu thời gian audit dùng UTC (`SYSUTCDATETIME()`), ứng dụng chuyển sang giờ Việt Nam khi hiển thị.

## 8. Nội dung chưa thiết kế trong giai đoạn này

- Phiếu bàn giao/thu hồi.
- Điều chuyển giữa nhân viên, khoa, phòng và kho.
- Lịch sử thay đổi cấu hình.
- Sửa chữa, bảo hành, bảo trì.
- Kiểm kê, chênh lệch kiểm kê.
- Thanh lý/mất/hủy.
- Nhà cung cấp, hợp đồng, hóa đơn và chi phí.

Các nội dung trên nên sử dụng bảng nghiệp vụ riêng và đồng thời cập nhật trạng thái hiện tại trong `itam.ThietBi` bằng transaction SQL.
