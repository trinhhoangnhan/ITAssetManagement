using System.Data;
using System.Data.SqlClient;

namespace ITAssetManagement.DAO
{
    public sealed class CatalogTransferDAO
    {
        private readonly DbProvider _db = new DbProvider();
        public DataTable GetExportData(string catalogKey, bool includeInactive)
        {
            return _db.ExecuteDataTable("itam.usp_DanhMuc_Export",
                DbProvider.Param("@DanhMuc", catalogKey, SqlDbType.VarChar),
                DbProvider.Param("@IncludeInactive", includeInactive, SqlDbType.Bit));
        }
    }
}
