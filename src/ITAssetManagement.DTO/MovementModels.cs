using System;
using System.Collections.Generic;

namespace ITAssetManagement.DTO
{
    public static class LoaiPhieuThietBi
    {
        public const string CapPhat = "CAP_PHAT";
        public const string ThuHoi = "THU_HOI";
    }

    public static class TrangThaiPhieuThietBi
    {
        public const string Nhap = "DRAFT";
        public const string DaXacNhan = "CONFIRMED";
    }

    public sealed class PhieuThietBiChiTietDTO
    {
        public long PhieuChiTietID { get; set; }
        public long ThietBiID { get; set; }
        public string MaThietBi { get; set; }
        public string TenThietBi { get; set; }
        public string ServiceTag { get; set; }
        public short? TinhTrangTruocID { get; set; }
        public short? TinhTrangSauID { get; set; }
        public short? HuongXuTriTrangThaiID { get; set; }
        public string GhiChu { get; set; }
    }

    public sealed class PhieuThietBiDTO
    {
        public long PhieuID { get; set; }
        public string SoPhieu { get; set; }
        public string LoaiPhieu { get; set; }
        public DateTime NgayPhieu { get; set; } = DateTime.Now;
        public long NguoiSuDungID { get; set; }
        public int DonViID { get; set; }
        public int ToaNhaID { get; set; }
        public int PhongID { get; set; }
        public long NhanVienThucHienID { get; set; }
        public string LyDo { get; set; }
        public string GhiChu { get; set; }
        public string TrangThaiPhieu { get; set; } = TrangThaiPhieuThietBi.Nhap;
        public DateTime? NgayXacNhan { get; set; }
        public long? PhieuGhiNhanNguonID { get; set; }
        public string NguonTaoPhieu { get; set; }
        public byte[] RowVersion { get; set; }
        public List<PhieuThietBiChiTietDTO> ChiTiet { get; set; } = new List<PhieuThietBiChiTietDTO>();
    }

    public sealed class NhanThietBiDTO
    {
        public long ThietBiID { get; set; }
        public string MaThietBi { get; set; }
        public string TenThietBi { get; set; }
        public string ServiceTag { get; set; }
        public DateTime? NgayNhapKho { get; set; }
    }
}
