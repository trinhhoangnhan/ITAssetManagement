# Kiểm tra tĩnh IT Asset Management WinForms v2.0.1

- File C#: 116
- Truy cập sai thuộc tính GridView qua `PopupView` kiểu `ColumnView`: 0
- Thành phần bắt buộc của block sửa lỗi bị thiếu: 0
- Lỗi XML/project/config/RESX: 0
- File C# mất cân bằng ngoặc nhọn: 0

## Kết quả sửa lỗi

`SearchLookUpEdit.Properties.PopupView` được ép kiểu an toàn sang `DevExpress.XtraGrid.Views.Grid.GridView` trước khi cấu hình:

- `EnableAppearanceFocusedCell`
- `ShowAutoFilterRow`
- `ShowGroupPanel`

Phiên bản này không thay đổi database.
