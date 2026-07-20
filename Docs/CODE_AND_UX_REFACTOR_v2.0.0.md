# IT Asset Management WinForms v2.0.0

## Mục tiêu phát hành

Phiên bản 2.0.0 là đợt refactor lớn cho nhánh **WinForms .NET Framework 4.8 + DevExpress 23.2**. Mục tiêu là chuẩn hóa coding conventions, tách dependencies bằng constructor injection và hiện đại hóa giao diện theo phong cách Windows 11/High-DPI mà không thay đổi database.

## Cấu trúc UI chuẩn

### Form chính

```text
RibbonForm
└── RibbonControl
    ├── SvgImageCollection
    ├── Hệ thống
    ├── Danh mục
    ├── Thiết bị
    └── Báo cáo
└── XtraTabbedMdiManager
```

Icon được lưu dưới dạng SVG nhúng trong assembly và được cấu hình trong `FrmItAssetManagement.Designer.cs`.

### Form danh mục

```text
ModernXtraFormBase
└── TablePanel (Auto / Relative / Auto)
    ├── XtraScrollableControl: vùng nhập liệu
    ├── GridControl + GridView: danh sách
    └── StackPanel: thanh thao tác
```

Grid danh mục bật Find Panel, Auto Filter Row, hàng cao 30 px và sử dụng `DXValidationProvider` cho trường bắt buộc.

### Form cấu hình

```text
ModernXtraFormBase
└── LayoutControl
    └── LayoutControlGroup
        ├── BaseEdit controls
        ├── LabelControl hướng dẫn
        └── StackPanel thao tác
```

Đã áp dụng cho kết nối database, FTP và cấu hình máy in.

### Form nghiệp vụ

Các form bảo trì, sự cố, thanh lý và nhắc bảo trì dùng `TablePanel` cho ba vùng: nhập liệu, danh sách/chi tiết và thanh nút. `SplitContainerControl` chỉ được giữ tại các màn hình master-detail vì người dùng cần kéo thay đổi không gian làm việc.

### Dashboard và báo cáo

Dashboard dùng `TablePanel` ở cấp cao nhất để quản lý vùng lọc, KPI và nội dung tab. Các vùng biểu đồ sử dụng splitter co giãn để hỗ trợ màn hình 125%, 150% và 4K. Form báo cáo dùng `TablePanel + StackPanel`; mọi GridView bật Find Panel và Auto Filter Row.

## Coding conventions

- PascalCase cho type, method, property, event và constant.
- camelCase cho local variable và parameter.
- `_camelCase` cho private field.
- Type suffix chuẩn: `Dto`, `Dao`, `Bus`.
- Allman braces và guard clauses.
- Không dùng `.Result` hoặc `.Wait()`.
- Composition root duy nhất: `ApplicationServices`.
- I/O mới có API async trong `DbProvider` và UI chạy qua `UiOperationRunner` với Overlay Splash Screen.
- Public type và public method có XML documentation.
- DTO chuyển sang immutable `record` khi phù hợp.

## Cấu hình hiện đại

- Skin mặc định: `WXI`.
- Per Monitor V2 DPI awareness.
- DirectX hardware acceleration được bật tại startup.
- Font giao diện chuẩn: Segoe UI 10 pt.
- Nút thao tác tối thiểu 104 × 38 px.
- Editor tối thiểu 32 px chiều cao.
- `XtraMessageBox` và Overlay Splash Screen thay cho MessageBox/khóa UI truyền thống.

## Không thay đổi database

Phiên bản này chỉ refactor source và giao diện. Không cần chạy script SQL nâng cấp.
