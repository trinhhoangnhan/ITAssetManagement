/*
    IT Asset Management v1.5.3
    Nâng cấp trực tiếp từ v1.5.2 lên v1.5.3.
    Không dùng :r, :setvar hoặc SQLCMD Mode.
*/

IF DB_ID(N'ITAssetManagement') IS NULL
    THROW 51000, N'Không tìm thấy database ITAssetManagement. Hãy sửa tên database trong script nếu hệ thống dùng tên khác.', 1;
GO

USE [ITAssetManagement];
GO

IF SCHEMA_ID(N'itam') IS NULL
    THROW 51001, N'Không tìm thấy schema itam.', 1;
GO

CREATE OR ALTER PROCEDURE itam.usp_GhiNhanViTri_GetById
    @PhieuGhiNhanID BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.*
    FROM itam.PhieuGhiNhanViTri AS p
    WHERE p.PhieuGhiNhanID = @PhieuGhiNhanID;

    SELECT
        ct.*,
        tb.MaThietBi,
        tb.TenThietBi,
        tb.ServiceTag,
        tb.NgayNhapKho
    FROM itam.PhieuGhiNhanViTriChiTiet AS ct
    INNER JOIN itam.ThietBi AS tb
        ON tb.ThietBiID = ct.ThietBiID
    WHERE ct.PhieuGhiNhanID = @PhieuGhiNhanID
    ORDER BY ct.PhieuGhiNhanChiTietID;
END;
GO

PRINT N'Đã nâng cấp chức năng tải nội dung phiếu ghi nhận vị trí lên v1.5.3.';
GO
