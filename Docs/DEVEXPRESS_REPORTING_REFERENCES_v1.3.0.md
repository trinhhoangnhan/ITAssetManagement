# DevExpress Reporting references v1.3.0

Các DLL trực tiếp mới:

- `DevExpress.DataAccess.v23.2.dll`
- `DevExpress.XtraPrinting.v23.2.dll`
- `DevExpress.XtraReports.v23.2.dll`

Các DLL nền vẫn gồm Data, Drawing, Printing Core, Utils, XtraEditors, XtraBars và XtraGrid.

Tất cả reference được khai báo tập trung trong `Build/DevExpress.WinForms23.2.targets`. Script `tools/verify_devexpress_references.cmd` kiểm tra file, assembly identity, nhánh 23.2 và service patch đồng nhất.

Khi thiếu Reporting DLL, mở DevExpress Installer, chọn Modify/Repair và cài **Reporting for WinForms 23.2**. Không chép từng DLL từ máy khác.
