# Cập nhật giao diện danh mục v1.8.1

## Phạm vi

Áp dụng cho 12 màn hình danh mục: Tòa nhà/tầng, đơn vị, đơn vị-tòa nhà, phòng, nhân viên, nhân viên-đơn vị, chủng loại, hãng sản xuất, model, trạng thái, tình trạng và hạng mục cấu hình.

## Quy tắc Designer

- Constructor của form chỉ gọi `InitializeComponent()`.
- Đăng ký `FocusedRowChanged`, `Load`, `Click`, `CheckedChanged` và cấu hình danh sách tĩnh của ComboBox được đặt trong `.Designer.cs`.
- `splitMain.Horizontal = false`: Panel1 là vùng trên, Panel2 là vùng dưới.
- `FixedPanel = None` và `IsSplitterFixed = false`: người dùng có thể kéo splitter; hai panel cùng co giãn theo form.
- Không đặt `Panel1.MinSize`/`Panel2.MinSize` và không đặt thuộc tính khóa control trong source.
- Các container chung có modifier `protected`, cho phép form kế thừa chỉnh thuộc tính trong Visual Designer.
- Font chuẩn: Segoe UI 10pt; tiêu đề nhóm và header GridView dùng 10pt bold.
- Editor một dòng cao 30px, CheckEdit cao 28px, button cao 36px, GridView RowHeight 28px.

## Bố cục

1. Panel1: `editHost` chứa `grpEditor`, Dock Top, chiều cao vừa đủ control của từng form.
2. Panel2: `gridMain`, Dock Fill.
3. `pnlToolbar`: Dock Bottom, nằm ngoài SplitContainer và chiếm toàn bộ chiều rộng.

## Chỉnh giao diện trong Visual Studio

1. Build `ITAssetManagement.UI` thành công.
2. Mở form danh mục bằng View Designer.
3. Chọn `splitMain`; có thể kéo splitter hoặc đổi `SplitterPosition`.
4. Chọn control trong `grpEditor`; Locked phải để False trong cửa sổ Properties.
5. Không chuyển sự kiện trở lại constructor/code xử lý.
