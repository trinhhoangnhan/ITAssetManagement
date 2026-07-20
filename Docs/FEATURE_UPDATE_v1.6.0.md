# IT Asset Management v1.6.0

## Thay đổi

- Sửa in A4 theo khay giấy bằng `PrintingSystem.StartPrint` và `PrintDocument.DefaultPageSettings.PaperSource`.
- Chuẩn hóa số phiếu cấp phát thành `CPyyyyMMdd-0001` cho cả tạo trực tiếp và import từ phiếu ghi nhận vị trí.
- Chuẩn hóa lại số phiếu cấp phát hiện có bằng script nâng cấp.
- Tìm phiếu ghi nhận vị trí theo số phiếu, mã thiết bị hoặc Service Tag.
- Bổ sung lookup phân cấp: tầng/tòa nhà → khoa/phòng → phòng; chọn phòng tự điền tầng/tòa nhà và khoa/phòng.

## Lưu ý dữ liệu tòa nhà

Danh mục hiện tại lưu tầng và tòa nhà chung trong `itam.ToaNha` (ví dụ `Tầng 3 - Tòa A`), nên `lkToaNha` được hiển thị là **Tầng / tòa nhà**.
