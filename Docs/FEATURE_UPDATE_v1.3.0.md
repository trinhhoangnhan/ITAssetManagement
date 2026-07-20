# Cập nhật chức năng v1.3.0

## 1. Danh sách thiết bị cấp phát

Stored procedure `itam.usp_ThietBi_SearchForMovement` áp dụng:

- `CAP_PHAT`: chỉ thiết bị đang hoạt động, trạng thái `STOCK`, chưa có người sử dụng, đơn vị và phòng hiện tại.
- `THU_HOI`: chỉ thiết bị đang thuộc người sử dụng được chọn.

Khi xác nhận cấp phát, `itam.usp_PhieuThietBi_Confirm` kiểm tra lại thiết bị vẫn còn `STOCK`. Thiết bị đã đổi trạng thái sẽ không được xác nhận.

## 2. SearchLookUpEdit

Các control sau là `DevExpress.XtraEditors.SearchLookUpEdit`:

- `lkNguoiSuDung`
- `lkNhanVienThucHien`
- `lkDonVi`
- `lkToaNha`
- `lkPhong`
- `lkThietBi`

Mỗi popup dùng một `GridView` riêng, khai báo cột trong `frmPhieuThietBi.Designer.cs`. Không gọi `PopulateColumns()` nên Designer là nguồn định nghĩa cột.

## 3. Report Designer

Phiếu cấp phát và thu hồi dùng chung report:

- `Reports/rptPhieuThietBi.cs`: nạp và ánh xạ dữ liệu.
- `Reports/rptPhieuThietBi.Designer.cs`: bands, labels, table, chữ ký và định dạng.
- `Reports/rptPhieuThietBi.resx`: tài nguyên Designer.

Mở file `rptPhieuThietBi.cs`, chọn **View Designer** để sửa giao diện. Không đưa nghiệp vụ hoặc truy vấn SQL vào `.Designer.cs`.

## 4. Connection string

Giá trị được lưu tại:

```xml
<connectionStrings>
  <add name="ITAssetDb"
       providerName="System.Data.SqlClient"
       connectionString="DPAPI-LM-V2:..." />
</connectionStrings>
```

Chuỗi sau tiền tố là ciphertext DPAPI theo máy Windows. Ứng dụng đọc App.config/exe.config trước; nếu không có giá trị hoặc kết nối không thành công mới mở màn hình cấu hình database.
