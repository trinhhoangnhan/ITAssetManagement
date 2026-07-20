using System;
using System.Collections.Generic;

namespace ITAssetManagement.DTO
{
    public static class TrangThaiPhieuNghiepVu
    {
        public const string Moi = "NEW";
        public const string DaXacNhan = "CONFIRMED";
        public const string DaChuyenCapPhat = "IMPORTED";
    }

    public sealed class GhiNhanViTriDTO
    {
        public long PhieuGhiNhanID { get; set; }
        public string SoPhieu { get; set; }
        public DateTime NgayGhiNhan { get; set; } = DateTime.Now;
        public int DonViID { get; set; }
        public int ToaNhaID { get; set; }
        public int PhongID { get; set; }
        public string ViTriLapMay { get; set; }
        public long? NguoiSuDungID { get; set; }
        public long NhanVienGhiNhanID { get; set; }
        public string GhiChu { get; set; }
        public string TrangThaiPhieu { get; set; } = TrangThaiPhieuNghiepVu.Moi;
        public byte[] RowVersion { get; set; }
        public List<long> ThietBiIDs { get; set; } = new List<long>();
    }

    public sealed class BaoTriThietBiDTO
    {
        public long BaoTriID { get; set; }
        public long ThietBiID { get; set; }
        public DateTime NgayBaoTri { get; set; } = DateTime.Now;
        public long NhanVienBaoTriID { get; set; }
        public short? TinhTrangTruocID { get; set; }
        public short? TinhTrangSauID { get; set; }
        public string NoiDungBaoTri { get; set; }
        public string GhiChu { get; set; }
        public DateTime? NgayBaoTriTiepTheo { get; set; }
        public string TrangThaiPhieu { get; set; } = TrangThaiPhieuNghiepVu.Moi;
        public byte[] RowVersion { get; set; }
    }

    public sealed class SuCoThietBiDTO
    {
        public long SuCoID { get; set; }
        public long ThietBiID { get; set; }
        public DateTime NgaySuCo { get; set; } = DateTime.Now;
        public long NguoiBaoID { get; set; }
        public long NhanVienTiepNhanID { get; set; }
        public string MoTaSuCo { get; set; }
        public short HuongXuTriTrangThaiID { get; set; }
        public string KetQuaXuLy { get; set; }
        public string GhiChu { get; set; }
        public string TrangThaiPhieu { get; set; } = TrangThaiPhieuNghiepVu.Moi;
        public byte[] RowVersion { get; set; }
    }

    public sealed class ThanhLyThietBiDTO
    {
        public long ThanhLyID { get; set; }
        public long ThietBiID { get; set; }
        public DateTime NgayDeXuat { get; set; } = DateTime.Now;
        public long NhanVienDeXuatID { get; set; }
        public string LyDoThanhLy { get; set; }
        public string GhiChu { get; set; }
        public string TrangThaiPhieu { get; set; } = TrangThaiPhieuNghiepVu.Moi;
        public byte[] RowVersion { get; set; }
    }

    public sealed class CauHinhBaoTriDTO
    {
        public long CauHinhBaoTriID { get; set; }
        public long ThietBiID { get; set; }
        public int ChuKyThang { get; set; }
        public DateTime? NgayBaoTriGanNhat { get; set; }
        public DateTime NgayBaoTriKeTiep { get; set; }
        public int NhacTruocNgay { get; set; } = 7;
        public bool IsActive { get; set; } = true;
    }
}
