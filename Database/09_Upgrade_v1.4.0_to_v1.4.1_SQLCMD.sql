/*
    IT Asset Management v1.4.0 -> v1.4.1
    Không thay đổi cấu trúc bảng.
    Cập nhật lại toàn bộ Stored Procedure và sửa cú pháp
    itam.usp_ThietBi_FindByCode.

    SSMS: Query -> SQLCMD Mode trước khi chạy.
*/
:setvar DatabaseName "ITAssetManagement"

USE [$(DatabaseName)];
GO

:r .\03_Stored_Procedures_v1.4.1.sql
GO

PRINT N'Nâng cấp database IT Asset Management lên v1.4.1 hoàn tất.';
GO
