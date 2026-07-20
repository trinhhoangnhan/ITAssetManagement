using System;
using System.Data;
using ITAssetManagement.DAO;

namespace ITAssetManagement.BUS
{
    public sealed class ReportBUS
    {
        private readonly ReportDAO _dao = new ReportDAO();

        public DataTable ByDepartment() => _dao.ByDepartment();
        public DataTable ByLocation() => _dao.ByLocation();
        public DataTable ByUser() => _dao.ByUser();
        public DataTable ByCategory() => _dao.ByCategory();
        public DataTable ByStatus() => _dao.ByStatus();

        public DataSet Dashboard(
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int? departmentId = null,
            int? buildingId = null,
            int? categoryId = null,
            short? statusId = null,
            string maintenanceBucket = null)
        {
            if (fromDate.HasValue && toDate.HasValue && fromDate.Value.Date > toDate.Value.Date)
            {
                throw new ArgumentException("Từ ngày không được lớn hơn đến ngày.");
            }

            return _dao.Dashboard(
                fromDate,
                toDate,
                departmentId,
                buildingId,
                categoryId,
                statusId,
                string.IsNullOrWhiteSpace(maintenanceBucket) ? null : maintenanceBucket.Trim().ToUpperInvariant());
        }
    }
}
