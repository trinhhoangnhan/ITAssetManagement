/*
    IT ASSET MANAGEMENT - DATABASE SCHEMA
    Target: Microsoft SQL Server 2017 or newer
    Purpose: Master data and current-state inventory only.
    Asset movement, handover, repair, maintenance and disposal history
    will be designed in a later phase.
*/

IF DB_ID(N'ITAssetManagement') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [ITAssetManagement]');
END;
GO

USE ITAssetManagement;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
GO

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'itam')
    EXEC(N'CREATE SCHEMA itam AUTHORIZATION dbo;');
GO

/* =========================================================
   1. ORGANIZATION / LOCATION MASTER DATA
   Only fields needed by the IT asset system are replicated.
   ========================================================= */

CREATE TABLE itam.ToaNha
(
    ToaNhaID           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_ToaNha PRIMARY KEY,
    MaToaNha           NVARCHAR(20) NOT NULL,
    TenToaNha          NVARCHAR(255) NOT NULL,
    GhiChu             NVARCHAR(1000) NULL,
    IsActive           BIT NOT NULL CONSTRAINT DF_itam_ToaNha_IsActive DEFAULT (1),
    NguonDuLieu        NVARCHAR(50) NULL,
    CreatedDate        DATETIME2(0) NOT NULL CONSTRAINT DF_itam_ToaNha_CreatedDate DEFAULT (SYSUTCDATETIME()),
    CreatedBy          NVARCHAR(100) NULL,
    UpdatedDate        DATETIME2(0) NULL,
    UpdatedBy          NVARCHAR(100) NULL,
    CONSTRAINT UQ_itam_ToaNha_Ma UNIQUE (MaToaNha)
);
GO

CREATE TABLE itam.DonVi
(
    DonViID            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_DonVi PRIMARY KEY,
    MaDonVi            NVARCHAR(50) NOT NULL,
    TenDonVi           NVARCHAR(255) NOT NULL,
    TenVietTat         NVARCHAR(100) NULL,
    MaBHYT             NVARCHAR(50) NULL,
    TenBHYT            NVARCHAR(255) NULL,
    MoTa               NVARCHAR(1000) NULL,
    IsActive           BIT NOT NULL CONSTRAINT DF_itam_DonVi_IsActive DEFAULT (1),
    NguonDuLieu        NVARCHAR(50) NULL,
    CreatedDate        DATETIME2(0) NOT NULL CONSTRAINT DF_itam_DonVi_CreatedDate DEFAULT (SYSUTCDATETIME()),
    CreatedBy          NVARCHAR(100) NULL,
    UpdatedDate        DATETIME2(0) NULL,
    UpdatedBy          NVARCHAR(100) NULL,
    CONSTRAINT UQ_itam_DonVi_Ma UNIQUE (MaDonVi)
);
GO

CREATE TABLE itam.DonViToaNha
(
    DonViID            INT NOT NULL,
    ToaNhaID           INT NOT NULL,
    IsPrimary          BIT NOT NULL CONSTRAINT DF_itam_DonViToaNha_IsPrimary DEFAULT (0),
    CONSTRAINT PK_itam_DonViToaNha PRIMARY KEY (DonViID, ToaNhaID),
    CONSTRAINT FK_itam_DonViToaNha_DonVi FOREIGN KEY (DonViID) REFERENCES itam.DonVi(DonViID),
    CONSTRAINT FK_itam_DonViToaNha_ToaNha FOREIGN KEY (ToaNhaID) REFERENCES itam.ToaNha(ToaNhaID)
);
GO

CREATE UNIQUE INDEX UX_itam_DonViToaNha_Primary
ON itam.DonViToaNha(DonViID)
WHERE IsPrimary = 1;
GO

CREATE TABLE itam.Phong
(
    PhongID            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_Phong PRIMARY KEY,
    MaPhong            NVARCHAR(50) NOT NULL,
    TenPhong           NVARCHAR(255) NOT NULL,
    DonViID            INT NULL,
    ToaNhaID           INT NULL,
    DiaDiem            NVARCHAR(500) NULL,
    LoaiPhongNguon     NVARCHAR(200) NULL,
    GhiChu             NVARCHAR(1000) NULL,
    IsActive           BIT NOT NULL CONSTRAINT DF_itam_Phong_IsActive DEFAULT (1),
    NguonDuLieu        NVARCHAR(50) NULL,
    CreatedDate        DATETIME2(0) NOT NULL CONSTRAINT DF_itam_Phong_CreatedDate DEFAULT (SYSUTCDATETIME()),
    CreatedBy          NVARCHAR(100) NULL,
    UpdatedDate        DATETIME2(0) NULL,
    UpdatedBy          NVARCHAR(100) NULL,
    CONSTRAINT UQ_itam_Phong_Ma UNIQUE (MaPhong),
    CONSTRAINT FK_itam_Phong_DonVi FOREIGN KEY (DonViID) REFERENCES itam.DonVi(DonViID),
    CONSTRAINT FK_itam_Phong_ToaNha FOREIGN KEY (ToaNhaID) REFERENCES itam.ToaNha(ToaNhaID)
);
GO

CREATE INDEX IX_itam_Phong_DonViID ON itam.Phong(DonViID);
CREATE INDEX IX_itam_Phong_ToaNhaID ON itam.Phong(ToaNhaID);
GO

CREATE TABLE itam.NhanVien
(
    NhanVienID         BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_NhanVien PRIMARY KEY,
    MaNhanVien         NVARCHAR(50) NOT NULL,
    HoTen              NVARCHAR(255) NOT NULL,
    NgaySinh           DATE NULL,
    GioiTinh           TINYINT NULL,
    Email              NVARCHAR(255) NULL,
    SoDienThoai        NVARCHAR(30) NULL,
    MaChucVu           NVARCHAR(50) NULL,
    ChucDanh           NVARCHAR(255) NULL,
    IsActive           BIT NOT NULL CONSTRAINT DF_itam_NhanVien_IsActive DEFAULT (1),
    NguonDuLieu        NVARCHAR(50) NULL,
    CreatedDate        DATETIME2(0) NOT NULL CONSTRAINT DF_itam_NhanVien_CreatedDate DEFAULT (SYSUTCDATETIME()),
    CreatedBy          NVARCHAR(100) NULL,
    UpdatedDate        DATETIME2(0) NULL,
    UpdatedBy          NVARCHAR(100) NULL,
    CONSTRAINT UQ_itam_NhanVien_Ma UNIQUE (MaNhanVien),
    CONSTRAINT CK_itam_NhanVien_GioiTinh CHECK (GioiTinh IS NULL OR GioiTinh IN (1,2,3))
);
GO

CREATE INDEX IX_itam_NhanVien_HoTen ON itam.NhanVien(HoTen);
CREATE INDEX IX_itam_NhanVien_Email ON itam.NhanVien(Email) WHERE Email IS NOT NULL;
GO

CREATE TABLE itam.NhanVienDonVi
(
    NhanVienID         BIGINT NOT NULL,
    DonViID            INT NOT NULL,
    IsPrimary          BIT NOT NULL CONSTRAINT DF_itam_NhanVienDonVi_IsPrimary DEFAULT (0),
    TuNgay             DATE NULL,
    DenNgay            DATE NULL,
    CONSTRAINT PK_itam_NhanVienDonVi PRIMARY KEY (NhanVienID, DonViID),
    CONSTRAINT FK_itam_NhanVienDonVi_NhanVien FOREIGN KEY (NhanVienID) REFERENCES itam.NhanVien(NhanVienID),
    CONSTRAINT FK_itam_NhanVienDonVi_DonVi FOREIGN KEY (DonViID) REFERENCES itam.DonVi(DonViID),
    CONSTRAINT CK_itam_NhanVienDonVi_Date CHECK (DenNgay IS NULL OR TuNgay IS NULL OR DenNgay >= TuNgay)
);
GO

CREATE UNIQUE INDEX UX_itam_NhanVienDonVi_Primary
ON itam.NhanVienDonVi(NhanVienID)
WHERE IsPrimary = 1 AND DenNgay IS NULL;
GO

/* =========================================================
   2. DEVICE CATALOGS
   ========================================================= */

CREATE TABLE itam.ChungLoaiThietBi
(
    ChungLoaiID        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_ChungLoaiThietBi PRIMARY KEY,
    MaChungLoai        VARCHAR(30) NOT NULL,
    TenChungLoai       NVARCHAR(150) NOT NULL,
    TienToMaTaiSan     VARCHAR(20) NULL,
    LaMayTinh          BIT NOT NULL CONSTRAINT DF_itam_ChungLoai_LaMayTinh DEFAULT (0),
    LaThietBiHienThi   BIT NOT NULL CONSTRAINT DF_itam_ChungLoai_LaHienThi DEFAULT (0),
    CoKetNoiMang       BIT NOT NULL CONSTRAINT DF_itam_ChungLoai_CoMang DEFAULT (0),
    IsActive           BIT NOT NULL CONSTRAINT DF_itam_ChungLoai_IsActive DEFAULT (1),
    ThuTu              INT NOT NULL CONSTRAINT DF_itam_ChungLoai_ThuTu DEFAULT (0),
    CONSTRAINT UQ_itam_ChungLoai_Ma UNIQUE (MaChungLoai)
);
GO

CREATE TABLE itam.HangSanXuat
(
    HangSanXuatID      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_HangSanXuat PRIMARY KEY,
    MaHang             VARCHAR(30) NULL,
    TenHang            NVARCHAR(150) NOT NULL,
    IsActive           BIT NOT NULL CONSTRAINT DF_itam_HangSanXuat_IsActive DEFAULT (1),
    CONSTRAINT UQ_itam_HangSanXuat_Ten UNIQUE (TenHang)
);
GO

CREATE TABLE itam.ModelThietBi
(
    ModelID            BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_ModelThietBi PRIMARY KEY,
    ChungLoaiID        INT NOT NULL,
    HangSanXuatID      INT NULL,
    MaModel            NVARCHAR(150) NULL,
    TenModel           NVARCHAR(255) NOT NULL,
    MoTa               NVARCHAR(2000) NULL,
    BaoHanhMacDinhThang SMALLINT NULL,
    ThongSoJson        NVARCHAR(MAX) NULL,
    IsActive           BIT NOT NULL CONSTRAINT DF_itam_ModelThietBi_IsActive DEFAULT (1),
    CreatedDate        DATETIME2(0) NOT NULL CONSTRAINT DF_itam_ModelThietBi_CreatedDate DEFAULT (SYSUTCDATETIME()),
    UpdatedDate        DATETIME2(0) NULL,
    CONSTRAINT FK_itam_ModelThietBi_ChungLoai FOREIGN KEY (ChungLoaiID) REFERENCES itam.ChungLoaiThietBi(ChungLoaiID),
    CONSTRAINT FK_itam_ModelThietBi_Hang FOREIGN KEY (HangSanXuatID) REFERENCES itam.HangSanXuat(HangSanXuatID),
    CONSTRAINT CK_itam_ModelThietBi_BaoHanh CHECK (BaoHanhMacDinhThang IS NULL OR BaoHanhMacDinhThang >= 0),
    CONSTRAINT CK_itam_ModelThietBi_Json CHECK (ThongSoJson IS NULL OR ISJSON(ThongSoJson) = 1)
);
GO

CREATE INDEX IX_itam_ModelThietBi_ChungLoai ON itam.ModelThietBi(ChungLoaiID);
CREATE INDEX IX_itam_ModelThietBi_Hang ON itam.ModelThietBi(HangSanXuatID);
GO

CREATE TABLE itam.TrangThaiThietBi
(
    TrangThaiID        SMALLINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_TrangThaiThietBi PRIMARY KEY,
    MaTrangThai        VARCHAR(30) NOT NULL,
    TenTrangThai       NVARCHAR(150) NOT NULL,
    IsTerminal         BIT NOT NULL CONSTRAINT DF_itam_TrangThai_IsTerminal DEFAULT (0),
    ThuTu              INT NOT NULL CONSTRAINT DF_itam_TrangThai_ThuTu DEFAULT (0),
    IsActive           BIT NOT NULL CONSTRAINT DF_itam_TrangThai_IsActive DEFAULT (1),
    CONSTRAINT UQ_itam_TrangThai_Ma UNIQUE (MaTrangThai)
);
GO

CREATE TABLE itam.TinhTrangThietBi
(
    TinhTrangID        SMALLINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_TinhTrangThietBi PRIMARY KEY,
    MaTinhTrang        VARCHAR(30) NOT NULL,
    TenTinhTrang       NVARCHAR(150) NOT NULL,
    ThuTu              INT NOT NULL CONSTRAINT DF_itam_TinhTrang_ThuTu DEFAULT (0),
    IsActive           BIT NOT NULL CONSTRAINT DF_itam_TinhTrang_IsActive DEFAULT (1),
    CONSTRAINT UQ_itam_TinhTrang_Ma UNIQUE (MaTinhTrang)
);
GO

/* =========================================================
   3. DEVICE MASTER - CURRENT STATE
   Current holder/location is kept here. Historical movement
   tables will be added in the next phase.
   ========================================================= */

CREATE TABLE itam.ThietBi
(
    ThietBiID          BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_ThietBi PRIMARY KEY,
    MaThietBi          NVARCHAR(50) NOT NULL,
    TenThietBi         NVARCHAR(255) NULL,
    ChungLoaiID        INT NOT NULL,
    HangSanXuatID      INT NULL,
    ModelID            BIGINT NULL,
    ServiceTag         NVARCHAR(320) NULL,
    MoTaCauHinh        NVARCHAR(2000) NULL,
    NgayNhapKho        DATE NULL,
    NgayMua            DATE NULL,
    BaoHanhThang       SMALLINT NULL,
    NgayHetBaoHanh     DATE NULL,
    TrangThaiID        SMALLINT NOT NULL,
    TinhTrangID        SMALLINT NULL,

    NhanVienHienTaiID  BIGINT NULL,
    DonViHienTaiID     INT NULL,
    PhongHienTaiID     INT NULL,
    ViTriHienTaiText   NVARCHAR(500) NULL,
    NgayBanGiaoHienTai DATE NULL,

    GhiChu             NVARCHAR(2000) NULL,
    IsActive           BIT NOT NULL CONSTRAINT DF_itam_ThietBi_IsActive DEFAULT (1),
    NguonSheet         NVARCHAR(100) NULL,
    DongNguon          INT NULL,
    CreatedDate        DATETIME2(0) NOT NULL CONSTRAINT DF_itam_ThietBi_CreatedDate DEFAULT (SYSUTCDATETIME()),
    CreatedBy          NVARCHAR(100) NULL,
    UpdatedDate        DATETIME2(0) NULL,
    UpdatedBy          NVARCHAR(100) NULL,
    RowVersion         ROWVERSION NOT NULL,

    CONSTRAINT UQ_itam_ThietBi_Ma UNIQUE (MaThietBi),
    CONSTRAINT FK_itam_ThietBi_ChungLoai FOREIGN KEY (ChungLoaiID) REFERENCES itam.ChungLoaiThietBi(ChungLoaiID),
    CONSTRAINT FK_itam_ThietBi_Hang FOREIGN KEY (HangSanXuatID) REFERENCES itam.HangSanXuat(HangSanXuatID),
    CONSTRAINT FK_itam_ThietBi_Model FOREIGN KEY (ModelID) REFERENCES itam.ModelThietBi(ModelID),
    CONSTRAINT FK_itam_ThietBi_TrangThai FOREIGN KEY (TrangThaiID) REFERENCES itam.TrangThaiThietBi(TrangThaiID),
    CONSTRAINT FK_itam_ThietBi_TinhTrang FOREIGN KEY (TinhTrangID) REFERENCES itam.TinhTrangThietBi(TinhTrangID),
    CONSTRAINT FK_itam_ThietBi_NhanVien FOREIGN KEY (NhanVienHienTaiID) REFERENCES itam.NhanVien(NhanVienID),
    CONSTRAINT FK_itam_ThietBi_DonVi FOREIGN KEY (DonViHienTaiID) REFERENCES itam.DonVi(DonViID),
    CONSTRAINT FK_itam_ThietBi_Phong FOREIGN KEY (PhongHienTaiID) REFERENCES itam.Phong(PhongID),
    CONSTRAINT CK_itam_ThietBi_BaoHanh CHECK (BaoHanhThang IS NULL OR BaoHanhThang >= 0),
    CONSTRAINT CK_itam_ThietBi_Dates CHECK (NgayHetBaoHanh IS NULL OR NgayMua IS NULL OR NgayHetBaoHanh >= NgayMua)
);
GO

CREATE UNIQUE INDEX UX_itam_ThietBi_ServiceTag
ON itam.ThietBi(ServiceTag)
WHERE ServiceTag IS NOT NULL;
GO

CREATE INDEX IX_itam_ThietBi_ChungLoai ON itam.ThietBi(ChungLoaiID);
CREATE INDEX IX_itam_ThietBi_TrangThai ON itam.ThietBi(TrangThaiID);
CREATE INDEX IX_itam_ThietBi_NhanVien ON itam.ThietBi(NhanVienHienTaiID);
CREATE INDEX IX_itam_ThietBi_DonVi ON itam.ThietBi(DonViHienTaiID);
CREATE INDEX IX_itam_ThietBi_Phong ON itam.ThietBi(PhongHienTaiID);
GO

CREATE TABLE itam.ChiTietMayTinh
(
    ThietBiID          BIGINT NOT NULL CONSTRAINT PK_itam_ChiTietMayTinh PRIMARY KEY,
    TenMayTinh         NVARCHAR(100) NULL,
    CPUText            NVARCHAR(500) NULL,
    RAM_GB             DECIMAL(10,2) NULL,
    RAMText            NVARCHAR(100) NULL,
    Storage_GB         DECIMAL(12,2) NULL,
    StorageText        NVARCHAR(200) NULL,
    OSName             NVARCHAR(200) NULL,
    OSVersion          NVARCHAR(200) NULL,
    DomainName         NVARCHAR(150) NULL,
    IsDomainJoined     BIT NULL,
    CheDoCapIP         VARCHAR(20) NULL,
    GhiChu             NVARCHAR(1000) NULL,
    CONSTRAINT FK_itam_ChiTietMayTinh_ThietBi FOREIGN KEY (ThietBiID) REFERENCES itam.ThietBi(ThietBiID),
    CONSTRAINT CK_itam_ChiTietMayTinh_IPMode CHECK (CheDoCapIP IS NULL OR CheDoCapIP IN ('DHCP','STATIC','OTHER'))
);
GO

CREATE TABLE itam.ChiTietManHinh
(
    ThietBiID          BIGINT NOT NULL CONSTRAINT PK_itam_ChiTietManHinh PRIMARY KEY,
    KichThuocInch      DECIMAL(8,2) NULL,
    DoPhanGiai         NVARCHAR(100) NULL,
    CongKetNoi         NVARCHAR(255) NULL,
    GhiChu             NVARCHAR(1000) NULL,
    CONSTRAINT FK_itam_ChiTietManHinh_ThietBi FOREIGN KEY (ThietBiID) REFERENCES itam.ThietBi(ThietBiID),
    CONSTRAINT CK_itam_ChiTietManHinh_Size CHECK (KichThuocInch IS NULL OR KichThuocInch > 0)
);
GO

CREATE TABLE itam.CardMang
(
    CardMangID         BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_CardMang PRIMARY KEY,
    ThietBiID          BIGINT NOT NULL,
    LoaiCard           VARCHAR(20) NOT NULL,
    MacAddress         VARCHAR(30) NULL,
    IPAddress          VARCHAR(50) NULL,
    IsDHCP             BIT NULL,
    IsPrimary          BIT NOT NULL CONSTRAINT DF_itam_CardMang_IsPrimary DEFAULT (0),
    GhiChu             NVARCHAR(500) NULL,
    CONSTRAINT FK_itam_CardMang_ThietBi FOREIGN KEY (ThietBiID) REFERENCES itam.ThietBi(ThietBiID),
    CONSTRAINT CK_itam_CardMang_Loai CHECK (LoaiCard IN ('LAN','WIFI','OTHER'))
);
GO

CREATE UNIQUE INDEX UX_itam_CardMang_MAC
ON itam.CardMang(MacAddress)
WHERE MacAddress IS NOT NULL;
GO

CREATE INDEX IX_itam_CardMang_ThietBiID ON itam.CardMang(ThietBiID);
GO

/* Generic attributes for GPU, converter, UPS capacity or future device types. */
CREATE TABLE itam.ThuocTinhThietBi
(
    ThietBiID          BIGINT NOT NULL,
    MaThuocTinh        VARCHAR(50) NOT NULL,
    TenThuocTinh       NVARCHAR(150) NOT NULL,
    GiaTriChuoi        NVARCHAR(1000) NULL,
    GiaTriSo           DECIMAL(18,4) NULL,
    GiaTriNgay         DATE NULL,
    GiaTriBit          BIT NULL,
    DonViTinh          NVARCHAR(50) NULL,
    ThuTu              INT NOT NULL CONSTRAINT DF_itam_ThuocTinhThietBi_ThuTu DEFAULT (0),
    CONSTRAINT PK_itam_ThuocTinhThietBi PRIMARY KEY (ThietBiID, MaThuocTinh),
    CONSTRAINT FK_itam_ThuocTinhThietBi_ThietBi FOREIGN KEY (ThietBiID) REFERENCES itam.ThietBi(ThietBiID),
    CONSTRAINT CK_itam_ThuocTinhThietBi_OneValue CHECK
    (
        (CASE WHEN GiaTriChuoi IS NULL THEN 0 ELSE 1 END) +
        (CASE WHEN GiaTriSo IS NULL THEN 0 ELSE 1 END) +
        (CASE WHEN GiaTriNgay IS NULL THEN 0 ELSE 1 END) +
        (CASE WHEN GiaTriBit IS NULL THEN 0 ELSE 1 END) <= 1
    )
);
GO

/* =========================================================
   4. SOFTWARE / CONFIGURATION CHECKLIST
   LAPTOP SOFTWARE contains both software and configuration tasks.
   ========================================================= */

CREATE TABLE itam.HangMucCauHinh
(
    HangMucID          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_HangMucCauHinh PRIMARY KEY,
    MaHangMuc          VARCHAR(50) NOT NULL,
    TenHangMuc         NVARCHAR(200) NOT NULL,
    LoaiHangMuc        VARCHAR(20) NOT NULL,
    ChungLoaiID        INT NULL,
    IsActive           BIT NOT NULL CONSTRAINT DF_itam_HangMucCauHinh_IsActive DEFAULT (1),
    ThuTu              INT NOT NULL CONSTRAINT DF_itam_HangMucCauHinh_ThuTu DEFAULT (0),
    CONSTRAINT UQ_itam_HangMucCauHinh_Ma UNIQUE (MaHangMuc),
    CONSTRAINT FK_itam_HangMucCauHinh_ChungLoai FOREIGN KEY (ChungLoaiID) REFERENCES itam.ChungLoaiThietBi(ChungLoaiID),
    CONSTRAINT CK_itam_HangMucCauHinh_Loai CHECK (LoaiHangMuc IN ('SOFTWARE','CONFIG','CHECKLIST'))
);
GO

CREATE TABLE itam.ThietBiHangMucCauHinh
(
    ThietBiID          BIGINT NOT NULL,
    HangMucID          INT NOT NULL,
    TrangThai          VARCHAR(20) NOT NULL,
    PhienBan           NVARCHAR(100) NULL,
    NgayHoanThanh      DATE NULL,
    NguoiThucHienID    BIGINT NULL,
    GhiChu             NVARCHAR(1000) NULL,
    UpdatedDate        DATETIME2(0) NOT NULL CONSTRAINT DF_itam_ThietBiHangMuc_UpdatedDate DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_itam_ThietBiHangMuc PRIMARY KEY (ThietBiID, HangMucID),
    CONSTRAINT FK_itam_ThietBiHangMuc_ThietBi FOREIGN KEY (ThietBiID) REFERENCES itam.ThietBi(ThietBiID),
    CONSTRAINT FK_itam_ThietBiHangMuc_HangMuc FOREIGN KEY (HangMucID) REFERENCES itam.HangMucCauHinh(HangMucID),
    CONSTRAINT FK_itam_ThietBiHangMuc_NhanVien FOREIGN KEY (NguoiThucHienID) REFERENCES itam.NhanVien(NhanVienID),
    CONSTRAINT CK_itam_ThietBiHangMuc_Status CHECK (TrangThai IN ('PENDING','COMPLETED','NOT_REQUIRED','FAILED'))
);
GO

/* =========================================================
   5. INITIAL MASTER SEEDS
   ========================================================= */

INSERT INTO itam.ChungLoaiThietBi
    (MaChungLoai, TenChungLoai, TienToMaTaiSan, LaMayTinh, LaThietBiHienThi, CoKetNoiMang, ThuTu)
SELECT v.Ma, v.Ten, v.PrefixCode, v.IsComputer, v.IsDisplay, v.IsNetwork, v.SortOrder
FROM (VALUES
    ('LAPTOP',          N'Máy tính xách tay',             'LAP', 1, 0, 1, 10),
    ('DESKTOP',         N'Máy tính để bàn / CPU',         'CPU', 1, 0, 1, 20),
    ('MONITOR',         N'Màn hình máy tính',             'MNT', 0, 1, 0, 30),
    ('QMS_MONITOR',     N'Màn hình hệ thống gọi số QMS',  'QMS', 0, 1, 1, 40),
    ('MEETING_TV',      N'Tivi phòng họp',                'MTV', 0, 1, 1, 50),
    ('UPS',             N'Bộ lưu điện UPS',               'UPS', 0, 0, 0, 60),
    ('LASER_PRINTER',   N'Máy in văn phòng',              'PRT', 0, 0, 1, 70),
    ('BARCODE_PRINTER', N'Máy in mã vạch / vòng đeo tay', 'BCP', 0, 0, 1, 80),
    ('BARCODE_SCANNER', N'Máy quét mã vạch',              'SCN', 0, 0, 0, 90),
    ('GPU',             N'Card đồ họa',                   'GPU', 0, 0, 0, 100),
    ('CONVERTER',       N'Bộ chuyển đổi',                  'CVT', 0, 0, 1, 110),
    ('OTHER',           N'Thiết bị khác',                  'OTH', 0, 0, 0, 999)
) v(Ma, Ten, PrefixCode, IsComputer, IsDisplay, IsNetwork, SortOrder)
WHERE NOT EXISTS (SELECT 1 FROM itam.ChungLoaiThietBi x WHERE x.MaChungLoai = v.Ma);
GO

INSERT INTO itam.HangSanXuat(MaHang, TenHang)
SELECT v.Ma, v.Ten
FROM (VALUES
    ('DELL',      N'Dell'),
    ('HP',        N'HP'),
    ('LG',        N'LG'),
    ('APC',       N'APC'),
    ('BROTHER',   N'Brother'),
    ('ZEBRA',     N'Zebra'),
    ('VIEWSONIC', N'ViewSonic'),
    ('ASUS',      N'ASUS'),
    ('NVIDIA',    N'NVIDIA'),
    ('USR',       N'USR'),
    ('CUSTOM',    N'Customize')
) v(Ma, Ten)
WHERE NOT EXISTS (SELECT 1 FROM itam.HangSanXuat x WHERE x.TenHang = v.Ten);
GO

INSERT INTO itam.TrangThaiThietBi(MaTrangThai, TenTrangThai, IsTerminal, ThuTu)
SELECT v.Ma, v.Ten, v.IsTerminal, v.SortOrder
FROM (VALUES
    ('STOCK',       N'Tồn kho',                 0, 10),
    ('IN_USE',      N'Đang sử dụng',            0, 20),
    ('RESERVED',    N'Đã giữ chỗ',              0, 30),
    ('BORROWED',    N'Cho mượn',                0, 40),
    ('REPAIR',      N'Đang sửa chữa',           0, 50),
    ('MAINTENANCE', N'Đang bảo trì',            0, 60),
    ('LOST',        N'Mất / không tìm thấy',    1, 70),
    ('RETIRED',     N'Ngừng sử dụng',           1, 80),
    ('LIQUIDATED',  N'Đã thanh lý',             1, 90)
) v(Ma, Ten, IsTerminal, SortOrder)
WHERE NOT EXISTS (SELECT 1 FROM itam.TrangThaiThietBi x WHERE x.MaTrangThai = v.Ma);
GO

INSERT INTO itam.TinhTrangThietBi(MaTinhTrang, TenTinhTrang, ThuTu)
SELECT v.Ma, v.Ten, v.SortOrder
FROM (VALUES
    ('NEW',      N'Mới',              10),
    ('GOOD',     N'Tốt',              20),
    ('DEGRADED', N'Xuống cấp',        30),
    ('DAMAGED',  N'Hư hỏng',          40),
    ('UNKNOWN',  N'Chưa đánh giá',    999)
) v(Ma, Ten, SortOrder)
WHERE NOT EXISTS (SELECT 1 FROM itam.TinhTrangThietBi x WHERE x.MaTinhTrang = v.Ma);
GO

DECLARE @LaptopCategoryID INT = (SELECT ChungLoaiID FROM itam.ChungLoaiThietBi WHERE MaChungLoai = 'LAPTOP');

INSERT INTO itam.HangMucCauHinh(MaHangMuc, TenHangMuc, LoaiHangMuc, ChungLoaiID, ThuTu)
SELECT v.Ma, v.Ten, v.Loai, @LaptopCategoryID, v.SortOrder
FROM (VALUES
    ('OFFICE',            N'Microsoft Office',                  'SOFTWARE',  10),
    ('ZALO',              N'Zalo',                              'SOFTWARE',  20),
    ('FOXIT_PDF',         N'Foxit PDF',                         'SOFTWARE',  30),
    ('SEVEN_ZIP',         N'7-Zip',                             'SOFTWARE',  40),
    ('SHRINK_DISK',       N'Chia / thu nhỏ phân vùng ổ đĩa',   'CONFIG',    50),
    ('PRINTER_DRIVER',    N'Cài đặt máy in',                    'CONFIG',    60),
    ('SCANNER_DRIVER',    N'Cài đặt máy quét',                  'CONFIG',    70),
    ('OUTLOOK_LOGIN',     N'Đăng nhập Outlook',                 'CONFIG',    80),
    ('MAC_COLLECTED',     N'Đã thu thập địa chỉ MAC',           'CHECKLIST', 90),
    ('UNIKEY',            N'UniKey',                            'SOFTWARE',  100),
    ('LOCAL_USER_ADMIN',  N'Tạo tài khoản người dùng/Admin',    'CONFIG',    110),
    ('DOMAIN_JOIN',       N'Gia nhập Domain',                   'CONFIG',    120)
) v(Ma, Ten, Loai, SortOrder)
WHERE NOT EXISTS (SELECT 1 FROM itam.HangMucCauHinh x WHERE x.MaHangMuc = v.Ma);
GO

/* =========================================================
   6. VIEW FOR WINFORMS GRID / SEARCH SCREEN
   ========================================================= */

CREATE OR ALTER VIEW itam.vw_ThietBiTongHop
AS
SELECT
    tb.ThietBiID,
    tb.MaThietBi,
    tb.TenThietBi,
    cl.MaChungLoai,
    cl.TenChungLoai,
    hsx.TenHang,
    mdl.MaModel,
    mdl.TenModel,
    tb.ServiceTag,
    tt.MaTrangThai,
    tt.TenTrangThai,
    tg.MaTinhTrang,
    tg.TenTinhTrang,
    nv.MaNhanVien,
    nv.HoTen AS NguoiSuDungHienTai,
    dv.MaDonVi,
    dv.TenDonVi,
    p.MaPhong,
    p.TenPhong,
    tn.MaToaNha,
    tn.TenToaNha,
    tb.ViTriHienTaiText,
    tb.NgayNhapKho,
    tb.NgayMua,
    tb.NgayHetBaoHanh,
    tb.IsActive,
    tb.RowVersion
FROM itam.ThietBi tb
INNER JOIN itam.ChungLoaiThietBi cl ON cl.ChungLoaiID = tb.ChungLoaiID
INNER JOIN itam.TrangThaiThietBi tt ON tt.TrangThaiID = tb.TrangThaiID
LEFT JOIN itam.TinhTrangThietBi tg ON tg.TinhTrangID = tb.TinhTrangID
LEFT JOIN itam.HangSanXuat hsx ON hsx.HangSanXuatID = tb.HangSanXuatID
LEFT JOIN itam.ModelThietBi mdl ON mdl.ModelID = tb.ModelID
LEFT JOIN itam.NhanVien nv ON nv.NhanVienID = tb.NhanVienHienTaiID
LEFT JOIN itam.DonVi dv ON dv.DonViID = tb.DonViHienTaiID
LEFT JOIN itam.Phong p ON p.PhongID = tb.PhongHienTaiID
LEFT JOIN itam.ToaNha tn ON tn.ToaNhaID = p.ToaNhaID;
GO

/*
IMPORT NORMALIZATION RULES
1. Convert Excel serial dates to DATE before inserting.
2. Convert '', 'N/A', 'Pending' in Serial/Service Tag to NULL.
3. Normalize status:
   STOCK/Stock/IN STOCK <location> -> STOCK; move location text to ViTriHienTaiText.
   IN USE/IN USE <department> -> IN_USE; resolve department separately.
4. Do not import plaintext values from the LAPTOP.Administrator column.
5. Use MaNhanVien, MaDonVi, MaPhong and MaToaNha for matching; never match permanently by name.
6. USER ASSET updates current holder/location columns in itam.ThietBi.
   Historical allocation/retrieval documents are stored in itam.PhieuThietBi and itam.PhieuThietBiChiTiet.
*/


/* =========================================================
   7. DEVICE ALLOCATION / RETRIEVAL DOCUMENTS
   One header/detail structure is shared by CAP_PHAT and THU_HOI.
   ========================================================= */
CREATE TABLE itam.PhieuThietBi
(
    PhieuID              BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_PhieuThietBi PRIMARY KEY,
    SoPhieu              NVARCHAR(30) NOT NULL,
    LoaiPhieu            VARCHAR(20) NOT NULL,
    NgayPhieu            DATETIME2(0) NOT NULL CONSTRAINT DF_itam_PhieuThietBi_NgayPhieu DEFAULT (SYSDATETIME()),
    NguoiSuDungID        BIGINT NOT NULL,
    DonViID              INT NOT NULL,
    ToaNhaID             INT NOT NULL,
    PhongID              INT NOT NULL,
    NhanVienThucHienID   BIGINT NOT NULL,
    LyDo                 NVARCHAR(500) NULL,
    GhiChu               NVARCHAR(2000) NULL,
    TrangThaiPhieu       VARCHAR(20) NOT NULL CONSTRAINT DF_itam_PhieuThietBi_TrangThai DEFAULT ('DRAFT'),
    NhanVienXacNhanID    BIGINT NULL,
    NgayXacNhan          DATETIME2(0) NULL,
    CreatedDate          DATETIME2(0) NOT NULL CONSTRAINT DF_itam_PhieuThietBi_CreatedDate DEFAULT (SYSUTCDATETIME()),
    CreatedBy            NVARCHAR(100) NULL,
    UpdatedDate          DATETIME2(0) NULL,
    UpdatedBy            NVARCHAR(100) NULL,
    RowVersion           ROWVERSION NOT NULL,
    CONSTRAINT UQ_itam_PhieuThietBi_SoPhieu UNIQUE (SoPhieu),
    CONSTRAINT CK_itam_PhieuThietBi_Loai CHECK (LoaiPhieu IN ('CAP_PHAT','THU_HOI')),
    CONSTRAINT CK_itam_PhieuThietBi_TrangThai CHECK (TrangThaiPhieu IN ('DRAFT','CONFIRMED')),
    CONSTRAINT FK_itam_PhieuThietBi_NguoiSuDung FOREIGN KEY (NguoiSuDungID) REFERENCES itam.NhanVien(NhanVienID),
    CONSTRAINT FK_itam_PhieuThietBi_DonVi FOREIGN KEY (DonViID) REFERENCES itam.DonVi(DonViID),
    CONSTRAINT FK_itam_PhieuThietBi_ToaNha FOREIGN KEY (ToaNhaID) REFERENCES itam.ToaNha(ToaNhaID),
    CONSTRAINT FK_itam_PhieuThietBi_Phong FOREIGN KEY (PhongID) REFERENCES itam.Phong(PhongID),
    CONSTRAINT FK_itam_PhieuThietBi_NhanVienThucHien FOREIGN KEY (NhanVienThucHienID) REFERENCES itam.NhanVien(NhanVienID),
    CONSTRAINT FK_itam_PhieuThietBi_NhanVienXacNhan FOREIGN KEY (NhanVienXacNhanID) REFERENCES itam.NhanVien(NhanVienID)
);
GO
CREATE INDEX IX_itam_PhieuThietBi_LoaiNgay ON itam.PhieuThietBi(LoaiPhieu, NgayPhieu DESC);
CREATE INDEX IX_itam_PhieuThietBi_NguoiSuDung ON itam.PhieuThietBi(NguoiSuDungID, NgayPhieu DESC);
CREATE INDEX IX_itam_PhieuThietBi_TrangThai ON itam.PhieuThietBi(TrangThaiPhieu, NgayPhieu DESC);
GO

CREATE TABLE itam.PhieuThietBiChiTiet
(
    PhieuChiTietID       BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_PhieuThietBiChiTiet PRIMARY KEY,
    PhieuID              BIGINT NOT NULL,
    ThietBiID            BIGINT NOT NULL,
    MaThietBiSnapshot    NVARCHAR(50) NOT NULL,
    TenThietBiSnapshot   NVARCHAR(255) NULL,
    ServiceTagSnapshot   NVARCHAR(320) NULL,
    TinhTrangTruocID     SMALLINT NULL,
    TinhTrangSauID       SMALLINT NULL,
    GhiChu               NVARCHAR(1000) NULL,
    CONSTRAINT UQ_itam_PhieuThietBiChiTiet UNIQUE (PhieuID, ThietBiID),
    CONSTRAINT FK_itam_PhieuThietBiChiTiet_Phieu FOREIGN KEY (PhieuID) REFERENCES itam.PhieuThietBi(PhieuID),
    CONSTRAINT FK_itam_PhieuThietBiChiTiet_ThietBi FOREIGN KEY (ThietBiID) REFERENCES itam.ThietBi(ThietBiID),
    CONSTRAINT FK_itam_PhieuThietBiChiTiet_TinhTrangTruoc FOREIGN KEY (TinhTrangTruocID) REFERENCES itam.TinhTrangThietBi(TinhTrangID),
    CONSTRAINT FK_itam_PhieuThietBiChiTiet_TinhTrangSau FOREIGN KEY (TinhTrangSauID) REFERENCES itam.TinhTrangThietBi(TinhTrangID)
);
GO
CREATE INDEX IX_itam_PhieuThietBiChiTiet_ThietBi ON itam.PhieuThietBiChiTiet(ThietBiID, PhieuID DESC);
GO


/* =========================================================
   8. OPERATIONAL RECORDS v1.4.0
   ========================================================= */
CREATE TABLE itam.PhieuGhiNhanViTri(PhieuGhiNhanID BIGINT IDENTITY(1,1) PRIMARY KEY,SoPhieu NVARCHAR(30) NULL,NgayGhiNhan DATETIME2(0) NOT NULL,DonViID INT NOT NULL,ToaNhaID INT NOT NULL,PhongID INT NOT NULL,ViTriLapMay NVARCHAR(500) NULL,NguoiSuDungID BIGINT NULL,NhanVienGhiNhanID BIGINT NOT NULL,GhiChu NVARCHAR(2000) NULL,TrangThaiPhieu VARCHAR(20) NOT NULL DEFAULT('NEW'),PhieuCapPhatID BIGINT NULL,CreatedDate DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),CreatedBy NVARCHAR(100) NULL,UpdatedDate DATETIME2(0) NULL,UpdatedBy NVARCHAR(100) NULL,RowVersion ROWVERSION NOT NULL,FOREIGN KEY(DonViID) REFERENCES itam.DonVi(DonViID),FOREIGN KEY(ToaNhaID) REFERENCES itam.ToaNha(ToaNhaID),FOREIGN KEY(PhongID) REFERENCES itam.Phong(PhongID),FOREIGN KEY(NguoiSuDungID) REFERENCES itam.NhanVien(NhanVienID),FOREIGN KEY(NhanVienGhiNhanID) REFERENCES itam.NhanVien(NhanVienID));
CREATE TABLE itam.PhieuGhiNhanViTriChiTiet(PhieuGhiNhanChiTietID BIGINT IDENTITY(1,1) PRIMARY KEY,PhieuGhiNhanID BIGINT NOT NULL,ThietBiID BIGINT NOT NULL,FOREIGN KEY(PhieuGhiNhanID) REFERENCES itam.PhieuGhiNhanViTri(PhieuGhiNhanID),FOREIGN KEY(ThietBiID) REFERENCES itam.ThietBi(ThietBiID),CONSTRAINT UQ_GhiNhanViTri_ThietBi UNIQUE(PhieuGhiNhanID,ThietBiID));
CREATE TABLE itam.BaoTriThietBi(BaoTriID BIGINT IDENTITY(1,1) PRIMARY KEY,SoPhieu NVARCHAR(30) NULL,ThietBiID BIGINT NOT NULL,NgayBaoTri DATETIME2(0) NOT NULL,NhanVienBaoTriID BIGINT NOT NULL,TinhTrangTruocID SMALLINT NULL,TinhTrangSauID SMALLINT NULL,NoiDungBaoTri NVARCHAR(3000) NULL,GhiChu NVARCHAR(2000) NULL,NgayBaoTriTiepTheo DATE NULL,TrangThaiPhieu VARCHAR(20) NOT NULL DEFAULT('NEW'),CreatedDate DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),CreatedBy NVARCHAR(100) NULL,UpdatedDate DATETIME2(0) NULL,UpdatedBy NVARCHAR(100) NULL,RowVersion ROWVERSION NOT NULL,FOREIGN KEY(ThietBiID) REFERENCES itam.ThietBi(ThietBiID),FOREIGN KEY(NhanVienBaoTriID) REFERENCES itam.NhanVien(NhanVienID));
CREATE TABLE itam.SuCoThietBi(SuCoID BIGINT IDENTITY(1,1) PRIMARY KEY,SoPhieu NVARCHAR(30) NULL,ThietBiID BIGINT NOT NULL,NgaySuCo DATETIME2(0) NOT NULL,NguoiBaoID BIGINT NULL,NhanVienTiepNhanID BIGINT NULL,MoTaSuCo NVARCHAR(3000) NOT NULL,HuongXuTriTrangThaiID SMALLINT NOT NULL,KetQuaXuLy NVARCHAR(3000) NULL,GhiChu NVARCHAR(2000) NULL,TrangThaiPhieu VARCHAR(20) NOT NULL DEFAULT('NEW'),CreatedDate DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),CreatedBy NVARCHAR(100) NULL,UpdatedDate DATETIME2(0) NULL,UpdatedBy NVARCHAR(100) NULL,RowVersion ROWVERSION NOT NULL,FOREIGN KEY(ThietBiID) REFERENCES itam.ThietBi(ThietBiID),FOREIGN KEY(HuongXuTriTrangThaiID) REFERENCES itam.TrangThaiThietBi(TrangThaiID));
CREATE TABLE itam.ThanhLyThietBi(ThanhLyID BIGINT IDENTITY(1,1) PRIMARY KEY,SoPhieu NVARCHAR(30) NULL,ThietBiID BIGINT NOT NULL,NgayDeXuat DATETIME2(0) NOT NULL,NhanVienDeXuatID BIGINT NOT NULL,LyDoThanhLy NVARCHAR(3000) NOT NULL,GhiChu NVARCHAR(2000) NULL,TrangThaiPhieu VARCHAR(20) NOT NULL DEFAULT('NEW'),CreatedDate DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),CreatedBy NVARCHAR(100) NULL,UpdatedDate DATETIME2(0) NULL,UpdatedBy NVARCHAR(100) NULL,RowVersion ROWVERSION NOT NULL,FOREIGN KEY(ThietBiID) REFERENCES itam.ThietBi(ThietBiID),FOREIGN KEY(NhanVienDeXuatID) REFERENCES itam.NhanVien(NhanVienID));
CREATE TABLE itam.CauHinhBaoTri(CauHinhBaoTriID BIGINT IDENTITY(1,1) PRIMARY KEY,ThietBiID BIGINT NOT NULL UNIQUE,ChuKyThang INT NOT NULL,NgayBaoTriGanNhat DATE NULL,NgayBaoTriKeTiep DATE NOT NULL,NhacTruocNgay INT NOT NULL DEFAULT(7),IsActive BIT NOT NULL DEFAULT(1),FOREIGN KEY(ThietBiID) REFERENCES itam.ThietBi(ThietBiID));
CREATE TABLE itam.TepDinhKem(
    TepDinhKemID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    LoaiDoiTuong VARCHAR(30) NOT NULL,
    DoiTuongID BIGINT NOT NULL,
    TenFileGoc NVARCHAR(260) NOT NULL,
    TenFileLuu NVARCHAR(260) NOT NULL,
    DuongDanFtp NVARCHAR(1000) NOT NULL,
    MimeType VARCHAR(150) NULL,
    KichThuocBytes BIGINT NOT NULL DEFAULT(0),
    IsImage BIT NOT NULL DEFAULT(0),
    MoTa NVARCHAR(500) NULL,
    NgayTaiLen DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),
    NguoiTaiLen NVARCHAR(100) NULL,
    IsActive BIT NOT NULL DEFAULT(1),
    NgayXoa DATETIME2(0) NULL,
    NguoiXoa NVARCHAR(100) NULL,
    RowVersion ROWVERSION NOT NULL,
    CONSTRAINT CK_itam_TepDinhKem_Loai CHECK(LoaiDoiTuong IN('BAO_TRI','SU_CO','THANH_LY','CAU_HINH_BAO_TRI'))
);
CREATE INDEX IX_itam_TepDinhKem_DoiTuong ON itam.TepDinhKem(LoaiDoiTuong,DoiTuongID,IsActive,NgayTaiLen DESC);
GO

ALTER TABLE itam.PhieuThietBi ADD PhieuGhiNhanNguonID BIGINT NULL, NguonTaoPhieu VARCHAR(20) NULL;
ALTER TABLE itam.PhieuThietBiChiTiet ADD HuongXuTriTrangThaiID SMALLINT NULL;
GO

/* Dashboard/report indexes v1.8.0 */
CREATE INDEX IX_itam_CauHinhBaoTri_NgayKeTiep
ON itam.CauHinhBaoTri(IsActive, NgayBaoTriKeTiep)
INCLUDE(ThietBiID, NhacTruocNgay);
GO
CREATE INDEX IX_itam_BaoTriThietBi_ThietBiNgay
ON itam.BaoTriThietBi(ThietBiID, NgayBaoTri DESC)
INCLUDE(TrangThaiPhieu, SoPhieu);
GO
CREATE INDEX IX_itam_SuCoThietBi_ThietBiNgay
ON itam.SuCoThietBi(ThietBiID, NgaySuCo DESC)
INCLUDE(TrangThaiPhieu, SoPhieu);
GO
CREATE INDEX IX_itam_ThanhLyThietBi_ThietBiNgay
ON itam.ThanhLyThietBi(ThietBiID, NgayDeXuat DESC)
INCLUDE(TrangThaiPhieu, SoPhieu);
GO
CREATE INDEX IX_itam_GhiNhanViTriChiTiet_ThietBi
ON itam.PhieuGhiNhanViTriChiTiet(ThietBiID, PhieuGhiNhanID);
GO
