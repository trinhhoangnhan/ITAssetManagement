using System;
using System.Configuration;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;

namespace ITAssetManagement.DAO
{
    /// <summary>
    /// Lưu chuỗi kết nối đã mã hóa DPAPI ngay trong thuộc tính connectionString
    /// của section connectionStrings trong file App.config/exe.config.
    /// Không dùng ProtectSection nên không sinh configProtectionProvider.
    /// </summary>
    internal static class ConnectionStringStore
    {
        private const string Prefix = "DPAPI-LM-V2:";
        private const string LegacyPrefix = "DPAPI-LM-V1:";
        private const string LegacyEncryptedSettingKey = "ITAssetDb.Encrypted";
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("ITAssetManagement.ConnectionString.v2");
        private static readonly byte[] LegacyEntropy = Encoding.UTF8.GetBytes("ITAssetManagement.ConnectionString.v1");

        internal static bool HasSavedConnectionString()
        {
            string value = ReadConfiguredValue();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return true;
            }

            ConfigurationManager.RefreshSection("appSettings");
            return !string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings[LegacyEncryptedSettingKey]);
        }

        internal static string LoadConnectionString()
        {
            string configuredValue = ReadConfiguredValue();
            if (!string.IsNullOrWhiteSpace(configuredValue))
            {
                if (configuredValue.StartsWith(Prefix, StringComparison.Ordinal))
                {
                    return Unprotect(configuredValue, Prefix, Entropy);
                }

                // Tương thích cấu hình rõ cũ. Khi người dùng nhấn Lưu, giá trị
                // được chuyển sang DPAPI và vẫn nằm tại connectionStrings/ITAssetDb.
                return configuredValue;
            }

            // Tự chuyển dữ liệu do v1.2.1 lưu tại appSettings sang connectionStrings.
            ConfigurationManager.RefreshSection("appSettings");
            string legacyEncrypted = ConfigurationManager.AppSettings[LegacyEncryptedSettingKey];
            if (string.IsNullOrWhiteSpace(legacyEncrypted))
            {
                return null;
            }

            string plain = legacyEncrypted.StartsWith(LegacyPrefix, StringComparison.Ordinal)
                ? Unprotect(legacyEncrypted, LegacyPrefix, LegacyEntropy)
                : legacyEncrypted;
            SaveConnectionString(plain);
            return plain;
        }

        internal static void SaveConnectionString(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("Câu kết nối không được để trống.", nameof(connectionString));
            }

            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            ConnectionStringsSection section = config.ConnectionStrings;
            if (section.SectionInformation.IsProtected)
            {
                section.SectionInformation.UnprotectSection();
            }

            ConnectionStringSettings current = section.ConnectionStrings[DbProvider.ConnectionName];
            string encryptedValue = Protect(connectionString);
            if (current == null)
            {
                section.ConnectionStrings.Add(new ConnectionStringSettings(
                    DbProvider.ConnectionName,
                    encryptedValue,
                    "System.Data.SqlClient"));
            }
            else
            {
                current.ConnectionString = encryptedValue;
                current.ProviderName = "System.Data.SqlClient";
            }

            // Xóa khóa của v1.2.1 để chỉ còn một nguồn cấu hình chính thức.
            if (config.AppSettings.Settings[LegacyEncryptedSettingKey] != null)
            {
                config.AppSettings.Settings.Remove(LegacyEncryptedSettingKey);
            }

            section.SectionInformation.ForceSave = true;
            config.AppSettings.SectionInformation.ForceSave = true;
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("connectionStrings");
            ConfigurationManager.RefreshSection("appSettings");
        }

        private static string ReadConfiguredValue()
        {
            ConfigurationManager.RefreshSection("connectionStrings");
            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings[DbProvider.ConnectionName];
            return setting == null ? null : setting.ConnectionString;
        }

        private static string Protect(string plainText)
        {
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] protectedBytes = ProtectedData.Protect(
                plainBytes,
                Entropy,
                DataProtectionScope.LocalMachine);
            return Prefix + Convert.ToBase64String(protectedBytes);
        }

        private static string Unprotect(string encryptedValue, string prefix, byte[] entropy)
        {
            try
            {
                string payload = encryptedValue.StartsWith(prefix, StringComparison.Ordinal)
                    ? encryptedValue.Substring(prefix.Length)
                    : encryptedValue;
                byte[] protectedBytes = Convert.FromBase64String(payload);
                byte[] plainBytes = ProtectedData.Unprotect(
                    protectedBytes,
                    entropy,
                    DataProtectionScope.LocalMachine);
                return Encoding.UTF8.GetString(plainBytes);
            }
            catch (Exception ex) when (ex is FormatException || ex is CryptographicException)
            {
                throw new ConfigurationErrorsException(
                    "Không giải mã được câu kết nối trong App.config. Cấu hình có thể được sao chép từ máy khác hoặc đã bị thay đổi. Hãy cấu hình lại kết nối cơ sở dữ liệu.",
                    ex);
            }
        }

        /// <summary>
        /// Sửa file config do các phiên bản cũ tạo bằng ProtectSection.
        /// Hàm đọc XML thô để chạy được trước ConfigurationManager.
        /// </summary>
        internal static bool RepairLegacyProtectedConfig(out string backupPath)
        {
            backupPath = null;
            string configPath = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
            if (string.IsNullOrWhiteSpace(configPath) || !File.Exists(configPath))
            {
                return false;
            }

            XDocument document;
            try { document = XDocument.Load(configPath, LoadOptions.PreserveWhitespace); }
            catch { return false; }

            XElement root = document.Root;
            XElement connectionStrings = root == null ? null : root.Element("connectionStrings");
            if (connectionStrings == null || connectionStrings.Attribute("configProtectionProvider") == null)
            {
                return false;
            }

            backupPath = configPath + ".legacy-protected." + DateTime.Now.ToString("yyyyMMddHHmmss") + ".bak";
            File.Copy(configPath, backupPath, true);

            XElement replacement = new XElement("connectionStrings",
                new XElement("add",
                    new XAttribute("name", DbProvider.ConnectionName),
                    new XAttribute("providerName", "System.Data.SqlClient"),
                    new XAttribute("connectionString", string.Empty)));
            connectionStrings.ReplaceWith(replacement);
            document.Save(configPath);
            return true;
        }
    }
}
