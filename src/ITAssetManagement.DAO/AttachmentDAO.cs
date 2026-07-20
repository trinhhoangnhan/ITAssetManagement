using System;
using System.Data;
using ITAssetManagement.DTO;

namespace ITAssetManagement.DAO
{
    public sealed class AttachmentDAO
    {
        private readonly DbProvider _db = new DbProvider();

        public DataTable Search(string objectType, long objectId)
        {
            return _db.ExecuteDataTable("itam.usp_TepDinhKem_Search",
                DbProvider.Param("@LoaiDoiTuong", objectType, SqlDbType.VarChar),
                DbProvider.Param("@DoiTuongID", objectId, SqlDbType.BigInt));
        }

        public long Insert(TepDinhKemDTO value)
        {
            return Convert.ToInt64(_db.ExecuteScalar("itam.usp_TepDinhKem_Insert",
                DbProvider.Param("@LoaiDoiTuong", value.LoaiDoiTuong, SqlDbType.VarChar),
                DbProvider.Param("@DoiTuongID", value.DoiTuongID, SqlDbType.BigInt),
                DbProvider.Param("@TenFileGoc", value.TenFileGoc, SqlDbType.NVarChar),
                DbProvider.Param("@TenFileLuu", value.TenFileLuu, SqlDbType.NVarChar),
                DbProvider.Param("@DuongDanFtp", value.DuongDanFtp, SqlDbType.NVarChar),
                DbProvider.Param("@MimeType", value.MimeType, SqlDbType.VarChar),
                DbProvider.Param("@KichThuocBytes", value.KichThuocBytes, SqlDbType.BigInt),
                DbProvider.Param("@IsImage", value.IsImage, SqlDbType.Bit),
                DbProvider.Param("@MoTa", value.MoTa, SqlDbType.NVarChar),
                DbProvider.Param("@NguoiTaiLen", Environment.UserName, SqlDbType.NVarChar)));
        }

        public void Delete(long attachmentId, byte[] rowVersion)
        {
            _db.ExecuteNonQuery("itam.usp_TepDinhKem_Delete",
                DbProvider.Param("@TepDinhKemID", attachmentId, SqlDbType.BigInt),
                DbProvider.Param("@RowVersion", rowVersion, SqlDbType.Binary),
                DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar));
        }
    }
}
