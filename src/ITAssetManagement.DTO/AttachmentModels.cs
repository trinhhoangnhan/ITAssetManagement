using System;

namespace ITAssetManagement.DTO
{
    public static class LoaiDoiTuongTepDinhKem
    {
        public const string BaoTri = "BAO_TRI";
        public const string SuCo = "SU_CO";
        public const string ThanhLy = "THANH_LY";
        public const string CauHinhBaoTri = "CAU_HINH_BAO_TRI";
    }

    public sealed class FtpConfigurationDTO
    {
        public string Host { get; set; }
        public int Port { get; set; } = 21;
        public string UserName { get; set; }
        public string Password { get; set; }
        public string RootPath { get; set; } = "/ITAssetManagement";
        public bool UsePassive { get; set; } = true;
        public bool EnableSsl { get; set; }
        public int TimeoutSeconds { get; set; } = 30;

        public bool IsConfigured => !string.IsNullOrWhiteSpace(Host)
            && !string.IsNullOrWhiteSpace(UserName);
    }

    public sealed class TepDinhKemDTO
    {
        public long TepDinhKemID { get; set; }
        public string LoaiDoiTuong { get; set; }
        public long DoiTuongID { get; set; }
        public string TenFileGoc { get; set; }
        public string TenFileLuu { get; set; }
        public string DuongDanFtp { get; set; }
        public string MimeType { get; set; }
        public long KichThuocBytes { get; set; }
        public bool IsImage { get; set; }
        public string MoTa { get; set; }
        public DateTime NgayTaiLen { get; set; }
        public string NguoiTaiLen { get; set; }
        public byte[] RowVersion { get; set; }
    }
}
