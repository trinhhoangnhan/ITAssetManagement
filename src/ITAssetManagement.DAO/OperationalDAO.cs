using System;
using System.Data;
using System.Data.SqlClient;
using ITAssetManagement.DTO;

namespace ITAssetManagement.DAO
{
    public sealed class OperationalDAO
    {
        private readonly DbProvider _db = new DbProvider();
        public DataTable SearchDevice(string keyword) => _db.ExecuteDataTable("itam.usp_ThietBi_FindByCode", DbProvider.Param("@Keyword", keyword, SqlDbType.NVarChar));
        public DataTable FindDeviceForLocation(string keyword) => _db.ExecuteDataTable("itam.usp_GhiNhanViTri_FindDevice", DbProvider.Param("@Keyword", keyword, SqlDbType.NVarChar));
        public DataTable CheckLocation(int phongId) => _db.ExecuteDataTable("itam.usp_GhiNhanViTri_CheckLocation", DbProvider.Param("@PhongID", phongId, SqlDbType.Int));
        public DataTable SearchLocationRecords(string keyword) => _db.ExecuteDataTable("itam.usp_GhiNhanViTri_Search", DbProvider.Param("@Keyword", keyword, SqlDbType.NVarChar));
        public DataSet GetLocationRecord(long id) => _db.ExecuteDataSet("itam.usp_GhiNhanViTri_GetById", DbProvider.Param("@PhieuGhiNhanID", id, SqlDbType.BigInt));
        public long SaveLocation(GhiNhanViTriDTO x, string ids) => Convert.ToInt64(_db.ExecuteScalar("itam.usp_GhiNhanViTri_Save",
            DbProvider.Param("@PhieuGhiNhanID", x.PhieuGhiNhanID, SqlDbType.BigInt), DbProvider.Param("@NgayGhiNhan", x.NgayGhiNhan, SqlDbType.DateTime2),
            DbProvider.Param("@DonViID", x.DonViID, SqlDbType.Int), DbProvider.Param("@ToaNhaID", x.ToaNhaID, SqlDbType.Int), DbProvider.Param("@PhongID", x.PhongID, SqlDbType.Int),
            DbProvider.Param("@ViTriLapMay", x.ViTriLapMay, SqlDbType.NVarChar), DbProvider.Param("@NguoiSuDungID", x.NguoiSuDungID, SqlDbType.BigInt),
            DbProvider.Param("@NhanVienGhiNhanID", x.NhanVienGhiNhanID, SqlDbType.BigInt), DbProvider.Param("@GhiChu", x.GhiChu, SqlDbType.NVarChar),
            DbProvider.Param("@ThietBiIDs", ids, SqlDbType.VarChar), DbProvider.Param("@RowVersion", x.RowVersion, SqlDbType.Binary), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar)));
        public byte[] ConfirmLocation(long id, byte[] rv) => (byte[])_db.ExecuteScalar("itam.usp_GhiNhanViTri_Confirm", DbProvider.Param("@PhieuGhiNhanID", id, SqlDbType.BigInt), DbProvider.Param("@RowVersion", rv, SqlDbType.Binary), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar));
        public long ImportAllocation(long id, byte[] rv) => Convert.ToInt64(_db.ExecuteScalar("itam.usp_GhiNhanViTri_ImportAllocation", DbProvider.Param("@PhieuGhiNhanID", id, SqlDbType.BigInt), DbProvider.Param("@RowVersion", rv, SqlDbType.Binary), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar)));

        public DataTable SearchMaintenance(string keyword) => _db.ExecuteDataTable("itam.usp_BaoTri_Search", DbProvider.Param("@Keyword", keyword, SqlDbType.NVarChar));
        public long SaveMaintenance(BaoTriThietBiDTO x) => Convert.ToInt64(_db.ExecuteScalar("itam.usp_BaoTri_Save", ParamsMaintenance(x)));
        private static SqlParameter[] ParamsMaintenance(BaoTriThietBiDTO x) => new[] { DbProvider.Param("@BaoTriID", x.BaoTriID, SqlDbType.BigInt), DbProvider.Param("@ThietBiID", x.ThietBiID, SqlDbType.BigInt), DbProvider.Param("@NgayBaoTri", x.NgayBaoTri, SqlDbType.DateTime2), DbProvider.Param("@NhanVienBaoTriID", x.NhanVienBaoTriID, SqlDbType.BigInt), DbProvider.Param("@TinhTrangTruocID", x.TinhTrangTruocID, SqlDbType.SmallInt), DbProvider.Param("@TinhTrangSauID", x.TinhTrangSauID, SqlDbType.SmallInt), DbProvider.Param("@NoiDungBaoTri", x.NoiDungBaoTri, SqlDbType.NVarChar), DbProvider.Param("@GhiChu", x.GhiChu, SqlDbType.NVarChar), DbProvider.Param("@NgayBaoTriTiepTheo", x.NgayBaoTriTiepTheo, SqlDbType.Date), DbProvider.Param("@RowVersion", x.RowVersion, SqlDbType.Binary), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar) };
        public byte[] ConfirmMaintenance(long id, byte[] rv) => (byte[])_db.ExecuteScalar("itam.usp_BaoTri_Confirm", DbProvider.Param("@BaoTriID", id, SqlDbType.BigInt), DbProvider.Param("@RowVersion", rv, SqlDbType.Binary), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar));
        public DataSet GetMaintenancePrint(long id) => _db.ExecuteDataSet("itam.usp_BaoTri_GetPrintData", DbProvider.Param("@BaoTriID", id, SqlDbType.BigInt));

        public DataTable SearchIncident(string keyword) => _db.ExecuteDataTable("itam.usp_SuCo_Search", DbProvider.Param("@Keyword", keyword, SqlDbType.NVarChar));
        public long SaveIncident(SuCoThietBiDTO x) => Convert.ToInt64(_db.ExecuteScalar("itam.usp_SuCo_Save", DbProvider.Param("@SuCoID", x.SuCoID, SqlDbType.BigInt), DbProvider.Param("@ThietBiID", x.ThietBiID, SqlDbType.BigInt), DbProvider.Param("@NgaySuCo", x.NgaySuCo, SqlDbType.DateTime2), DbProvider.Param("@NguoiBaoID", x.NguoiBaoID, SqlDbType.BigInt), DbProvider.Param("@NhanVienTiepNhanID", x.NhanVienTiepNhanID, SqlDbType.BigInt), DbProvider.Param("@MoTaSuCo", x.MoTaSuCo, SqlDbType.NVarChar), DbProvider.Param("@HuongXuTriTrangThaiID", x.HuongXuTriTrangThaiID, SqlDbType.SmallInt), DbProvider.Param("@KetQuaXuLy", x.KetQuaXuLy, SqlDbType.NVarChar), DbProvider.Param("@GhiChu", x.GhiChu, SqlDbType.NVarChar), DbProvider.Param("@RowVersion", x.RowVersion, SqlDbType.Binary), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar)));
        public byte[] ConfirmIncident(long id, byte[] rv) => (byte[])_db.ExecuteScalar("itam.usp_SuCo_Confirm", DbProvider.Param("@SuCoID", id, SqlDbType.BigInt), DbProvider.Param("@RowVersion", rv, SqlDbType.Binary), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar));
        public DataSet GetIncidentPrint(long id) => _db.ExecuteDataSet("itam.usp_SuCo_GetPrintData", DbProvider.Param("@SuCoID", id, SqlDbType.BigInt));

        public DataTable SearchLiquidation(string keyword) => _db.ExecuteDataTable("itam.usp_ThanhLy_Search", DbProvider.Param("@Keyword", keyword, SqlDbType.NVarChar));
        public long SaveLiquidation(ThanhLyThietBiDTO x) => Convert.ToInt64(_db.ExecuteScalar("itam.usp_ThanhLy_Save", DbProvider.Param("@ThanhLyID", x.ThanhLyID, SqlDbType.BigInt), DbProvider.Param("@ThietBiID", x.ThietBiID, SqlDbType.BigInt), DbProvider.Param("@NgayDeXuat", x.NgayDeXuat, SqlDbType.DateTime2), DbProvider.Param("@NhanVienDeXuatID", x.NhanVienDeXuatID, SqlDbType.BigInt), DbProvider.Param("@LyDoThanhLy", x.LyDoThanhLy, SqlDbType.NVarChar), DbProvider.Param("@GhiChu", x.GhiChu, SqlDbType.NVarChar), DbProvider.Param("@RowVersion", x.RowVersion, SqlDbType.Binary), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar)));
        public byte[] ConfirmLiquidation(long id, byte[] rv) => (byte[])_db.ExecuteScalar("itam.usp_ThanhLy_Confirm", DbProvider.Param("@ThanhLyID", id, SqlDbType.BigInt), DbProvider.Param("@RowVersion", rv, SqlDbType.Binary), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar));

        public DataTable SearchMaintenanceReminder() => _db.ExecuteDataTable("itam.usp_NhacBaoTri_Search");
        public long SaveMaintenanceConfig(CauHinhBaoTriDTO x) => Convert.ToInt64(_db.ExecuteScalar("itam.usp_CauHinhBaoTri_Save", DbProvider.Param("@CauHinhBaoTriID", x.CauHinhBaoTriID, SqlDbType.BigInt), DbProvider.Param("@ThietBiID", x.ThietBiID, SqlDbType.BigInt), DbProvider.Param("@ChuKyThang", x.ChuKyThang, SqlDbType.Int), DbProvider.Param("@NgayBaoTriGanNhat", x.NgayBaoTriGanNhat, SqlDbType.Date), DbProvider.Param("@NgayBaoTriKeTiep", x.NgayBaoTriKeTiep, SqlDbType.Date), DbProvider.Param("@NhacTruocNgay", x.NhacTruocNgay, SqlDbType.Int), DbProvider.Param("@IsActive", x.IsActive, SqlDbType.Bit)));
    }
}
