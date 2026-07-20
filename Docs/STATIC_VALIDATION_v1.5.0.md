# Kiểm tra tĩnh v1.5.0

- Phiên bản source: 1.5.0.
- App.config và csproj hợp lệ về cấu trúc XML.
- Có đủ file `frmPrinterSettings.cs` và `.Designer.cs`.
- Có đủ `PrinterConfigurationStore.cs` và `ReportPrinterService.cs` trong project UI.
- Không còn lời gọi `ReportPrintTool` bên ngoài dịch vụ in tập trung.
- In nhãn dùng `ReportPrinterProfile.Label`.
- Phiếu giao nhận và phiếu nghiệp vụ dùng `ReportPrinterProfile.Document`.
- App.config có đủ bốn khóa cấu hình máy in/khay giấy.
- Không thay đổi database hoặc Stored Procedure.

Môi trường tạo source không có Visual Studio, DevExpress 23.2 và driver máy in Windows nên chưa thể Rebuild và in thử vật lý. Cần kiểm thử trên máy Windows đích.
