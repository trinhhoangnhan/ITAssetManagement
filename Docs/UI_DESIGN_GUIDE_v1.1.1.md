# Hướng dẫn chỉnh giao diện WinForms v1.1.1

## 1. Bố cục màn hình danh mục

Các màn hình danh mục kế thừa `frmCrudBase` và dùng bố cục thống nhất:

- Thanh thao tác ở trên cùng.
- Vùng nhập liệu nằm ở nửa trên của form.
- Danh sách `GridControl/GridView` nằm ở nửa dưới.
- Thanh chia ngang có thể kéo để tăng hoặc giảm diện tích nhập liệu.
- `editHost.AutoScroll = true`, vì vậy các trường không bị mất khi cửa sổ nhỏ.

Mỗi màn hình có `GroupControl grpEditor`. Các control được đặt trực tiếp bằng `Location`, `Size`, `Anchor` và `Dock`; solution không sử dụng `TableLayoutPanel`.

## 2. Chỉnh vùng nhập liệu

Mở file `.Designer.cs` tương ứng hoặc dùng Visual Studio Designer. Có thể thay đổi:

- `grpEditor.Size` để tăng chiều cao vùng nhập.
- `splitMain.SplitterPosition` để thay đổi tỷ lệ nhập liệu/danh sách.
- `Location`, `Size`, `Anchor` của từng control.
- `TabIndex` để điều khiển thứ tự nhấn phím Tab.

Không đổi tên biến control nếu chưa cập nhật file xử lý `.cs` tương ứng.

## 3. Chỉnh cột GridView

Mỗi `GridView` đã khai báo `GridColumn` trực tiếp trong `.Designer.cs`, gồm:

- `Caption`: tiêu đề hiển thị.
- `FieldName`: tên cột trả về từ stored procedure.
- `VisibleIndex`: thứ tự hiển thị.
- `Width`: độ rộng cột.
- `Visible`: ẩn/hiện cột.

Có thể chỉnh Caption, Width, Visible và VisibleIndex trong Grid Designer. Không đổi `FieldName` nếu stored procedure chưa đổi tên cột trả về.

`frmThietBi` có thiết kế cột riêng cho:

- Danh sách thiết bị.
- Card mạng.
- Checklist cấu hình.
- Thuộc tính mở rộng.

## 4. Danh sách màn hình danh mục đã bố trí lại

- Tòa nhà/tầng.
- Đơn vị/khoa phòng.
- Phòng/vị trí.
- Nhân viên.
- Đơn vị–tòa nhà.
- Nhân viên–đơn vị.
- Chủng loại thiết bị.
- Hãng sản xuất.
- Model thiết bị.
- Trạng thái thiết bị.
- Tình trạng thiết bị.
- Hạng mục phần mềm/checklist.

## 5. Lưu ý Designer

- Không đặt vòng lặp, hàm dựng layout tùy chỉnh hoặc truy cập database trong `InitializeComponent()`.
- Sự kiện `FocusedRowChanged` được đăng ký trong constructor sau `InitializeComponent()`, không đặt trong `.Designer.cs`.
- Sau khi sửa Designer, xóa `.vs`, `bin`, `obj` và Rebuild nếu Visual Studio vẫn giữ cache cũ.
