using System;
using System.Data;

namespace ITAssetManagement.DAO
{
    public sealed class ReportDAO
    {
        private readonly DbProvider _db = new DbProvider();

        public DataTable ByDepartment() => _db.ExecuteDataTable("itam.usp_BaoCao_ThietBiTheoKhoa");
        public DataTable ByLocation() => _db.ExecuteDataTable("itam.usp_BaoCao_ThietBiTheoViTri");
        public DataTable ByUser() => _db.ExecuteDataTable("itam.usp_BaoCao_ThietBiTheoNguoiDung");
        public DataTable ByCategory() => _db.ExecuteDataTable("itam.usp_BaoCao_ThietBiTheoChungLoai");
        public DataTable ByStatus() => _db.ExecuteDataTable("itam.usp_BaoCao_ThietBiTheoTrangThai");

        public DataSet Dashboard(
            DateTime? fromDate,
            DateTime? toDate,
            int? departmentId,
            int? buildingId,
            int? categoryId,
            short? statusId,
            string maintenanceBucket)
        {
            return _db.ExecuteDataSet(
                "itam.usp_Dashboard_ThietBi",
                DbProvider.Param("@TuNgay", fromDate, SqlDbType.Date),
                DbProvider.Param("@DenNgay", toDate, SqlDbType.Date),
                DbProvider.Param("@DonViID", departmentId, SqlDbType.Int),
                DbProvider.Param("@ToaNhaID", buildingId, SqlDbType.Int),
                DbProvider.Param("@ChungLoaiID", categoryId, SqlDbType.Int),
                DbProvider.Param("@TrangThaiID", statusId, SqlDbType.SmallInt),
                DbProvider.Param("@BaoTriBucket", maintenanceBucket, SqlDbType.VarChar));
        }
    }
}
