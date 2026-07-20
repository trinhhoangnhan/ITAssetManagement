# Sửa lỗi WinForms Designer — v1.0.1

> **Đã được thay thế bởi v1.0.2:** reference `DevExpress.Printing.Core.v23.2.dll` được loại bỏ vì ứng dụng chưa dùng chức năng in. `XtraTabControl` nằm trong `DevExpress.XtraEditors.v23.2.dll`, không cần DLL `DevExpress.XtraTab.v23.2.dll` riêng.


## Lỗi đã xử lý

```text
Method 'DevExpress.XtraEditors.XtraForm.BuildComputerLayout' not found.
Method 'DevExpress.XtraEditors.XtraForm.BuildDisplayLayout' not found.
```

Nguyên nhân là `InitializeComponent()` của `frmThietBi` gọi các hàm bố cục tự viết. CodeDom Serializer của WinForms Designer không hỗ trợ ổn định kiểu lệnh này và cố tìm method trên lớp nền `XtraForm`.

## Thay đổi

- Viết lại `frmThietBi.Designer.cs` theo cấu trúc designer chuẩn.
- Không còn `BuildGeneralLayout`, `BuildComputerLayout`, `BuildDisplayLayout`, `AddRow`, `InitTable` trong file Designer.
- Khai báo trực tiếp toàn bộ label, editor, bảng bố cục, tab và event trong `InitializeComponent()`.
- Thêm `DesignModeHelper` để ngăn các form truy cập database lúc preview.
- Bổ sung reference `DevExpress.Drawing.v23.2.dll` và `DevExpress.Printing.Core.v23.2.dll`.
- Thêm bước MSBuild kiểm tra các DLL DevExpress bắt buộc.

## Cách áp dụng

1. Đóng Visual Studio.
2. Thay source cũ bằng solution v1.0.1.
3. Xóa thư mục `.vs`, `src/**/bin` và `src/**/obj`.
4. Mở `Directory.Build.props`, kiểm tra `DevExpressBin` trỏ đúng thư mục DevExpress 23.2.
5. Mở solution và chọn **Build > Rebuild Solution**.
6. Chuột phải `frmThietBi.cs` → **View Designer**.

## Lưu ý DLL thiết kế

Không thêm `DevExpress.Design.v23.2.dll` vào References của project. Design-time DLL do DevExpress Visual Studio Integration quản lý. Khi build thành công nhưng Designer/Toolbox vẫn không tải, chạy DevExpress Installer và chọn Repair hoặc cài Visual Studio Integration cho đúng phiên bản Visual Studio.
