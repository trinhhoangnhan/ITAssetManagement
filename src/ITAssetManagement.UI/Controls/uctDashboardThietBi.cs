using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using ITAssetManagement.BUS;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Controls
{
    public partial class uctDashboardThietBi : DevExpress.XtraEditors.XtraUserControl
    {
        private readonly ReportBUS _reportBus = new ReportBUS();
        private readonly MasterDataBUS _masterBus = new MasterDataBUS();

        private readonly Dictionary<string, int> _statusMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> _categoryMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> _departmentMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _maintenanceMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, DateTime> _monthMap = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        private string _maintenanceBucket;
        private bool _initialized;
        private bool _loading;

        public uctDashboardThietBi()
        {
            InitializeComponent();

            chartStatus.MouseClick += chartStatus_MouseClick;
            chartCategory.MouseClick += chartCategory_MouseClick;
            chartDepartment.MouseClick += chartDepartment_MouseClick;
            chartMaintenance.MouseClick += chartMaintenance_MouseClick;
            chartActivity.MouseClick += chartActivity_MouseClick;
            viewAssets.RowStyle += viewAssets_RowStyle;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignModeHelper.IsDesignMode(this) || _initialized)
            {
                return;
            }

            _initialized = true;
            InitializeFilters();
            ReloadData();
        }

        public void ReloadData()
        {
            if (DesignModeHelper.IsDesignMode(this) || _loading)
            {
                return;
            }

            if (!_initialized)
            {
                _initialized = true;
                InitializeFilters();
            }

            try
            {
                _loading = true;
                DataSet data = _reportBus.Dashboard(
                    GetNullableDate(deFrom),
                    GetNullableDate(deTo),
                    GetNullableInt(lkDepartment.EditValue),
                    GetNullableInt(lkBuilding.EditValue),
                    GetNullableInt(lkCategory.EditValue),
                    GetNullableShort(lkStatus.EditValue),
                    _maintenanceBucket);

                BindDashboard(data);
                UpdateFilterCaption();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
            finally
            {
                _loading = false;
            }
        }

        private void InitializeFilters()
        {
            DateTime thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            deFrom.EditValue = thisMonth.AddMonths(-11);
            deTo.EditValue = DateTime.Today;

            BindLookup(lkDepartment, _masterBus.GetDonVi(false), "TenDonVi", "DonViID");
            BindLookup(lkBuilding, _masterBus.GetToaNha(false), "TenToaNha", "ToaNhaID");
            BindLookup(lkCategory, _masterBus.GetChungLoai(false), "TenChungLoai", "ChungLoaiID");
            BindLookup(lkStatus, _masterBus.GetTrangThai(), "TenTrangThai", "TrangThaiID");
        }

        private static void BindLookup(DevExpress.XtraEditors.SearchLookUpEdit lookup, DataTable data, string displayMember, string valueMember)
        {
            lookup.Properties.DataSource = data;
            lookup.Properties.DisplayMember = displayMember;
            lookup.Properties.ValueMember = valueMember;
            lookup.Properties.NullText = "Tất cả";
            lookup.EditValue = null;
        }

        private void BindDashboard(DataSet ds)
        {
            if (ds == null || ds.Tables.Count < 8)
            {
                throw new InvalidOperationException("Stored Procedure dashboard chưa trả đủ 8 bảng dữ liệu theo thiết kế v1.8.0.");
            }

            BindKpis(ds.Tables[0]);
            BindStatusChart(ds.Tables[1]);
            BindCategoryChart(ds.Tables[2]);
            BindDepartmentChart(ds.Tables[3]);
            BindActivityChart(ds.Tables[4]);
            BindMaintenanceChart(ds.Tables[5]);
            gridAssets.DataSource = ds.Tables[6];
            gridRecent.DataSource = ds.Tables[7];

            lblAssetCount.Text = string.Format("Danh sách chi tiết: {0:N0} thiết bị", ds.Tables[6].Rows.Count);
            viewAssets.BestFitColumns();
        }

        private void BindKpis(DataTable table)
        {
            if (table.Rows.Count == 0)
            {
                return;
            }

            DataRow row = table.Rows[0];
            SetKpi(lblTotalValue, row, "TongThietBi");
            SetKpi(lblInUseValue, row, "DangSuDung");
            SetKpi(lblStockValue, row, "TonKho");
            SetKpi(lblMaintenanceValue, row, "DangBaoTriSuaChua");
            SetKpi(lblUnassignedValue, row, "ChuaDuViTri");
            SetKpi(lblWarrantyValue, row, "BaoHanhCanhBao");
            SetKpi(lblOverdueValue, row, "QuaHanBaoTri");
            SetKpi(lblIncidentValue, row, "SuCoMoi");
        }

        private static void SetKpi(DevExpress.XtraEditors.LabelControl label, DataRow row, string field)
        {
            long value = row.Table.Columns.Contains(field) && row[field] != DBNull.Value
                ? Convert.ToInt64(row[field])
                : 0L;
            label.Text = value.ToString("N0");
        }

        private void BindStatusChart(DataTable table)
        {
            _statusMap.Clear();
            Series series = CreateSeries("Trạng thái", ViewType.Doughnut, table, "TenTrangThai", "SoLuong", "TrangThaiID", _statusMap);
            ConfigureSingleSeriesChart(chartStatus, series, "Thiết bị theo trạng thái", true);
        }

        private void BindCategoryChart(DataTable table)
        {
            _categoryMap.Clear();
            Series series = CreateSeries("Chủng loại", ViewType.Bar, table, "TenChungLoai", "SoLuong", "ChungLoaiID", _categoryMap);
            ConfigureSingleSeriesChart(chartCategory, series, "Thiết bị theo chủng loại", false);
        }

        private void BindDepartmentChart(DataTable table)
        {
            _departmentMap.Clear();
            Series series = CreateSeries("Khoa/phòng", ViewType.Bar, table, "TenDonVi", "SoLuong", "DonViID", _departmentMap);
            ConfigureSingleSeriesChart(chartDepartment, series, "Top khoa/phòng theo số thiết bị", false);
        }

        private void BindMaintenanceChart(DataTable table)
        {
            _maintenanceMap.Clear();
            chartMaintenance.Series.Clear();
            chartMaintenance.Titles.Clear();
            chartMaintenance.Titles.Add(new ChartTitle { Text = "Kế hoạch bảo trì" });

            Series series = new Series("Bảo trì", ViewType.Bar);
            foreach (DataRow row in table.Rows)
            {
                string label = Convert.ToString(row["TenBucket"]);
                string code = Convert.ToString(row["MaBucket"]);
                double value = Convert.ToDouble(row["SoLuong"]);
                series.Points.Add(new SeriesPoint(label, value));
                if (!_maintenanceMap.ContainsKey(label))
                {
                    _maintenanceMap.Add(label, code);
                }
            }
            series.LabelsVisibility = DefaultBoolean.True;
            chartMaintenance.Series.Add(series);
            chartMaintenance.Legend.Visibility = DefaultBoolean.False;
        }

        private void BindActivityChart(DataTable table)
        {
            _monthMap.Clear();
            chartActivity.Series.Clear();
            chartActivity.Titles.Clear();
            chartActivity.Titles.Add(new ChartTitle { Text = "Xu hướng hoạt động quản lý theo tháng" });

            AddActivitySeries(chartActivity, table, "Cấp phát", "CapPhat");
            AddActivitySeries(chartActivity, table, "Thu hồi", "ThuHoi");
            AddActivitySeries(chartActivity, table, "Ghi nhận vị trí", "GhiNhanViTri");
            AddActivitySeries(chartActivity, table, "Bảo trì", "BaoTri");
            AddActivitySeries(chartActivity, table, "Sự cố", "SuCo");
            AddActivitySeries(chartActivity, table, "Thanh lý", "ThanhLy");

            foreach (DataRow row in table.Rows)
            {
                string label = Convert.ToString(row["ThangHienThi"]);
                DateTime month = Convert.ToDateTime(row["Thang"]);
                if (!_monthMap.ContainsKey(label))
                {
                    _monthMap.Add(label, month);
                }
            }

            chartActivity.Legend.Visibility = DefaultBoolean.True;
        }

        private static void AddActivitySeries(ChartControl chart, DataTable table, string caption, string field)
        {
            Series series = new Series(caption, ViewType.Line);
            foreach (DataRow row in table.Rows)
            {
                string month = Convert.ToString(row["ThangHienThi"]);
                double value = row[field] == DBNull.Value ? 0D : Convert.ToDouble(row[field]);
                series.Points.Add(new SeriesPoint(month, value));
            }
            series.LabelsVisibility = DefaultBoolean.False;
            chart.Series.Add(series);
        }

        private static Series CreateSeries(
            string seriesName,
            ViewType viewType,
            DataTable table,
            string argumentField,
            string valueField,
            string idField,
            IDictionary<string, int> map)
        {
            Series series = new Series(seriesName, viewType);
            foreach (DataRow row in table.Rows)
            {
                string argument = Convert.ToString(row[argumentField]);
                double value = row[valueField] == DBNull.Value ? 0D : Convert.ToDouble(row[valueField]);
                series.Points.Add(new SeriesPoint(argument, value));

                int id = row[idField] == DBNull.Value ? 0 : Convert.ToInt32(row[idField]);
                if (!map.ContainsKey(argument))
                {
                    map.Add(argument, id);
                }
            }
            return series;
        }

        private static void ConfigureSingleSeriesChart(ChartControl chart, Series series, string title, bool showLegend)
        {
            chart.Series.Clear();
            chart.Titles.Clear();
            chart.Titles.Add(new ChartTitle { Text = title });
            series.LabelsVisibility = DefaultBoolean.True;
            chart.Series.Add(series);
            chart.Legend.Visibility = showLegend ? DefaultBoolean.True : DefaultBoolean.False;
        }

        private void chartStatus_MouseClick(object sender, MouseEventArgs e)
        {
            ApplyChartFilter(chartStatus, e.Location, _statusMap, id =>
            {
                short selectedId = Convert.ToInt16(id);
                short? currentId = GetNullableShort(lkStatus.EditValue);
                lkStatus.EditValue = currentId.HasValue && currentId.Value == selectedId ? null : (object)selectedId;
            });
        }

        private void chartCategory_MouseClick(object sender, MouseEventArgs e)
        {
            ApplyChartFilter(chartCategory, e.Location, _categoryMap, id =>
            {
                int? currentId = GetNullableInt(lkCategory.EditValue);
                lkCategory.EditValue = currentId.HasValue && currentId.Value == id ? null : (object)id;
            });
        }

        private void chartDepartment_MouseClick(object sender, MouseEventArgs e)
        {
            ApplyChartFilter(chartDepartment, e.Location, _departmentMap, id =>
            {
                int? currentId = GetNullableInt(lkDepartment.EditValue);
                lkDepartment.EditValue = currentId.HasValue && currentId.Value == id ? null : (object)id;
            });
        }

        private void chartMaintenance_MouseClick(object sender, MouseEventArgs e)
        {
            ChartHitInfo hit = chartMaintenance.CalcHitInfo(e.Location);
            if (hit.SeriesPoint == null)
            {
                return;
            }

            string argument = hit.SeriesPoint.Argument;
            if (!_maintenanceMap.TryGetValue(argument, out string code))
            {
                return;
            }

            _maintenanceBucket = string.Equals(_maintenanceBucket, code, StringComparison.OrdinalIgnoreCase) ? null : code;
            ReloadData();
        }

        private void chartActivity_MouseClick(object sender, MouseEventArgs e)
        {
            ChartHitInfo hit = chartActivity.CalcHitInfo(e.Location);
            if (hit.SeriesPoint == null)
            {
                return;
            }

            string argument = hit.SeriesPoint.Argument;
            if (!_monthMap.TryGetValue(argument, out DateTime month))
            {
                return;
            }

            deFrom.EditValue = month.Date;
            deTo.EditValue = month.AddMonths(1).AddDays(-1).Date;
            ReloadData();
        }

        private void ApplyChartFilter(ChartControl chart, Point location, IDictionary<string, int> map, Action<int> apply)
        {
            ChartHitInfo hit = chart.CalcHitInfo(location);
            if (hit.SeriesPoint == null)
            {
                return;
            }

            string argument = hit.SeriesPoint.Argument;
            if (!map.TryGetValue(argument, out int id))
            {
                return;
            }

            apply(id);
            ReloadData();
        }


        private void viewAssets_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e)
        {
            if (e.RowHandle < 0)
            {
                return;
            }

            DataRow row = viewAssets.GetDataRow(e.RowHandle);
            if (row == null || !row.Table.Columns.Contains("CanhBao"))
            {
                return;
            }

            string warning = Convert.ToString(row["CanhBao"]);
            if (string.IsNullOrWhiteSpace(warning) || string.Equals(warning, "Bình thường", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (warning.IndexOf("Quá hạn", StringComparison.OrdinalIgnoreCase) >= 0 ||
                warning.IndexOf("Sự cố", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                e.Appearance.BackColor = Color.MistyRose;
                e.Appearance.ForeColor = Color.DarkRed;
            }
            else
            {
                e.Appearance.BackColor = Color.LemonChiffon;
                e.Appearance.ForeColor = Color.DarkGoldenrod;
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            ReloadData();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DateTime thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            deFrom.EditValue = thisMonth.AddMonths(-11);
            deTo.EditValue = DateTime.Today;
            lkDepartment.EditValue = null;
            lkBuilding.EditValue = null;
            lkCategory.EditValue = null;
            lkStatus.EditValue = null;
            _maintenanceBucket = null;
            ReloadData();
        }

        private void btnExportDetail_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                dialog.FileName = "Dashboard_ChiTietThietBi_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                gridAssets.ExportToXlsx(dialog.FileName);
                DevExpress.XtraEditors.XtraMessageBox.Show(this, "Đã xuất dữ liệu chi tiết.", "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateFilterCaption()
        {
            List<string> filters = new List<string>();
            DateTime? from = GetNullableDate(deFrom);
            DateTime? to = GetNullableDate(deTo);
            if (from.HasValue && to.HasValue)
            {
                filters.Add("Hoạt động: " + from.Value.ToString("dd/MM/yyyy") + " - " + to.Value.ToString("dd/MM/yyyy"));
            }

            if (lkDepartment.EditValue != null)
            {
                int departmentId = Convert.ToInt32(lkDepartment.EditValue);
                filters.Add("Khoa/phòng: " + (departmentId == 0 ? "Chưa phân khoa/phòng" : lkDepartment.Text));
            }
            if (lkBuilding.EditValue != null)
            {
                filters.Add("Tầng/tòa nhà: " + lkBuilding.Text);
            }

            if (lkCategory.EditValue != null)
            {
                filters.Add("Chủng loại: " + lkCategory.Text);
            }

            if (lkStatus.EditValue != null)
            {
                filters.Add("Trạng thái: " + lkStatus.Text);
            }

            if (!string.IsNullOrWhiteSpace(_maintenanceBucket))
            {
                filters.Add("Bảo trì: " + GetMaintenanceCaption(_maintenanceBucket));
            }

            lblActiveFilter.Text = filters.Count == 0
                ? "Bộ lọc đang áp dụng: Toàn bệnh viện"
                : "Bộ lọc đang áp dụng: " + string.Join(" | ", filters);
        }

        private static string GetMaintenanceCaption(string code)
        {
            switch ((code ?? string.Empty).ToUpperInvariant())
            {
                case "OVERDUE": return "Quá hạn";
                case "DUE_7": return "Đến hạn trong 7 ngày";
                case "DUE_30": return "Đến hạn trong 30 ngày";
                case "LATER": return "Còn trên 30 ngày";
                case "NO_PLAN": return "Chưa cấu hình";
                default: return code;
            }
        }

        private static DateTime? GetNullableDate(DevExpress.XtraEditors.DateEdit edit)
        {
            return edit.EditValue == null || edit.EditValue == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(edit.EditValue).Date;
        }

        private static int? GetNullableInt(object value)
        {
            return value == null || value == DBNull.Value ? (int?)null : Convert.ToInt32(value);
        }

        private static short? GetNullableShort(object value)
        {
            return value == null || value == DBNull.Value ? (short?)null : Convert.ToInt16(value);
        }
    }
}
