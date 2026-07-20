# Phân tích yêu cầu — IT Asset Management v1.0.1

## 1. Phạm vi

Phiên bản 1.0.1 quản lý danh mục nền và trạng thái hiện tại của thiết bị CNTT. Dữ liệu nguồn gồm danh mục tòa nhà, khoa/phòng, phòng vật lý, nhân viên và các sheet tài sản đã được đưa vào cấu trúc SQL Server đã phân tích trước đó.

Phạm vi chưa bao gồm lịch sử bàn giao, điều chuyển, mượn trả, sửa chữa, bảo trì, kiểm kê và thanh lý. Các phân hệ này nên được bổ sung bằng bảng giao dịch riêng trong phiên bản tiếp theo, không ghi đè lịch sử vào bảng `itam.ThietBi`.

## 2. Kiến trúc source

- `ITAssetManagement.DTO`: các đối tượng truyền dữ liệu.
- `ITAssetManagement.DAO`: kết nối SQL Server và gọi stored procedure.
- `ITAssetManagement.BUS`: kiểm tra dữ liệu, quy tắc nghiệp vụ và điều phối DAO.
- `ITAssetManagement.UI`: WinForms .NET Framework 4.8, DevExpress 23.2.

Luồng phụ thuộc thực tế:

`UI → BUS → DAO → SQL Server`, trong đó DTO được BUS và DAO dùng chung. UI không tham chiếu trực tiếp DAO.

## 3. Nguyên tắc dữ liệu

- Mã danh mục và mã thiết bị là duy nhất.
- Xóa danh mục chính được xử lý theo hướng `IsActive = 0` để tránh mất liên kết.
- Thiết bị dùng `rowversion` để phát hiện cập nhật đồng thời.
- Chi tiết máy tính, màn hình, card mạng, checklist và thuộc tính mở rộng được lưu cùng transaction khi lưu thiết bị.
- Mật khẩu thiết bị, mật khẩu domain và mật khẩu quản trị không được lưu trong database.
- Password của tài khoản SQL trong connection string có thể xuất hiện trong file cấu hình; ưu tiên Windows Authentication.

## 4. Màn hình

1. Cấu hình kết nối database.
2. Tòa nhà/tầng.
3. Khoa/đơn vị.
4. Phân bổ đơn vị–tòa nhà.
5. Phòng/vị trí.
6. Nhân viên.
7. Phân bổ nhân viên–đơn vị.
8. Chủng loại thiết bị.
9. Hãng sản xuất.
10. Model thiết bị.
11. Trạng thái và tình trạng thiết bị.
12. Hạng mục phần mềm/checklist.
13. Tài khoản người dùng.
14. FaceID/ZKTeco.
15. Danh sách và nhập liệu thiết bị.

## 5. Quy tắc phiên bản

Dùng Semantic Versioning `MAJOR.MINOR.PATCH`:

- `MAJOR`: thay đổi phá vỡ cấu trúc hoặc không tương thích dữ liệu/source cũ.
- `MINOR`: thêm chức năng hoặc màn hình mới nhưng vẫn tương thích.
- `PATCH`: sửa lỗi hoặc điều chỉnh nhỏ không đổi nghiệp vụ chính.

Mỗi lần phát hành phải cập nhật đồng thời:

- `ITAssetManagement.DTO/VersionInfo.cs`.
- `AssemblyVersion`, `AssemblyFileVersion`, `AssemblyInformationalVersion` của 4 project.
- `CHANGELOG.md`.
- Tên script SQL có thay đổi cấu trúc/SP.


## Phạm vi bản vá 1.0.1

Chỉ sửa khả năng preview/build giao diện và reference DevExpress; không thay đổi nghiệp vụ, DTO, DAO, BUS hoặc database.
