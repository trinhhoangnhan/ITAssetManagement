# Hướng dẫn FTP và tệp đính kèm v1.9.0

## Cấu hình lưu trong ứng dụng

Các khóa nằm trong `appSettings`:

```xml
<add key="Ftp.Host" value="" />
<add key="Ftp.Port" value="21" />
<add key="Ftp.UserName" value="" />
<add key="Ftp.Password" value="" />
<add key="Ftp.RootPath" value="/ITAssetManagement" />
<add key="Ftp.UsePassive" value="True" />
<add key="Ftp.EnableSsl" value="False" />
<add key="Ftp.TimeoutSeconds" value="30" />
```

`Ftp.Password` được lưu dạng `DPAPI-LM-FTP-V1:<ciphertext>`. Dữ liệu mã hóa chỉ giải mã được trên máy Windows đã lưu cấu hình.

## Cấu trúc thư mục FTP

```text
/ITAssetManagement
  /BAO_TRI/yyyy/MM/<BaoTriID>/file
  /SU_CO/yyyy/MM/<SuCoID>/file
  /THANH_LY/yyyy/MM/<ThanhLyID>/file
  /CAU_HINH_BAO_TRI/yyyy/MM/<CauHinhBaoTriID>/file
```

Tên file lưu trên FTP có GUID để tránh trùng, còn tên gốc vẫn được giữ trong database để hiển thị và tải về.

## Quyền FTP cần thiết

Tài khoản FTP cần các quyền:

- List directory.
- Create directory.
- Upload/write file.
- Download/read file.
- Delete file nếu cho phép người dùng xóa tệp.

Nên cấp quyền trong đúng thư mục gốc của ứng dụng, không dùng tài khoản quản trị FTP.

## Quy tắc hồ sơ

- Phải lưu hồ sơ trước khi upload.
- Hồ sơ `NEW`: upload, xem, tải về và xóa.
- Hồ sơ đã xác nhận: upload thêm, xem và tải về; không xóa file đã lưu.
- Mỗi metadata file được kiểm tra `RowVersion` khi xóa.

## Xem file

- JPG/JPEG/PNG/BMP/GIF/TIFF/WEBP: xem trực tiếp bằng `PictureEdit`.
- PDF, Word, Excel, TXT, ZIP và file khác: tải vào thư mục tạm rồi mở bằng chương trình mặc định của Windows.
