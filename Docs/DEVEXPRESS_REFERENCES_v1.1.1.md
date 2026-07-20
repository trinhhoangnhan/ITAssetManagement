# Quản lý reference DevExpress — v1.1.1

## Nguyên nhân lỗi IBasePrintable

`DevExpress.XtraGrid.GridControl` triển khai `DevExpress.XtraPrinting.IBasePrintable`. Trong DevExpress 23.2, interface này nằm trong:

```text
DevExpress.Printing.v23.2.Core.dll
```

Tên đúng không phải `DevExpress.Printing.Core.v23.2.dll`.

## Nơi quản lý reference

Toàn bộ reference DevExpress của project UI được tập trung tại:

```text
Build/DevExpress.WinForms23.2.targets
```

Không thêm DLL DevExpress rải rác trực tiếp trong nhiều file project. Khi dùng control DevExpress mới, cập nhật file targets này và danh sách `_RequiredDevExpressAssembly` cùng lúc.

## Kiểm tra trước build

Chạy:

```text
tools\verify_devexpress_references.cmd
```

Công cụ kiểm tra:

1. Tất cả DLL được khai báo có tồn tại.
2. Tên assembly bên trong DLL khớp reference.
3. DLL thuộc nhánh 23.2.
4. Các DLL trực tiếp dùng cùng một service patch, ví dụ cùng `23.2.4.0`.
5. Dependency DevExpress trực tiếp tồn tại và đúng phiên bản.

## Khi kiểm tra báo thiếu DLL

1. Mở DevExpress Installer.
2. Chọn **Modify/Repair**.
3. Cài **WinForms Controls 23.2** và Visual Studio Integration.
4. Kiểm tra `Directory.Build.props` trỏ đến thư mục thực tế.
5. Chạy lại công cụ kiểm tra.
6. Chạy `reset_designer_cache.cmd`.
7. Rebuild solution.

Không sao chép từng DLL từ máy khác hoặc từ service patch khác, vì có thể gây lỗi lệch assembly version.
