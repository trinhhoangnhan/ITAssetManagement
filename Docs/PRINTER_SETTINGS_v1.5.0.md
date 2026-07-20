# Cài đặt máy in — v1.5.0

## 1. Vị trí chức năng

Mở ứng dụng và chọn:

`Hệ thống > Cài đặt máy in`

## 2. Cấu hình

### Máy in nhãn

Chọn máy in chuyên dùng cho nhãn thiết bị 50 × 25 mm. Nút **In ngay** tại màn hình in nhãn sẽ gửi thẳng tới máy in này và không mở PrintDialog.

### Máy in văn bản

Chọn máy in dùng cho:

- Phiếu cấp phát thiết bị.
- Phiếu thu hồi thiết bị.
- Phiếu bảo trì thiết bị.
- Phiếu ghi nhận sự cố/hư hỏng.

Sau khi chọn máy in, danh sách **Khay giấy in** được đọc trực tiếp từ driver của máy in đó.

## 3. Nơi lưu cấu hình

Cấu hình được lưu trong file chạy thực tế:

`ITAssetManagement.exe.config`

Các khóa:

```xml
<appSettings>
  <add key="Printing.LabelPrinterName" value="..." />
  <add key="Printing.DocumentPrinterName" value="..." />
  <add key="Printing.DocumentPaperSourceName" value="..." />
  <add key="Printing.DocumentPaperSourceRawKind" value="..." />
</appSettings>
```

Tên máy in và khay giấy không chứa mật khẩu nên không mã hóa. Connection string vẫn dùng cơ chế DPAPI riêng.

## 4. Cơ chế in

Tất cả report đi qua `ReportPrinterService`:

- `ReportPrinterProfile.Label`: dùng máy in nhãn.
- `ReportPrinterProfile.Document`: dùng máy in văn bản và khay giấy.

Dịch vụ sẽ kiểm tra máy in còn được Windows nhận diện trước khi in. Khi khay giấy đã lưu không còn tồn tại, chương trình không tự chọn nhầm khay khác mà yêu cầu người dùng cấu hình lại.

## 5. Lưu ý driver máy in

Tên khay giấy do driver trả về, ví dụ `Tray 1`, `Cassette 1`, `Manual Feed` hoặc tên tiếng Việt. Khi cài lại driver, tên hoặc mã khay có thể thay đổi; hãy mở lại màn hình cài đặt và lưu lại.

Máy chạy ứng dụng cần quyền ghi file `ITAssetManagement.exe.config`, tương tự chức năng lưu connection string.
