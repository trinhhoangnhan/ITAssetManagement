# ITAssetManagement v1.9.2 - Sửa lỗi SVG Designer và Chart references

## 1. Lỗi `frmITAsset_Management` không có thuộc tính `Assembly`

Khai báo cũ trong `frmITAsset_Management.Designer.cs`:

```csharp
SvgImage.FromResources(resourceName, typeof(frmITAsset_Management).Assembly);
```

được thay bằng constructor nhận trực tiếp `Type` của form:

```csharp
new DevExpress.Utils.Svg.SvgImage(
    typeof(frmITAsset_Management),
    resourceName);
```

Cách này vẫn gán icon hoàn toàn trong `.Designer.cs`, nhưng không yêu cầu Designer phân giải thuộc tính `Assembly` trên biểu thức `typeof(...)`.

## 2. Chart references

Hai reference bắt buộc được khai báo trực tiếp trong `ITAssetManagement.UI.csproj`:

- `DevExpress.Charts.v23.2.Core.dll`
- `DevExpress.XtraCharts.v23.2.dll`

Các dependency nền vẫn được quản lý trong `Build/DevExpress.WinForms23.2.targets`:

- `DevExpress.Data.v23.2.dll`
- `DevExpress.Data.Desktop.v23.2.dll`
- `DevExpress.Drawing.v23.2.dll`
- `DevExpress.Printing.v23.2.Core.dll`
- `DevExpress.Utils.v23.2.dll`
- `DevExpress.XtraEditors.v23.2.dll`
- `DevExpress.XtraBars.v23.2.dll`
- `DevExpress.XtraPrinting.v23.2.dll`
- `DevExpress.XtraGrid.v23.2.dll`

Khai báo Chart trực tiếp trong project giúp Visual Studio và WinForms Designer nhìn thấy `ChartControl`, `Series`, `SeriesPoint`, `XYDiagram` và các kiểu biểu đồ ngay khi load project.

## 3. Kiểm tra trước khi build

Chạy:

```bat
tools\verify_devexpress_references.cmd
```

Công cụ kiểm tra cả file targets và `ITAssetManagement.UI.csproj`, xác nhận hai chart references nằm trực tiếp trong project UI, kiểm tra file DLL, phiên bản 23.2 và sự đồng nhất service patch.

## 4. Quy trình build

1. Đóng Visual Studio.
2. Xóa `.vs`, `bin`, `obj`.
3. Chạy công cụ kiểm tra reference.
4. Mở solution và build theo thứ tự `DTO → DAO → BUS → UI`.
5. Clean và Rebuild Solution.

Không cần chạy script SQL cho phiên bản này.
