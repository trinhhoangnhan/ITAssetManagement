USE ITAssetManagement;
GO
SET XACT_ABORT ON;
GO
BEGIN TRANSACTION;

IF OBJECT_ID(N'itam.usp_SinhTracHoc_Delete', N'P') IS NOT NULL DROP PROCEDURE itam.usp_SinhTracHoc_Delete;
IF OBJECT_ID(N'itam.usp_SinhTracHoc_Save', N'P') IS NOT NULL DROP PROCEDURE itam.usp_SinhTracHoc_Save;
IF OBJECT_ID(N'itam.usp_SinhTracHoc_GetAll', N'P') IS NOT NULL DROP PROCEDURE itam.usp_SinhTracHoc_GetAll;
IF OBJECT_ID(N'itam.usp_TaiKhoan_Delete', N'P') IS NOT NULL DROP PROCEDURE itam.usp_TaiKhoan_Delete;
IF OBJECT_ID(N'itam.usp_TaiKhoan_Save', N'P') IS NOT NULL DROP PROCEDURE itam.usp_TaiKhoan_Save;
IF OBJECT_ID(N'itam.usp_TaiKhoan_GetAll', N'P') IS NOT NULL DROP PROCEDURE itam.usp_TaiKhoan_GetAll;

IF COL_LENGTH(N'itam.ChiTietMayTinh', N'TaiKhoanDangNhapID') IS NOT NULL
BEGIN
    IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name=N'FK_itam_ChiTietMayTinh_TaiKhoan')
        ALTER TABLE itam.ChiTietMayTinh DROP CONSTRAINT FK_itam_ChiTietMayTinh_TaiKhoan;
    ALTER TABLE itam.ChiTietMayTinh DROP COLUMN TaiKhoanDangNhapID;
END;

IF OBJECT_ID(N'itam.DangKySinhTracHoc', N'U') IS NOT NULL DROP TABLE itam.DangKySinhTracHoc;
IF OBJECT_ID(N'itam.TaiKhoanNguoiDung', N'U') IS NOT NULL DROP TABLE itam.TaiKhoanNguoiDung;

COMMIT TRANSACTION;
GO

:r .\03_Stored_Procedures_v1.1.0.sql
:r .\04_Verify_Installation.sql
