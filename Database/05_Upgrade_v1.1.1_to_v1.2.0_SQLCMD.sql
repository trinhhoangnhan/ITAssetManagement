USE ITAssetManagement;
GO
SET XACT_ABORT ON;
GO
IF NOT EXISTS (SELECT 1 FROM itam.TrangThaiThietBi WHERE MaTrangThai='ALLOCATED')
 INSERT itam.TrangThaiThietBi(MaTrangThai,TenTrangThai,IsTerminal,ThuTu,IsActive) VALUES('ALLOCATED',N'Đã cấp phát',0,25,1);
IF NOT EXISTS (SELECT 1 FROM itam.TrangThaiThietBi WHERE MaTrangThai='RETRIEVED')
 INSERT itam.TrangThaiThietBi(MaTrangThai,TenTrangThai,IsTerminal,ThuTu,IsActive) VALUES('RETRIEVED',N'Đã thu hồi',0,15,1);
GO
IF OBJECT_ID(N'itam.PhieuThietBi',N'U') IS NULL
BEGIN
 CREATE TABLE itam.PhieuThietBi
 (
  PhieuID BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_PhieuThietBi PRIMARY KEY,
  SoPhieu NVARCHAR(30) NOT NULL,LoaiPhieu VARCHAR(20) NOT NULL,NgayPhieu DATETIME2(0) NOT NULL CONSTRAINT DF_itam_PhieuThietBi_NgayPhieu DEFAULT(SYSDATETIME()),
  NguoiSuDungID BIGINT NOT NULL,DonViID INT NOT NULL,ToaNhaID INT NOT NULL,PhongID INT NOT NULL,NhanVienThucHienID BIGINT NOT NULL,
  LyDo NVARCHAR(500) NULL,GhiChu NVARCHAR(2000) NULL,TrangThaiPhieu VARCHAR(20) NOT NULL CONSTRAINT DF_itam_PhieuThietBi_TrangThai DEFAULT('DRAFT'),
  NhanVienXacNhanID BIGINT NULL,NgayXacNhan DATETIME2(0) NULL,CreatedDate DATETIME2(0) NOT NULL CONSTRAINT DF_itam_PhieuThietBi_CreatedDate DEFAULT(SYSUTCDATETIME()),
  CreatedBy NVARCHAR(100) NULL,UpdatedDate DATETIME2(0) NULL,UpdatedBy NVARCHAR(100) NULL,RowVersion ROWVERSION NOT NULL,
  CONSTRAINT UQ_itam_PhieuThietBi_SoPhieu UNIQUE(SoPhieu),CONSTRAINT CK_itam_PhieuThietBi_Loai CHECK(LoaiPhieu IN('CAP_PHAT','THU_HOI')),
  CONSTRAINT CK_itam_PhieuThietBi_TrangThai CHECK(TrangThaiPhieu IN('DRAFT','CONFIRMED')),
  CONSTRAINT FK_itam_PhieuThietBi_NguoiSuDung FOREIGN KEY(NguoiSuDungID) REFERENCES itam.NhanVien(NhanVienID),
  CONSTRAINT FK_itam_PhieuThietBi_DonVi FOREIGN KEY(DonViID) REFERENCES itam.DonVi(DonViID),CONSTRAINT FK_itam_PhieuThietBi_ToaNha FOREIGN KEY(ToaNhaID) REFERENCES itam.ToaNha(ToaNhaID),
  CONSTRAINT FK_itam_PhieuThietBi_Phong FOREIGN KEY(PhongID) REFERENCES itam.Phong(PhongID),CONSTRAINT FK_itam_PhieuThietBi_NhanVienThucHien FOREIGN KEY(NhanVienThucHienID) REFERENCES itam.NhanVien(NhanVienID),
  CONSTRAINT FK_itam_PhieuThietBi_NhanVienXacNhan FOREIGN KEY(NhanVienXacNhanID) REFERENCES itam.NhanVien(NhanVienID)
 );
 CREATE INDEX IX_itam_PhieuThietBi_LoaiNgay ON itam.PhieuThietBi(LoaiPhieu,NgayPhieu DESC);
 CREATE INDEX IX_itam_PhieuThietBi_NguoiSuDung ON itam.PhieuThietBi(NguoiSuDungID,NgayPhieu DESC);
 CREATE INDEX IX_itam_PhieuThietBi_TrangThai ON itam.PhieuThietBi(TrangThaiPhieu,NgayPhieu DESC);
END;
GO
IF OBJECT_ID(N'itam.PhieuThietBiChiTiet',N'U') IS NULL
BEGIN
 CREATE TABLE itam.PhieuThietBiChiTiet
 (
  PhieuChiTietID BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_itam_PhieuThietBiChiTiet PRIMARY KEY,PhieuID BIGINT NOT NULL,ThietBiID BIGINT NOT NULL,
  MaThietBiSnapshot NVARCHAR(50) NOT NULL,TenThietBiSnapshot NVARCHAR(255) NULL,SoSerialSnapshot NVARCHAR(150) NULL,ServiceTagSnapshot NVARCHAR(150) NULL,
  TinhTrangTruocID SMALLINT NULL,TinhTrangSauID SMALLINT NULL,GhiChu NVARCHAR(1000) NULL,
  CONSTRAINT UQ_itam_PhieuThietBiChiTiet UNIQUE(PhieuID,ThietBiID),CONSTRAINT FK_itam_PhieuThietBiChiTiet_Phieu FOREIGN KEY(PhieuID) REFERENCES itam.PhieuThietBi(PhieuID),
  CONSTRAINT FK_itam_PhieuThietBiChiTiet_ThietBi FOREIGN KEY(ThietBiID) REFERENCES itam.ThietBi(ThietBiID),
  CONSTRAINT FK_itam_PhieuThietBiChiTiet_TinhTrangTruoc FOREIGN KEY(TinhTrangTruocID) REFERENCES itam.TinhTrangThietBi(TinhTrangID),
  CONSTRAINT FK_itam_PhieuThietBiChiTiet_TinhTrangSau FOREIGN KEY(TinhTrangSauID) REFERENCES itam.TinhTrangThietBi(TinhTrangID)
 );
 CREATE INDEX IX_itam_PhieuThietBiChiTiet_ThietBi ON itam.PhieuThietBiChiTiet(ThietBiID,PhieuID DESC);
END;
GO
:r .\\03_Stored_Procedures_v1.2.0.sql
