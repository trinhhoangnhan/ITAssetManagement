# Cập nhật chức năng ghi nhận vị trí v1.5.4

## 1. Tải phiếu khi click danh sách

Màn hình đăng ký trực tiếp sự kiện `RowClick` trong constructor, không đặt sự kiện trong Designer. Khi click một dòng, chương trình đọc `PhieuGhiNhanID`, gọi `itam.usp_GhiNhanViTri_GetById`, sau đó nạp:

- Thông tin header vào các control.
- Danh sách thiết bị vào `gridItems`.
- `RowVersion` mới nhất.
- Trạng thái phiếu và số phiếu.

Click lại cùng một dòng vẫn tải lại dữ liệu từ database. Phím Enter trên dòng đang focus cũng mở phiếu.

## 2. Trạng thái nút

| Trạng thái màn hình/phiếu | Lưu | Xác nhận | Chuyển cấp phát |
|---|---:|---:|---:|
| Đang tạo phiếu mới | Bật | Ẩn | Ẩn |
| NEW | Tắt | Hiển thị và bật | Hiển thị nhưng tắt |
| CONFIRMED | Tắt | Ẩn | Hiển thị và bật |
| IMPORTED | Tắt | Ẩn | Hiển thị nhưng tắt |

## 3. Database

Không thay đổi bảng hoặc Stored Procedure. Không cần chạy script SQL khi nâng cấp từ v1.5.3.
