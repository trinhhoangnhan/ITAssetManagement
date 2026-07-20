# Sửa chức năng in nhãn thiết bị v1.4.1

## 1. Xử lý txtKeyword_Validated

Khi `txtKeyword` rỗng hoặc chỉ có khoảng trắng, sự kiện `Validated` thoát ngay và không:

- gọi Stored Procedure;
- thay đổi DataSource;
- chọn hoặc bỏ chọn dòng hiện tại.

Khi có mã thiết bị hoặc Service Tag, ứng dụng tải danh sách phù hợp và tự động check toàn bộ dòng kết quả.

## 2. Tách xem nhãn và in nhãn

- **Xem nhãn**: mở `ShowRibbonPreviewDialog()`.
- **In ngay 50 x 25 mm**: gọi `ReportPrintTool.Print()` để gửi trực tiếp tới máy in mặc định, không mở Preview và không mở PrintDialog.

## 3. Sửa barcode Code 128

Report không dùng `DataBindings.Add()` cho barcode nữa. Trước khi in từng dòng, report:

1. lấy `MaThietBi`, nếu rỗng thì dùng `ServiceTag`;
2. loại bỏ dấu Unicode và ký tự điều khiển;
3. chỉ giữ ký tự ASCII in được từ 32 đến 126;
4. gán trực tiếp vào `XRBarCode.Text` tại `Detail.BeforePrint`;
5. bật `AutoModule` để DevExpress tự tính độ rộng module.

## 4. Kích thước nhãn

Report dùng `Dpi = 100` và khổ custom:

- `PageWidth = 197` đơn vị report, tương đương xấp xỉ 50 mm;
- `PageHeight = 98` đơn vị report, tương đương xấp xỉ 25 mm;
- lề trang bằng 0;
- `Detail.HeightF = 97`, nhỏ hơn chiều cao trang;
- `PageBreak = AfterBandExceptLastEntry`, bảo đảm mỗi thiết bị là một trang nhãn.

Khung ngoài dày 2 px. Các control nằm trong vùng cách biên 4 report unit, tương đương khoảng 1 mm mỗi cạnh.

## 5. App.config

`App.config` trong source được thay đúng bằng file người dùng cung cấp. Ứng dụng tiếp tục đọc `connectionStrings/ITAssetDb` trước; chỉ mở màn hình kết nối khi không có cấu hình hoặc kiểm tra kết nối thất bại.

Giá trị `DPAPI-LM-V2` dùng `DataProtectionScope.LocalMachine`, nên chỉ giải mã được trên máy Windows đã tạo chuỗi mã hóa hoặc máy có cùng ngữ cảnh DPAPI phù hợp.
