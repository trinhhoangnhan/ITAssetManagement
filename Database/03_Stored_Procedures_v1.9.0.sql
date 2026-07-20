/*
    IT ASSET MANAGEMENT - STORED PROCEDURES
    Version: 1.3.0
    Target: SQL Server 2017+
    Rule: WinForms source must not execute ad-hoc CRUD SQL.
*/
USE ITAssetManagement;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
GO

CREATE OR ALTER PROCEDURE itam.usp_System_Ping
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DB_NAME() AS DatabaseName, CAST(SERVERPROPERTY('ProductVersion') AS NVARCHAR(100)) AS SqlVersion, SYSUTCDATETIME() AS ServerUtcTime;
END;
GO

/* ========================= TÒA NHÀ ========================= */
CREATE OR ALTER PROCEDURE itam.usp_ToaNha_GetAll @IncludeInactive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ToaNhaID, MaToaNha, TenToaNha, GhiChu, IsActive
    FROM itam.ToaNha
    WHERE @IncludeInactive = 1 OR IsActive = 1
    ORDER BY MaToaNha;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_ToaNha_Save
    @ToaNhaID INT = 0, @MaToaNha NVARCHAR(20), @TenToaNha NVARCHAR(255), @GhiChu NVARCHAR(1000) = NULL,
    @IsActive BIT = 1, @UserName NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @MaToaNha = UPPER(LTRIM(RTRIM(@MaToaNha)));
    SET @TenToaNha = LTRIM(RTRIM(@TenToaNha));
    IF NULLIF(@MaToaNha, N'') IS NULL OR NULLIF(@TenToaNha, N'') IS NULL THROW 50001, N'Mã và tên tòa nhà không được để trống.', 1;
    IF EXISTS (SELECT 1 FROM itam.ToaNha WHERE MaToaNha=@MaToaNha AND ToaNhaID<>ISNULL(@ToaNhaID,0)) THROW 50002, N'Mã tòa nhà đã tồn tại.', 1;
    IF ISNULL(@ToaNhaID,0)=0
    BEGIN
        INSERT itam.ToaNha(MaToaNha,TenToaNha,GhiChu,IsActive,NguonDuLieu,CreatedBy) VALUES(@MaToaNha,@TenToaNha,@GhiChu,@IsActive,N'WINFORM',@UserName);
        SET @ToaNhaID=SCOPE_IDENTITY();
    END
    ELSE
        UPDATE itam.ToaNha SET MaToaNha=@MaToaNha,TenToaNha=@TenToaNha,GhiChu=@GhiChu,IsActive=@IsActive,UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName WHERE ToaNhaID=@ToaNhaID;
    SELECT @ToaNhaID;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_ToaNha_Delete @ToaNhaID INT, @UserName NVARCHAR(100)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE itam.ToaNha SET IsActive=0,UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName WHERE ToaNhaID=@ToaNhaID;
END;
GO

/* ========================= ĐƠN VỊ ========================= */
CREATE OR ALTER PROCEDURE itam.usp_DonVi_GetAll @IncludeInactive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DonViID,MaDonVi,TenDonVi,TenVietTat,MaBHYT,TenBHYT,MoTa,IsActive
    FROM itam.DonVi WHERE @IncludeInactive=1 OR IsActive=1 ORDER BY TenDonVi;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_DonVi_Save
    @DonViID INT=0,@MaDonVi NVARCHAR(50),@TenDonVi NVARCHAR(255),@TenVietTat NVARCHAR(100)=NULL,
    @MaBHYT NVARCHAR(50)=NULL,@TenBHYT NVARCHAR(255)=NULL,@MoTa NVARCHAR(1000)=NULL,@IsActive BIT=1,@UserName NVARCHAR(100)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @MaDonVi=UPPER(LTRIM(RTRIM(@MaDonVi))); SET @TenDonVi=LTRIM(RTRIM(@TenDonVi));
    IF NULLIF(@MaDonVi,N'') IS NULL OR NULLIF(@TenDonVi,N'') IS NULL THROW 50003,N'Mã và tên đơn vị không được để trống.',1;
    IF EXISTS(SELECT 1 FROM itam.DonVi WHERE MaDonVi=@MaDonVi AND DonViID<>ISNULL(@DonViID,0)) THROW 50004,N'Mã đơn vị đã tồn tại.',1;
    IF ISNULL(@DonViID,0)=0
    BEGIN
      INSERT itam.DonVi(MaDonVi,TenDonVi,TenVietTat,MaBHYT,TenBHYT,MoTa,IsActive,NguonDuLieu,CreatedBy)
      VALUES(@MaDonVi,@TenDonVi,@TenVietTat,@MaBHYT,@TenBHYT,@MoTa,@IsActive,N'WINFORM',@UserName); SET @DonViID=SCOPE_IDENTITY();
    END
    ELSE UPDATE itam.DonVi SET MaDonVi=@MaDonVi,TenDonVi=@TenDonVi,TenVietTat=@TenVietTat,MaBHYT=@MaBHYT,TenBHYT=@TenBHYT,MoTa=@MoTa,IsActive=@IsActive,UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName WHERE DonViID=@DonViID;
    SELECT @DonViID;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_DonVi_Delete @DonViID INT,@UserName NVARCHAR(100)=NULL
AS BEGIN SET NOCOUNT ON; UPDATE itam.DonVi SET IsActive=0,UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName WHERE DonViID=@DonViID; END;
GO

/* ========================= PHÒNG ========================= */
CREATE OR ALTER PROCEDURE itam.usp_Phong_GetAll @IncludeInactive BIT=0
AS
BEGIN
 SET NOCOUNT ON;
 SELECT p.PhongID,p.MaPhong,p.TenPhong,p.DonViID,dv.TenDonVi,p.ToaNhaID,tn.TenToaNha,p.DiaDiem,p.LoaiPhongNguon,p.GhiChu,p.IsActive
 FROM itam.Phong p LEFT JOIN itam.DonVi dv ON dv.DonViID=p.DonViID LEFT JOIN itam.ToaNha tn ON tn.ToaNhaID=p.ToaNhaID
 WHERE @IncludeInactive=1 OR p.IsActive=1 ORDER BY p.MaPhong;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_Phong_Save
 @PhongID INT=0,@MaPhong NVARCHAR(50),@TenPhong NVARCHAR(255),@DonViID INT=NULL,@ToaNhaID INT=NULL,
 @DiaDiem NVARCHAR(500)=NULL,@LoaiPhongNguon NVARCHAR(200)=NULL,@GhiChu NVARCHAR(1000)=NULL,@IsActive BIT=1,@UserName NVARCHAR(100)=NULL
AS
BEGIN
 SET NOCOUNT ON; SET @MaPhong=UPPER(LTRIM(RTRIM(@MaPhong))); SET @TenPhong=LTRIM(RTRIM(@TenPhong));
 IF NULLIF(@MaPhong,N'') IS NULL OR NULLIF(@TenPhong,N'') IS NULL THROW 50005,N'Mã và tên phòng không được để trống.',1;
 IF EXISTS(SELECT 1 FROM itam.Phong WHERE MaPhong=@MaPhong AND PhongID<>ISNULL(@PhongID,0)) THROW 50006,N'Mã phòng đã tồn tại.',1;
 IF ISNULL(@PhongID,0)=0
 BEGIN INSERT itam.Phong(MaPhong,TenPhong,DonViID,ToaNhaID,DiaDiem,LoaiPhongNguon,GhiChu,IsActive,NguonDuLieu,CreatedBy)
 VALUES(@MaPhong,@TenPhong,@DonViID,@ToaNhaID,@DiaDiem,@LoaiPhongNguon,@GhiChu,@IsActive,N'WINFORM',@UserName); SET @PhongID=SCOPE_IDENTITY(); END
 ELSE UPDATE itam.Phong SET MaPhong=@MaPhong,TenPhong=@TenPhong,DonViID=@DonViID,ToaNhaID=@ToaNhaID,DiaDiem=@DiaDiem,LoaiPhongNguon=@LoaiPhongNguon,GhiChu=@GhiChu,IsActive=@IsActive,UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName WHERE PhongID=@PhongID;
 SELECT @PhongID;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_Phong_Delete @PhongID INT,@UserName NVARCHAR(100)=NULL
AS BEGIN SET NOCOUNT ON; UPDATE itam.Phong SET IsActive=0,UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName WHERE PhongID=@PhongID; END;
GO

/* ========================= NHÂN VIÊN ========================= */
CREATE OR ALTER PROCEDURE itam.usp_NhanVien_GetAll @IncludeInactive BIT=0
AS
BEGIN
 SET NOCOUNT ON;
 SELECT nv.NhanVienID,nv.MaNhanVien,nv.HoTen,nv.NgaySinh,nv.GioiTinh,nv.Email,nv.SoDienThoai,nv.MaChucVu,nv.ChucDanh,nv.IsActive,
        dv.DonViID AS DonViChinhID,dv.TenDonVi AS DonViChinh
 FROM itam.NhanVien nv
 OUTER APPLY(SELECT TOP 1 d.DonViID,d.TenDonVi FROM itam.NhanVienDonVi ndv JOIN itam.DonVi d ON d.DonViID=ndv.DonViID WHERE ndv.NhanVienID=nv.NhanVienID AND ndv.IsPrimary=1 AND ndv.DenNgay IS NULL) dv
 WHERE @IncludeInactive=1 OR nv.IsActive=1 ORDER BY nv.HoTen;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_NhanVien_Save
 @NhanVienID BIGINT=0,@MaNhanVien NVARCHAR(50),@HoTen NVARCHAR(255),@NgaySinh DATE=NULL,@GioiTinh TINYINT=NULL,
 @Email NVARCHAR(255)=NULL,@SoDienThoai NVARCHAR(30)=NULL,@MaChucVu NVARCHAR(50)=NULL,@ChucDanh NVARCHAR(255)=NULL,@IsActive BIT=1,@UserName NVARCHAR(100)=NULL
AS
BEGIN
 SET NOCOUNT ON; SET @MaNhanVien=UPPER(LTRIM(RTRIM(@MaNhanVien))); SET @HoTen=LTRIM(RTRIM(@HoTen));
 IF NULLIF(@MaNhanVien,N'') IS NULL OR NULLIF(@HoTen,N'') IS NULL THROW 50007,N'Mã nhân viên và họ tên không được để trống.',1;
 IF EXISTS(SELECT 1 FROM itam.NhanVien WHERE MaNhanVien=@MaNhanVien AND NhanVienID<>ISNULL(@NhanVienID,0)) THROW 50008,N'Mã nhân viên đã tồn tại.',1;
 IF ISNULL(@NhanVienID,0)=0
 BEGIN INSERT itam.NhanVien(MaNhanVien,HoTen,NgaySinh,GioiTinh,Email,SoDienThoai,MaChucVu,ChucDanh,IsActive,NguonDuLieu,CreatedBy)
 VALUES(@MaNhanVien,@HoTen,@NgaySinh,@GioiTinh,@Email,@SoDienThoai,@MaChucVu,@ChucDanh,@IsActive,N'WINFORM',@UserName); SET @NhanVienID=SCOPE_IDENTITY(); END
 ELSE UPDATE itam.NhanVien SET MaNhanVien=@MaNhanVien,HoTen=@HoTen,NgaySinh=@NgaySinh,GioiTinh=@GioiTinh,Email=@Email,SoDienThoai=@SoDienThoai,MaChucVu=@MaChucVu,ChucDanh=@ChucDanh,IsActive=@IsActive,UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName WHERE NhanVienID=@NhanVienID;
 SELECT @NhanVienID;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_NhanVien_Delete @NhanVienID BIGINT,@UserName NVARCHAR(100)=NULL
AS BEGIN SET NOCOUNT ON; UPDATE itam.NhanVien SET IsActive=0,UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName WHERE NhanVienID=@NhanVienID; END;
GO

/* ========================= CHỦNG LOẠI ========================= */
CREATE OR ALTER PROCEDURE itam.usp_ChungLoai_GetAll @IncludeInactive BIT=0
AS BEGIN SET NOCOUNT ON; SELECT ChungLoaiID,MaChungLoai,TenChungLoai,TienToMaTaiSan,LaMayTinh,LaThietBiHienThi,CoKetNoiMang,IsActive,ThuTu FROM itam.ChungLoaiThietBi WHERE @IncludeInactive=1 OR IsActive=1 ORDER BY ThuTu,TenChungLoai; END;
GO
CREATE OR ALTER PROCEDURE itam.usp_ChungLoai_Save
 @ChungLoaiID INT=0,@MaChungLoai VARCHAR(30),@TenChungLoai NVARCHAR(150),@TienToMaTaiSan VARCHAR(20)=NULL,
 @LaMayTinh BIT=0,@LaThietBiHienThi BIT=0,@CoKetNoiMang BIT=0,@IsActive BIT=1,@ThuTu INT=0
AS
BEGIN
 SET NOCOUNT ON; SET @MaChungLoai=UPPER(LTRIM(RTRIM(@MaChungLoai))); SET @TenChungLoai=LTRIM(RTRIM(@TenChungLoai));
 IF EXISTS(SELECT 1 FROM itam.ChungLoaiThietBi WHERE MaChungLoai=@MaChungLoai AND ChungLoaiID<>ISNULL(@ChungLoaiID,0)) THROW 50009,N'Mã chủng loại đã tồn tại.',1;
 IF ISNULL(@ChungLoaiID,0)=0 BEGIN INSERT itam.ChungLoaiThietBi(MaChungLoai,TenChungLoai,TienToMaTaiSan,LaMayTinh,LaThietBiHienThi,CoKetNoiMang,IsActive,ThuTu) VALUES(@MaChungLoai,@TenChungLoai,@TienToMaTaiSan,@LaMayTinh,@LaThietBiHienThi,@CoKetNoiMang,@IsActive,@ThuTu); SET @ChungLoaiID=SCOPE_IDENTITY(); END
 ELSE UPDATE itam.ChungLoaiThietBi SET MaChungLoai=@MaChungLoai,TenChungLoai=@TenChungLoai,TienToMaTaiSan=@TienToMaTaiSan,LaMayTinh=@LaMayTinh,LaThietBiHienThi=@LaThietBiHienThi,CoKetNoiMang=@CoKetNoiMang,IsActive=@IsActive,ThuTu=@ThuTu WHERE ChungLoaiID=@ChungLoaiID;
 SELECT @ChungLoaiID;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_ChungLoai_Delete @ChungLoaiID INT AS BEGIN SET NOCOUNT ON; UPDATE itam.ChungLoaiThietBi SET IsActive=0 WHERE ChungLoaiID=@ChungLoaiID; END;
GO

/* ========================= HÃNG ========================= */
CREATE OR ALTER PROCEDURE itam.usp_HangSanXuat_GetAll @IncludeInactive BIT=0
AS BEGIN SET NOCOUNT ON; SELECT HangSanXuatID,MaHang,TenHang,IsActive FROM itam.HangSanXuat WHERE @IncludeInactive=1 OR IsActive=1 ORDER BY TenHang; END;
GO
CREATE OR ALTER PROCEDURE itam.usp_HangSanXuat_Save @HangSanXuatID INT=0,@MaHang VARCHAR(30)=NULL,@TenHang NVARCHAR(150),@IsActive BIT=1
AS
BEGIN
 SET NOCOUNT ON; SET @TenHang=LTRIM(RTRIM(@TenHang));
 IF EXISTS(SELECT 1 FROM itam.HangSanXuat WHERE TenHang=@TenHang AND HangSanXuatID<>ISNULL(@HangSanXuatID,0)) THROW 50010,N'Tên hãng đã tồn tại.',1;
 IF ISNULL(@HangSanXuatID,0)=0 BEGIN INSERT itam.HangSanXuat(MaHang,TenHang,IsActive) VALUES(@MaHang,@TenHang,@IsActive); SET @HangSanXuatID=SCOPE_IDENTITY(); END
 ELSE UPDATE itam.HangSanXuat SET MaHang=@MaHang,TenHang=@TenHang,IsActive=@IsActive WHERE HangSanXuatID=@HangSanXuatID;
 SELECT @HangSanXuatID;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_HangSanXuat_Delete @HangSanXuatID INT AS BEGIN SET NOCOUNT ON; UPDATE itam.HangSanXuat SET IsActive=0 WHERE HangSanXuatID=@HangSanXuatID; END;
GO

/* ========================= MODEL ========================= */
CREATE OR ALTER PROCEDURE itam.usp_Model_GetAll @IncludeInactive BIT=0
AS
BEGIN
 SET NOCOUNT ON;
 SELECT m.ModelID,m.ChungLoaiID,cl.TenChungLoai,m.HangSanXuatID,h.TenHang,m.MaModel,m.TenModel,m.MoTa,m.BaoHanhMacDinhThang,m.ThongSoJson,m.IsActive
 FROM itam.ModelThietBi m JOIN itam.ChungLoaiThietBi cl ON cl.ChungLoaiID=m.ChungLoaiID LEFT JOIN itam.HangSanXuat h ON h.HangSanXuatID=m.HangSanXuatID
 WHERE @IncludeInactive=1 OR m.IsActive=1 ORDER BY cl.ThuTu,h.TenHang,m.TenModel;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_Model_Save
 @ModelID BIGINT=0,@ChungLoaiID INT,@HangSanXuatID INT=NULL,@MaModel NVARCHAR(150)=NULL,@TenModel NVARCHAR(255),
 @MoTa NVARCHAR(2000)=NULL,@BaoHanhMacDinhThang SMALLINT=NULL,@ThongSoJson NVARCHAR(MAX)=NULL,@IsActive BIT=1
AS
BEGIN
 SET NOCOUNT ON; SET @TenModel=LTRIM(RTRIM(@TenModel));
 IF @ThongSoJson IS NOT NULL AND ISJSON(@ThongSoJson)<>1 THROW 50011,N'Thông số JSON không hợp lệ.',1;
 IF EXISTS(SELECT 1 FROM itam.ModelThietBi WHERE ChungLoaiID=@ChungLoaiID AND ISNULL(HangSanXuatID,0)=ISNULL(@HangSanXuatID,0) AND TenModel=@TenModel AND ModelID<>ISNULL(@ModelID,0)) THROW 50012,N'Model đã tồn tại trong cùng chủng loại và hãng.',1;
 IF ISNULL(@ModelID,0)=0 BEGIN INSERT itam.ModelThietBi(ChungLoaiID,HangSanXuatID,MaModel,TenModel,MoTa,BaoHanhMacDinhThang,ThongSoJson,IsActive) VALUES(@ChungLoaiID,@HangSanXuatID,@MaModel,@TenModel,@MoTa,@BaoHanhMacDinhThang,@ThongSoJson,@IsActive); SET @ModelID=SCOPE_IDENTITY(); END
 ELSE UPDATE itam.ModelThietBi SET ChungLoaiID=@ChungLoaiID,HangSanXuatID=@HangSanXuatID,MaModel=@MaModel,TenModel=@TenModel,MoTa=@MoTa,BaoHanhMacDinhThang=@BaoHanhMacDinhThang,ThongSoJson=@ThongSoJson,IsActive=@IsActive,UpdatedDate=SYSUTCDATETIME() WHERE ModelID=@ModelID;
 SELECT @ModelID;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_Model_Delete @ModelID BIGINT AS BEGIN SET NOCOUNT ON; UPDATE itam.ModelThietBi SET IsActive=0,UpdatedDate=SYSUTCDATETIME() WHERE ModelID=@ModelID; END;
GO

/* ========================= TRẠNG THÁI/TÌNH TRẠNG/HẠNG MỤC ========================= */
CREATE OR ALTER PROCEDURE itam.usp_TrangThai_GetAll
AS BEGIN SET NOCOUNT ON; SELECT TrangThaiID,MaTrangThai,TenTrangThai,IsTerminal,ThuTu,IsActive FROM itam.TrangThaiThietBi WHERE IsActive=1 ORDER BY ThuTu; END;
GO
CREATE OR ALTER PROCEDURE itam.usp_TinhTrang_GetAll
AS BEGIN SET NOCOUNT ON; SELECT TinhTrangID,MaTinhTrang,TenTinhTrang,ThuTu,IsActive FROM itam.TinhTrangThietBi WHERE IsActive=1 ORDER BY ThuTu; END;
GO
CREATE OR ALTER PROCEDURE itam.usp_HangMucCauHinh_GetAll @ChungLoaiID INT=NULL
AS BEGIN SET NOCOUNT ON; SELECT HangMucID,MaHangMuc,TenHangMuc,LoaiHangMuc,ChungLoaiID,IsActive,ThuTu FROM itam.HangMucCauHinh WHERE IsActive=1 AND (@ChungLoaiID IS NULL OR ChungLoaiID IS NULL OR ChungLoaiID=@ChungLoaiID) ORDER BY ThuTu; END;
GO

/* ========================= THIẾT BỊ ========================= */
CREATE OR ALTER PROCEDURE itam.usp_ThietBi_Search
 @Keyword NVARCHAR(200)=NULL,@ChungLoaiID INT=NULL,@TrangThaiID SMALLINT=NULL,@IncludeInactive BIT=0
AS
BEGIN
 SET NOCOUNT ON; SET @Keyword=NULLIF(LTRIM(RTRIM(@Keyword)),N'');
 SELECT tb.ThietBiID,tb.MaThietBi,tb.TenThietBi,cl.TenChungLoai,h.TenHang,m.TenModel,tb.ServiceTag,
        tt.TenTrangThai,tg.TenTinhTrang,nv.HoTen AS NguoiSuDungHienTai,dv.TenDonVi,p.TenPhong,tb.ViTriHienTaiText,
        tb.NgayMua,tb.NgayHetBaoHanh,tb.IsActive,tb.RowVersion
 FROM itam.ThietBi tb JOIN itam.ChungLoaiThietBi cl ON cl.ChungLoaiID=tb.ChungLoaiID
 JOIN itam.TrangThaiThietBi tt ON tt.TrangThaiID=tb.TrangThaiID
 LEFT JOIN itam.TinhTrangThietBi tg ON tg.TinhTrangID=tb.TinhTrangID LEFT JOIN itam.HangSanXuat h ON h.HangSanXuatID=tb.HangSanXuatID
 LEFT JOIN itam.ModelThietBi m ON m.ModelID=tb.ModelID LEFT JOIN itam.NhanVien nv ON nv.NhanVienID=tb.NhanVienHienTaiID
 LEFT JOIN itam.DonVi dv ON dv.DonViID=tb.DonViHienTaiID LEFT JOIN itam.Phong p ON p.PhongID=tb.PhongHienTaiID
 WHERE (@IncludeInactive=1 OR tb.IsActive=1) AND (@ChungLoaiID IS NULL OR tb.ChungLoaiID=@ChungLoaiID) AND (@TrangThaiID IS NULL OR tb.TrangThaiID=@TrangThaiID)
 AND (@Keyword IS NULL OR tb.MaThietBi LIKE N'%'+@Keyword+N'%' OR tb.TenThietBi LIKE N'%'+@Keyword+N'%' OR tb.ServiceTag LIKE N'%'+@Keyword+N'%' OR nv.HoTen LIKE N'%'+@Keyword+N'%')
 ORDER BY cl.ThuTu,tb.MaThietBi;
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_ThietBi_GetById @ThietBiID BIGINT
AS
BEGIN
 SET NOCOUNT ON;
 SELECT * FROM itam.ThietBi WHERE ThietBiID=@ThietBiID;
 SELECT * FROM itam.ChiTietMayTinh WHERE ThietBiID=@ThietBiID;
 SELECT * FROM itam.ChiTietManHinh WHERE ThietBiID=@ThietBiID;
 SELECT CardMangID,LoaiCard,MacAddress,IPAddress,IsDHCP,IsPrimary,GhiChu FROM itam.CardMang WHERE ThietBiID=@ThietBiID ORDER BY IsPrimary DESC,CardMangID;
 SELECT hm.HangMucID,hm.MaHangMuc,hm.TenHangMuc,hm.LoaiHangMuc,COALESCE(x.TrangThai,'PENDING') AS TrangThai,x.PhienBan,x.NgayHoanThanh,x.NguoiThucHienID,x.GhiChu
 FROM itam.ThietBi tb JOIN itam.HangMucCauHinh hm ON hm.IsActive=1 AND (hm.ChungLoaiID IS NULL OR hm.ChungLoaiID=tb.ChungLoaiID)
 LEFT JOIN itam.ThietBiHangMucCauHinh x ON x.ThietBiID=tb.ThietBiID AND x.HangMucID=hm.HangMucID
 WHERE tb.ThietBiID=@ThietBiID ORDER BY hm.ThuTu;
 SELECT MaThuocTinh,TenThuocTinh,GiaTriChuoi,GiaTriSo,GiaTriNgay,GiaTriBit,DonViTinh,ThuTu FROM itam.ThuocTinhThietBi WHERE ThietBiID=@ThietBiID ORDER BY ThuTu,MaThuocTinh;
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_ThietBi_Save
 @ThietBiID BIGINT=0,@MaThietBi NVARCHAR(50),@TenThietBi NVARCHAR(255)=NULL,@ChungLoaiID INT,@HangSanXuatID INT=NULL,@ModelID BIGINT=NULL,
 @ServiceTag NVARCHAR(320)=NULL,@MoTaCauHinh NVARCHAR(2000)=NULL,@NgayNhapKho DATE=NULL,@NgayMua DATE=NULL,
 @BaoHanhThang SMALLINT=NULL,@NgayHetBaoHanh DATE=NULL,@TrangThaiID SMALLINT,@TinhTrangID SMALLINT=NULL,@NhanVienHienTaiID BIGINT=NULL,
 @DonViHienTaiID INT=NULL,@PhongHienTaiID INT=NULL,@ViTriHienTaiText NVARCHAR(500)=NULL,@NgayBanGiaoHienTai DATE=NULL,
 @GhiChu NVARCHAR(2000)=NULL,@IsActive BIT=1,@RowVersion BINARY(8)=NULL,@UserName NVARCHAR(100)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SET @MaThietBi=UPPER(LTRIM(RTRIM(@MaThietBi))); SET @ServiceTag=NULLIF(LTRIM(RTRIM(@ServiceTag)),N'');
 IF EXISTS(SELECT 1 FROM itam.ThietBi WHERE MaThietBi=@MaThietBi AND ThietBiID<>ISNULL(@ThietBiID,0)) THROW 50020,N'Mã thiết bị đã tồn tại.',1;
 IF @ServiceTag IS NOT NULL AND EXISTS(SELECT 1 FROM itam.ThietBi WHERE ServiceTag=@ServiceTag AND ThietBiID<>ISNULL(@ThietBiID,0)) THROW 50022,N'Serial / Service tag đã tồn tại.',1;
 IF @ModelID IS NOT NULL AND NOT EXISTS(SELECT 1 FROM itam.ModelThietBi WHERE ModelID=@ModelID AND ChungLoaiID=@ChungLoaiID) THROW 50023,N'Model không thuộc chủng loại đã chọn.',1;
 IF @PhongHienTaiID IS NOT NULL
 BEGIN
   IF @DonViHienTaiID IS NULL SELECT @DonViHienTaiID=DonViID FROM itam.Phong WHERE PhongID=@PhongHienTaiID;
 END
 IF ISNULL(@ThietBiID,0)=0
 BEGIN
   INSERT itam.ThietBi(MaThietBi,TenThietBi,ChungLoaiID,HangSanXuatID,ModelID,ServiceTag,MoTaCauHinh,NgayNhapKho,NgayMua,BaoHanhThang,NgayHetBaoHanh,TrangThaiID,TinhTrangID,NhanVienHienTaiID,DonViHienTaiID,PhongHienTaiID,ViTriHienTaiText,NgayBanGiaoHienTai,GhiChu,IsActive,NguonSheet,CreatedBy)
   VALUES(@MaThietBi,@TenThietBi,@ChungLoaiID,@HangSanXuatID,@ModelID,@ServiceTag,@MoTaCauHinh,@NgayNhapKho,@NgayMua,@BaoHanhThang,@NgayHetBaoHanh,@TrangThaiID,@TinhTrangID,@NhanVienHienTaiID,@DonViHienTaiID,@PhongHienTaiID,@ViTriHienTaiText,@NgayBanGiaoHienTai,@GhiChu,@IsActive,N'WINFORM',@UserName);
   SET @ThietBiID=SCOPE_IDENTITY();
 END
 ELSE
 BEGIN
   IF @RowVersion IS NULL THROW 50024,N'Thiếu RowVersion để kiểm soát cập nhật đồng thời.',1;
   UPDATE itam.ThietBi SET MaThietBi=@MaThietBi,TenThietBi=@TenThietBi,ChungLoaiID=@ChungLoaiID,HangSanXuatID=@HangSanXuatID,ModelID=@ModelID,ServiceTag=@ServiceTag,MoTaCauHinh=@MoTaCauHinh,NgayNhapKho=@NgayNhapKho,NgayMua=@NgayMua,BaoHanhThang=@BaoHanhThang,NgayHetBaoHanh=@NgayHetBaoHanh,TrangThaiID=@TrangThaiID,TinhTrangID=@TinhTrangID,NhanVienHienTaiID=@NhanVienHienTaiID,DonViHienTaiID=@DonViHienTaiID,PhongHienTaiID=@PhongHienTaiID,ViTriHienTaiText=@ViTriHienTaiText,NgayBanGiaoHienTai=@NgayBanGiaoHienTai,GhiChu=@GhiChu,IsActive=@IsActive,UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName
   WHERE ThietBiID=@ThietBiID AND RowVersion=@RowVersion;
   IF @@ROWCOUNT=0 THROW 50025,N'Dữ liệu thiết bị đã được người khác thay đổi. Vui lòng tải lại trước khi lưu.',1;
 END
 SELECT ThietBiID,RowVersion FROM itam.ThietBi WHERE ThietBiID=@ThietBiID;
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_ThietBi_Delete @ThietBiID BIGINT,@RowVersion BINARY(8),@UserName NVARCHAR(100)=NULL
AS
BEGIN SET NOCOUNT ON;
 UPDATE itam.ThietBi SET IsActive=0,UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName WHERE ThietBiID=@ThietBiID AND RowVersion=@RowVersion;
 IF @@ROWCOUNT=0 THROW 50026,N'Dữ liệu đã thay đổi hoặc thiết bị không tồn tại.',1;
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_ChiTietMayTinh_Save
 @ThietBiID BIGINT,@TenMayTinh NVARCHAR(100)=NULL,@CPUText NVARCHAR(500)=NULL,@RAM_GB DECIMAL(10,2)=NULL,@RAMText NVARCHAR(100)=NULL,
 @Storage_GB DECIMAL(12,2)=NULL,@StorageText NVARCHAR(200)=NULL,@OSName NVARCHAR(200)=NULL,@OSVersion NVARCHAR(200)=NULL,
 @DomainName NVARCHAR(150)=NULL,@IsDomainJoined BIT=NULL,@CheDoCapIP VARCHAR(20)=NULL,@GhiChu NVARCHAR(1000)=NULL
AS
BEGIN SET NOCOUNT ON;
 IF @TenMayTinh IS NULL AND @CPUText IS NULL AND @RAM_GB IS NULL AND @RAMText IS NULL AND @Storage_GB IS NULL AND @StorageText IS NULL AND @OSName IS NULL AND @OSVersion IS NULL AND @DomainName IS NULL AND @IsDomainJoined IS NULL AND @CheDoCapIP IS NULL AND @GhiChu IS NULL
 BEGIN DELETE itam.ChiTietMayTinh WHERE ThietBiID=@ThietBiID; RETURN; END
 MERGE itam.ChiTietMayTinh AS t USING(SELECT @ThietBiID AS ThietBiID) s ON t.ThietBiID=s.ThietBiID
 WHEN MATCHED THEN UPDATE SET TenMayTinh=@TenMayTinh,CPUText=@CPUText,RAM_GB=@RAM_GB,RAMText=@RAMText,Storage_GB=@Storage_GB,StorageText=@StorageText,OSName=@OSName,OSVersion=@OSVersion,DomainName=@DomainName,IsDomainJoined=@IsDomainJoined,CheDoCapIP=@CheDoCapIP,GhiChu=@GhiChu
 WHEN NOT MATCHED THEN INSERT(ThietBiID,TenMayTinh,CPUText,RAM_GB,RAMText,Storage_GB,StorageText,OSName,OSVersion,DomainName,IsDomainJoined,CheDoCapIP,GhiChu) VALUES(@ThietBiID,@TenMayTinh,@CPUText,@RAM_GB,@RAMText,@Storage_GB,@StorageText,@OSName,@OSVersion,@DomainName,@IsDomainJoined,@CheDoCapIP,@GhiChu);
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_ChiTietManHinh_Save @ThietBiID BIGINT,@KichThuocInch DECIMAL(8,2)=NULL,@DoPhanGiai NVARCHAR(100)=NULL,@CongKetNoi NVARCHAR(255)=NULL,@GhiChu NVARCHAR(1000)=NULL
AS
BEGIN SET NOCOUNT ON;
 IF @KichThuocInch IS NULL AND @DoPhanGiai IS NULL AND @CongKetNoi IS NULL AND @GhiChu IS NULL BEGIN DELETE itam.ChiTietManHinh WHERE ThietBiID=@ThietBiID; RETURN; END
 MERGE itam.ChiTietManHinh t USING(SELECT @ThietBiID AS ThietBiID)s ON t.ThietBiID=s.ThietBiID
 WHEN MATCHED THEN UPDATE SET KichThuocInch=@KichThuocInch,DoPhanGiai=@DoPhanGiai,CongKetNoi=@CongKetNoi,GhiChu=@GhiChu
 WHEN NOT MATCHED THEN INSERT(ThietBiID,KichThuocInch,DoPhanGiai,CongKetNoi,GhiChu) VALUES(@ThietBiID,@KichThuocInch,@DoPhanGiai,@CongKetNoi,@GhiChu);
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_CardMang_SaveBatch @ThietBiID BIGINT,@CardsXml XML
AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @T TABLE(LoaiCard VARCHAR(20),MacAddress VARCHAR(30),IPAddress VARCHAR(50),IsDHCP BIT,IsPrimary BIT,GhiChu NVARCHAR(500));
 INSERT @T SELECT NULLIF(X.N.value('@LoaiCard','VARCHAR(20)'),''),NULLIF(X.N.value('@MacAddress','VARCHAR(30)'),''),NULLIF(X.N.value('@IPAddress','VARCHAR(50)'),''),
 CASE WHEN X.N.exist('@IsDHCP')=1 THEN X.N.value('@IsDHCP','BIT') END,ISNULL(X.N.value('@IsPrimary','BIT'),0),NULLIF(X.N.value('@GhiChu','NVARCHAR(500)'),N'') FROM @CardsXml.nodes('/Cards/Card') X(N);
 IF EXISTS(SELECT 1 FROM @T WHERE LoaiCard NOT IN('LAN','WIFI','OTHER')) THROW 50027,N'Loại card mạng không hợp lệ.',1;
 DELETE itam.CardMang WHERE ThietBiID=@ThietBiID;
 INSERT itam.CardMang(ThietBiID,LoaiCard,MacAddress,IPAddress,IsDHCP,IsPrimary,GhiChu) SELECT @ThietBiID,LoaiCard,MacAddress,IPAddress,IsDHCP,IsPrimary,GhiChu FROM @T WHERE LoaiCard IS NOT NULL;
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_ThietBiHangMuc_SaveBatch @ThietBiID BIGINT,@ItemsXml XML
AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @T TABLE(HangMucID INT PRIMARY KEY,TrangThai VARCHAR(20),PhienBan NVARCHAR(100),NgayHoanThanh DATE,NguoiThucHienID BIGINT,GhiChu NVARCHAR(1000));
 INSERT @T SELECT X.N.value('@HangMucID','INT'),COALESCE(NULLIF(X.N.value('@TrangThai','VARCHAR(20)'),''),'PENDING'),NULLIF(X.N.value('@PhienBan','NVARCHAR(100)'),N''),
 TRY_CONVERT(DATE,NULLIF(X.N.value('@NgayHoanThanh','VARCHAR(10)'),''),23),TRY_CONVERT(BIGINT,NULLIF(X.N.value('@NguoiThucHienID','VARCHAR(30)'),'')),NULLIF(X.N.value('@GhiChu','NVARCHAR(1000)'),N'') FROM @ItemsXml.nodes('/Items/Item') X(N);
 IF EXISTS(SELECT 1 FROM @T WHERE TrangThai NOT IN('PENDING','COMPLETED','NOT_REQUIRED','FAILED')) THROW 50028,N'Trạng thái checklist không hợp lệ.',1;
 MERGE itam.ThietBiHangMucCauHinh t USING @T s ON t.ThietBiID=@ThietBiID AND t.HangMucID=s.HangMucID
 WHEN MATCHED THEN UPDATE SET TrangThai=s.TrangThai,PhienBan=s.PhienBan,NgayHoanThanh=s.NgayHoanThanh,NguoiThucHienID=s.NguoiThucHienID,GhiChu=s.GhiChu,UpdatedDate=SYSUTCDATETIME()
 WHEN NOT MATCHED THEN INSERT(ThietBiID,HangMucID,TrangThai,PhienBan,NgayHoanThanh,NguoiThucHienID,GhiChu) VALUES(@ThietBiID,s.HangMucID,s.TrangThai,s.PhienBan,s.NgayHoanThanh,s.NguoiThucHienID,s.GhiChu)
 WHEN NOT MATCHED BY SOURCE AND t.ThietBiID=@ThietBiID THEN DELETE;
END;
GO

/* ========================= DANH MỤC BỔ SUNG ========================= */
CREATE OR ALTER PROCEDURE itam.usp_TrangThai_GetAllFull @IncludeInactive BIT=0
AS BEGIN SET NOCOUNT ON; SELECT TrangThaiID,MaTrangThai,TenTrangThai,IsTerminal,ThuTu,IsActive FROM itam.TrangThaiThietBi WHERE @IncludeInactive=1 OR IsActive=1 ORDER BY ThuTu; END;
GO
CREATE OR ALTER PROCEDURE itam.usp_TrangThai_Save @TrangThaiID SMALLINT=0,@MaTrangThai VARCHAR(30),@TenTrangThai NVARCHAR(150),@IsTerminal BIT=0,@ThuTu INT=0,@IsActive BIT=1
AS BEGIN SET NOCOUNT ON; SET @MaTrangThai=UPPER(LTRIM(RTRIM(@MaTrangThai))); IF EXISTS(SELECT 1 FROM itam.TrangThaiThietBi WHERE MaTrangThai=@MaTrangThai AND TrangThaiID<>ISNULL(@TrangThaiID,0)) THROW 50040,N'Mã trạng thái đã tồn tại.',1; IF ISNULL(@TrangThaiID,0)=0 BEGIN INSERT itam.TrangThaiThietBi(MaTrangThai,TenTrangThai,IsTerminal,ThuTu,IsActive)VALUES(@MaTrangThai,@TenTrangThai,@IsTerminal,@ThuTu,@IsActive);SET @TrangThaiID=SCOPE_IDENTITY();END ELSE UPDATE itam.TrangThaiThietBi SET MaTrangThai=@MaTrangThai,TenTrangThai=@TenTrangThai,IsTerminal=@IsTerminal,ThuTu=@ThuTu,IsActive=@IsActive WHERE TrangThaiID=@TrangThaiID;SELECT @TrangThaiID; END;
GO
CREATE OR ALTER PROCEDURE itam.usp_TrangThai_Delete @TrangThaiID SMALLINT AS BEGIN SET NOCOUNT ON;UPDATE itam.TrangThaiThietBi SET IsActive=0 WHERE TrangThaiID=@TrangThaiID;END;
GO
CREATE OR ALTER PROCEDURE itam.usp_TinhTrang_GetAllFull @IncludeInactive BIT=0
AS BEGIN SET NOCOUNT ON; SELECT TinhTrangID,MaTinhTrang,TenTinhTrang,ThuTu,IsActive FROM itam.TinhTrangThietBi WHERE @IncludeInactive=1 OR IsActive=1 ORDER BY ThuTu; END;
GO
CREATE OR ALTER PROCEDURE itam.usp_TinhTrang_Save @TinhTrangID SMALLINT=0,@MaTinhTrang VARCHAR(30),@TenTinhTrang NVARCHAR(150),@ThuTu INT=0,@IsActive BIT=1
AS BEGIN SET NOCOUNT ON;SET @MaTinhTrang=UPPER(LTRIM(RTRIM(@MaTinhTrang)));IF EXISTS(SELECT 1 FROM itam.TinhTrangThietBi WHERE MaTinhTrang=@MaTinhTrang AND TinhTrangID<>ISNULL(@TinhTrangID,0))THROW 50041,N'Mã tình trạng đã tồn tại.',1;IF ISNULL(@TinhTrangID,0)=0 BEGIN INSERT itam.TinhTrangThietBi(MaTinhTrang,TenTinhTrang,ThuTu,IsActive)VALUES(@MaTinhTrang,@TenTinhTrang,@ThuTu,@IsActive);SET @TinhTrangID=SCOPE_IDENTITY();END ELSE UPDATE itam.TinhTrangThietBi SET MaTinhTrang=@MaTinhTrang,TenTinhTrang=@TenTinhTrang,ThuTu=@ThuTu,IsActive=@IsActive WHERE TinhTrangID=@TinhTrangID;SELECT @TinhTrangID;END;
GO
CREATE OR ALTER PROCEDURE itam.usp_TinhTrang_Delete @TinhTrangID SMALLINT AS BEGIN SET NOCOUNT ON;UPDATE itam.TinhTrangThietBi SET IsActive=0 WHERE TinhTrangID=@TinhTrangID;END;
GO
CREATE OR ALTER PROCEDURE itam.usp_HangMucCauHinh_GetAllFull @IncludeInactive BIT=0
AS BEGIN SET NOCOUNT ON;SELECT h.HangMucID,h.MaHangMuc,h.TenHangMuc,h.LoaiHangMuc,h.ChungLoaiID,c.TenChungLoai,h.IsActive,h.ThuTu FROM itam.HangMucCauHinh h LEFT JOIN itam.ChungLoaiThietBi c ON c.ChungLoaiID=h.ChungLoaiID WHERE @IncludeInactive=1 OR h.IsActive=1 ORDER BY h.ThuTu;END;
GO
CREATE OR ALTER PROCEDURE itam.usp_HangMucCauHinh_Save @HangMucID INT=0,@MaHangMuc VARCHAR(50),@TenHangMuc NVARCHAR(200),@LoaiHangMuc VARCHAR(20),@ChungLoaiID INT=NULL,@IsActive BIT=1,@ThuTu INT=0
AS BEGIN SET NOCOUNT ON;SET @MaHangMuc=UPPER(LTRIM(RTRIM(@MaHangMuc)));SET @LoaiHangMuc=UPPER(LTRIM(RTRIM(@LoaiHangMuc)));IF @LoaiHangMuc NOT IN('SOFTWARE','CONFIG','CHECKLIST')THROW 50042,N'Loại hạng mục không hợp lệ.',1;IF EXISTS(SELECT 1 FROM itam.HangMucCauHinh WHERE MaHangMuc=@MaHangMuc AND HangMucID<>ISNULL(@HangMucID,0))THROW 50043,N'Mã hạng mục đã tồn tại.',1;IF ISNULL(@HangMucID,0)=0 BEGIN INSERT itam.HangMucCauHinh(MaHangMuc,TenHangMuc,LoaiHangMuc,ChungLoaiID,IsActive,ThuTu)VALUES(@MaHangMuc,@TenHangMuc,@LoaiHangMuc,@ChungLoaiID,@IsActive,@ThuTu);SET @HangMucID=SCOPE_IDENTITY();END ELSE UPDATE itam.HangMucCauHinh SET MaHangMuc=@MaHangMuc,TenHangMuc=@TenHangMuc,LoaiHangMuc=@LoaiHangMuc,ChungLoaiID=@ChungLoaiID,IsActive=@IsActive,ThuTu=@ThuTu WHERE HangMucID=@HangMucID;SELECT @HangMucID;END;
GO
CREATE OR ALTER PROCEDURE itam.usp_HangMucCauHinh_Delete @HangMucID INT AS BEGIN SET NOCOUNT ON;UPDATE itam.HangMucCauHinh SET IsActive=0 WHERE HangMucID=@HangMucID;END;
GO

/* ========================= QUAN HỆ DANH MỤC ========================= */
CREATE OR ALTER PROCEDURE itam.usp_DonViToaNha_GetAll
AS BEGIN SET NOCOUNT ON;SELECT x.DonViID,d.MaDonVi,d.TenDonVi,x.ToaNhaID,t.MaToaNha,t.TenToaNha,x.IsPrimary FROM itam.DonViToaNha x JOIN itam.DonVi d ON d.DonViID=x.DonViID JOIN itam.ToaNha t ON t.ToaNhaID=x.ToaNhaID ORDER BY d.TenDonVi,t.MaToaNha;END;
GO
CREATE OR ALTER PROCEDURE itam.usp_DonViToaNha_Save @DonViID INT,@ToaNhaID INT,@IsPrimary BIT=0
AS BEGIN SET NOCOUNT ON;BEGIN TRAN;IF @IsPrimary=1 UPDATE itam.DonViToaNha SET IsPrimary=0 WHERE DonViID=@DonViID;MERGE itam.DonViToaNha t USING(SELECT @DonViID DonViID,@ToaNhaID ToaNhaID)s ON t.DonViID=s.DonViID AND t.ToaNhaID=s.ToaNhaID WHEN MATCHED THEN UPDATE SET IsPrimary=@IsPrimary WHEN NOT MATCHED THEN INSERT(DonViID,ToaNhaID,IsPrimary)VALUES(@DonViID,@ToaNhaID,@IsPrimary);COMMIT;END;
GO
CREATE OR ALTER PROCEDURE itam.usp_DonViToaNha_Delete @DonViID INT,@ToaNhaID INT AS BEGIN SET NOCOUNT ON;DELETE itam.DonViToaNha WHERE DonViID=@DonViID AND ToaNhaID=@ToaNhaID;END;
GO
CREATE OR ALTER PROCEDURE itam.usp_NhanVienDonVi_GetAll
AS BEGIN SET NOCOUNT ON;SELECT x.NhanVienID,n.MaNhanVien,n.HoTen,x.DonViID,d.MaDonVi,d.TenDonVi,x.IsPrimary,x.TuNgay,x.DenNgay FROM itam.NhanVienDonVi x JOIN itam.NhanVien n ON n.NhanVienID=x.NhanVienID JOIN itam.DonVi d ON d.DonViID=x.DonViID ORDER BY n.HoTen,x.IsPrimary DESC,d.TenDonVi;END;
GO
CREATE OR ALTER PROCEDURE itam.usp_NhanVienDonVi_Save @NhanVienID BIGINT,@DonViID INT,@IsPrimary BIT=0,@TuNgay DATE=NULL,@DenNgay DATE=NULL
AS BEGIN SET NOCOUNT ON;IF @DenNgay IS NOT NULL AND @TuNgay IS NOT NULL AND @DenNgay<@TuNgay THROW 50044,N'Đến ngày không thể nhỏ hơn từ ngày.',1;BEGIN TRAN;IF @IsPrimary=1 AND @DenNgay IS NULL UPDATE itam.NhanVienDonVi SET IsPrimary=0 WHERE NhanVienID=@NhanVienID AND DenNgay IS NULL;MERGE itam.NhanVienDonVi t USING(SELECT @NhanVienID NhanVienID,@DonViID DonViID)s ON t.NhanVienID=s.NhanVienID AND t.DonViID=s.DonViID WHEN MATCHED THEN UPDATE SET IsPrimary=@IsPrimary,TuNgay=@TuNgay,DenNgay=@DenNgay WHEN NOT MATCHED THEN INSERT(NhanVienID,DonViID,IsPrimary,TuNgay,DenNgay)VALUES(@NhanVienID,@DonViID,@IsPrimary,@TuNgay,@DenNgay);COMMIT;END;
GO
CREATE OR ALTER PROCEDURE itam.usp_NhanVienDonVi_Delete @NhanVienID BIGINT,@DonViID INT AS BEGIN SET NOCOUNT ON;DELETE itam.NhanVienDonVi WHERE NhanVienID=@NhanVienID AND DonViID=@DonViID;END;
GO

/* ========================= THUỘC TÍNH MỞ RỘNG ========================= */
CREATE OR ALTER PROCEDURE itam.usp_ThuocTinhThietBi_SaveBatch @ThietBiID BIGINT,@ItemsXml XML
AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @T TABLE(MaThuocTinh VARCHAR(50) PRIMARY KEY,TenThuocTinh NVARCHAR(150),GiaTriChuoi NVARCHAR(1000),GiaTriSo DECIMAL(18,4),GiaTriNgay DATE,GiaTriBit BIT,DonViTinh NVARCHAR(50),ThuTu INT);
 INSERT @T SELECT UPPER(LTRIM(RTRIM(X.N.value('@MaThuocTinh','VARCHAR(50)')))),X.N.value('@TenThuocTinh','NVARCHAR(150)'),NULLIF(X.N.value('@GiaTriChuoi','NVARCHAR(1000)'),N''),TRY_CONVERT(DECIMAL(18,4),NULLIF(X.N.value('@GiaTriSo','VARCHAR(50)'),'')),TRY_CONVERT(DATE,NULLIF(X.N.value('@GiaTriNgay','VARCHAR(10)'),''),23),CASE WHEN X.N.exist('@GiaTriBit')=1 THEN X.N.value('@GiaTriBit','BIT') END,NULLIF(X.N.value('@DonViTinh','NVARCHAR(50)'),N''),ISNULL(X.N.value('@ThuTu','INT'),0) FROM @ItemsXml.nodes('/Items/Item')X(N) WHERE NULLIF(X.N.value('@MaThuocTinh','VARCHAR(50)'),'') IS NOT NULL;
 IF EXISTS(SELECT 1 FROM @T WHERE (CASE WHEN GiaTriChuoi IS NULL THEN 0 ELSE 1 END)+(CASE WHEN GiaTriSo IS NULL THEN 0 ELSE 1 END)+(CASE WHEN GiaTriNgay IS NULL THEN 0 ELSE 1 END)+(CASE WHEN GiaTriBit IS NULL THEN 0 ELSE 1 END)>1) THROW 50045,N'Mỗi thuộc tính chỉ được nhập một loại giá trị.',1;
 MERGE itam.ThuocTinhThietBi t USING @T s ON t.ThietBiID=@ThietBiID AND t.MaThuocTinh=s.MaThuocTinh WHEN MATCHED THEN UPDATE SET TenThuocTinh=s.TenThuocTinh,GiaTriChuoi=s.GiaTriChuoi,GiaTriSo=s.GiaTriSo,GiaTriNgay=s.GiaTriNgay,GiaTriBit=s.GiaTriBit,DonViTinh=s.DonViTinh,ThuTu=s.ThuTu WHEN NOT MATCHED THEN INSERT(ThietBiID,MaThuocTinh,TenThuocTinh,GiaTriChuoi,GiaTriSo,GiaTriNgay,GiaTriBit,DonViTinh,ThuTu)VALUES(@ThietBiID,s.MaThuocTinh,s.TenThuocTinh,s.GiaTriChuoi,s.GiaTriSo,s.GiaTriNgay,s.GiaTriBit,s.DonViTinh,s.ThuTu) WHEN NOT MATCHED BY SOURCE AND t.ThietBiID=@ThietBiID THEN DELETE;
END;
GO



/* ========================= CẤP PHÁT / THU HỒI ========================= */
CREATE OR ALTER PROCEDURE itam.usp_PhieuThietBi_Search
 @LoaiPhieu VARCHAR(20), @Keyword NVARCHAR(200)=NULL, @TuNgay DATE=NULL, @DenNgay DATE=NULL, @TrangThaiPhieu VARCHAR(20)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SET @Keyword=NULLIF(LTRIM(RTRIM(@Keyword)),N'');
 SELECT p.PhieuID,p.SoPhieu,p.LoaiPhieu,p.NgayPhieu,p.NguoiSuDungID,nv.HoTen AS NguoiSuDung,
        p.DonViID,dv.TenDonVi,p.ToaNhaID,tn.TenToaNha,p.PhongID,ph.TenPhong,
        p.NhanVienThucHienID,nvth.HoTen AS NhanVienThucHien,p.LyDo,p.GhiChu,p.TrangThaiPhieu,
        CASE p.TrangThaiPhieu WHEN 'CONFIRMED' THEN N'Đã xác nhận' ELSE N'Phiếu nháp' END AS TenTrangThaiPhieu,
        p.NgayXacNhan,nvxn.HoTen AS NguoiXacNhan,
        (SELECT COUNT(1) FROM itam.PhieuThietBiChiTiet ct WHERE ct.PhieuID=p.PhieuID) AS SoLuongThietBi,
        p.RowVersion
 FROM itam.PhieuThietBi p
 JOIN itam.NhanVien nv ON nv.NhanVienID=p.NguoiSuDungID
 JOIN itam.DonVi dv ON dv.DonViID=p.DonViID
 JOIN itam.ToaNha tn ON tn.ToaNhaID=p.ToaNhaID
 JOIN itam.Phong ph ON ph.PhongID=p.PhongID
 JOIN itam.NhanVien nvth ON nvth.NhanVienID=p.NhanVienThucHienID
 LEFT JOIN itam.NhanVien nvxn ON nvxn.NhanVienID=p.NhanVienXacNhanID
 WHERE p.LoaiPhieu=@LoaiPhieu
   AND (@TuNgay IS NULL OR CONVERT(DATE,p.NgayPhieu)>=@TuNgay)
   AND (@DenNgay IS NULL OR CONVERT(DATE,p.NgayPhieu)<=@DenNgay)
   AND (@TrangThaiPhieu IS NULL OR @TrangThaiPhieu='' OR p.TrangThaiPhieu=@TrangThaiPhieu)
   AND (@Keyword IS NULL OR p.SoPhieu LIKE N'%'+@Keyword+N'%' OR nv.HoTen LIKE N'%'+@Keyword+N'%' OR nvth.HoTen LIKE N'%'+@Keyword+N'%' OR ph.TenPhong LIKE N'%'+@Keyword+N'%')
 ORDER BY p.NgayPhieu DESC,p.PhieuID DESC;
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_PhieuThietBi_GetById @PhieuID BIGINT
AS
BEGIN
 SET NOCOUNT ON;
 SELECT p.*,nv.HoTen AS NguoiSuDung,dv.TenDonVi,tn.TenToaNha,ph.TenPhong,nvth.HoTen AS NhanVienThucHien,nvxn.HoTen AS NguoiXacNhan
 FROM itam.PhieuThietBi p
 JOIN itam.NhanVien nv ON nv.NhanVienID=p.NguoiSuDungID
 JOIN itam.DonVi dv ON dv.DonViID=p.DonViID
 JOIN itam.ToaNha tn ON tn.ToaNhaID=p.ToaNhaID
 JOIN itam.Phong ph ON ph.PhongID=p.PhongID
 JOIN itam.NhanVien nvth ON nvth.NhanVienID=p.NhanVienThucHienID
 LEFT JOIN itam.NhanVien nvxn ON nvxn.NhanVienID=p.NhanVienXacNhanID
 WHERE p.PhieuID=@PhieuID;
 SELECT ct.PhieuChiTietID,ct.ThietBiID,ct.MaThietBiSnapshot AS MaThietBi,ct.TenThietBiSnapshot AS TenThietBi,
        ct.ServiceTagSnapshot AS ServiceTag,ct.TinhTrangTruocID,t1.TenTinhTrang AS TinhTrangTruoc,
        ct.TinhTrangSauID,t2.TenTinhTrang AS TinhTrangSau,ct.GhiChu
 FROM itam.PhieuThietBiChiTiet ct
 LEFT JOIN itam.TinhTrangThietBi t1 ON t1.TinhTrangID=ct.TinhTrangTruocID
 LEFT JOIN itam.TinhTrangThietBi t2 ON t2.TinhTrangID=ct.TinhTrangSauID
 WHERE ct.PhieuID=@PhieuID ORDER BY ct.PhieuChiTietID;
END;
GO

/* ========================= CHUẨN SỐ PHIẾU THIẾT BỊ ========================= */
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

CREATE OR ALTER PROCEDURE itam.usp_ThietBi_SearchForMovement
 @LoaiPhieu VARCHAR(20), @NguoiSuDungID BIGINT=NULL, @Keyword NVARCHAR(200)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SET @Keyword=NULLIF(LTRIM(RTRIM(@Keyword)),N'');
 IF @LoaiPhieu NOT IN('CAP_PHAT','THU_HOI') THROW 50100,N'Loại phiếu không hợp lệ.',1;
 SELECT TOP (300) tb.ThietBiID,tb.MaThietBi,tb.TenThietBi,tb.ServiceTag,tb.TinhTrangID,tg.TenTinhTrang,
        tb.NhanVienHienTaiID,tb.DonViHienTaiID,tb.PhongHienTaiID,
        CONCAT(tb.MaThietBi,N' - ',COALESCE(tb.TenThietBi,N''),N' | Serial/Tag: ',COALESCE(tb.ServiceTag,N'')) AS ThietBiHienThi
 FROM itam.ThietBi tb
 JOIN itam.TrangThaiThietBi tt ON tt.TrangThaiID=tb.TrangThaiID
 LEFT JOIN itam.TinhTrangThietBi tg ON tg.TinhTrangID=tb.TinhTrangID
 WHERE tb.IsActive=1 AND tt.IsTerminal=0
   AND ((@LoaiPhieu='CAP_PHAT' AND tt.MaTrangThai='STOCK' AND tb.NhanVienHienTaiID IS NULL AND tb.DonViHienTaiID IS NULL AND tb.PhongHienTaiID IS NULL)
     OR (@LoaiPhieu='THU_HOI' AND @NguoiSuDungID IS NOT NULL AND tb.NhanVienHienTaiID=@NguoiSuDungID))
   AND (@Keyword IS NULL OR tb.MaThietBi LIKE N'%'+@Keyword+N'%' OR tb.TenThietBi LIKE N'%'+@Keyword+N'%' OR tb.ServiceTag LIKE N'%'+@Keyword+N'%')
 ORDER BY tb.MaThietBi;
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

CREATE OR ALTER PROCEDURE itam.usp_PhieuThietBi_Delete @PhieuID BIGINT,@RowVersion BINARY(8)
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 IF EXISTS(SELECT 1 FROM itam.PhieuThietBi WHERE PhieuID=@PhieuID AND TrangThaiPhieu<>'DRAFT') THROW 50115,N'Phiếu đã xác nhận, không được xóa.',1;
 BEGIN TRAN;
 DECLARE @LoaiDelete VARCHAR(20)=(SELECT LoaiPhieu FROM itam.PhieuThietBi WHERE PhieuID=@PhieuID); IF @LoaiDelete='CAP_PHAT' BEGIN DECLARE @StockDelete SMALLINT=(SELECT TrangThaiID FROM itam.TrangThaiThietBi WHERE MaTrangThai='STOCK'); UPDATE tb SET TrangThaiID=@StockDelete FROM itam.ThietBi tb JOIN itam.PhieuThietBiChiTiet ct ON ct.ThietBiID=tb.ThietBiID WHERE ct.PhieuID=@PhieuID; END;
 DELETE itam.PhieuThietBiChiTiet WHERE PhieuID=@PhieuID;
 DELETE itam.PhieuThietBi WHERE PhieuID=@PhieuID AND RowVersion=@RowVersion AND TrangThaiPhieu='DRAFT';
 IF @@ROWCOUNT=0 BEGIN ROLLBACK; THROW 50116,N'Không tìm thấy phiếu hoặc phiếu đã được thay đổi.',1; END
 COMMIT;
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_PhieuThietBi_Confirm @PhieuID BIGINT,@RowVersion BINARY(8),@UserName NVARCHAR(100)=NULL
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 DECLARE @Loai VARCHAR(20),@Nguoi BIGINT,@DonVi INT,@ToaNha INT,@Phong INT,@Ngay DATETIME2(0),@TrangThaiID SMALLINT,@NhanVienThucHien BIGINT,@ViTri NVARCHAR(500);
 SELECT @Loai=LoaiPhieu,@Nguoi=NguoiSuDungID,@DonVi=DonViID,@ToaNha=ToaNhaID,@Phong=PhongID,@Ngay=NgayPhieu,@NhanVienThucHien=NhanVienThucHienID
 FROM itam.PhieuThietBi WHERE PhieuID=@PhieuID AND RowVersion=@RowVersion AND TrangThaiPhieu='DRAFT';
 IF @Loai IS NULL THROW 50117,N'Phiếu không tồn tại, đã xác nhận hoặc đã được thay đổi.',1;
 IF NOT EXISTS(SELECT 1 FROM itam.PhieuThietBiChiTiet WHERE PhieuID=@PhieuID) THROW 50118,N'Phiếu chưa có thiết bị.',1;
 SELECT @TrangThaiID=TrangThaiID FROM itam.TrangThaiThietBi WHERE MaTrangThai=CASE WHEN @Loai='CAP_PHAT' THEN 'IN_USE' ELSE 'RETRIEVED' END AND IsActive=1;
 IF @TrangThaiID IS NULL THROW 50119,N'Chưa có trạng thái ALLOCATED/RETRIEVED trong danh mục.',1;
 SELECT @ViTri=CONCAT(tn.TenToaNha,N' - ',ph.TenPhong) FROM itam.ToaNha tn CROSS JOIN itam.Phong ph WHERE tn.ToaNhaID=@ToaNha AND ph.PhongID=@Phong;
 BEGIN TRY
  BEGIN TRAN;
  IF @Loai='CAP_PHAT'
  BEGIN
    IF EXISTS(
       SELECT 1 FROM itam.PhieuThietBiChiTiet ct JOIN itam.ThietBi tb ON tb.ThietBiID=ct.ThietBiID JOIN itam.TrangThaiThietBi tt ON tt.TrangThaiID=tb.TrangThaiID
       WHERE ct.PhieuID=@PhieuID AND (tb.IsActive=0 OR tt.MaTrangThai<>'ALLOCATED' OR tb.NhanVienHienTaiID IS NOT NULL OR tb.DonViHienTaiID IS NOT NULL OR tb.PhongHienTaiID IS NOT NULL))
       THROW 50120,N'Có thiết bị đã được cấp phát, đang sử dụng hoặc không còn hợp lệ.',1;
    UPDATE tb SET TrangThaiID=@TrangThaiID,NhanVienHienTaiID=@Nguoi,DonViHienTaiID=@DonVi,PhongHienTaiID=@Phong,
                  ViTriHienTaiText=@ViTri,NgayBanGiaoHienTai=CONVERT(DATE,@Ngay),
                  TinhTrangID=COALESCE(ct.TinhTrangSauID,tb.TinhTrangID),UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName
    FROM itam.ThietBi tb JOIN itam.PhieuThietBiChiTiet ct ON ct.ThietBiID=tb.ThietBiID AND ct.PhieuID=@PhieuID;
  END
  ELSE
  BEGIN
    IF EXISTS(SELECT 1 FROM itam.PhieuThietBiChiTiet ct JOIN itam.ThietBi tb ON tb.ThietBiID=ct.ThietBiID WHERE ct.PhieuID=@PhieuID AND (ISNULL(tb.NhanVienHienTaiID,0)<>@Nguoi OR ISNULL(tb.DonViHienTaiID,0)<>@DonVi OR ISNULL(tb.PhongHienTaiID,0)<>@Phong))
       THROW 50121,N'Có thiết bị không còn thuộc đúng người sử dụng hoặc vị trí đã chọn. Hãy lập phiếu riêng theo từng phòng và tải lại dữ liệu.',1;
    UPDATE tb SET TrangThaiID=COALESCE(ct.HuongXuTriTrangThaiID,@TrangThaiID),NhanVienHienTaiID=NULL,DonViHienTaiID=NULL,PhongHienTaiID=NULL,ViTriHienTaiText=NULL,NgayBanGiaoHienTai=NULL,
                  TinhTrangID=COALESCE(ct.TinhTrangSauID,tb.TinhTrangID),UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName
    FROM itam.ThietBi tb JOIN itam.PhieuThietBiChiTiet ct ON ct.ThietBiID=tb.ThietBiID AND ct.PhieuID=@PhieuID;
  END
  UPDATE itam.PhieuThietBi SET TrangThaiPhieu='CONFIRMED',NhanVienXacNhanID=@NhanVienThucHien,NgayXacNhan=SYSUTCDATETIME(),UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName
  WHERE PhieuID=@PhieuID AND RowVersion=@RowVersion AND TrangThaiPhieu='DRAFT';
  IF @@ROWCOUNT=0 THROW 50122,N'Phiếu đã được thay đổi bởi người khác.',1;
  COMMIT;
 END TRY
 BEGIN CATCH
  IF @@TRANCOUNT>0 ROLLBACK;
  THROW;
 END CATCH;
 SELECT RowVersion FROM itam.PhieuThietBi WHERE PhieuID=@PhieuID;
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_PhieuThietBi_GetPrintData @PhieuID BIGINT
AS
BEGIN
 SET NOCOUNT ON;
 SELECT p.SoPhieu,p.LoaiPhieu,p.NgayPhieu,p.TrangThaiPhieu,p.NgayXacNhan,p.LyDo,p.GhiChu,
        nv.MaNhanVien,nv.HoTen AS NguoiSuDung,nv.ChucDanh,nv.SoDienThoai,dv.TenDonVi,tn.TenToaNha,ph.MaPhong,ph.TenPhong,ph.DiaDiem,
        nvth.HoTen AS NhanVienThucHien,nvxn.HoTen AS NguoiXacNhan
 FROM itam.PhieuThietBi p JOIN itam.NhanVien nv ON nv.NhanVienID=p.NguoiSuDungID JOIN itam.DonVi dv ON dv.DonViID=p.DonViID
 JOIN itam.ToaNha tn ON tn.ToaNhaID=p.ToaNhaID JOIN itam.Phong ph ON ph.PhongID=p.PhongID JOIN itam.NhanVien nvth ON nvth.NhanVienID=p.NhanVienThucHienID
 LEFT JOIN itam.NhanVien nvxn ON nvxn.NhanVienID=p.NhanVienXacNhanID WHERE p.PhieuID=@PhieuID;
 SELECT ROW_NUMBER() OVER(ORDER BY ct.PhieuChiTietID) AS STT,ct.MaThietBiSnapshot AS MaThietBi,ct.TenThietBiSnapshot AS TenThietBi,
        ct.ServiceTagSnapshot AS ServiceTag,t1.TenTinhTrang AS TinhTrangTruoc,t2.TenTinhTrang AS TinhTrangSau,ct.GhiChu
 FROM itam.PhieuThietBiChiTiet ct LEFT JOIN itam.TinhTrangThietBi t1 ON t1.TinhTrangID=ct.TinhTrangTruocID LEFT JOIN itam.TinhTrangThietBi t2 ON t2.TinhTrangID=ct.TinhTrangSauID
 WHERE ct.PhieuID=@PhieuID ORDER BY ct.PhieuChiTietID;
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_ThietBi_SearchForLabel @Keyword NVARCHAR(200)=NULL
AS
BEGIN
 SET NOCOUNT ON;SET @Keyword=NULLIF(LTRIM(RTRIM(@Keyword)),N'');
 SELECT tb.ThietBiID,tb.MaThietBi,tb.TenThietBi,tb.ServiceTag,tb.NgayNhapKho,cl.TenChungLoai,h.TenHang,m.TenModel
 FROM itam.ThietBi tb JOIN itam.ChungLoaiThietBi cl ON cl.ChungLoaiID=tb.ChungLoaiID
 LEFT JOIN itam.HangSanXuat h ON h.HangSanXuatID=tb.HangSanXuatID LEFT JOIN itam.ModelThietBi m ON m.ModelID=tb.ModelID
 WHERE tb.IsActive=1 AND (@Keyword IS NULL OR tb.MaThietBi LIKE N'%'+@Keyword+N'%' OR tb.TenThietBi LIKE N'%'+@Keyword+N'%' OR tb.ServiceTag LIKE N'%'+@Keyword+N'%')
 ORDER BY tb.MaThietBi;
END;
GO

PRINT N'Đã tạo đầy đủ stored procedure IT Asset Management v1.4.1.';
GO


/* v1.4.1 operational procedures */
CREATE OR ALTER PROCEDURE itam.usp_ThietBi_FindByCode
    @Keyword NVARCHAR(320)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Keyword = NULLIF(LTRIM(RTRIM(@Keyword)), N'');

    SELECT TOP (20)
        tb.ThietBiID,
        tb.MaThietBi,
        tb.TenThietBi,
        tb.ServiceTag,
        CONCAT(
            tb.MaThietBi,
            N' - ',
            ISNULL(tb.TenThietBi, N''),
            N' - ',
            ISNULL(tb.ServiceTag, N'')
        ) AS ThietBiHienThi,
        tb.TrangThaiID
    FROM itam.ThietBi AS tb
    WHERE tb.IsActive = 1
      AND
      (
          @Keyword IS NULL
          OR tb.MaThietBi = @Keyword
          OR tb.ServiceTag = @Keyword
          OR tb.MaThietBi LIKE N'%' + @Keyword + N'%'
          OR tb.ServiceTag LIKE N'%' + @Keyword + N'%'
      )
    ORDER BY
        CASE
            WHEN tb.MaThietBi = @Keyword THEN 1
            WHEN tb.ServiceTag = @Keyword THEN 2
            WHEN tb.MaThietBi LIKE @Keyword + N'%' THEN 3
            WHEN tb.ServiceTag LIKE @Keyword + N'%' THEN 4
            ELSE 5
        END,
        tb.MaThietBi;
END;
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
        latest.PhieuGhiNhanID,
        latest.SoPhieu AS SoPhieuGhiNhan,
        latest.TrangThaiPhieu AS TrangThaiPhieuGhiNhan,
        latest.NgayGhiNhan,
        latest.TenDonVi AS TenDonViGhiNhan,
        latest.TenToaNha AS TenToaNhaGhiNhan,
        latest.TenPhong AS TenPhongGhiNhan,
        latest.ViTriLapMay AS ViTriGhiNhan,
        latest.NguoiSuDung AS NguoiSuDungGhiNhan,
        CONVERT(BIT, CASE WHEN latest.PhieuGhiNhanID IS NULL THEN 0 ELSE 1 END)
            AS DaGhiNhanViTri
    FROM itam.ThietBi AS tb
    INNER JOIN itam.TrangThaiThietBi AS tt
        ON tt.TrangThaiID = tb.TrangThaiID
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
GO

CREATE OR ALTER PROCEDURE itam.usp_GhiNhanViTri_CheckLocation @PhongID INT AS SELECT tb.ThietBiID,tb.MaThietBi,tb.TenThietBi,tb.ServiceTag FROM itam.ThietBi tb WHERE tb.PhongHienTaiID=@PhongID AND tb.IsActive=1;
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
        INNER JOIN itam.PhieuGhiNhanViTriChiTiet AS oldDetail
            ON oldDetail.ThietBiID = input.ThietBiID
        INNER JOIN itam.PhieuGhiNhanViTri AS oldHeader
            ON oldHeader.PhieuGhiNhanID = oldDetail.PhieuGhiNhanID
        WHERE oldHeader.PhieuGhiNhanID <> ISNULL(@PhieuGhiNhanID, 0)
          AND oldHeader.TrangThaiPhieu IN ('NEW', 'CONFIRMED', 'IMPORTED')
    )
        THROW 51220, N'Một hoặc nhiều thiết bị đã tồn tại trong phiếu ghi nhận vị trí khác.', 1;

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

CREATE OR ALTER PROCEDURE itam.usp_GhiNhanViTri_Confirm @PhieuGhiNhanID BIGINT,@RowVersion BINARY(8),@UserName NVARCHAR(100)=NULL AS BEGIN SET NOCOUNT ON;SET XACT_ABORT ON;BEGIN TRAN;UPDATE itam.PhieuGhiNhanViTri SET TrangThaiPhieu='CONFIRMED',UpdatedDate=SYSDATETIME(),UpdatedBy=@UserName WHERE PhieuGhiNhanID=@PhieuGhiNhanID AND TrangThaiPhieu='NEW' AND RowVersion=@RowVersion;IF @@ROWCOUNT=0 THROW 51002,N'Phiếu không hợp lệ hoặc đã thay đổi.',1;UPDATE tb SET DonViHienTaiID=p.DonViID,PhongHienTaiID=p.PhongID,NhanVienHienTaiID=p.NguoiSuDungID,ViTriHienTaiText=CONCAT(tn.TenToaNha,N' - ',ph.TenPhong,N' - ',ISNULL(p.ViTriLapMay,N'')),UpdatedDate=SYSDATETIME(),UpdatedBy=@UserName FROM itam.ThietBi tb JOIN itam.PhieuGhiNhanViTriChiTiet ct ON ct.ThietBiID=tb.ThietBiID JOIN itam.PhieuGhiNhanViTri p ON p.PhieuGhiNhanID=ct.PhieuGhiNhanID JOIN itam.ToaNha tn ON tn.ToaNhaID=p.ToaNhaID JOIN itam.Phong ph ON ph.PhongID=p.PhongID WHERE p.PhieuGhiNhanID=@PhieuGhiNhanID;COMMIT;SELECT RowVersion FROM itam.PhieuGhiNhanViTri WHERE PhieuGhiNhanID=@PhieuGhiNhanID;END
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
CREATE OR ALTER PROCEDURE itam.usp_BaoTri_Confirm @BaoTriID BIGINT,@RowVersion BINARY(8),@UserName NVARCHAR(100)=NULL AS BEGIN UPDATE b SET TrangThaiPhieu='CONFIRMED',UpdatedDate=SYSDATETIME(),UpdatedBy=@UserName FROM itam.BaoTriThietBi b WHERE BaoTriID=@BaoTriID AND TrangThaiPhieu='NEW' AND RowVersion=@RowVersion;IF @@ROWCOUNT=0 THROW 51010,N'Phiếu bảo trì không hợp lệ.',1;UPDATE tb SET TinhTrangID=b.TinhTrangSauID FROM itam.ThietBi tb JOIN itam.BaoTriThietBi b ON b.ThietBiID=tb.ThietBiID WHERE b.BaoTriID=@BaoTriID;SELECT RowVersion FROM itam.BaoTriThietBi WHERE BaoTriID=@BaoTriID;END
GO
CREATE OR ALTER PROCEDURE itam.usp_BaoTri_GetPrintData @BaoTriID BIGINT AS SELECT b.*,tb.MaThietBi,tb.TenThietBi,tb.ServiceTag,nv.HoTen NhanVienBaoTri FROM itam.BaoTriThietBi b JOIN itam.ThietBi tb ON tb.ThietBiID=b.ThietBiID JOIN itam.NhanVien nv ON nv.NhanVienID=b.NhanVienBaoTriID WHERE BaoTriID=@BaoTriID;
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
CREATE OR ALTER PROCEDURE itam.usp_SuCo_Confirm @SuCoID BIGINT,@RowVersion BINARY(8),@UserName NVARCHAR(100)=NULL AS BEGIN UPDATE itam.SuCoThietBi SET TrangThaiPhieu='CONFIRMED',UpdatedDate=SYSDATETIME(),UpdatedBy=@UserName WHERE SuCoID=@SuCoID AND TrangThaiPhieu='NEW' AND RowVersion=@RowVersion;IF @@ROWCOUNT=0 THROW 51011,N'Phiếu sự cố không hợp lệ.',1;UPDATE tb SET TrangThaiID=s.HuongXuTriTrangThaiID FROM itam.ThietBi tb JOIN itam.SuCoThietBi s ON s.ThietBiID=tb.ThietBiID WHERE s.SuCoID=@SuCoID;SELECT RowVersion FROM itam.SuCoThietBi WHERE SuCoID=@SuCoID;END
GO
CREATE OR ALTER PROCEDURE itam.usp_SuCo_GetPrintData @SuCoID BIGINT AS SELECT s.*,tb.MaThietBi,tb.TenThietBi,tb.ServiceTag,tt.TenTrangThai HuongXuTri FROM itam.SuCoThietBi s JOIN itam.ThietBi tb ON tb.ThietBiID=s.ThietBiID JOIN itam.TrangThaiThietBi tt ON tt.TrangThaiID=s.HuongXuTriTrangThaiID WHERE SuCoID=@SuCoID;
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
CREATE OR ALTER PROCEDURE itam.usp_ThanhLy_Confirm @ThanhLyID BIGINT,@RowVersion BINARY(8),@UserName NVARCHAR(100)=NULL AS BEGIN UPDATE itam.ThanhLyThietBi SET TrangThaiPhieu='CONFIRMED',UpdatedDate=SYSDATETIME(),UpdatedBy=@UserName WHERE ThanhLyID=@ThanhLyID AND TrangThaiPhieu='NEW' AND RowVersion=@RowVersion;IF @@ROWCOUNT=0 THROW 51012,N'Phiếu thanh lý không hợp lệ.',1;DECLARE @S SMALLINT=(SELECT TrangThaiID FROM itam.TrangThaiThietBi WHERE MaTrangThai='LIQUIDATION_PENDING');UPDATE tb SET TrangThaiID=@S FROM itam.ThietBi tb JOIN itam.ThanhLyThietBi t ON t.ThietBiID=tb.ThietBiID WHERE t.ThanhLyID=@ThanhLyID;SELECT RowVersion FROM itam.ThanhLyThietBi WHERE ThanhLyID=@ThanhLyID;END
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

/* =========================================================
   v1.7.0 - Export danh mục, báo cáo và dashboard
   ========================================================= */
CREATE OR ALTER PROCEDURE itam.usp_DanhMuc_Export
    @DanhMuc VARCHAR(30),
    @IncludeInactive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SET @DanhMuc = UPPER(LTRIM(RTRIM(@DanhMuc)));
    IF @DanhMuc='TOANHA'
        SELECT MaToaNha,TenToaNha,GhiChu,IsActive FROM itam.ToaNha WHERE @IncludeInactive=1 OR IsActive=1 ORDER BY MaToaNha;
    ELSE IF @DanhMuc='DONVI'
        SELECT MaDonVi,TenDonVi,TenVietTat,MaBHYT,TenBHYT,MoTa,IsActive FROM itam.DonVi WHERE @IncludeInactive=1 OR IsActive=1 ORDER BY MaDonVi;
    ELSE IF @DanhMuc='PHONG'
        SELECT p.MaPhong,p.TenPhong,dv.MaDonVi,tn.MaToaNha,p.DiaDiem,p.LoaiPhongNguon,p.GhiChu,p.IsActive FROM itam.Phong p LEFT JOIN itam.DonVi dv ON dv.DonViID=p.DonViID LEFT JOIN itam.ToaNha tn ON tn.ToaNhaID=p.ToaNhaID WHERE @IncludeInactive=1 OR p.IsActive=1 ORDER BY p.MaPhong;
    ELSE IF @DanhMuc='NHANVIEN'
        SELECT MaNhanVien,HoTen,NgaySinh,CASE GioiTinh WHEN 1 THEN N'Nam' WHEN 2 THEN N'Nữ' WHEN 3 THEN N'Khác' END GioiTinh,Email,SoDienThoai,MaChucVu,ChucDanh,IsActive FROM itam.NhanVien WHERE @IncludeInactive=1 OR IsActive=1 ORDER BY MaNhanVien;
    ELSE IF @DanhMuc='CHUNGLOAI'
        SELECT MaChungLoai,TenChungLoai,TienToMaTaiSan,LaMayTinh,LaThietBiHienThi,CoKetNoiMang,ThuTu,IsActive FROM itam.ChungLoaiThietBi WHERE @IncludeInactive=1 OR IsActive=1 ORDER BY ThuTu,MaChungLoai;
    ELSE IF @DanhMuc='HANGSANXUAT'
        SELECT MaHang,TenHang,IsActive FROM itam.HangSanXuat WHERE @IncludeInactive=1 OR IsActive=1 ORDER BY TenHang;
    ELSE IF @DanhMuc='MODEL'
        SELECT cl.MaChungLoai,hsx.MaHang,m.MaModel,m.TenModel,m.MoTa,m.BaoHanhMacDinhThang,m.ThongSoJson,m.IsActive FROM itam.ModelThietBi m JOIN itam.ChungLoaiThietBi cl ON cl.ChungLoaiID=m.ChungLoaiID LEFT JOIN itam.HangSanXuat hsx ON hsx.HangSanXuatID=m.HangSanXuatID WHERE @IncludeInactive=1 OR m.IsActive=1 ORDER BY cl.MaChungLoai,m.TenModel;
    ELSE IF @DanhMuc='TRANGTHAI'
        SELECT MaTrangThai,TenTrangThai,IsTerminal,ThuTu,IsActive FROM itam.TrangThaiThietBi WHERE @IncludeInactive=1 OR IsActive=1 ORDER BY ThuTu;
    ELSE IF @DanhMuc='TINHTRANG'
        SELECT MaTinhTrang,TenTinhTrang,ThuTu,IsActive FROM itam.TinhTrangThietBi WHERE @IncludeInactive=1 OR IsActive=1 ORDER BY ThuTu;
    ELSE IF @DanhMuc='HANGMUC'
        SELECT hm.MaHangMuc,hm.TenHangMuc,hm.LoaiHangMuc,cl.MaChungLoai,hm.ThuTu,hm.IsActive FROM itam.HangMucCauHinh hm LEFT JOIN itam.ChungLoaiThietBi cl ON cl.ChungLoaiID=hm.ChungLoaiID WHERE @IncludeInactive=1 OR hm.IsActive=1 ORDER BY hm.ThuTu;
    ELSE IF @DanhMuc='DONVI_TOANHA'
        SELECT dv.MaDonVi,tn.MaToaNha,x.IsPrimary FROM itam.DonViToaNha x JOIN itam.DonVi dv ON dv.DonViID=x.DonViID JOIN itam.ToaNha tn ON tn.ToaNhaID=x.ToaNhaID ORDER BY dv.MaDonVi,tn.MaToaNha;
    ELSE IF @DanhMuc='NHANVIEN_DONVI'
        SELECT nv.MaNhanVien,dv.MaDonVi,x.IsPrimary,x.TuNgay,x.DenNgay FROM itam.NhanVienDonVi x JOIN itam.NhanVien nv ON nv.NhanVienID=x.NhanVienID JOIN itam.DonVi dv ON dv.DonViID=x.DonViID ORDER BY nv.MaNhanVien,dv.MaDonVi;
    ELSE THROW 51000,N'Danh mục export không được hỗ trợ.',1;
END;
GO

CREATE OR ALTER PROCEDURE itam.usp_BaoCao_ThietBiTheoKhoa AS
BEGIN
 SET NOCOUNT ON;
 SELECT ISNULL(dv.MaDonVi,'NO_UNIT') MaDonVi,ISNULL(dv.TenDonVi,N'Chưa phân khoa/phòng') TenDonVi,
        COUNT_BIG(*) SoLuong,
        ISNULL(SUM(CASE WHEN tt.MaTrangThai='IN_USE' THEN 1 ELSE 0 END),0) DangSuDung,
        ISNULL(SUM(CASE WHEN tt.MaTrangThai='STOCK' THEN 1 ELSE 0 END),0) TonKho,
        SUM(CASE WHEN tt.MaTrangThai IN('MAINTENANCE','REPAIR') THEN 1 ELSE 0 END) DangBaoTriSuaChua
 FROM itam.ThietBi tb LEFT JOIN itam.DonVi dv ON dv.DonViID=tb.DonViHienTaiID JOIN itam.TrangThaiThietBi tt ON tt.TrangThaiID=tb.TrangThaiID
 WHERE tb.IsActive=1 GROUP BY dv.MaDonVi,dv.TenDonVi ORDER BY TenDonVi;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_BaoCao_ThietBiTheoViTri AS
BEGIN
 SET NOCOUNT ON;
 SELECT ISNULL(tn.TenToaNha,N'Chưa xác định') TenToaNha,ISNULL(p.TenPhong,N'Chưa xác định') TenPhong,ISNULL(tb.ViTriHienTaiText,N'') ViTriHienTaiText,COUNT_BIG(*) SoLuong
 FROM itam.ThietBi tb LEFT JOIN itam.Phong p ON p.PhongID=tb.PhongHienTaiID LEFT JOIN itam.ToaNha tn ON tn.ToaNhaID=p.ToaNhaID
 WHERE tb.IsActive=1 GROUP BY tn.TenToaNha,p.TenPhong,tb.ViTriHienTaiText ORDER BY TenToaNha,TenPhong,ViTriHienTaiText;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_BaoCao_ThietBiTheoNguoiDung AS
BEGIN
 SET NOCOUNT ON;
 SELECT ISNULL(nv.MaNhanVien,'') MaNhanVien,ISNULL(nv.HoTen,N'Chưa phân người dùng') HoTen,ISNULL(dv.TenDonVi,N'') TenDonVi,COUNT_BIG(*) SoLuong
 FROM itam.ThietBi tb LEFT JOIN itam.NhanVien nv ON nv.NhanVienID=tb.NhanVienHienTaiID LEFT JOIN itam.DonVi dv ON dv.DonViID=tb.DonViHienTaiID
 WHERE tb.IsActive=1 GROUP BY nv.MaNhanVien,nv.HoTen,dv.TenDonVi ORDER BY HoTen;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_BaoCao_ThietBiTheoChungLoai AS
BEGIN
 SET NOCOUNT ON;
 SELECT cl.MaChungLoai,cl.TenChungLoai,COUNT_BIG(*) SoLuong FROM itam.ThietBi tb JOIN itam.ChungLoaiThietBi cl ON cl.ChungLoaiID=tb.ChungLoaiID WHERE tb.IsActive=1 GROUP BY cl.MaChungLoai,cl.TenChungLoai,cl.ThuTu ORDER BY cl.ThuTu;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_BaoCao_ThietBiTheoTrangThai AS
BEGIN
 SET NOCOUNT ON;
 SELECT cl.TenChungLoai,tt.MaTrangThai,tt.TenTrangThai,COUNT_BIG(*) SoLuong FROM itam.ThietBi tb JOIN itam.ChungLoaiThietBi cl ON cl.ChungLoaiID=tb.ChungLoaiID JOIN itam.TrangThaiThietBi tt ON tt.TrangThaiID=tb.TrangThaiID WHERE tb.IsActive=1 GROUP BY cl.TenChungLoai,cl.ThuTu,tt.MaTrangThai,tt.TenTrangThai,tt.ThuTu ORDER BY cl.ThuTu,tt.ThuTu;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_Dashboard_ThietBi
    @TuNgay DATE = NULL,
    @DenNgay DATE = NULL,
    @DonViID INT = NULL,
    @ToaNhaID INT = NULL,
    @ChungLoaiID INT = NULL,
    @TrangThaiID SMALLINT = NULL,
    @BaoTriBucket VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @DenNgay = ISNULL(@DenNgay, CONVERT(DATE, GETDATE()));
    SET @TuNgay = ISNULL(
        @TuNgay,
        DATEADD(MONTH, -11, DATEFROMPARTS(YEAR(@DenNgay), MONTH(@DenNgay), 1))
    );
    SET @BaoTriBucket = NULLIF(UPPER(LTRIM(RTRIM(@BaoTriBucket))), '');

    IF @TuNgay > @DenNgay
        THROW 51000, N'Từ ngày không được lớn hơn đến ngày.', 1;

    ;WITH DeviceBase AS
    (
        SELECT
            tb.ThietBiID,
            tb.MaThietBi,
            tb.TenThietBi,
            tb.ServiceTag,
            tb.ChungLoaiID,
            cl.MaChungLoai,
            cl.TenChungLoai,
            tb.TrangThaiID,
            tt.MaTrangThai,
            tt.TenTrangThai,
            tb.TinhTrangID,
            ISNULL(ttr.TenTinhTrang, N'') AS TenTinhTrang,
            tb.DonViHienTaiID AS DonViID,
            ISNULL(dv.MaDonVi, '') AS MaDonVi,
            ISNULL(dv.TenDonVi, N'Chưa phân khoa/phòng') AS TenDonVi,
            tb.PhongHienTaiID AS PhongID,
            ISNULL(p.TenPhong, N'Chưa xác định') AS TenPhong,
            p.ToaNhaID,
            ISNULL(tn.TenToaNha, N'Chưa xác định') AS TenToaNha,
            tb.NhanVienHienTaiID,
            ISNULL(nv.HoTen, N'Chưa phân người dùng') AS HoTen,
            tb.ViTriHienTaiText,
            tb.NgayNhapKho,
            tb.NgayHetBaoHanh,
            cb.CauHinhBaoTriID,
            cb.NgayBaoTriKeTiep,
            CASE
                WHEN cb.CauHinhBaoTriID IS NULL OR cb.IsActive = 0 THEN 'NO_PLAN'
                WHEN cb.NgayBaoTriKeTiep < CONVERT(DATE, GETDATE()) THEN 'OVERDUE'
                WHEN cb.NgayBaoTriKeTiep <= DATEADD(DAY, 7, CONVERT(DATE, GETDATE())) THEN 'DUE_7'
                WHEN cb.NgayBaoTriKeTiep <= DATEADD(DAY, 30, CONVERT(DATE, GETDATE())) THEN 'DUE_30'
                ELSE 'LATER'
            END AS BaoTriBucket
        FROM itam.ThietBi AS tb
        INNER JOIN itam.ChungLoaiThietBi AS cl
            ON cl.ChungLoaiID = tb.ChungLoaiID
        INNER JOIN itam.TrangThaiThietBi AS tt
            ON tt.TrangThaiID = tb.TrangThaiID
        LEFT JOIN itam.TinhTrangThietBi AS ttr
            ON ttr.TinhTrangID = tb.TinhTrangID
        LEFT JOIN itam.DonVi AS dv
            ON dv.DonViID = tb.DonViHienTaiID
        LEFT JOIN itam.Phong AS p
            ON p.PhongID = tb.PhongHienTaiID
        LEFT JOIN itam.ToaNha AS tn
            ON tn.ToaNhaID = p.ToaNhaID
        LEFT JOIN itam.NhanVien AS nv
            ON nv.NhanVienID = tb.NhanVienHienTaiID
        LEFT JOIN itam.CauHinhBaoTri AS cb
            ON cb.ThietBiID = tb.ThietBiID
           AND cb.IsActive = 1
        WHERE tb.IsActive = 1
          AND (@DonViID IS NULL OR (@DonViID = 0 AND tb.DonViHienTaiID IS NULL) OR tb.DonViHienTaiID = @DonViID)
          AND (@ToaNhaID IS NULL OR p.ToaNhaID = @ToaNhaID)
          AND (@ChungLoaiID IS NULL OR tb.ChungLoaiID = @ChungLoaiID)
          AND (@TrangThaiID IS NULL OR tb.TrangThaiID = @TrangThaiID)
    )
    SELECT *
    INTO #FilteredDevice
    FROM DeviceBase
    WHERE @BaoTriBucket IS NULL OR BaoTriBucket = @BaoTriBucket;

    CREATE UNIQUE CLUSTERED INDEX IX_Dashboard_FilteredDevice
        ON #FilteredDevice(ThietBiID);

    /* 0. KPI */
    SELECT
        COUNT_BIG(*) AS TongThietBi,
        ISNULL(SUM(CASE WHEN MaTrangThai = 'IN_USE' THEN 1 ELSE 0 END), 0) AS DangSuDung,
        ISNULL(SUM(CASE WHEN MaTrangThai = 'STOCK' THEN 1 ELSE 0 END), 0) AS TonKho,
        ISNULL(SUM(CASE WHEN MaTrangThai IN ('MAINTENANCE', 'REPAIR') THEN 1 ELSE 0 END), 0) AS DangBaoTriSuaChua,
        ISNULL(SUM(CASE WHEN DonViID IS NULL OR PhongID IS NULL OR NhanVienHienTaiID IS NULL THEN 1 ELSE 0 END), 0) AS ChuaDuViTri,
        ISNULL(SUM(CASE WHEN NgayHetBaoHanh IS NOT NULL AND NgayHetBaoHanh <= DATEADD(DAY, 30, CONVERT(DATE, GETDATE())) THEN 1 ELSE 0 END), 0) AS BaoHanhCanhBao,
        ISNULL(SUM(CASE WHEN BaoTriBucket = 'OVERDUE' THEN 1 ELSE 0 END), 0) AS QuaHanBaoTri,
        (
            SELECT COUNT_BIG(*)
            FROM itam.SuCoThietBi AS sc
            INNER JOIN #FilteredDevice AS fd
                ON fd.ThietBiID = sc.ThietBiID
            WHERE sc.TrangThaiPhieu = 'NEW'
        ) AS SuCoMoi
    FROM #FilteredDevice;

    /* 1. Theo trạng thái */
    SELECT
        TrangThaiID,
        MaTrangThai,
        TenTrangThai,
        COUNT_BIG(*) AS SoLuong,
        CAST(COUNT_BIG(*) * 100.0 / NULLIF((SELECT COUNT_BIG(*) FROM #FilteredDevice), 0) AS DECIMAL(7, 2)) AS TyLe
    FROM #FilteredDevice
    GROUP BY TrangThaiID, MaTrangThai, TenTrangThai
    ORDER BY SoLuong DESC, TenTrangThai;

    /* 2. Theo chủng loại */
    SELECT
        ChungLoaiID,
        MaChungLoai,
        TenChungLoai,
        COUNT_BIG(*) AS SoLuong,
        CAST(COUNT_BIG(*) * 100.0 / NULLIF((SELECT COUNT_BIG(*) FROM #FilteredDevice), 0) AS DECIMAL(7, 2)) AS TyLe
    FROM #FilteredDevice
    GROUP BY ChungLoaiID, MaChungLoai, TenChungLoai
    ORDER BY SoLuong DESC, TenChungLoai;

    /* 3. Top khoa/phòng */
    SELECT TOP (15)
        ISNULL(DonViID, 0) AS DonViID,
        MaDonVi,
        TenDonVi,
        COUNT_BIG(*) AS SoLuong,
        ISNULL(SUM(CASE WHEN MaTrangThai = 'IN_USE' THEN 1 ELSE 0 END), 0) AS DangSuDung,
        ISNULL(SUM(CASE WHEN MaTrangThai IN ('MAINTENANCE', 'REPAIR') THEN 1 ELSE 0 END), 0) AS CanXuLy
    FROM #FilteredDevice
    GROUP BY DonViID, MaDonVi, TenDonVi
    ORDER BY SoLuong DESC, TenDonVi;

    /* Tập hoạt động đã lọc theo thiết bị và thời gian */
    CREATE TABLE #Activity
    (
        ActivityKey NVARCHAR(80) NOT NULL,
        ActivityDate DATETIME2(0) NOT NULL,
        ActivityType VARCHAR(30) NOT NULL,
        SoPhieu NVARCHAR(30) NULL,
        TrangThaiPhieu VARCHAR(20) NULL,
        NguoiLienQuan NVARCHAR(255) NULL,
        SoLuongThietBi BIGINT NOT NULL
    );

    INSERT INTO #Activity(ActivityKey, ActivityDate, ActivityType, SoPhieu, TrangThaiPhieu, NguoiLienQuan, SoLuongThietBi)
    SELECT
        N'PTB-' + CONVERT(NVARCHAR(30), p.PhieuID),
        p.NgayPhieu,
        p.LoaiPhieu,
        p.SoPhieu,
        p.TrangThaiPhieu,
        ISNULL(nv.HoTen, N''),
        COUNT_BIG(DISTINCT d.ThietBiID)
    FROM itam.PhieuThietBi AS p
    INNER JOIN itam.PhieuThietBiChiTiet AS d
        ON d.PhieuID = p.PhieuID
    INNER JOIN #FilteredDevice AS fd
        ON fd.ThietBiID = d.ThietBiID
    LEFT JOIN itam.NhanVien AS nv
        ON nv.NhanVienID = p.NguoiSuDungID
    WHERE p.NgayPhieu >= @TuNgay
      AND p.NgayPhieu < DATEADD(DAY, 1, @DenNgay)
    GROUP BY p.PhieuID, p.NgayPhieu, p.LoaiPhieu, p.SoPhieu, p.TrangThaiPhieu, nv.HoTen;

    INSERT INTO #Activity(ActivityKey, ActivityDate, ActivityType, SoPhieu, TrangThaiPhieu, NguoiLienQuan, SoLuongThietBi)
    SELECT
        N'GNVT-' + CONVERT(NVARCHAR(30), g.PhieuGhiNhanID),
        g.NgayGhiNhan,
        'GHI_NHAN_VI_TRI',
        g.SoPhieu,
        g.TrangThaiPhieu,
        ISNULL(nv.HoTen, N''),
        COUNT_BIG(DISTINCT d.ThietBiID)
    FROM itam.PhieuGhiNhanViTri AS g
    INNER JOIN itam.PhieuGhiNhanViTriChiTiet AS d
        ON d.PhieuGhiNhanID = g.PhieuGhiNhanID
    INNER JOIN #FilteredDevice AS fd
        ON fd.ThietBiID = d.ThietBiID
    LEFT JOIN itam.NhanVien AS nv
        ON nv.NhanVienID = g.NhanVienGhiNhanID
    WHERE g.NgayGhiNhan >= @TuNgay
      AND g.NgayGhiNhan < DATEADD(DAY, 1, @DenNgay)
    GROUP BY g.PhieuGhiNhanID, g.NgayGhiNhan, g.SoPhieu, g.TrangThaiPhieu, nv.HoTen;

    INSERT INTO #Activity(ActivityKey, ActivityDate, ActivityType, SoPhieu, TrangThaiPhieu, NguoiLienQuan, SoLuongThietBi)
    SELECT
        N'BT-' + CONVERT(NVARCHAR(30), b.BaoTriID),
        b.NgayBaoTri,
        'BAO_TRI',
        b.SoPhieu,
        b.TrangThaiPhieu,
        ISNULL(nv.HoTen, N''),
        1
    FROM itam.BaoTriThietBi AS b
    INNER JOIN #FilteredDevice AS fd
        ON fd.ThietBiID = b.ThietBiID
    LEFT JOIN itam.NhanVien AS nv
        ON nv.NhanVienID = b.NhanVienBaoTriID
    WHERE b.NgayBaoTri >= @TuNgay
      AND b.NgayBaoTri < DATEADD(DAY, 1, @DenNgay);

    INSERT INTO #Activity(ActivityKey, ActivityDate, ActivityType, SoPhieu, TrangThaiPhieu, NguoiLienQuan, SoLuongThietBi)
    SELECT
        N'SC-' + CONVERT(NVARCHAR(30), s.SuCoID),
        s.NgaySuCo,
        'SU_CO',
        s.SoPhieu,
        s.TrangThaiPhieu,
        ISNULL(nv.HoTen, N''),
        1
    FROM itam.SuCoThietBi AS s
    INNER JOIN #FilteredDevice AS fd
        ON fd.ThietBiID = s.ThietBiID
    LEFT JOIN itam.NhanVien AS nv
        ON nv.NhanVienID = COALESCE(s.NhanVienTiepNhanID, s.NguoiBaoID)
    WHERE s.NgaySuCo >= @TuNgay
      AND s.NgaySuCo < DATEADD(DAY, 1, @DenNgay);

    INSERT INTO #Activity(ActivityKey, ActivityDate, ActivityType, SoPhieu, TrangThaiPhieu, NguoiLienQuan, SoLuongThietBi)
    SELECT
        N'TL-' + CONVERT(NVARCHAR(30), l.ThanhLyID),
        l.NgayDeXuat,
        'THANH_LY',
        l.SoPhieu,
        l.TrangThaiPhieu,
        ISNULL(nv.HoTen, N''),
        1
    FROM itam.ThanhLyThietBi AS l
    INNER JOIN #FilteredDevice AS fd
        ON fd.ThietBiID = l.ThietBiID
    LEFT JOIN itam.NhanVien AS nv
        ON nv.NhanVienID = l.NhanVienDeXuatID
    WHERE l.NgayDeXuat >= @TuNgay
      AND l.NgayDeXuat < DATEADD(DAY, 1, @DenNgay);

    /* 4. Xu hướng theo tháng */
    ;WITH MonthNumbers AS
    (
        SELECT TOP (DATEDIFF(MONTH, DATEFROMPARTS(YEAR(@TuNgay), MONTH(@TuNgay), 1), DATEFROMPARTS(YEAR(@DenNgay), MONTH(@DenNgay), 1)) + 1)
            ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1 AS N
        FROM sys.all_objects AS a
        CROSS JOIN sys.all_objects AS b
    ),
    Months AS
    (
        SELECT DATEADD(MONTH, N, DATEFROMPARTS(YEAR(@TuNgay), MONTH(@TuNgay), 1)) AS Thang
        FROM MonthNumbers
    )
    SELECT
        m.Thang,
        RIGHT('0' + CONVERT(VARCHAR(2), MONTH(m.Thang)), 2) + '/' + CONVERT(VARCHAR(4), YEAR(m.Thang)) AS ThangHienThi,
        ISNULL(SUM(CASE WHEN a.ActivityType = 'CAP_PHAT' THEN 1 ELSE 0 END), 0) AS CapPhat,
        ISNULL(SUM(CASE WHEN a.ActivityType = 'THU_HOI' THEN 1 ELSE 0 END), 0) AS ThuHoi,
        ISNULL(SUM(CASE WHEN a.ActivityType = 'GHI_NHAN_VI_TRI' THEN 1 ELSE 0 END), 0) AS GhiNhanViTri,
        ISNULL(SUM(CASE WHEN a.ActivityType = 'BAO_TRI' THEN 1 ELSE 0 END), 0) AS BaoTri,
        ISNULL(SUM(CASE WHEN a.ActivityType = 'SU_CO' THEN 1 ELSE 0 END), 0) AS SuCo,
        ISNULL(SUM(CASE WHEN a.ActivityType = 'THANH_LY' THEN 1 ELSE 0 END), 0) AS ThanhLy
    FROM Months AS m
    LEFT JOIN #Activity AS a
        ON a.ActivityDate >= m.Thang
       AND a.ActivityDate < DATEADD(MONTH, 1, m.Thang)
    GROUP BY m.Thang
    ORDER BY m.Thang;

    /* 5. Phân nhóm lịch bảo trì */
    ;WITH Buckets AS
    (
        SELECT 1 AS ThuTu, 'OVERDUE' AS MaBucket, N'Quá hạn' AS TenBucket
        UNION ALL SELECT 2, 'DUE_7', N'Trong 7 ngày'
        UNION ALL SELECT 3, 'DUE_30', N'Trong 30 ngày'
        UNION ALL SELECT 4, 'LATER', N'Trên 30 ngày'
        UNION ALL SELECT 5, 'NO_PLAN', N'Chưa cấu hình'
    )
    SELECT
        b.MaBucket,
        b.TenBucket,
        COUNT_BIG(fd.ThietBiID) AS SoLuong
    FROM Buckets AS b
    LEFT JOIN #FilteredDevice AS fd
        ON fd.BaoTriBucket = b.MaBucket
    GROUP BY b.ThuTu, b.MaBucket, b.TenBucket
    ORDER BY b.ThuTu;

    /* 6. Chi tiết thiết bị và chỉ báo rủi ro */
    SELECT
        fd.ThietBiID,
        fd.MaThietBi,
        fd.TenThietBi,
        fd.ServiceTag,
        fd.TenChungLoai,
        fd.TenTrangThai,
        fd.TenTinhTrang,
        fd.TenDonVi,
        fd.TenToaNha,
        fd.TenPhong,
        fd.HoTen,
        fd.ViTriHienTaiText,
        fd.NgayNhapKho,
        fd.NgayHetBaoHanh,
        fd.NgayBaoTriKeTiep,
        ISNULL(sc.SoSuCo12Thang, 0) AS SoSuCo12Thang,
        CASE
            WHEN fd.BaoTriBucket = 'OVERDUE' THEN N'Quá hạn bảo trì'
            WHEN fd.MaTrangThai IN ('MAINTENANCE', 'REPAIR') THEN N'Đang bảo trì/sửa chữa'
            WHEN fd.NgayHetBaoHanh IS NOT NULL AND fd.NgayHetBaoHanh < CONVERT(DATE, GETDATE()) THEN N'Hết bảo hành'
            WHEN fd.NgayHetBaoHanh IS NOT NULL AND fd.NgayHetBaoHanh <= DATEADD(DAY, 30, CONVERT(DATE, GETDATE())) THEN N'Sắp hết bảo hành'
            WHEN fd.DonViID IS NULL OR fd.PhongID IS NULL OR fd.NhanVienHienTaiID IS NULL THEN N'Chưa đủ vị trí/người dùng'
            WHEN ISNULL(sc.SoSuCo12Thang, 0) > 0 THEN N'Có sự cố trong 12 tháng'
            ELSE N'Bình thường'
        END AS CanhBao
    FROM #FilteredDevice AS fd
    OUTER APPLY
    (
        SELECT COUNT_BIG(*) AS SoSuCo12Thang
        FROM itam.SuCoThietBi AS s
        WHERE s.ThietBiID = fd.ThietBiID
          AND s.NgaySuCo >= DATEADD(MONTH, -12, CONVERT(DATE, GETDATE()))
    ) AS sc
    ORDER BY
        CASE
            WHEN fd.BaoTriBucket = 'OVERDUE' THEN 1
            WHEN fd.MaTrangThai IN ('MAINTENANCE', 'REPAIR') THEN 2
            WHEN fd.NgayHetBaoHanh IS NOT NULL AND fd.NgayHetBaoHanh <= DATEADD(DAY, 30, CONVERT(DATE, GETDATE())) THEN 3
            WHEN fd.DonViID IS NULL OR fd.PhongID IS NULL OR fd.NhanVienHienTaiID IS NULL THEN 4
            WHEN ISNULL(sc.SoSuCo12Thang, 0) > 0 THEN 5
            ELSE 9
        END,
        fd.MaThietBi;

    /* 7. Hoạt động gần nhất trong khoảng thời gian */
    SELECT TOP (50)
        SoPhieu,
        ActivityType AS LoaiPhieu,
        ActivityDate AS NgayPhieu,
        TrangThaiPhieu,
        NguoiLienQuan,
        SoLuongThietBi
    FROM #Activity
    ORDER BY ActivityDate DESC, ActivityKey DESC;
END;
GO

/* =========================================================
   v1.9.0 - Tệp đính kèm qua FTP
   ========================================================= */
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
