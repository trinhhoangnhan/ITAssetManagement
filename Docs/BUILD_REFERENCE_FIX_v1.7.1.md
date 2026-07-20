# Sửa lỗi build reference — v1.7.1

## Triệu chứng

```text
Metadata file '...ITAssetManagement.BUS.dll' could not be found
The type 'IXmlSerializable' is defined in an assembly that is not referenced.
Add a reference to System.Xml, Version=4.0.0.0.
```

## Nguyên nhân

`ITAssetManagement.BUS` sử dụng `DataTable` và `DataSet` trong public API. Các kiểu này triển khai `System.Xml.Serialization.IXmlSerializable`, vì vậy project BUS phải tham chiếu trực tiếp `System.Xml`.

Ở v1.7.0, BUS có `System.Data` nhưng thiếu `System.Xml`, làm BUS không biên dịch. Vì DLL BUS không được tạo, project UI phát sinh thêm lỗi metadata. Lỗi metadata không phải lỗi độc lập.

## Bản sửa

Project BUS đã bổ sung:

```xml
<Reference Include="System.Xml" />
<Reference Include="System.Xml.Linq" />
```

## Cách áp dụng

1. Đóng Visual Studio.
2. Chép đè patch v1.7.1.
3. Xóa `.vs`, `bin`, `obj` của cả 4 project.
4. Chạy `tools\verify_framework_references.cmd`.
5. Mở solution và build theo thứ tự DTO → DAO → BUS → UI, hoặc chọn Rebuild Solution.

Không cần chạy script SQL.
