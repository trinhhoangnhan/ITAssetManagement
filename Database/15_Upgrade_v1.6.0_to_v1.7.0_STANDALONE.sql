IF DB_ID(N'ITAssetManagement') IS NULL THROW 51000,N'Không tìm thấy database ITAssetManagement.',1;
GO
USE [ITAssetManagement];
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
CREATE OR ALTER PROCEDURE itam.usp_Dashboard_ThietBi AS
BEGIN
 SET NOCOUNT ON;
 SELECT COUNT_BIG(*) TongThietBi,
        ISNULL(SUM(CASE WHEN tt.MaTrangThai='IN_USE' THEN 1 ELSE 0 END),0) DangSuDung,
        ISNULL(SUM(CASE WHEN tt.MaTrangThai='STOCK' THEN 1 ELSE 0 END),0) TonKho,
        (SELECT COUNT_BIG(*) FROM itam.CauHinhBaoTri c WHERE c.IsActive=1 AND c.NgayBaoTriKeTiep<=DATEADD(DAY,c.NhacTruocNgay,CONVERT(date,GETDATE()))) CanBaoTri
 FROM itam.ThietBi tb JOIN itam.TrangThaiThietBi tt ON tt.TrangThaiID=tb.TrangThaiID WHERE tb.IsActive=1;
 SELECT tt.TenTrangThai,COUNT_BIG(*) SoLuong FROM itam.ThietBi tb JOIN itam.TrangThaiThietBi tt ON tt.TrangThaiID=tb.TrangThaiID WHERE tb.IsActive=1 GROUP BY tt.TenTrangThai,tt.ThuTu ORDER BY tt.ThuTu;
 SELECT cl.TenChungLoai,COUNT_BIG(*) SoLuong FROM itam.ThietBi tb JOIN itam.ChungLoaiThietBi cl ON cl.ChungLoaiID=tb.ChungLoaiID WHERE tb.IsActive=1 GROUP BY cl.TenChungLoai,cl.ThuTu ORDER BY cl.ThuTu;
 ;WITH HoatDong AS
 (
     SELECT p.SoPhieu,p.LoaiPhieu,p.NgayPhieu,p.TrangThaiPhieu,
            ISNULL(nv.HoTen,N'') NguoiLienQuan,p.PhieuID ThuTu
     FROM itam.PhieuThietBi p
     LEFT JOIN itam.NhanVien nv ON nv.NhanVienID=p.NguoiSuDungID
     UNION ALL
     SELECT g.SoPhieu,'GHI_NHAN_VI_TRI',g.NgayGhiNhan,g.TrangThaiPhieu,
            ISNULL(nv.HoTen,N''),g.PhieuGhiNhanID
     FROM itam.PhieuGhiNhanViTri g
     LEFT JOIN itam.NhanVien nv ON nv.NhanVienID=g.NhanVienGhiNhanID
     UNION ALL
     SELECT b.SoPhieu,'BAO_TRI',b.NgayBaoTri,b.TrangThaiPhieu,
            ISNULL(nv.HoTen,N''),b.BaoTriID
     FROM itam.BaoTriThietBi b
     LEFT JOIN itam.NhanVien nv ON nv.NhanVienID=b.NhanVienBaoTriID
     UNION ALL
     SELECT s.SoPhieu,'SU_CO',s.NgaySuCo,s.TrangThaiPhieu,
            ISNULL(nv.HoTen,N''),s.SuCoID
     FROM itam.SuCoThietBi s
     LEFT JOIN itam.NhanVien nv ON nv.NhanVienID=COALESCE(s.NhanVienTiepNhanID,s.NguoiBaoID)
     UNION ALL
     SELECT l.SoPhieu,'THANH_LY',l.NgayDeXuat,l.TrangThaiPhieu,
            ISNULL(nv.HoTen,N''),l.ThanhLyID
     FROM itam.ThanhLyThietBi l
     LEFT JOIN itam.NhanVien nv ON nv.NhanVienID=l.NhanVienDeXuatID
 )
 SELECT TOP(30) SoPhieu,LoaiPhieu,NgayPhieu,TrangThaiPhieu,NguoiLienQuan
 FROM HoatDong
 ORDER BY NgayPhieu DESC,ThuTu DESC;
END;
GO
PRINT N'Nâng cấp v1.6.0 lên v1.7.0 hoàn tất.';
GO
