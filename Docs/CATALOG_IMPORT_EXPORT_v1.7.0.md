# Hướng dẫn import/export danh mục v1.7.0

## Xuất template

1. Mở màn hình danh mục.
2. Nhấn **Xuất template**.
3. Chọn nơi lưu file `.xlsx`.

File gồm:

- `Data`: dòng đầu là tên trường kỹ thuật; người dùng nhập dữ liệu từ dòng 2.
- `HuongDan`: tên hiển thị, bắt buộc/không bắt buộc, kiểu dữ liệu, hướng dẫn và ví dụ.

Không đổi tên cột trong sheet `Data`.

## Import

1. Nhập dữ liệu vào sheet `Data`.
2. Không xóa các cột trong template.
3. Nhấn **Import Excel** và chọn file.
4. Hệ thống xử lý từng dòng độc lập.

Quy tắc:

- Trùng mã: cập nhật bản ghi đang có.
- Chưa có mã: thêm bản ghi mới.
- Dòng rỗng: bỏ qua.
- Dòng lỗi: không dừng toàn bộ file; lỗi được ghi vào file `*.import-errors.txt`.
- Các mã tham chiếu như `MaDonVi`, `MaToaNha`, `MaChungLoai` phải tồn tại trước.

Đối với hãng sản xuất và model, khi mã để trống hệ thống dùng tên để dò bản ghi cũ do schema hiện tại cho phép mã rỗng.

## Export dữ liệu

Nhấn **Export dữ liệu** để lấy dữ liệu danh mục theo đúng cấu trúc có thể import lại. Tùy chọn **Hiện dữ liệu ngừng dùng** quyết định dữ liệu ngừng sử dụng có được xuất hay không.

## Định dạng dữ liệu

- Boolean: `1/0`, `True/False`, `Có/Không`, `Yes/No`.
- Ngày: `dd/MM/yyyy`, `yyyy-MM-dd` hoặc ngày Excel hợp lệ.
- Giới tính: `Nam`, `Nữ`, `Khác` hoặc `1`, `2`, `3`.
