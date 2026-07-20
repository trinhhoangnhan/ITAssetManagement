# ITAssetManagement v1.9.4 - Sửa RESX/SVG `Root element is missing`

## Nguyên nhân

Lỗi không phải do thẻ XML gốc của toàn bộ file `.resx` bị thiếu. File RESX vẫn có thể đọc được, nhưng một phần tử `<data>` bên trong đang chứa đối tượng `DevExpress.Utils.Svg.SvgImage` đã được Designer serialize. Payload SVG bên trong đối tượng này rỗng hoặc hỏng, vì vậy constructor `SvgImage(SerializationInfo, StreamingContext)` gọi `SvgLoader` và phát sinh `Root element is missing`.

Trường hợp này thường xảy ra khi chọn SVG bằng Property Grid của DevExpress. Visual Studio tạo `frmITAsset_Management.resx` và chuyển `ImageOptions.SvgImage` thành `resources.GetObject(...)` hoặc dữ liệu nhị phân serialize trong RESX.

## Cách sửa trong v1.9.4

- Không sử dụng `frmITAsset_Management.resx` để lưu SVG Ribbon.
- 22 file SVG được giữ dưới `Images\Ribbon` và khai báo `EmbeddedResource` trong project.
- 26 `BarButtonItem` nạp SVG trực tiếp trong `frmITAsset_Management.Designer.cs` bằng `new SvgImage(typeof(frmITAsset_Management), resourceName)`.
- `ITAssetManagement.UI.csproj` không tham chiếu `frmITAsset_Management.resx`.
- Bổ sung công cụ sửa tự động `tools\repair_invalid_svg_resx.cmd`:
  - sao lưu và xóa `frmITAsset_Management.resx` cũ;
  - bỏ project reference cũ nếu Visual Studio từng thêm;
  - loại bỏ các entry `SvgImage` serialize trong các RESX form khác;
  - không sửa các RESX của XtraReport.

## Cách áp dụng

1. Đóng Visual Studio.
2. Chép đè patch v1.9.4.
3. Chạy `remove_obsolete_v1.9.4.cmd` hoặc `tools\repair_invalid_svg_resx.cmd`.
4. Xóa `.vs`, `bin`, `obj`.
5. Chạy `tools\verify_designer_compatibility.cmd`.
6. Mở solution, Clean và Rebuild.
7. Mở `frmITAsset_Management` bằng View Designer.

Các file `.invalid-svg-<timestamp>.bak` chỉ là bản sao lưu và có thể xóa sau khi build ổn định.
