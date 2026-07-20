using System;
using ITAssetManagement.DAO;
using ITAssetManagement.DTO;

namespace ITAssetManagement.BUS
{
    public sealed class ConnectionBUS
    {
        private readonly ConnectionConfigDAO _dao = new ConnectionConfigDAO();
        public static bool RepairLegacyProtectedConfig(out string backupPath) => ConnectionConfigDAO.RepairLegacyProtectedConfig(out backupPath);
        public bool HasSavedConnectionString() => _dao.HasSavedConnectionString();
        public ConnectionSettingDTO Load() => _dao.Load();
        public void Test(ConnectionSettingDTO dto) { Validate(dto); _dao.Test(dto); }
        public void Save(ConnectionSettingDTO dto) { Validate(dto); _dao.Save(dto); }
        private static void Validate(ConnectionSettingDTO dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            dto.ServerName = ValidationHelper.Required(dto.ServerName, "Tên SQL Server");
            dto.DatabaseName = ValidationHelper.Required(dto.DatabaseName, "Tên database");
            if (!dto.UseWindowsAuthentication)
            {
                dto.UserName = ValidationHelper.Required(dto.UserName, "Tài khoản SQL");
                dto.Password = dto.Password ?? string.Empty;
            }
        }
    }
}
