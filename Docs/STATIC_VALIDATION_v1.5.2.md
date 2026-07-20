# Kiểm tra tĩnh v1.5.2

- `usp_GhiNhanViTri_FindDevice` chỉ đặt `DaGhiNhanViTri = 1` khi tìm thấy phiếu ghi nhận vị trí.
- Không dùng các trường vị trí hiện hành trên `itam.ThietBi` làm điều kiện chặn.
- `usp_GhiNhanViTri_Save` chỉ kiểm tra trùng trong `PhieuGhiNhanViTri/PhieuGhiNhanViTriChiTiet` và loại trừ phiếu đang sửa.
- Thông báo UI có số phiếu ghi nhận và thông tin phiếu gần nhất.
- Script nâng cấp là file standalone, không dùng SQLCMD `:r`.
