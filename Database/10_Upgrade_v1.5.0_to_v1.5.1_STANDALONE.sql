/*
    IT Asset Management v1.5.1
    Nâng cấp độc lập từ v1.5.0 lên v1.5.1.
    Không sử dụng :r, :setvar và không cần SQLCMD Mode.

    Lưu ý: đổi tên database ở dòng USE nếu database thực tế có tên khác.
*/
USE [ITAssetManagement];
GO

SET NOCOUNT ON;
GO

IF SCHEMA_ID(N'itam') IS NULL
    THROW 52000, N'Không tìm thấy schema itam. Hãy kiểm tra đúng database.', 1;
GO

CREATE OR ALTER PROCEDURE itam.usp_GhiNhanViTri_FindDevice
    @Keyword NVARCHAR(320)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Keyword = NULLIF(LTRIM(RTRIM(@Keyword)), N'');
    IF @Keyword IS NULL
    BEGIN
        SELECT TOP (0)
            CAST(NULL AS BIGINT) AS ThietBiID,
            CAST(NULL AS NVARCHAR(50)) AS MaThietBi,
            CAST(NULL AS NVARCHAR(255)) AS TenThietBi,
            CAST(NULL AS NVARCHAR(320)) AS ServiceTag,
            CAST(NULL AS DATE) AS NgayNhapKho,
            CAST(NULL AS SMALLINT) AS TrangThaiID,
            CAST(NULL AS VARCHAR(30)) AS MaTrangThai,
            CAST(NULL AS NVARCHAR(150)) AS TenTrangThai,
            CAST(NULL AS INT) AS DonViHienTaiID,
            CAST(NULL AS NVARCHAR(255)) AS TenDonViHienTai,
            CAST(NULL AS INT) AS PhongHienTaiID,
            CAST(NULL AS NVARCHAR(255)) AS TenPhongHienTai,
            CAST(NULL AS NVARCHAR(255)) AS TenToaNhaHienTai,
            CAST(NULL AS NVARCHAR(500)) AS ViTriHienTaiText,
            CAST(NULL AS BIGINT) AS NhanVienHienTaiID,
            CAST(NULL AS NVARCHAR(255)) AS NguoiSuDungHienTai,
            CAST(NULL AS BIGINT) AS PhieuGhiNhanID,
            CAST(NULL AS NVARCHAR(30)) AS SoPhieuGhiNhan,
            CAST(NULL AS VARCHAR(20)) AS TrangThaiPhieuGhiNhan,
            CAST(NULL AS DATETIME2(0)) AS NgayGhiNhan,
            CAST(NULL AS NVARCHAR(255)) AS TenDonViGhiNhan,
            CAST(NULL AS NVARCHAR(255)) AS TenToaNhaGhiNhan,
            CAST(NULL AS NVARCHAR(255)) AS TenPhongGhiNhan,
            CAST(NULL AS NVARCHAR(500)) AS ViTriGhiNhan,
            CAST(NULL AS NVARCHAR(255)) AS NguoiSuDungGhiNhan,
            CAST(0 AS BIT) AS DaGhiNhanViTri;
        RETURN;
    END;

    SELECT TOP (1)
        tb.ThietBiID,
        tb.MaThietBi,
        tb.TenThietBi,
        tb.ServiceTag,
        tb.NgayNhapKho,
        tb.TrangThaiID,
        tt.MaTrangThai,
        tt.TenTrangThai,
        tb.DonViHienTaiID,
        dvht.TenDonVi AS TenDonViHienTai,
        tb.PhongHienTaiID,
        phht.TenPhong AS TenPhongHienTai,
        tnht.TenToaNha AS TenToaNhaHienTai,
        tb.ViTriHienTaiText,
        tb.NhanVienHienTaiID,
        nvht.HoTen AS NguoiSuDungHienTai,
        latest.PhieuGhiNhanID,
        latest.SoPhieu AS SoPhieuGhiNhan,
        latest.TrangThaiPhieu AS TrangThaiPhieuGhiNhan,
        latest.NgayGhiNhan,
        latest.TenDonVi AS TenDonViGhiNhan,
        latest.TenToaNha AS TenToaNhaGhiNhan,
        latest.TenPhong AS TenPhongGhiNhan,
        latest.ViTriLapMay AS ViTriGhiNhan,
        latest.NguoiSuDung AS NguoiSuDungGhiNhan,
        CONVERT(BIT,
            CASE
                WHEN tb.DonViHienTaiID IS NOT NULL
                  OR tb.PhongHienTaiID IS NOT NULL
                  OR tb.NhanVienHienTaiID IS NOT NULL
                  OR NULLIF(LTRIM(RTRIM(tb.ViTriHienTaiText)), N'') IS NOT NULL
                  OR latest.PhieuGhiNhanID IS NOT NULL
                THEN 1 ELSE 0
            END) AS DaGhiNhanViTri
    FROM itam.ThietBi AS tb
    INNER JOIN itam.TrangThaiThietBi AS tt
        ON tt.TrangThaiID = tb.TrangThaiID
    LEFT JOIN itam.DonVi AS dvht
        ON dvht.DonViID = tb.DonViHienTaiID
    LEFT JOIN itam.Phong AS phht
        ON phht.PhongID = tb.PhongHienTaiID
    LEFT JOIN itam.ToaNha AS tnht
        ON tnht.ToaNhaID = phht.ToaNhaID
    LEFT JOIN itam.NhanVien AS nvht
        ON nvht.NhanVienID = tb.NhanVienHienTaiID
    OUTER APPLY
    (
        SELECT TOP (1)
            p.PhieuGhiNhanID,
            p.SoPhieu,
            p.TrangThaiPhieu,
            p.NgayGhiNhan,
            dv.TenDonVi,
            tn.TenToaNha,
            ph.TenPhong,
            p.ViTriLapMay,
            nv.HoTen AS NguoiSuDung
        FROM itam.PhieuGhiNhanViTriChiTiet AS ct
        INNER JOIN itam.PhieuGhiNhanViTri AS p
            ON p.PhieuGhiNhanID = ct.PhieuGhiNhanID
        INNER JOIN itam.DonVi AS dv
            ON dv.DonViID = p.DonViID
        INNER JOIN itam.ToaNha AS tn
            ON tn.ToaNhaID = p.ToaNhaID
        INNER JOIN itam.Phong AS ph
            ON ph.PhongID = p.PhongID
        LEFT JOIN itam.NhanVien AS nv
            ON nv.NhanVienID = p.NguoiSuDungID
        WHERE ct.ThietBiID = tb.ThietBiID
          AND p.TrangThaiPhieu IN ('NEW', 'CONFIRMED', 'IMPORTED')
        ORDER BY p.PhieuGhiNhanID DESC
    ) AS latest
    WHERE tb.IsActive = 1
      AND (tb.MaThietBi = @Keyword OR tb.ServiceTag = @Keyword)
    ORDER BY CASE WHEN tb.MaThietBi = @Keyword THEN 1 ELSE 2 END;
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_GhiNhanViTri_Save
    @PhieuGhiNhanID BIGINT = 0,
    @NgayGhiNhan DATETIME2,
    @DonViID INT,
    @ToaNhaID INT,
    @PhongID INT,
    @ViTriLapMay NVARCHAR(500) = NULL,
    @NguoiSuDungID BIGINT = NULL,
    @NhanVienGhiNhanID BIGINT,
    @GhiChu NVARCHAR(2000) = NULL,
    @ThietBiIDs VARCHAR(MAX),
    @RowVersion BINARY(8) = NULL,
    @UserName NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @ViTriLapMay = NULLIF(LTRIM(RTRIM(@ViTriLapMay)), N'');
    SET @ThietBiIDs = NULLIF(LTRIM(RTRIM(@ThietBiIDs)), '');

    IF @NgayGhiNhan IS NULL
        THROW 51210, N'Ngày ghi nhận không được để trống.', 1;
    IF ISNULL(@DonViID, 0) <= 0
        THROW 51211, N'Khoa/phòng không được để trống.', 1;
    IF ISNULL(@ToaNhaID, 0) <= 0
        THROW 51212, N'Tòa nhà không được để trống.', 1;
    IF ISNULL(@PhongID, 0) <= 0
        THROW 51213, N'Phòng không được để trống.', 1;
    IF @ViTriLapMay IS NULL
        THROW 51214, N'Vị trí lắp máy không được để trống.', 1;
    IF ISNULL(@NguoiSuDungID, 0) <= 0
        THROW 51215, N'Người sử dụng không được để trống.', 1;
    IF ISNULL(@NhanVienGhiNhanID, 0) <= 0
        THROW 51216, N'Nhân viên ghi nhận không được để trống.', 1;
    IF @ThietBiIDs IS NULL
        THROW 51217, N'Phiếu phải có ít nhất một thiết bị.', 1;

    DECLARE @DeviceIDs TABLE
    (
        ThietBiID BIGINT NOT NULL PRIMARY KEY
    );

    INSERT INTO @DeviceIDs(ThietBiID)
    SELECT DISTINCT TRY_CONVERT(BIGINT, value)
    FROM STRING_SPLIT(@ThietBiIDs, ',')
    WHERE TRY_CONVERT(BIGINT, value) IS NOT NULL;

    IF NOT EXISTS (SELECT 1 FROM @DeviceIDs)
        THROW 51218, N'Danh sách thiết bị không hợp lệ.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM @DeviceIDs AS input
        LEFT JOIN itam.ThietBi AS tb
            ON tb.ThietBiID = input.ThietBiID
        WHERE tb.ThietBiID IS NULL OR tb.IsActive = 0
    )
        THROW 51219, N'Danh sách có thiết bị không tồn tại hoặc đã ngừng sử dụng.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM @DeviceIDs AS input
        INNER JOIN itam.ThietBi AS tb
            ON tb.ThietBiID = input.ThietBiID
        WHERE tb.DonViHienTaiID IS NOT NULL
           OR tb.PhongHienTaiID IS NOT NULL
           OR tb.NhanVienHienTaiID IS NOT NULL
           OR NULLIF(LTRIM(RTRIM(tb.ViTriHienTaiText)), N'') IS NOT NULL
           OR EXISTS
             (
                 SELECT 1
                 FROM itam.PhieuGhiNhanViTriChiTiet AS oldDetail
                 INNER JOIN itam.PhieuGhiNhanViTri AS oldHeader
                     ON oldHeader.PhieuGhiNhanID = oldDetail.PhieuGhiNhanID
                 WHERE oldDetail.ThietBiID = tb.ThietBiID
                   AND oldHeader.PhieuGhiNhanID <> ISNULL(@PhieuGhiNhanID, 0)
                   AND oldHeader.TrangThaiPhieu IN ('NEW', 'CONFIRMED', 'IMPORTED')
             )
    )
        THROW 51220, N'Một hoặc nhiều thiết bị đã được ghi nhận vị trí. Vui lòng quét lại để xem thông tin chi tiết.', 1;

    BEGIN TRANSACTION;

    IF ISNULL(@PhieuGhiNhanID, 0) = 0
    BEGIN
        INSERT INTO itam.PhieuGhiNhanViTri
        (
            NgayGhiNhan,
            DonViID,
            ToaNhaID,
            PhongID,
            ViTriLapMay,
            NguoiSuDungID,
            NhanVienGhiNhanID,
            GhiChu,
            CreatedBy
        )
        VALUES
        (
            @NgayGhiNhan,
            @DonViID,
            @ToaNhaID,
            @PhongID,
            @ViTriLapMay,
            @NguoiSuDungID,
            @NhanVienGhiNhanID,
            @GhiChu,
            @UserName
        );

        SET @PhieuGhiNhanID = SCOPE_IDENTITY();

        UPDATE itam.PhieuGhiNhanViTri
        SET SoPhieu = CONCAT('GNVT-', FORMAT(@PhieuGhiNhanID, '000000'))
        WHERE PhieuGhiNhanID = @PhieuGhiNhanID;
    END
    ELSE
    BEGIN
        IF EXISTS
        (
            SELECT 1
            FROM itam.PhieuGhiNhanViTri
            WHERE PhieuGhiNhanID = @PhieuGhiNhanID
              AND TrangThaiPhieu <> 'NEW'
        )
            THROW 51000, N'Phiếu đã xác nhận, không được sửa.', 1;

        UPDATE itam.PhieuGhiNhanViTri
        SET NgayGhiNhan = @NgayGhiNhan,
            DonViID = @DonViID,
            ToaNhaID = @ToaNhaID,
            PhongID = @PhongID,
            ViTriLapMay = @ViTriLapMay,
            NguoiSuDungID = @NguoiSuDungID,
            NhanVienGhiNhanID = @NhanVienGhiNhanID,
            GhiChu = @GhiChu,
            UpdatedDate = SYSDATETIME(),
            UpdatedBy = @UserName
        WHERE PhieuGhiNhanID = @PhieuGhiNhanID
          AND RowVersion = @RowVersion;

        IF @@ROWCOUNT = 0
            THROW 51001, N'Dữ liệu đã thay đổi. Vui lòng tải lại phiếu.', 1;

        DELETE FROM itam.PhieuGhiNhanViTriChiTiet
        WHERE PhieuGhiNhanID = @PhieuGhiNhanID;
    END;

    INSERT INTO itam.PhieuGhiNhanViTriChiTiet
    (
        PhieuGhiNhanID,
        ThietBiID
    )
    SELECT @PhieuGhiNhanID, input.ThietBiID
    FROM @DeviceIDs AS input;

    COMMIT TRANSACTION;

    SELECT @PhieuGhiNhanID;
END;
GO

IF OBJECT_ID(N'itam.usp_GhiNhanViTri_FindDevice', N'P') IS NULL
    THROW 52001, N'Không tạo được itam.usp_GhiNhanViTri_FindDevice.', 1;

IF OBJECT_ID(N'itam.usp_GhiNhanViTri_Save', N'P') IS NULL
    THROW 52002, N'Không cập nhật được itam.usp_GhiNhanViTri_Save.', 1;

PRINT N'Nâng cấp IT Asset Management từ v1.5.0 lên v1.5.1 hoàn tất.';
GO
