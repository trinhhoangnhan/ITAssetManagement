/* IT Asset Management v1.5.5 -> v1.6.0
   Chạy trực tiếp trong SSMS. Không cần SQLCMD Mode. */
USE [ITAssetManagement];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

/* Chuẩn hóa toàn bộ số phiếu cấp phát hiện có về CPyyyyMMdd-0001. */
IF OBJECT_ID('tempdb..#CapPhatNumber') IS NOT NULL DROP TABLE #CapPhatNumber;

;WITH Numbered AS
(
    SELECT p.PhieuID,
           CONVERT(DATE,p.NgayPhieu) AS NgayPhieu,
           ROW_NUMBER() OVER(PARTITION BY CONVERT(DATE,p.NgayPhieu) ORDER BY p.PhieuID) AS SoThuTu
    FROM itam.PhieuThietBi p
    WHERE p.LoaiPhieu='CAP_PHAT'
)
SELECT PhieuID,NgayPhieu,SoThuTu
INTO #CapPhatNumber
FROM Numbered;

IF EXISTS(SELECT 1 FROM #CapPhatNumber WHERE SoThuTu>9999)
    THROW 50600,N'Có ngày vượt quá 9.999 phiếu cấp phát, không thể chuẩn hóa số phiếu.',1;

BEGIN TRY
    BEGIN TRAN;

    UPDATE p
    SET SoPhieu=N'MIG-CP-'+CONVERT(NVARCHAR(20),p.PhieuID)
    FROM itam.PhieuThietBi p
    JOIN #CapPhatNumber n ON n.PhieuID=p.PhieuID;

    UPDATE p
    SET SoPhieu=N'CP'+CONVERT(CHAR(8),n.NgayPhieu,112)+N'-'
               +RIGHT(N'0000'+CONVERT(NVARCHAR(10),n.SoThuTu),4)
    FROM itam.PhieuThietBi p
    JOIN #CapPhatNumber n ON n.PhieuID=p.PhieuID;

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT>0 ROLLBACK;
    THROW;
END CATCH;
GO

CREATE OR ALTER FUNCTION itam.ufn_DinhDangSoPhieuThietBi
(
    @LoaiPhieu VARCHAR(20),
    @NgayPhieu DATE,
    @SoThuTu INT
)
RETURNS NVARCHAR(30)
AS
BEGIN
    DECLARE @Prefix NVARCHAR(3) = CASE WHEN @LoaiPhieu = 'CAP_PHAT' THEN N'CP' ELSE N'TH' END;
    RETURN @Prefix
        + CONVERT(CHAR(8), @NgayPhieu, 112)
        + N'-'
        + RIGHT(N'0000' + CONVERT(NVARCHAR(10), @SoThuTu), 4);
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_PhieuThietBi_Save
 @PhieuID BIGINT=0,@SoPhieu NVARCHAR(30)=NULL,@LoaiPhieu VARCHAR(20),@NgayPhieu DATETIME2(0),
 @NguoiSuDungID BIGINT,@DonViID INT,@ToaNhaID INT,@PhongID INT,@NhanVienThucHienID BIGINT,
 @LyDo NVARCHAR(500)=NULL,@GhiChu NVARCHAR(2000)=NULL,@ItemsXml XML,@PhieuGhiNhanNguonID BIGINT=NULL,@NguonTaoPhieu VARCHAR(20)=NULL,@RowVersion BINARY(8)=NULL,@UserName NVARCHAR(100)=NULL
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 IF @LoaiPhieu NOT IN('CAP_PHAT','THU_HOI') THROW 50101,N'Loại phiếu không hợp lệ.',1;
 IF NOT EXISTS(SELECT 1 FROM itam.NhanVien WHERE NhanVienID=@NguoiSuDungID AND IsActive=1) THROW 50102,N'Người nhận/người sử dụng không hợp lệ.',1;
 IF NOT EXISTS(SELECT 1 FROM itam.NhanVien WHERE NhanVienID=@NhanVienThucHienID AND IsActive=1) THROW 50103,N'Nhân viên thực hiện không hợp lệ.',1;
 IF NOT EXISTS(SELECT 1 FROM itam.DonVi WHERE DonViID=@DonViID AND IsActive=1) THROW 50104,N'Khoa/phòng không hợp lệ.',1;
 IF NOT EXISTS(SELECT 1 FROM itam.ToaNha WHERE ToaNhaID=@ToaNhaID AND IsActive=1) THROW 50105,N'Tòa nhà không hợp lệ.',1;
 IF NOT EXISTS(SELECT 1 FROM itam.Phong WHERE PhongID=@PhongID AND IsActive=1) THROW 50106,N'Phòng lắp máy không hợp lệ.',1;
 IF EXISTS(SELECT 1 FROM itam.Phong WHERE PhongID=@PhongID AND DonViID IS NOT NULL AND DonViID<>@DonViID) THROW 50107,N'Phòng đã chọn không thuộc khoa/phòng đã chọn.',1;
 IF EXISTS(SELECT 1 FROM itam.Phong WHERE PhongID=@PhongID AND ToaNhaID IS NOT NULL AND ToaNhaID<>@ToaNhaID) THROW 50108,N'Phòng đã chọn không thuộc tòa nhà đã chọn.',1;

 DECLARE @T TABLE(ThietBiID BIGINT PRIMARY KEY,TinhTrangSauID SMALLINT NULL,HuongXuTriTrangThaiID SMALLINT NULL,GhiChu NVARCHAR(1000) NULL);
 INSERT @T(ThietBiID,TinhTrangSauID,HuongXuTriTrangThaiID,GhiChu)
 SELECT X.N.value('@ThietBiID','BIGINT'),TRY_CONVERT(SMALLINT,NULLIF(X.N.value('@TinhTrangSauID','VARCHAR(10)'),'')),TRY_CONVERT(SMALLINT,NULLIF(X.N.value('@HuongXuTriTrangThaiID','VARCHAR(10)'),'')),NULLIF(X.N.value('@GhiChu','NVARCHAR(1000)'),N'')
 FROM @ItemsXml.nodes('/Items/Item') X(N);
 IF NOT EXISTS(SELECT 1 FROM @T) THROW 50109,N'Phiếu chưa có thiết bị.',1;
 IF EXISTS(SELECT 1 FROM @T x LEFT JOIN itam.ThietBi tb ON tb.ThietBiID=x.ThietBiID WHERE tb.ThietBiID IS NULL OR tb.IsActive=0) THROW 50110,N'Phiếu chứa thiết bị không tồn tại hoặc đã ngừng sử dụng.',1;

 BEGIN TRY
  BEGIN TRAN;
  IF ISNULL(@PhieuID,0)=0
  BEGIN
    -- Mọi phiếu mới đều được cấp số theo cùng một chuẩn:
    -- CPyyyyMMdd-0001 hoặc THyyyyMMdd-0001.
    DECLARE @Prefix VARCHAR(3)=CASE WHEN @LoaiPhieu='CAP_PHAT' THEN 'CP' ELSE 'TH' END;
    DECLARE @Base NVARCHAR(20)=@Prefix+CONVERT(CHAR(8),@NgayPhieu,112)+N'-';
    DECLARE @Next INT;
    SELECT @Next=ISNULL(MAX(TRY_CONVERT(INT,RIGHT(SoPhieu,4))),0)+1
    FROM itam.PhieuThietBi WITH(UPDLOCK,HOLDLOCK)
    WHERE LoaiPhieu=@LoaiPhieu AND SoPhieu LIKE @Base+N'[0-9][0-9][0-9][0-9]';
    IF @Next>9999 THROW 50124,N'Đã vượt quá 9.999 phiếu trong ngày.',1;
    SET @SoPhieu=itam.ufn_DinhDangSoPhieuThietBi(@LoaiPhieu,CONVERT(DATE,@NgayPhieu),@Next);
    INSERT itam.PhieuThietBi(SoPhieu,LoaiPhieu,NgayPhieu,NguoiSuDungID,DonViID,ToaNhaID,PhongID,NhanVienThucHienID,LyDo,GhiChu,TrangThaiPhieu,CreatedBy,PhieuGhiNhanNguonID,NguonTaoPhieu)
    VALUES(@SoPhieu,@LoaiPhieu,@NgayPhieu,@NguoiSuDungID,@DonViID,@ToaNhaID,@PhongID,@NhanVienThucHienID,@LyDo,@GhiChu,'DRAFT',@UserName,@PhieuGhiNhanNguonID,@NguonTaoPhieu);
    SET @PhieuID=SCOPE_IDENTITY();
  END
  ELSE
  BEGIN
    IF @RowVersion IS NULL THROW 50111,N'Thiếu RowVersion của phiếu.',1;
    IF NOT EXISTS(SELECT 1 FROM itam.PhieuThietBi WHERE PhieuID=@PhieuID AND LoaiPhieu=@LoaiPhieu) THROW 50112,N'Không tìm thấy phiếu.',1;
    IF EXISTS(SELECT 1 FROM itam.PhieuThietBi WHERE PhieuID=@PhieuID AND TrangThaiPhieu<>'DRAFT') THROW 50113,N'Phiếu đã xác nhận, không được sửa.',1;
    UPDATE itam.PhieuThietBi SET NgayPhieu=@NgayPhieu,NguoiSuDungID=@NguoiSuDungID,DonViID=@DonViID,ToaNhaID=@ToaNhaID,PhongID=@PhongID,
           NhanVienThucHienID=@NhanVienThucHienID,LyDo=@LyDo,GhiChu=@GhiChu,UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName
    WHERE PhieuID=@PhieuID AND RowVersion=@RowVersion;
    IF @@ROWCOUNT=0 THROW 50114,N'Phiếu đã được thay đổi bởi người khác. Hãy tải lại dữ liệu.',1;
  END
  IF @LoaiPhieu='CAP_PHAT' BEGIN DECLARE @StockEdit SMALLINT=(SELECT TrangThaiID FROM itam.TrangThaiThietBi WHERE MaTrangThai='STOCK'); UPDATE tb SET TrangThaiID=@StockEdit FROM itam.ThietBi tb JOIN itam.PhieuThietBiChiTiet oldct ON oldct.ThietBiID=tb.ThietBiID WHERE oldct.PhieuID=@PhieuID; END;
  DELETE itam.PhieuThietBiChiTiet WHERE PhieuID=@PhieuID;
  INSERT itam.PhieuThietBiChiTiet(PhieuID,ThietBiID,MaThietBiSnapshot,TenThietBiSnapshot,ServiceTagSnapshot,TinhTrangTruocID,TinhTrangSauID,HuongXuTriTrangThaiID,GhiChu)
  SELECT @PhieuID,tb.ThietBiID,tb.MaThietBi,tb.TenThietBi,tb.ServiceTag,tb.TinhTrangID,x.TinhTrangSauID,x.HuongXuTriTrangThaiID,x.GhiChu
  FROM @T x JOIN itam.ThietBi tb ON tb.ThietBiID=x.ThietBiID;
  IF @LoaiPhieu='CAP_PHAT' BEGIN DECLARE @AllocatedSave SMALLINT=(SELECT TrangThaiID FROM itam.TrangThaiThietBi WHERE MaTrangThai='ALLOCATED'); UPDATE tb SET TrangThaiID=@AllocatedSave FROM itam.ThietBi tb JOIN itam.PhieuThietBiChiTiet ct ON ct.ThietBiID=tb.ThietBiID WHERE ct.PhieuID=@PhieuID; END;
  COMMIT;
 END TRY
 BEGIN CATCH
  IF @@TRANCOUNT>0 ROLLBACK;
  THROW;
 END CATCH;
 SELECT PhieuID,SoPhieu,TrangThaiPhieu,RowVersion FROM itam.PhieuThietBi WHERE PhieuID=@PhieuID;
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_GhiNhanViTri_Search
    @Keyword NVARCHAR(200)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Keyword = NULLIF(LTRIM(RTRIM(@Keyword)), N'');

    SELECT p.PhieuGhiNhanID,p.SoPhieu,p.NgayGhiNhan,dv.TenDonVi,tn.TenToaNha,
           ph.TenPhong,p.ViTriLapMay,nv.HoTen NguoiSuDung,nvg.HoTen NhanVienGhiNhan,
           p.TrangThaiPhieu,p.PhieuCapPhatID,p.RowVersion
    FROM itam.PhieuGhiNhanViTri p
    JOIN itam.DonVi dv ON dv.DonViID=p.DonViID
    JOIN itam.ToaNha tn ON tn.ToaNhaID=p.ToaNhaID
    JOIN itam.Phong ph ON ph.PhongID=p.PhongID
    LEFT JOIN itam.NhanVien nv ON nv.NhanVienID=p.NguoiSuDungID
    JOIN itam.NhanVien nvg ON nvg.NhanVienID=p.NhanVienGhiNhanID
    WHERE @Keyword IS NULL
       OR p.SoPhieu LIKE N'%'+@Keyword+N'%'
       OR EXISTS
       (
           SELECT 1
           FROM itam.PhieuGhiNhanViTriChiTiet ct
           JOIN itam.ThietBi tb ON tb.ThietBiID=ct.ThietBiID
           WHERE ct.PhieuGhiNhanID=p.PhieuGhiNhanID
             AND
             (
                 tb.ServiceTag LIKE N'%'+@Keyword+N'%'
                 OR tb.MaThietBi LIKE N'%'+@Keyword+N'%'
             )
       )
    ORDER BY p.PhieuGhiNhanID DESC;
END;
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
        DECLARE @NgayPhieu DATE;
        DECLARE @BaseSoPhieu NVARCHAR(20);
        DECLARE @SoThuTu INT;
        DECLARE @SoPhieuChinhThuc NVARCHAR(30);

        SELECT @NgayPhieu=CONVERT(DATE,NgayGhiNhan)
        FROM itam.PhieuGhiNhanViTri
        WHERE PhieuGhiNhanID=@PhieuGhiNhanID;

        SET @BaseSoPhieu=N'CP'+CONVERT(CHAR(8),@NgayPhieu,112)+N'-';
        SELECT @SoThuTu=ISNULL(MAX(TRY_CONVERT(INT,RIGHT(SoPhieu,4))),0)+1
        FROM itam.PhieuThietBi WITH(UPDLOCK,HOLDLOCK)
        WHERE LoaiPhieu='CAP_PHAT'
          AND SoPhieu LIKE @BaseSoPhieu+N'[0-9][0-9][0-9][0-9]';

        IF @SoThuTu>9999 THROW 50324,N'Đã vượt quá 9.999 phiếu cấp phát trong ngày.',1;
        SET @SoPhieuChinhThuc=itam.ufn_DinhDangSoPhieuThietBi('CAP_PHAT',@NgayPhieu,@SoThuTu);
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
            @SoPhieuChinhThuc,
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

PRINT N'Nâng cấp v1.6.0 hoàn tất.';
GO
