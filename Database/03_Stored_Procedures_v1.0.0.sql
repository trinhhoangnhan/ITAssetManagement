/*
    IT ASSET MANAGEMENT - STORED PROCEDURES
    Version: 1.0.0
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

/* ========================= TÀI KHOẢN ========================= */
CREATE OR ALTER PROCEDURE itam.usp_TaiKhoan_GetAll @IncludeInactive BIT=0
AS
BEGIN SET NOCOUNT ON;
 SELECT t.TaiKhoanID,t.NhanVienID,nv.MaNhanVien,nv.HoTen,t.LoaiTaiKhoan,t.TenDangNhap,t.TenHienThi,t.TenMien,t.Email,t.IsActive,t.GhiChu
 FROM itam.TaiKhoanNguoiDung t LEFT JOIN itam.NhanVien nv ON nv.NhanVienID=t.NhanVienID
 WHERE @IncludeInactive=1 OR t.IsActive=1 ORDER BY t.LoaiTaiKhoan,t.TenDangNhap;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_TaiKhoan_Save
 @TaiKhoanID BIGINT=0,@NhanVienID BIGINT=NULL,@LoaiTaiKhoan VARCHAR(20),@TenDangNhap NVARCHAR(150),@TenHienThi NVARCHAR(255)=NULL,
 @TenMien NVARCHAR(150)=NULL,@Email NVARCHAR(255)=NULL,@IsActive BIT=1,@GhiChu NVARCHAR(1000)=NULL
AS
BEGIN SET NOCOUNT ON;
 SET @LoaiTaiKhoan=UPPER(LTRIM(RTRIM(@LoaiTaiKhoan))); SET @TenDangNhap=LTRIM(RTRIM(@TenDangNhap));
 IF EXISTS(SELECT 1 FROM itam.TaiKhoanNguoiDung WHERE LoaiTaiKhoan=@LoaiTaiKhoan AND TenDangNhap=@TenDangNhap AND ISNULL(TenMien,N'')=ISNULL(@TenMien,N'') AND TaiKhoanID<>ISNULL(@TaiKhoanID,0)) THROW 50013,N'Tài khoản đã tồn tại.',1;
 IF ISNULL(@TaiKhoanID,0)=0 BEGIN INSERT itam.TaiKhoanNguoiDung(NhanVienID,LoaiTaiKhoan,TenDangNhap,TenHienThi,TenMien,Email,IsActive,GhiChu,NguonDuLieu) VALUES(@NhanVienID,@LoaiTaiKhoan,@TenDangNhap,@TenHienThi,@TenMien,@Email,@IsActive,@GhiChu,N'WINFORM'); SET @TaiKhoanID=SCOPE_IDENTITY(); END
 ELSE UPDATE itam.TaiKhoanNguoiDung SET NhanVienID=@NhanVienID,LoaiTaiKhoan=@LoaiTaiKhoan,TenDangNhap=@TenDangNhap,TenHienThi=@TenHienThi,TenMien=@TenMien,Email=@Email,IsActive=@IsActive,GhiChu=@GhiChu,UpdatedDate=SYSUTCDATETIME() WHERE TaiKhoanID=@TaiKhoanID;
 SELECT @TaiKhoanID;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_TaiKhoan_Delete @TaiKhoanID BIGINT AS BEGIN SET NOCOUNT ON; UPDATE itam.TaiKhoanNguoiDung SET IsActive=0,UpdatedDate=SYSUTCDATETIME() WHERE TaiKhoanID=@TaiKhoanID; END;
GO

/* ========================= THIẾT BỊ ========================= */
CREATE OR ALTER PROCEDURE itam.usp_ThietBi_Search
 @Keyword NVARCHAR(200)=NULL,@ChungLoaiID INT=NULL,@TrangThaiID SMALLINT=NULL,@IncludeInactive BIT=0
AS
BEGIN
 SET NOCOUNT ON; SET @Keyword=NULLIF(LTRIM(RTRIM(@Keyword)),N'');
 SELECT tb.ThietBiID,tb.MaThietBi,tb.TenThietBi,cl.TenChungLoai,h.TenHang,m.TenModel,tb.SoSerial,tb.ServiceTag,
        tt.TenTrangThai,tg.TenTinhTrang,nv.HoTen AS NguoiSuDungHienTai,dv.TenDonVi,p.TenPhong,tb.ViTriHienTaiText,
        tb.NgayMua,tb.NgayHetBaoHanh,tb.IsActive,tb.RowVersion
 FROM itam.ThietBi tb JOIN itam.ChungLoaiThietBi cl ON cl.ChungLoaiID=tb.ChungLoaiID
 JOIN itam.TrangThaiThietBi tt ON tt.TrangThaiID=tb.TrangThaiID
 LEFT JOIN itam.TinhTrangThietBi tg ON tg.TinhTrangID=tb.TinhTrangID LEFT JOIN itam.HangSanXuat h ON h.HangSanXuatID=tb.HangSanXuatID
 LEFT JOIN itam.ModelThietBi m ON m.ModelID=tb.ModelID LEFT JOIN itam.NhanVien nv ON nv.NhanVienID=tb.NhanVienHienTaiID
 LEFT JOIN itam.DonVi dv ON dv.DonViID=tb.DonViHienTaiID LEFT JOIN itam.Phong p ON p.PhongID=tb.PhongHienTaiID
 WHERE (@IncludeInactive=1 OR tb.IsActive=1) AND (@ChungLoaiID IS NULL OR tb.ChungLoaiID=@ChungLoaiID) AND (@TrangThaiID IS NULL OR tb.TrangThaiID=@TrangThaiID)
 AND (@Keyword IS NULL OR tb.MaThietBi LIKE N'%'+@Keyword+N'%' OR tb.TenThietBi LIKE N'%'+@Keyword+N'%' OR tb.SoSerial LIKE N'%'+@Keyword+N'%' OR tb.ServiceTag LIKE N'%'+@Keyword+N'%' OR nv.HoTen LIKE N'%'+@Keyword+N'%')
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
 @SoSerial NVARCHAR(150)=NULL,@ServiceTag NVARCHAR(150)=NULL,@MoTaCauHinh NVARCHAR(2000)=NULL,@NgayNhapKho DATE=NULL,@NgayMua DATE=NULL,
 @BaoHanhThang SMALLINT=NULL,@NgayHetBaoHanh DATE=NULL,@TrangThaiID SMALLINT,@TinhTrangID SMALLINT=NULL,@NhanVienHienTaiID BIGINT=NULL,
 @DonViHienTaiID INT=NULL,@PhongHienTaiID INT=NULL,@ViTriHienTaiText NVARCHAR(500)=NULL,@NgayBanGiaoHienTai DATE=NULL,
 @GhiChu NVARCHAR(2000)=NULL,@IsActive BIT=1,@RowVersion BINARY(8)=NULL,@UserName NVARCHAR(100)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SET @MaThietBi=UPPER(LTRIM(RTRIM(@MaThietBi))); SET @SoSerial=NULLIF(LTRIM(RTRIM(@SoSerial)),N''); SET @ServiceTag=NULLIF(LTRIM(RTRIM(@ServiceTag)),N'');
 IF EXISTS(SELECT 1 FROM itam.ThietBi WHERE MaThietBi=@MaThietBi AND ThietBiID<>ISNULL(@ThietBiID,0)) THROW 50020,N'Mã thiết bị đã tồn tại.',1;
 IF @SoSerial IS NOT NULL AND EXISTS(SELECT 1 FROM itam.ThietBi WHERE SoSerial=@SoSerial AND ThietBiID<>ISNULL(@ThietBiID,0)) THROW 50021,N'Số serial đã tồn tại.',1;
 IF @ServiceTag IS NOT NULL AND EXISTS(SELECT 1 FROM itam.ThietBi WHERE ServiceTag=@ServiceTag AND ThietBiID<>ISNULL(@ThietBiID,0)) THROW 50022,N'Service tag đã tồn tại.',1;
 IF @ModelID IS NOT NULL AND NOT EXISTS(SELECT 1 FROM itam.ModelThietBi WHERE ModelID=@ModelID AND ChungLoaiID=@ChungLoaiID) THROW 50023,N'Model không thuộc chủng loại đã chọn.',1;
 IF @PhongHienTaiID IS NOT NULL
 BEGIN
   IF @DonViHienTaiID IS NULL SELECT @DonViHienTaiID=DonViID FROM itam.Phong WHERE PhongID=@PhongHienTaiID;
 END
 IF ISNULL(@ThietBiID,0)=0
 BEGIN
   INSERT itam.ThietBi(MaThietBi,TenThietBi,ChungLoaiID,HangSanXuatID,ModelID,SoSerial,ServiceTag,MoTaCauHinh,NgayNhapKho,NgayMua,BaoHanhThang,NgayHetBaoHanh,TrangThaiID,TinhTrangID,NhanVienHienTaiID,DonViHienTaiID,PhongHienTaiID,ViTriHienTaiText,NgayBanGiaoHienTai,GhiChu,IsActive,NguonSheet,CreatedBy)
   VALUES(@MaThietBi,@TenThietBi,@ChungLoaiID,@HangSanXuatID,@ModelID,@SoSerial,@ServiceTag,@MoTaCauHinh,@NgayNhapKho,@NgayMua,@BaoHanhThang,@NgayHetBaoHanh,@TrangThaiID,@TinhTrangID,@NhanVienHienTaiID,@DonViHienTaiID,@PhongHienTaiID,@ViTriHienTaiText,@NgayBanGiaoHienTai,@GhiChu,@IsActive,N'WINFORM',@UserName);
   SET @ThietBiID=SCOPE_IDENTITY();
 END
 ELSE
 BEGIN
   IF @RowVersion IS NULL THROW 50024,N'Thiếu RowVersion để kiểm soát cập nhật đồng thời.',1;
   UPDATE itam.ThietBi SET MaThietBi=@MaThietBi,TenThietBi=@TenThietBi,ChungLoaiID=@ChungLoaiID,HangSanXuatID=@HangSanXuatID,ModelID=@ModelID,SoSerial=@SoSerial,ServiceTag=@ServiceTag,MoTaCauHinh=@MoTaCauHinh,NgayNhapKho=@NgayNhapKho,NgayMua=@NgayMua,BaoHanhThang=@BaoHanhThang,NgayHetBaoHanh=@NgayHetBaoHanh,TrangThaiID=@TrangThaiID,TinhTrangID=@TinhTrangID,NhanVienHienTaiID=@NhanVienHienTaiID,DonViHienTaiID=@DonViHienTaiID,PhongHienTaiID=@PhongHienTaiID,ViTriHienTaiText=@ViTriHienTaiText,NgayBanGiaoHienTai=@NgayBanGiaoHienTai,GhiChu=@GhiChu,IsActive=@IsActive,UpdatedDate=SYSUTCDATETIME(),UpdatedBy=@UserName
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
 @DomainName NVARCHAR(150)=NULL,@IsDomainJoined BIT=NULL,@CheDoCapIP VARCHAR(20)=NULL,@TaiKhoanDangNhapID BIGINT=NULL,@GhiChu NVARCHAR(1000)=NULL
AS
BEGIN SET NOCOUNT ON;
 IF @TenMayTinh IS NULL AND @CPUText IS NULL AND @RAM_GB IS NULL AND @RAMText IS NULL AND @Storage_GB IS NULL AND @StorageText IS NULL AND @OSName IS NULL AND @OSVersion IS NULL AND @DomainName IS NULL AND @IsDomainJoined IS NULL AND @CheDoCapIP IS NULL AND @TaiKhoanDangNhapID IS NULL AND @GhiChu IS NULL
 BEGIN DELETE itam.ChiTietMayTinh WHERE ThietBiID=@ThietBiID; RETURN; END
 MERGE itam.ChiTietMayTinh AS t USING(SELECT @ThietBiID AS ThietBiID) s ON t.ThietBiID=s.ThietBiID
 WHEN MATCHED THEN UPDATE SET TenMayTinh=@TenMayTinh,CPUText=@CPUText,RAM_GB=@RAM_GB,RAMText=@RAMText,Storage_GB=@Storage_GB,StorageText=@StorageText,OSName=@OSName,OSVersion=@OSVersion,DomainName=@DomainName,IsDomainJoined=@IsDomainJoined,CheDoCapIP=@CheDoCapIP,TaiKhoanDangNhapID=@TaiKhoanDangNhapID,GhiChu=@GhiChu
 WHEN NOT MATCHED THEN INSERT(ThietBiID,TenMayTinh,CPUText,RAM_GB,RAMText,Storage_GB,StorageText,OSName,OSVersion,DomainName,IsDomainJoined,CheDoCapIP,TaiKhoanDangNhapID,GhiChu) VALUES(@ThietBiID,@TenMayTinh,@CPUText,@RAM_GB,@RAMText,@Storage_GB,@StorageText,@OSName,@OSVersion,@DomainName,@IsDomainJoined,@CheDoCapIP,@TaiKhoanDangNhapID,@GhiChu);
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

/* ========================= SINH TRẮC HỌC ========================= */
CREATE OR ALTER PROCEDURE itam.usp_SinhTracHoc_GetAll @IncludeInactive BIT=0
AS
BEGIN SET NOCOUNT ON;
 SELECT d.DangKyID,d.NhanVienID,nv.MaNhanVien,nv.HoTen,d.HeThong,d.ExternalUserID,d.MaNhanVienNguon,d.TenNhanVienNguon,d.DonViNguon,d.ChucDanhNguon,d.ViTri,d.DaDangKy,d.CanDangKy,d.TrangThaiNguon,d.GhiChu
 FROM itam.DangKySinhTracHoc d LEFT JOIN itam.NhanVien nv ON nv.NhanVienID=d.NhanVienID ORDER BY d.HeThong,d.TenNhanVienNguon;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_SinhTracHoc_Save
 @DangKyID BIGINT=0,@NhanVienID BIGINT=NULL,@HeThong VARCHAR(20),@ExternalUserID NVARCHAR(100)=NULL,@MaNhanVienNguon NVARCHAR(50)=NULL,
 @TenNhanVienNguon NVARCHAR(255)=NULL,@DonViNguon NVARCHAR(255)=NULL,@ChucDanhNguon NVARCHAR(255)=NULL,@ViTri NVARCHAR(255)=NULL,
 @DaDangKy BIT=0,@CanDangKy BIT=0,@TrangThaiNguon NVARCHAR(100)=NULL,@GhiChu NVARCHAR(1000)=NULL
AS
BEGIN SET NOCOUNT ON;
 SET @HeThong=UPPER(LTRIM(RTRIM(@HeThong)));
 IF @ExternalUserID IS NOT NULL AND EXISTS(SELECT 1 FROM itam.DangKySinhTracHoc WHERE HeThong=@HeThong AND ExternalUserID=@ExternalUserID AND DangKyID<>ISNULL(@DangKyID,0)) THROW 50030,N'Mã người dùng bên hệ thống sinh trắc học đã tồn tại.',1;
 IF ISNULL(@DangKyID,0)=0 BEGIN INSERT itam.DangKySinhTracHoc(NhanVienID,HeThong,ExternalUserID,MaNhanVienNguon,TenNhanVienNguon,DonViNguon,ChucDanhNguon,ViTri,DaDangKy,CanDangKy,TrangThaiNguon,GhiChu,NguonSheet) VALUES(@NhanVienID,@HeThong,@ExternalUserID,@MaNhanVienNguon,@TenNhanVienNguon,@DonViNguon,@ChucDanhNguon,@ViTri,@DaDangKy,@CanDangKy,@TrangThaiNguon,@GhiChu,N'WINFORM'); SET @DangKyID=SCOPE_IDENTITY(); END
 ELSE UPDATE itam.DangKySinhTracHoc SET NhanVienID=@NhanVienID,HeThong=@HeThong,ExternalUserID=@ExternalUserID,MaNhanVienNguon=@MaNhanVienNguon,TenNhanVienNguon=@TenNhanVienNguon,DonViNguon=@DonViNguon,ChucDanhNguon=@ChucDanhNguon,ViTri=@ViTri,DaDangKy=@DaDangKy,CanDangKy=@CanDangKy,TrangThaiNguon=@TrangThaiNguon,GhiChu=@GhiChu,UpdatedDate=SYSUTCDATETIME() WHERE DangKyID=@DangKyID;
 SELECT @DangKyID;
END;
GO
CREATE OR ALTER PROCEDURE itam.usp_SinhTracHoc_Delete @DangKyID BIGINT AS BEGIN SET NOCOUNT ON; DELETE itam.DangKySinhTracHoc WHERE DangKyID=@DangKyID; END;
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

PRINT N'Đã tạo đầy đủ stored procedure IT Asset Management v1.0.0.';
GO
