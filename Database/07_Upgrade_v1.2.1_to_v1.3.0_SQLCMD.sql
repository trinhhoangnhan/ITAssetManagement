/*
  Nâng cấp IT Asset Management v1.2.1 -> v1.3.0
  Bật Query -> SQLCMD Mode trước khi chạy.
  Không thay đổi cấu trúc bảng; cập nhật Stored Procedure nghiệp vụ.
*/
:on error exit
:r .\03_Stored_Procedures_v1.4.1.sql
:r .\04_Verify_Installation.sql
PRINT N'Nâng cấp database lên v1.3.0 hoàn tất.';
GO
