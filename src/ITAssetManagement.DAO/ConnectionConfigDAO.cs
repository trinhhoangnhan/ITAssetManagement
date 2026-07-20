using System;
using System.Data;
using System.Data.SqlClient;
using ITAssetManagement.DTO;

namespace ITAssetManagement.DAO
{
    public sealed class ConnectionConfigDAO
    {
        public static bool RepairLegacyProtectedConfig(out string backupPath)
        {
            return ConnectionStringStore.RepairLegacyProtectedConfig(out backupPath);
        }

        public bool HasSavedConnectionString()
        {
            return ConnectionStringStore.HasSavedConnectionString();
        }

        public ConnectionSettingDTO Load()
        {
            string connectionString = ConnectionStringStore.LoadConnectionString();
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return new ConnectionSettingDTO { DatabaseName = "ITAssetManagement", TrustServerCertificate = true, ConnectTimeout = 15 };
            }

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectionString);
            return new ConnectionSettingDTO
            {
                ServerName = builder.DataSource,
                DatabaseName = builder.InitialCatalog,
                UseWindowsAuthentication = builder.IntegratedSecurity,
                UserName = builder.UserID,
                Password = builder.Password,
                TrustServerCertificate = builder.TrustServerCertificate,
                ConnectTimeout = builder.ConnectTimeout
            };
        }

        public string BuildConnectionString(ConnectionSettingDTO dto)
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = dto.ServerName,
                InitialCatalog = dto.DatabaseName,
                IntegratedSecurity = dto.UseWindowsAuthentication,
                TrustServerCertificate = dto.TrustServerCertificate,
                ConnectTimeout = dto.ConnectTimeout <= 0 ? 15 : dto.ConnectTimeout,
                MultipleActiveResultSets = true,
                ApplicationName = "ITAssetManagement"
            };
            if (!dto.UseWindowsAuthentication)
            {
                builder.UserID = dto.UserName;
                builder.Password = dto.Password;
            }
            return builder.ConnectionString;
        }

        public void Test(ConnectionSettingDTO dto)
        {
            using (SqlConnection connection = new SqlConnection(BuildConnectionString(dto)))
            using (SqlCommand command = new SqlCommand("itam.usp_System_Ping", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 15;
                connection.Open();
                command.ExecuteScalar();
            }
        }

        public void Save(ConnectionSettingDTO dto)
        {
            ConnectionStringStore.SaveConnectionString(BuildConnectionString(dto));
        }
    }
}
