/* IT Asset Management v1.5.5
   Chạy trực tiếp trong SSMS, không cần SQLCMD Mode.
*/
IF DB_ID(N'ITAssetManagement') IS NULL
    THROW 51000, N'Không tìm thấy database ITAssetManagement.', 1;
GO
USE [ITAssetManagement];
GO

CREATE OR ALTER PROCEDURE itam.usp_GhiNhanViTri_ImportAllocation
    @PhieuGhiNhanID BIGINT,
    @RowVersion BINARY(8),
    @UserName NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS
        (
            SELECT 1
            FROM itam.PhieuGhiNhanViTri WITH (UPDLOCK, HOLDLOCK)
            WHERE PhieuGhiNhanID = @PhieuGhiNhanID
              AND TrangThaiPhieu = 'CONFIRMED'
              AND RowVersion = @RowVersion
        )
            THROW 51003, N'Phiếu ghi nhận chưa xác nhận, đã chuyển cấp phát hoặc dữ liệu đã thay đổi.', 1;

        IF EXISTS
        (
            SELECT 1
            FROM itam.PhieuThietBi
            WHERE PhieuGhiNhanNguonID = @PhieuGhiNhanID
              AND LoaiPhieu = 'CAP_PHAT'
        )
            THROW 51004, N'Phiếu ghi nhận này đã được chuyển thành phiếu cấp phát.', 1;

        DECLARE @PhieuID BIGINT;
        DECLARE @SoPhieuTam NVARCHAR(30) = N'TMP-' + LEFT(REPLACE(CONVERT(NVARCHAR(36), NEWID()), N'-', N''), 26);
        DECLARE @SoPhieuChinhThuc NVARCHAR(30);
        DECLARE @TrangThaiAllocated SMALLINT;

        SELECT @TrangThaiAllocated = TrangThaiID
        FROM itam.TrangThaiThietBi
        WHERE MaTrangThai = 'ALLOCATED';

        IF @TrangThaiAllocated IS NULL
            THROW 51005, N'Không tìm thấy trạng thái thiết bị ALLOCATED.', 1;

        INSERT INTO itam.PhieuThietBi
        (
            SoPhieu,
            LoaiPhieu,
            NgayPhieu,
            NguoiSuDungID,
            DonViID,
            ToaNhaID,
            PhongID,
            NhanVienThucHienID,
            LyDo,
            GhiChu,
            TrangThaiPhieu,
            CreatedBy,
            PhieuGhiNhanNguonID,
            NguonTaoPhieu
        )
        SELECT
            @SoPhieuTam,
            'CAP_PHAT',
            NgayGhiNhan,
            ISNULL(NguoiSuDungID, NhanVienGhiNhanID),
            DonViID,
            ToaNhaID,
            PhongID,
            NhanVienGhiNhanID,
            N'Import từ phiếu ghi nhận vị trí ' + ISNULL(SoPhieu, N''),
            GhiChu,
            'DRAFT',
            @UserName,
            PhieuGhiNhanID,
            'IMPORT'
        FROM itam.PhieuGhiNhanViTri
        WHERE PhieuGhiNhanID = @PhieuGhiNhanID;

        SET @PhieuID = CONVERT(BIGINT, SCOPE_IDENTITY());
        SET @SoPhieuChinhThuc = N'CP-' + RIGHT(REPLICATE('0', 8) + CONVERT(VARCHAR(20), @PhieuID), 8);

        UPDATE itam.PhieuThietBi
        SET SoPhieu = @SoPhieuChinhThuc
        WHERE PhieuID = @PhieuID;

        INSERT INTO itam.PhieuThietBiChiTiet
        (
            PhieuID,
            ThietBiID,
            MaThietBiSnapshot,
            TenThietBiSnapshot,
            ServiceTagSnapshot
        )
        SELECT
            @PhieuID,
            tb.ThietBiID,
            tb.MaThietBi,
            tb.TenThietBi,
            tb.ServiceTag
        FROM itam.PhieuGhiNhanViTriChiTiet AS ct
        INNER JOIN itam.ThietBi AS tb
            ON tb.ThietBiID = ct.ThietBiID
        WHERE ct.PhieuGhiNhanID = @PhieuGhiNhanID;

        IF @@ROWCOUNT = 0
            THROW 51006, N'Phiếu ghi nhận không có thiết bị để chuyển cấp phát.', 1;

        UPDATE tb
        SET TrangThaiID = @TrangThaiAllocated,
            UpdatedDate = SYSUTCDATETIME(),
            UpdatedBy = @UserName
        FROM itam.ThietBi AS tb
        INNER JOIN itam.PhieuGhiNhanViTriChiTiet AS ct
            ON ct.ThietBiID = tb.ThietBiID
        WHERE ct.PhieuGhiNhanID = @PhieuGhiNhanID;

        UPDATE itam.PhieuGhiNhanViTri
        SET TrangThaiPhieu = 'IMPORTED',
            PhieuCapPhatID = @PhieuID,
            UpdatedDate = SYSUTCDATETIME(),
            UpdatedBy = @UserName
        WHERE PhieuGhiNhanID = @PhieuGhiNhanID;

        COMMIT TRANSACTION;

        SELECT
            @PhieuID AS PhieuID,
            @SoPhieuChinhThuc AS SoPhieu;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END
GO

PRINT N'Đã cập nhật itam.usp_GhiNhanViTri_ImportAllocation v1.5.5.';
GO
