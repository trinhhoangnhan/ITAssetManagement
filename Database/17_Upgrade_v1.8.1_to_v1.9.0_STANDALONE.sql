USE [ITAssetManagement];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF SCHEMA_ID(N'itam') IS NULL
    THROW 51000, N'Không tìm thấy schema itam.', 1;
GO

CREATE OR ALTER PROCEDURE itam.usp_BaoTri_Save
    @BaoTriID BIGINT=0,@ThietBiID BIGINT,@NgayBaoTri DATETIME2,
    @NhanVienBaoTriID BIGINT,@TinhTrangTruocID SMALLINT=NULL,@TinhTrangSauID SMALLINT=NULL,
    @NoiDungBaoTri NVARCHAR(3000)=NULL,@GhiChu NVARCHAR(2000)=NULL,
    @NgayBaoTriTiepTheo DATE=NULL,@RowVersion BINARY(8)=NULL,@UserName NVARCHAR(100)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @BaoTriID=0
    BEGIN
        INSERT itam.BaoTriThietBi(ThietBiID,NgayBaoTri,NhanVienBaoTriID,TinhTrangTruocID,TinhTrangSauID,NoiDungBaoTri,GhiChu,NgayBaoTriTiepTheo,CreatedBy)
        VALUES(@ThietBiID,@NgayBaoTri,@NhanVienBaoTriID,@TinhTrangTruocID,@TinhTrangSauID,@NoiDungBaoTri,@GhiChu,@NgayBaoTriTiepTheo,@UserName);
        SET @BaoTriID=SCOPE_IDENTITY();
        UPDATE itam.BaoTriThietBi SET SoPhieu=CONCAT('BT-',RIGHT(REPLICATE('0',6)+CONVERT(VARCHAR(20),@BaoTriID),6)) WHERE BaoTriID=@BaoTriID;
    END
    ELSE
    BEGIN
        UPDATE itam.BaoTriThietBi
        SET NgayBaoTri=@NgayBaoTri,NhanVienBaoTriID=@NhanVienBaoTriID,
            TinhTrangTruocID=@TinhTrangTruocID,TinhTrangSauID=@TinhTrangSauID,
            NoiDungBaoTri=@NoiDungBaoTri,GhiChu=@GhiChu,NgayBaoTriTiepTheo=@NgayBaoTriTiepTheo,
            UpdatedDate=SYSDATETIME(),UpdatedBy=@UserName
        WHERE BaoTriID=@BaoTriID AND TrangThaiPhieu='NEW' AND RowVersion=@RowVersion;
        IF @@ROWCOUNT=0 THROW 51052,N'Phiếu bảo trì đã được xác nhận hoặc dữ liệu đã thay đổi.',1;
    END
    DECLARE @TrangThaiBaoTri SMALLINT=(SELECT TrangThaiID FROM itam.TrangThaiThietBi WHERE MaTrangThai='MAINTENANCE');
    IF @TrangThaiBaoTri IS NOT NULL UPDATE itam.ThietBi SET TrangThaiID=@TrangThaiBaoTri WHERE ThietBiID=@ThietBiID;
    SELECT @BaoTriID;
END
GO

CREATE OR ALTER PROCEDURE itam.usp_SuCo_Save
    @SuCoID BIGINT=0,@ThietBiID BIGINT,@NgaySuCo DATETIME2,@NguoiBaoID BIGINT=NULL,
    @NhanVienTiepNhanID BIGINT=NULL,@MoTaSuCo NVARCHAR(3000),@HuongXuTriTrangThaiID SMALLINT,
    @KetQuaXuLy NVARCHAR(3000)=NULL,@GhiChu NVARCHAR(2000)=NULL,
    @RowVersion BINARY(8)=NULL,@UserName NVARCHAR(100)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @SuCoID=0
    BEGIN
        INSERT itam.SuCoThietBi(ThietBiID,NgaySuCo,NguoiBaoID,NhanVienTiepNhanID,MoTaSuCo,HuongXuTriTrangThaiID,KetQuaXuLy,GhiChu,CreatedBy)
        VALUES(@ThietBiID,@NgaySuCo,@NguoiBaoID,@NhanVienTiepNhanID,@MoTaSuCo,@HuongXuTriTrangThaiID,@KetQuaXuLy,@GhiChu,@UserName);
        SET @SuCoID=SCOPE_IDENTITY();
        UPDATE itam.SuCoThietBi SET SoPhieu=CONCAT('SC-',RIGHT(REPLICATE('0',6)+CONVERT(VARCHAR(20),@SuCoID),6)) WHERE SuCoID=@SuCoID;
    END
    ELSE
    BEGIN
        UPDATE itam.SuCoThietBi
        SET NgaySuCo=@NgaySuCo,NguoiBaoID=@NguoiBaoID,NhanVienTiepNhanID=@NhanVienTiepNhanID,
            MoTaSuCo=@MoTaSuCo,HuongXuTriTrangThaiID=@HuongXuTriTrangThaiID,
            KetQuaXuLy=@KetQuaXuLy,GhiChu=@GhiChu,UpdatedDate=SYSDATETIME(),UpdatedBy=@UserName
        WHERE SuCoID=@SuCoID AND TrangThaiPhieu='NEW' AND RowVersion=@RowVersion;
        IF @@ROWCOUNT=0 THROW 51053,N'Phiếu sự cố đã được xác nhận hoặc dữ liệu đã thay đổi.',1;
    END
    SELECT @SuCoID;
END
GO

CREATE OR ALTER PROCEDURE itam.usp_ThanhLy_Save
    @ThanhLyID BIGINT=0,@ThietBiID BIGINT,@NgayDeXuat DATETIME2,@NhanVienDeXuatID BIGINT,
    @LyDoThanhLy NVARCHAR(3000),@GhiChu NVARCHAR(2000)=NULL,
    @RowVersion BINARY(8)=NULL,@UserName NVARCHAR(100)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @ThanhLyID=0
    BEGIN
        INSERT itam.ThanhLyThietBi(ThietBiID,NgayDeXuat,NhanVienDeXuatID,LyDoThanhLy,GhiChu,CreatedBy)
        VALUES(@ThietBiID,@NgayDeXuat,@NhanVienDeXuatID,@LyDoThanhLy,@GhiChu,@UserName);
        SET @ThanhLyID=SCOPE_IDENTITY();
        UPDATE itam.ThanhLyThietBi SET SoPhieu=CONCAT('TL-',RIGHT(REPLICATE('0',6)+CONVERT(VARCHAR(20),@ThanhLyID),6)) WHERE ThanhLyID=@ThanhLyID;
    END
    ELSE
    BEGIN
        UPDATE itam.ThanhLyThietBi
        SET NgayDeXuat=@NgayDeXuat,NhanVienDeXuatID=@NhanVienDeXuatID,
            LyDoThanhLy=@LyDoThanhLy,GhiChu=@GhiChu,UpdatedDate=SYSDATETIME(),UpdatedBy=@UserName
        WHERE ThanhLyID=@ThanhLyID AND TrangThaiPhieu='NEW' AND RowVersion=@RowVersion;
        IF @@ROWCOUNT=0 THROW 51054,N'Phiếu thanh lý đã được xác nhận hoặc dữ liệu đã thay đổi.',1;
    END
    SELECT @ThanhLyID;
END
GO

IF OBJECT_ID(N'itam.TepDinhKem',N'U') IS NULL
BEGIN
    CREATE TABLE itam.TepDinhKem
    (
        TepDinhKemID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        LoaiDoiTuong VARCHAR(30) NOT NULL,
        DoiTuongID BIGINT NOT NULL,
        TenFileGoc NVARCHAR(260) NOT NULL,
        TenFileLuu NVARCHAR(260) NOT NULL,
        DuongDanFtp NVARCHAR(1000) NOT NULL,
        MimeType VARCHAR(150) NULL,
        KichThuocBytes BIGINT NOT NULL CONSTRAINT DF_itam_TepDinhKem_KichThuoc DEFAULT(0),
        IsImage BIT NOT NULL CONSTRAINT DF_itam_TepDinhKem_IsImage DEFAULT(0),
        MoTa NVARCHAR(500) NULL,
        NgayTaiLen DATETIME2(0) NOT NULL CONSTRAINT DF_itam_TepDinhKem_NgayTaiLen DEFAULT(SYSDATETIME()),
        NguoiTaiLen NVARCHAR(100) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_itam_TepDinhKem_IsActive DEFAULT(1),
        NgayXoa DATETIME2(0) NULL,
        NguoiXoa NVARCHAR(100) NULL,
        RowVersion ROWVERSION NOT NULL,
        CONSTRAINT CK_itam_TepDinhKem_Loai CHECK(LoaiDoiTuong IN('BAO_TRI','SU_CO','THANH_LY','CAU_HINH_BAO_TRI'))
    );
END
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE object_id=OBJECT_ID(N'itam.TepDinhKem')
      AND name=N'IX_itam_TepDinhKem_DoiTuong'
)
    CREATE INDEX IX_itam_TepDinhKem_DoiTuong
        ON itam.TepDinhKem(LoaiDoiTuong,DoiTuongID,IsActive,NgayTaiLen DESC);
GO

CREATE OR ALTER PROCEDURE itam.usp_BaoTri_Search
    @Keyword NVARCHAR(200)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Keyword=NULLIF(LTRIM(RTRIM(@Keyword)),N'');
    SELECT b.BaoTriID,b.SoPhieu,b.ThietBiID,b.NgayBaoTri,b.NhanVienBaoTriID,
           b.TinhTrangTruocID,b.TinhTrangSauID,b.NoiDungBaoTri,b.GhiChu,b.NgayBaoTriTiepTheo,
           tb.MaThietBi,tb.TenThietBi,tb.ServiceTag,nv.HoTen AS NhanVienBaoTri,
           ttt.TenTinhTrang AS TinhTrangTruoc,tts.TenTinhTrang AS TinhTrangSau,
           b.TrangThaiPhieu,b.RowVersion
    FROM itam.BaoTriThietBi b
    JOIN itam.ThietBi tb ON tb.ThietBiID=b.ThietBiID
    JOIN itam.NhanVien nv ON nv.NhanVienID=b.NhanVienBaoTriID
    LEFT JOIN itam.TinhTrangThietBi ttt ON ttt.TinhTrangID=b.TinhTrangTruocID
    LEFT JOIN itam.TinhTrangThietBi tts ON tts.TinhTrangID=b.TinhTrangSauID
    WHERE @Keyword IS NULL OR b.SoPhieu LIKE N'%'+@Keyword+N'%' OR tb.MaThietBi LIKE N'%'+@Keyword+N'%' OR tb.ServiceTag LIKE N'%'+@Keyword+N'%'
    ORDER BY b.BaoTriID DESC;
END
GO

CREATE OR ALTER PROCEDURE itam.usp_SuCo_Search
    @Keyword NVARCHAR(200)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Keyword=NULLIF(LTRIM(RTRIM(@Keyword)),N'');
    SELECT s.SuCoID,s.SoPhieu,s.ThietBiID,s.NgaySuCo,s.NguoiBaoID,s.NhanVienTiepNhanID,
           s.MoTaSuCo,s.HuongXuTriTrangThaiID,s.KetQuaXuLy,s.GhiChu,
           tb.MaThietBi,tb.TenThietBi,tb.ServiceTag,
           nb.HoTen AS NguoiBao,ntn.HoTen AS NhanVienTiepNhan,
           tt.TenTrangThai AS HuongXuTri,s.TrangThaiPhieu,s.RowVersion
    FROM itam.SuCoThietBi s
    JOIN itam.ThietBi tb ON tb.ThietBiID=s.ThietBiID
    LEFT JOIN itam.NhanVien nb ON nb.NhanVienID=s.NguoiBaoID
    LEFT JOIN itam.NhanVien ntn ON ntn.NhanVienID=s.NhanVienTiepNhanID
    JOIN itam.TrangThaiThietBi tt ON tt.TrangThaiID=s.HuongXuTriTrangThaiID
    WHERE @Keyword IS NULL OR s.SoPhieu LIKE N'%'+@Keyword+N'%' OR tb.MaThietBi LIKE N'%'+@Keyword+N'%' OR tb.ServiceTag LIKE N'%'+@Keyword+N'%'
    ORDER BY s.SuCoID DESC;
END
GO

CREATE OR ALTER PROCEDURE itam.usp_ThanhLy_Search
    @Keyword NVARCHAR(200)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Keyword=NULLIF(LTRIM(RTRIM(@Keyword)),N'');
    SELECT t.ThanhLyID,t.SoPhieu,t.ThietBiID,t.NgayDeXuat,t.NhanVienDeXuatID,t.LyDoThanhLy,t.GhiChu,
           tb.MaThietBi,tb.TenThietBi,tb.ServiceTag,nv.HoTen AS NhanVienDeXuat,
           t.TrangThaiPhieu,t.RowVersion
    FROM itam.ThanhLyThietBi t
    JOIN itam.ThietBi tb ON tb.ThietBiID=t.ThietBiID
    JOIN itam.NhanVien nv ON nv.NhanVienID=t.NhanVienDeXuatID
    WHERE @Keyword IS NULL OR t.SoPhieu LIKE N'%'+@Keyword+N'%' OR tb.MaThietBi LIKE N'%'+@Keyword+N'%' OR tb.ServiceTag LIKE N'%'+@Keyword+N'%'
    ORDER BY t.ThanhLyID DESC;
END
GO

CREATE OR ALTER PROCEDURE itam.usp_CauHinhBaoTri_Save
    @CauHinhBaoTriID BIGINT=0,
    @ThietBiID BIGINT,
    @ChuKyThang INT,
    @NgayBaoTriGanNhat DATE=NULL,
    @NgayBaoTriKeTiep DATE,
    @NhacTruocNgay INT=7,
    @IsActive BIT=1
AS
BEGIN
    SET NOCOUNT ON;
    IF @CauHinhBaoTriID>0
    BEGIN
        UPDATE itam.CauHinhBaoTri
        SET ChuKyThang=@ChuKyThang,NgayBaoTriGanNhat=@NgayBaoTriGanNhat,
            NgayBaoTriKeTiep=@NgayBaoTriKeTiep,NhacTruocNgay=@NhacTruocNgay,IsActive=@IsActive
        WHERE CauHinhBaoTriID=@CauHinhBaoTriID;
        IF @@ROWCOUNT=0 THROW 51051,N'Không tìm thấy cấu hình bảo trì.',1;
    END
    ELSE
    BEGIN
        SELECT @CauHinhBaoTriID=CauHinhBaoTriID FROM itam.CauHinhBaoTri WHERE ThietBiID=@ThietBiID;
        IF @CauHinhBaoTriID IS NULL
        BEGIN
            INSERT itam.CauHinhBaoTri(ThietBiID,ChuKyThang,NgayBaoTriGanNhat,NgayBaoTriKeTiep,NhacTruocNgay,IsActive)
            VALUES(@ThietBiID,@ChuKyThang,@NgayBaoTriGanNhat,@NgayBaoTriKeTiep,@NhacTruocNgay,@IsActive);
            SET @CauHinhBaoTriID=SCOPE_IDENTITY();
        END
        ELSE
            UPDATE itam.CauHinhBaoTri
            SET ChuKyThang=@ChuKyThang,NgayBaoTriGanNhat=@NgayBaoTriGanNhat,
                NgayBaoTriKeTiep=@NgayBaoTriKeTiep,NhacTruocNgay=@NhacTruocNgay,IsActive=@IsActive
            WHERE CauHinhBaoTriID=@CauHinhBaoTriID;
    END
    SELECT @CauHinhBaoTriID;
END
GO

CREATE OR ALTER PROCEDURE itam.usp_NhacBaoTri_Search
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.CauHinhBaoTriID,tb.ThietBiID,tb.MaThietBi,tb.TenThietBi,tb.ServiceTag,
           c.ChuKyThang,c.NgayBaoTriGanNhat,c.NgayBaoTriKeTiep,c.NhacTruocNgay,c.IsActive,
           DATEDIFF(DAY,CAST(GETDATE() AS DATE),c.NgayBaoTriKeTiep) AS SoNgayConLai,
           CASE WHEN c.IsActive=0 THEN N'Ngừng áp dụng'
                WHEN c.NgayBaoTriKeTiep<CAST(GETDATE() AS DATE) THEN N'Quá hạn'
                WHEN c.NgayBaoTriKeTiep<=DATEADD(DAY,c.NhacTruocNgay,CAST(GETDATE() AS DATE)) THEN N'Sắp đến hạn'
                ELSE N'Chưa đến hạn' END AS TrangThaiNhac
    FROM itam.CauHinhBaoTri c
    JOIN itam.ThietBi tb ON tb.ThietBiID=c.ThietBiID
    ORDER BY c.IsActive DESC,c.NgayBaoTriKeTiep;
END
GO

CREATE OR ALTER PROCEDURE itam.usp_TepDinhKem_Search
    @LoaiDoiTuong VARCHAR(30),
    @DoiTuongID BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TepDinhKemID,LoaiDoiTuong,DoiTuongID,TenFileGoc,TenFileLuu,DuongDanFtp,
           MimeType,KichThuocBytes,IsImage,MoTa,NgayTaiLen,NguoiTaiLen,RowVersion
    FROM itam.TepDinhKem
    WHERE LoaiDoiTuong=@LoaiDoiTuong AND DoiTuongID=@DoiTuongID AND IsActive=1
    ORDER BY NgayTaiLen DESC,TepDinhKemID DESC;
END
GO

CREATE OR ALTER PROCEDURE itam.usp_TepDinhKem_Insert
    @LoaiDoiTuong VARCHAR(30),
    @DoiTuongID BIGINT,
    @TenFileGoc NVARCHAR(260),
    @TenFileLuu NVARCHAR(260),
    @DuongDanFtp NVARCHAR(1000),
    @MimeType VARCHAR(150)=NULL,
    @KichThuocBytes BIGINT=0,
    @IsImage BIT=0,
    @MoTa NVARCHAR(500)=NULL,
    @NguoiTaiLen NVARCHAR(100)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @DoiTuongID<=0 THROW 51060,N'Mã hồ sơ đính kèm không hợp lệ.',1;
    IF @LoaiDoiTuong NOT IN('BAO_TRI','SU_CO','THANH_LY','CAU_HINH_BAO_TRI')
        THROW 51061,N'Loại hồ sơ đính kèm không hợp lệ.',1;
    IF NULLIF(LTRIM(RTRIM(@TenFileGoc)),N'') IS NULL OR NULLIF(LTRIM(RTRIM(@DuongDanFtp)),N'') IS NULL
        THROW 51063,N'Tên file hoặc đường dẫn FTP không hợp lệ.',1;
    IF (@LoaiDoiTuong='BAO_TRI' AND NOT EXISTS(SELECT 1 FROM itam.BaoTriThietBi WHERE BaoTriID=@DoiTuongID))
       OR (@LoaiDoiTuong='SU_CO' AND NOT EXISTS(SELECT 1 FROM itam.SuCoThietBi WHERE SuCoID=@DoiTuongID))
       OR (@LoaiDoiTuong='THANH_LY' AND NOT EXISTS(SELECT 1 FROM itam.ThanhLyThietBi WHERE ThanhLyID=@DoiTuongID))
       OR (@LoaiDoiTuong='CAU_HINH_BAO_TRI' AND NOT EXISTS(SELECT 1 FROM itam.CauHinhBaoTri WHERE CauHinhBaoTriID=@DoiTuongID))
        THROW 51064,N'Hồ sơ cần đính kèm không tồn tại.',1;
    INSERT itam.TepDinhKem(LoaiDoiTuong,DoiTuongID,TenFileGoc,TenFileLuu,DuongDanFtp,
                           MimeType,KichThuocBytes,IsImage,MoTa,NguoiTaiLen)
    VALUES(@LoaiDoiTuong,@DoiTuongID,@TenFileGoc,@TenFileLuu,@DuongDanFtp,
           @MimeType,@KichThuocBytes,@IsImage,@MoTa,@NguoiTaiLen);
    SELECT CONVERT(BIGINT,SCOPE_IDENTITY());
END
GO

CREATE OR ALTER PROCEDURE itam.usp_TepDinhKem_Delete
    @TepDinhKemID BIGINT,
    @RowVersion BINARY(8),
    @UserName NVARCHAR(100)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE itam.TepDinhKem
    SET IsActive=0,NgayXoa=SYSDATETIME(),NguoiXoa=@UserName
    WHERE TepDinhKemID=@TepDinhKemID AND IsActive=1 AND RowVersion=@RowVersion;
    IF @@ROWCOUNT=0 THROW 51062,N'Tệp đã bị thay đổi hoặc đã được xóa.',1;
END
GO

IF OBJECT_ID(N'itam.TepDinhKem',N'U') IS NULL
    THROW 51070,N'Không tạo được bảng itam.TepDinhKem.',1;
IF OBJECT_ID(N'itam.usp_TepDinhKem_Search',N'P') IS NULL
    THROW 51071,N'Thiếu Stored Procedure itam.usp_TepDinhKem_Search.',1;
SELECT N'Nâng cấp IT Asset Management v1.9.0 thành công.' AS KetQua;
GO
