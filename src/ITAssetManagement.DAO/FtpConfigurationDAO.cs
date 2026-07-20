using System;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;
using ITAssetManagement.DTO;

namespace ITAssetManagement.DAO
{
    public sealed class FtpConfigurationDAO
    {
        private const string HostKey = "Ftp.Host";
        private const string PortKey = "Ftp.Port";
        private const string UserKey = "Ftp.UserName";
        private const string PasswordKey = "Ftp.Password";
        private const string RootKey = "Ftp.RootPath";
        private const string PassiveKey = "Ftp.UsePassive";
        private const string SslKey = "Ftp.EnableSsl";
        private const string TimeoutKey = "Ftp.TimeoutSeconds";
        private const string PasswordPrefix = "DPAPI-LM-FTP-V1:";
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("ITAssetManagement.Ftp.Password.v1");

        public FtpConfigurationDTO Load()
        {
            ConfigurationManager.RefreshSection("appSettings");
            return new FtpConfigurationDTO
            {
                Host = Read(HostKey),
                Port = ReadInt(PortKey, 21),
                UserName = Read(UserKey),
                Password = Unprotect(Read(PasswordKey)),
                RootPath = NormalizeRootPath(Read(RootKey)),
                UsePassive = ReadBool(PassiveKey, true),
                EnableSsl = ReadBool(SslKey, false),
                TimeoutSeconds = ReadInt(TimeoutKey, 30)
            };
        }

        public void Save(FtpConfigurationDTO value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            Set(config, HostKey, value.Host == null ? string.Empty : value.Host.Trim());
            Set(config, PortKey, value.Port.ToString());
            Set(config, UserKey, value.UserName == null ? string.Empty : value.UserName.Trim());
            Set(config, PasswordKey, Protect(value.Password));
            Set(config, RootKey, NormalizeRootPath(value.RootPath));
            Set(config, PassiveKey, value.UsePassive.ToString());
            Set(config, SslKey, value.EnableSsl.ToString());
            Set(config, TimeoutKey, value.TimeoutSeconds.ToString());
            config.AppSettings.SectionInformation.ForceSave = true;
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        private static string Read(string key)
        {
            return ConfigurationManager.AppSettings[key] ?? string.Empty;
        }

        private static int ReadInt(string key, int defaultValue)
        {
            int value;
            return int.TryParse(Read(key), out value) ? value : defaultValue;
        }

        private static bool ReadBool(string key, bool defaultValue)
        {
            bool value;
            return bool.TryParse(Read(key), out value) ? value : defaultValue;
        }

        private static void Set(Configuration config, string key, string value)
        {
            KeyValueConfigurationElement item = config.AppSettings.Settings[key];
            if (item == null)
            {
                config.AppSettings.Settings.Add(key, value ?? string.Empty);
            }
            else
            {
                item.Value = value ?? string.Empty;
            }
        }

        private static string NormalizeRootPath(string path)
        {
            string value = string.IsNullOrWhiteSpace(path) ? "/ITAssetManagement" : path.Trim();
            value = value.Replace('\\', '/');
            if (!value.StartsWith("/", StringComparison.Ordinal))
            {
                value = "/" + value;
            }

            value = value.TrimEnd('/');
            return string.IsNullOrEmpty(value) ? "/" : value;
        }

        private static string Protect(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
            {
                return string.Empty;
            }

            byte[] input = Encoding.UTF8.GetBytes(plainText);
            byte[] output = ProtectedData.Protect(input, Entropy, DataProtectionScope.LocalMachine);
            return PasswordPrefix + Convert.ToBase64String(output);
        }

        private static string Unprotect(string encrypted)
        {
            if (string.IsNullOrWhiteSpace(encrypted))
            {
                return string.Empty;
            }

            if (!encrypted.StartsWith(PasswordPrefix, StringComparison.Ordinal))
            {
                return encrypted;
            }

            try
            {
                byte[] input = Convert.FromBase64String(encrypted.Substring(PasswordPrefix.Length));
                byte[] output = ProtectedData.Unprotect(input, Entropy, DataProtectionScope.LocalMachine);
                return Encoding.UTF8.GetString(output);
            }
            catch (Exception ex) when (ex is FormatException || ex is CryptographicException)
            {
                throw new ConfigurationErrorsException(
                    "Không giải mã được mật khẩu FTP. Cấu hình có thể được sao chép từ máy khác. Hãy cấu hình lại FTP.", ex);
            }
        }
    }
}
