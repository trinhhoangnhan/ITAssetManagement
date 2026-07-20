# Build fix v2.0.1

## Lỗi đã sửa

Ba thuộc tính sau chỉ tồn tại trên `DevExpress.XtraGrid.Views.Grid.GridView`:

- `OptionsSelection.EnableAppearanceFocusedCell`
- `OptionsView.ShowAutoFilterRow`
- `OptionsView.ShowGroupPanel`

`SearchLookUpEdit.Properties.PopupView` được công khai dưới kiểu cơ sở `ColumnView`. Vì vậy truy cập trực tiếp các thuộc tính trên làm phát sinh lỗi compile.

## Cách sửa

```csharp
DevExpress.XtraGrid.Views.Grid.GridView popupView =
    edit.Properties.PopupView as DevExpress.XtraGrid.Views.Grid.GridView;

if (popupView == null)
{
    return;
}

popupView.OptionsBehavior.Editable = false;
popupView.OptionsSelection.EnableAppearanceFocusedCell = false;
popupView.OptionsView.ShowAutoFilterRow = true;
popupView.OptionsView.ShowGroupPanel = false;
```

## Nâng cấp

1. Đóng Visual Studio.
2. Chép đè patch v2.0.1.
3. Xóa `.vs`, `bin`, `obj`.
4. Clean và Rebuild Solution theo thứ tự DTO → DAO → BUS → UI.

Không cần chạy SQL.
