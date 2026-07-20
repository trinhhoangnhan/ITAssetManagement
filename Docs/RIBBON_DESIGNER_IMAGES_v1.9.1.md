# ITAssetManagement v1.9.1 - Ribbon SVG images in Designer

## Mục tiêu

Toàn bộ icon vector của Ribbon menu được khai báo trong `frmITAsset_Management.Designer.cs`.
File xử lý `frmITAsset_Management.cs` chỉ giữ logic mở màn hình và xử lý sự kiện menu.

## Thay đổi

- Xóa lời gọi `ApplyVectorIcons()` khỏi constructor.
- Xóa phương thức `ApplyVectorIcons()` khỏi `frmITAsset_Management.cs`.
- Xóa helper runtime `Helpers/SvgIconProvider.cs`.
- Thêm 22 file SVG vào `Images/Ribbon` với Build Action `EmbeddedResource`.
- Gán trực tiếp 26 thuộc tính `BarButtonItem.ImageOptions.SvgImage` trong `InitializeComponent()`.
- Gán trực tiếp 26 thuộc tính `RibbonStyle = Large` trong Designer.
- Khai báo `LogicalName` cố định cho từng SVG trong project để tránh thay đổi tên manifest resource khi di chuyển project.

## Cấu trúc

```text
src/ITAssetManagement.UI/
├── frmITAsset_Management.cs
├── frmITAsset_Management.Designer.cs
└── Images/Ribbon/
    ├── database.svg
    ├── printer.svg
    ├── ftp.svg
    ├── building.svg
    ├── asset.svg
    ├── maintenance.svg
    ├── dashboard.svg
    └── ...
```

## Ví dụ khai báo trong Designer

```csharp
this.btnConnection.ImageOptions.SvgImage =
    DevExpress.Utils.Svg.new DevExpress.Utils.Svg.SvgImage(
        typeof(frmITAsset_Management),
        "ITAssetManagement.Images.Ribbon.database.svg");

this.btnConnection.RibbonStyle =
    DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
```

## Lưu ý khi thay icon

1. Thay nội dung file SVG tương ứng trong `Images/Ribbon`.
2. Giữ nguyên tên file và `LogicalName` để không cần sửa source.
3. Xóa `bin` và `obj`, sau đó Rebuild solution để nhúng lại resource.
4. Không thêm lại code gán icon trong constructor hoặc sự kiện `Load`.

## Database

Phiên bản này không thay đổi database và không cần chạy SQL upgrade.
