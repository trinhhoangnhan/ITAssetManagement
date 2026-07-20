using System;
using System.Collections.Generic;

namespace ITAssetManagement.DTO
{
    public sealed class ConnectionSettingDTO
    {
        public string ServerName { get; set; }
        public string DatabaseName { get; set; }
        public bool UseWindowsAuthentication { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool TrustServerCertificate { get; set; }
        public int ConnectTimeout { get; set; } = 15;
    }

    public sealed class ToaNhaDTO
    {
        public int ToaNhaID { get; set; }
        public string MaToaNha { get; set; }
        public string TenToaNha { get; set; }
        public string GhiChu { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public sealed class DonViDTO
    {
        public int DonViID { get; set; }
        public string MaDonVi { get; set; }
        public string TenDonVi { get; set; }
        public string TenVietTat { get; set; }
        public string MaBHYT { get; set; }
        public string TenBHYT { get; set; }
        public string MoTa { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public sealed class PhongDTO
    {
        public int PhongID { get; set; }
        public string MaPhong { get; set; }
        public string TenPhong { get; set; }
        public int? DonViID { get; set; }
        public int? ToaNhaID { get; set; }
        public string DiaDiem { get; set; }
        public string LoaiPhongNguon { get; set; }
        public string GhiChu { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public sealed class NhanVienDTO
    {
        public long NhanVienID { get; set; }
        public string MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public byte? GioiTinh { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string MaChucVu { get; set; }
        public string ChucDanh { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public sealed class ChungLoaiThietBiDTO
    {
        public int ChungLoaiID { get; set; }
        public string MaChungLoai { get; set; }
        public string TenChungLoai { get; set; }
        public string TienToMaTaiSan { get; set; }
        public bool LaMayTinh { get; set; }
        public bool LaThietBiHienThi { get; set; }
        public bool CoKetNoiMang { get; set; }
        public bool IsActive { get; set; } = true;
        public int ThuTu { get; set; }
    }

    public sealed class HangSanXuatDTO
    {
        public int HangSanXuatID { get; set; }
        public string MaHang { get; set; }
        public string TenHang { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public sealed class ModelThietBiDTO
    {
        public long ModelID { get; set; }
        public int ChungLoaiID { get; set; }
        public int? HangSanXuatID { get; set; }
        public string MaModel { get; set; }
        public string TenModel { get; set; }
        public string MoTa { get; set; }
        public short? BaoHanhMacDinhThang { get; set; }
        public string ThongSoJson { get; set; }
        public bool IsActive { get; set; } = true;
    }


    public sealed class ChiTietMayTinhDTO
    {
        public string TenMayTinh { get; set; }
        public string CPUText { get; set; }
        public decimal? RAM_GB { get; set; }
        public string RAMText { get; set; }
        public decimal? Storage_GB { get; set; }
        public string StorageText { get; set; }
        public string OSName { get; set; }
        public string OSVersion { get; set; }
        public string DomainName { get; set; }
        public bool? IsDomainJoined { get; set; }
        public string CheDoCapIP { get; set; }
        public string GhiChu { get; set; }
    }

    public sealed class ChiTietManHinhDTO
    {
        public decimal? KichThuocInch { get; set; }
        public string DoPhanGiai { get; set; }
        public string CongKetNoi { get; set; }
        public string GhiChu { get; set; }
    }

    public sealed class CardMangDTO
    {
        public long CardMangID { get; set; }
        public string LoaiCard { get; set; }
        public string MacAddress { get; set; }
        public string IPAddress { get; set; }
        public bool? IsDHCP { get; set; }
        public bool IsPrimary { get; set; }
        public string GhiChu { get; set; }
    }

    public sealed class ThietBiHangMucDTO
    {
        public int HangMucID { get; set; }
        public string MaHangMuc { get; set; }
        public string TenHangMuc { get; set; }
        public string TrangThai { get; set; }
        public string PhienBan { get; set; }
        public DateTime? NgayHoanThanh { get; set; }
        public long? NguoiThucHienID { get; set; }
        public string GhiChu { get; set; }
    }

    public sealed class ThietBiDTO
    {
        public long ThietBiID { get; set; }
        public string MaThietBi { get; set; }
        public string TenThietBi { get; set; }
        public int ChungLoaiID { get; set; }
        public int? HangSanXuatID { get; set; }
        public long? ModelID { get; set; }
        public string ServiceTag { get; set; }
        public string MoTaCauHinh { get; set; }
        public DateTime? NgayNhapKho { get; set; }
        public DateTime? NgayMua { get; set; }
        public short? BaoHanhThang { get; set; }
        public DateTime? NgayHetBaoHanh { get; set; }
        public short TrangThaiID { get; set; }
        public short? TinhTrangID { get; set; }
        public long? NhanVienHienTaiID { get; set; }
        public int? DonViHienTaiID { get; set; }
        public int? PhongHienTaiID { get; set; }
        public string ViTriHienTaiText { get; set; }
        public DateTime? NgayBanGiaoHienTai { get; set; }
        public string GhiChu { get; set; }
        public bool IsActive { get; set; } = true;
        public byte[] RowVersion { get; set; }
        public ChiTietMayTinhDTO ChiTietMayTinh { get; set; } = new ChiTietMayTinhDTO();
        public ChiTietManHinhDTO ChiTietManHinh { get; set; } = new ChiTietManHinhDTO();
        public List<CardMangDTO> CardMang { get; set; } = new List<CardMangDTO>();
        public List<ThietBiHangMucDTO> HangMucCauHinh { get; set; } = new List<ThietBiHangMucDTO>();
        public List<ThuocTinhThietBiDTO> ThuocTinhMoRong { get; set; } = new List<ThuocTinhThietBiDTO>();
    }

}
