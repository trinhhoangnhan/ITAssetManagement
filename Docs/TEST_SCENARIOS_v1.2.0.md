# Kịch bản kiểm thử v1.2.0

## Cấp phát

1. Tạo phiếu không chọn người nhận: phải báo lỗi.
2. Tạo phiếu không có thiết bị: phải báo lỗi.
3. Chọn thiết bị bằng serial/service tag, lưu phiếu nháp: phải cấp số `CPyyyyMMdd-xxxx`.
4. Chọn phiếu nháp: vùng nhập bị khóa; nhấn Sửa mới nhập được.
5. Xác nhận khi đang sửa nhưng chưa lưu: phải bị từ chối.
6. Xác nhận phiếu đã lưu: thiết bị có trạng thái `ALLOCATED`, người/phòng/đơn vị được cập nhật.
7. Thử sửa hoặc xóa phiếu đã xác nhận: phải bị từ chối ở UI và Stored Procedure.
8. Thử cấp phát lại cùng thiết bị: phải bị từ chối.

## Thu hồi

1. Chưa chọn người đang sử dụng: danh sách thiết bị thu hồi phải rỗng.
2. Chọn người dùng: chỉ hiển thị thiết bị hiện thuộc người đó.
3. Thêm thiết bị đầu tiên: khoa/phòng và phòng lắp máy được gợi ý từ vị trí hiện tại.
4. Chọn thiết bị khác phòng trong cùng phiếu: khi xác nhận phải bị từ chối và yêu cầu lập phiếu riêng.
5. Xác nhận phiếu hợp lệ: trạng thái thành `RETRIEVED`; người, đơn vị, phòng và vị trí hiện tại thành NULL.
6. Thử sửa hoặc xóa phiếu đã xác nhận: phải bị từ chối.

## In phiếu

1. In phiếu nháp: bản in thể hiện `PHIẾU NHÁP`.
2. In phiếu đã xác nhận: bản in thể hiện `ĐÃ XÁC NHẬN`.
3. Phiếu nhiều thiết bị: bảng phải tự sang trang và chữ ký chỉ nằm ở trang cuối.

## In nhãn

1. Chọn một thiết bị và xem trước nhãn.
2. Chọn nhiều thiết bị: mỗi thiết bị tạo một trang nhãn.
3. Kiểm tra giấy 50 × 25 mm, scale 100%, padding 1 mm, khung 2 px.
4. Quét barcode: tên thiết bị tiếng Việt được trả về dạng không dấu để phù hợp Code 128-B.
5. Kiểm tra ngày nhập hàng hiển thị theo `dd/MM/yyyy`.
