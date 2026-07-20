# Sửa lỗi WinForms Designer — v1.0.2

## 1. Nguyên nhân lỗi

### Base class `System.Void`

Thông báo này thường xuất hiện khi project UI không build được hoặc Designer không thể khởi tạo lớp nền.
Trong source cũ có ba nguyên nhân:

1. `frmCrudBase` chỉ có constructor `protected`, nên Designer không thể tạo trực tiếp form nền.
2. `frmDatabaseConnection(bool startupMode = false)` không phải constructor không tham số ở mức metadata. Giá trị mặc định của tham số không biến nó thành `.ctor()`.
3. Project bị chặn build bởi kiểm tra bắt buộc `DevExpress.Printing.Core.v23.2.dll` dù source không dùng chức năng in.

### Không xử lý được `this.components = new Container()`

Dòng này tự nó là mã chuẩn. Designer báo tại dòng đó vì `InitializeComponent()` chứa nhiều mã được tạo thủ công mà CodeDom không serialize ổn định, như:

- nhiều câu lệnh trên cùng một dòng;
- vòng lặp `for` để tạo `RowStyle`;
- object initializer để tạo label;
- gọi helper layout trong `InitializeComponent()`;
- gọi `AddItem()` rồi gán thuộc tính trên giá trị trả về.

Bản v1.0.2 đã thay các đoạn này bằng mã Designer chuẩn.

## 2. Reference DevExpress

Các assembly trực tiếp được UI sử dụng:

- `DevExpress.Data.v23.2.dll`
- `DevExpress.Data.Desktop.v23.2.dll`
- `DevExpress.Drawing.v23.2.dll`
- `DevExpress.Utils.v23.2.dll`
- `DevExpress.XtraEditors.v23.2.dll`
- `DevExpress.XtraBars.v23.2.dll`
- `DevExpress.XtraGrid.v23.2.dll`

`DevExpress.Printing.Core.v23.2.dll` đã bị loại bỏ vì source hiện tại không dùng chức năng in hoặc preview báo cáo.
`DevExpress.XtraLayout.v23.2.dll` cũng được loại bỏ; form kết nối đã chuyển sang `TableLayoutPanel`.
`XtraTabControl` có namespace `DevExpress.XtraTab` nhưng nằm trong assembly `DevExpress.XtraEditors.v23.2.dll`, nên không cần thêm một DLL `DevExpress.XtraTab.v23.2.dll` riêng.

Không sao chép DLL DevExpress từ máy khác nếu chưa kiểm tra giấy phép. Hãy cài hoặc Repair bộ **DevExpress WinForms 23.2** trên máy phát triển.

## 3. Các bước áp dụng

1. Đóng toàn bộ cửa sổ Visual Studio.
2. Thay source bằng v1.0.2 hoặc chép các file trong gói patch.
3. Chạy `reset_designer_cache.cmd`.
4. Mở `ITAssetManagement.sln`.
5. Kiểm tra `Directory.Build.props` trỏ đúng thư mục `Components\Bin\Framework`.
6. Chọn **Build → Rebuild Solution**.
7. Chỉ mở Designer sau khi Rebuild thành công.

## 4. Khi vẫn không mở được Designer

Kiểm tra các mục sau:

- Visual Studio đang dùng đúng DevExpress 23.2, không trộn 22.x/24.x.
- `DevExpress.XtraEditors.v23.2.dll` tồn tại trong `DevExpressBin`; assembly này chứa `XtraTabControl`.
- Project UI không còn reference màu vàng.
- Configuration Manager có build đủ cả DTO, DAO, BUS và UI.
- DevExpress Installer đã cài Visual Studio Integration cho Visual Studio 2022.

Sau đó chạy **Clean Solution**, đóng Visual Studio, xóa thư mục `.vs`, `bin`, `obj`, rồi Rebuild lại.
