# Static validation v1.4.1

- XML hợp lệ: 7 file
- C# kiểm tra cấu trúc: 82 file
- SP calls/definitions: 77/77; thiếu 0

## Kết quả
Không phát hiện lỗi trong các kiểm tra tĩnh đã thực hiện.
- `txtKeyword_Validated` bỏ qua từ khóa rỗng.
- Nút xem trước và in trực tiếp dùng hai handler riêng.
- Barcode được chuẩn hóa ASCII và gán tại `Detail.BeforePrint`.
- Tổng chiều cao band không vượt `PageHeight`; mỗi detail có page break.
- `App.config` khớp byte-for-byte với file người dùng cung cấp.
- Không còn `LabelPrintService` cũ trong source hoặc `.csproj`.
- Stored Procedure `itam.usp_ThietBi_FindByCode` không còn dấu ngoặc dư.
