# Designer Fix v1.0.3

## Lỗi

`The event FocusedRowChanged is read-only and cannot be changed.`

## Nguyên nhân

DevExpress `GridView.FocusedRowChanged` là event runtime. Khi dòng đăng ký event được lưu trong `InitializeComponent()` của một số phiên bản WinForms/DevExpress Designer, CodeDom có thể xử lý nó như một thuộc tính chỉ đọc và từ chối mở giao diện.

## Cách sửa đã áp dụng

Dòng sau đã được xóa khỏi mọi file `.Designer.cs`:

```csharp
this.viewMain.FocusedRowChanged +=
    new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(
        this.viewMain_FocusedRowChanged);
```

Sự kiện được đăng ký trong constructor của form, sau `InitializeComponent()`:

```csharp
public frmToaNha()
{
    InitializeComponent();
    this.viewMain.FocusedRowChanged += this.viewMain_FocusedRowChanged;
}
```

Cách này giữ nguyên hành vi runtime nhưng WinForms Designer không còn phải serialize event DevExpress.

## Các form đã sửa

- frmToaNha
- frmDonVi
- frmPhong
- frmNhanVien
- frmChungLoaiThietBi
- frmHangSanXuat
- frmModelThietBi
- frmTaiKhoanNguoiDung
- frmDangKySinhTracHoc
- frmTrangThaiThietBi
- frmTinhTrangThietBi
- frmHangMucCauHinh
- frmDonViToaNha
- frmNhanVienDonVi
- frmThietBi

## Sau khi cập nhật

1. Đóng Visual Studio.
2. Xóa `.vs`, `bin`, `obj` hoặc chạy `reset_designer_cache.cmd`.
3. Mở solution.
4. Rebuild Solution.
5. Mở lại Designer.
