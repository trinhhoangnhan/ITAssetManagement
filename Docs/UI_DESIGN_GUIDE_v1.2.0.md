# Hướng dẫn bố trí giao diện v1.2.0

## Bố cục chuẩn màn hình danh mục

```text
┌───────────────────────────────────────────────┐
│                VÙNG NHẬP LIỆU                 │
├───────────────────────────────────────────────┤
│                                               │
│                   GRIDVIEW                    │
│                                               │
├───────────────────────────────────────────────┤
│       Thêm mới | Lưu | Xóa | Tải lại          │
└───────────────────────────────────────────────┘
```

`frmCrudBase` sử dụng `SplitContainerControl` theo chiều ngang:

- `Panel1`: `editHost`, chứa control nhập liệu và có AutoScroll.
- `Panel2`: `gridMain`.
- `pnlToolbar`: Dock Bottom.

Không sử dụng `TableLayoutPanel`.

## Màn hình thiết bị

- `pnlTop`: điều kiện tìm kiếm.
- `splitMain.Panel1`: các tab nhập liệu.
- `splitMain.Panel2`: GridView danh sách thiết bị.
- `pnlBottom`: các nút Thêm mới, Lưu, Ngừng dùng.
- Các tab nhập liệu dùng `XtraScrollableControl` để không che control khi độ phân giải thấp.

## Màn hình cấp phát/thu hồi

- `grpInput`: nằm trên cùng.
- `splitGrid`: danh sách phiếu bên trái và thiết bị trong phiếu bên phải.
- `pnlButtons`: nằm dưới cùng.
- Có `MinimumSize` để tránh các nút và ô nhập chồng lên nhau.

GridView có cột khai báo trực tiếp trong `.Designer.cs`; chỉnh Caption, FieldName, Width, VisibleIndex bằng DevExpress Grid Designer.
