using System;
using ITAssetManagement.DAO;
using ITAssetManagement.DTO;

namespace ITAssetManagement.BUS
{
    public sealed class FtpBUS
    {
        private readonly FtpConfigurationDAO _configuration = new FtpConfigurationDAO();
        private readonly FtpStorageDAO _storage = new FtpStorageDAO();

        public FtpConfigurationDTO Load()
        {
            return _configuration.Load();
        }

        public void Save(FtpConfigurationDTO value)
        {
            Validate(value);
            _configuration.Save(value);
        }

        public void Test(FtpConfigurationDTO value)
        {
            Validate(value);
            _storage.TestConnection(value);
        }

        private static void Validate(FtpConfigurationDTO value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (string.IsNullOrWhiteSpace(value.Host))
            {
                throw new ArgumentException("Chưa nhập địa chỉ máy chủ FTP.");
            }

            if (value.Port <= 0 || value.Port > 65535)
            {
                throw new ArgumentException("Cổng FTP không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(value.UserName))
            {
                throw new ArgumentException("Chưa nhập tài khoản FTP.");
            }

            if (value.TimeoutSeconds < 5 || value.TimeoutSeconds > 600)
            {
                throw new ArgumentException("Thời gian chờ FTP phải từ 5 đến 600 giây.");
            }
        }
    }
}
