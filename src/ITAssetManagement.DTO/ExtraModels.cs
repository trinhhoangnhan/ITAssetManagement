using System;

namespace ITAssetManagement.DTO
{
    public sealed class TrangThaiThietBiDTO
    {
        public short TrangThaiID { get; set; }
        public string MaTrangThai { get; set; }
        public string TenTrangThai { get; set; }
        public bool IsTerminal { get; set; }
        public int ThuTu { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public sealed class TinhTrangThietBiDTO
    {
        public short TinhTrangID { get; set; }
        public string MaTinhTrang { get; set; }
        public string TenTinhTrang { get; set; }
        public int ThuTu { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public sealed class HangMucCauHinhDTO
    {
        public int HangMucID { get; set; }
        public string MaHangMuc { get; set; }
        public string TenHangMuc { get; set; }
        public string LoaiHangMuc { get; set; }
        public int? ChungLoaiID { get; set; }
        public bool IsActive { get; set; } = true;
        public int ThuTu { get; set; }
    }

    public sealed class DonViToaNhaDTO
    {
        public int DonViID { get; set; }
        public int ToaNhaID { get; set; }
        public bool IsPrimary { get; set; }
    }

    public sealed class NhanVienDonViDTO
    {
        public long NhanVienID { get; set; }
        public int DonViID { get; set; }
        public bool IsPrimary { get; set; }
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
    }

    public sealed class ThuocTinhThietBiDTO
    {
        public string MaThuocTinh { get; set; }
        public string TenThuocTinh { get; set; }
        public string GiaTriChuoi { get; set; }
        public decimal? GiaTriSo { get; set; }
        public DateTime? GiaTriNgay { get; set; }
        public bool? GiaTriBit { get; set; }
        public string DonViTinh { get; set; }
        public int ThuTu { get; set; }
    }
}
