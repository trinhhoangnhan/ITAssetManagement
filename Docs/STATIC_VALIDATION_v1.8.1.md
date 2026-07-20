# Static validation v1.8.1

## Kết quả

- Phiên bản DTO/DAO/BUS/UI: `1.8.1`.
- 98 file C# và 29 file Designer đã được kiểm tra cân bằng dấu ngoặc ở mức tĩnh.
- 12/12 màn hình danh mục có đăng ký `FocusedRowChanged` trong `.Designer.cs`.
- 0 đăng ký sự kiện giao diện trong constructor của 12 form danh mục.
- Constructor của 12 form danh mục chỉ còn `InitializeComponent()`.
- `frmCrudBase.Designer.cs` chứa toàn bộ sự kiện Load, Click, CheckedChanged và FocusedRowChanged.
- `splitMain.Horizontal = false`.
- `splitMain.FixedPanel = None`.
- `splitMain.IsSplitterFixed = false`.
- Không còn `Panel1.MinSize` hoặc `Panel2.MinSize` trong khung danh mục.
- Không phát hiện `Locked = true` trong các file Designer.
- Font chuẩn Segoe UI 10pt đã được thiết lập cho form, button, editor, label và GridView.
- Editor một dòng cao 30px; CheckEdit cao 28px; button cao 36px; GridView RowHeight 28px.
- Các control nhập liệu không vượt quá chiều cao `grpEditor` theo kiểm tra tọa độ/kích thước tĩnh.
- Các file `.csproj`, `.config` và `.targets` hợp lệ về XML.
- Không thay đổi database hoặc Stored Procedure so với v1.8.0.

## Giới hạn kiểm tra

Môi trường tạo bản vá không có Visual Studio 2022 và DevExpress WinForms 23.2, nên chưa thể mở Visual Designer hoặc Rebuild bằng compiler/assembly DevExpress thực tế.
