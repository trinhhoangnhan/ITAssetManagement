using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Forms
{
    public partial class frmBaoCaoThietBi : DevExpress.XtraEditors.XtraForm
    {
        private readonly ReportBUS _bus = new ReportBUS();

        public frmBaoCaoThietBi()
        {
            InitializeComponent();
        }

        private void frmBaoCaoThietBi_Load(object sender, EventArgs e)
        {
            if (!DesignModeHelper.IsDesignMode(this))
            {
                LoadReports();
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            RunSafe(LoadAll);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void RunSafe(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void LoadAll()
        {
            LoadReports();
            dashboardControl.ReloadData();
        }

        private void LoadReports()
        {
            DataTable byDepartment = _bus.ByDepartment();
            gridDepartment.DataSource = byDepartment;

            DataTable byLocation = _bus.ByLocation();
            gridLocation.DataSource = byLocation;

            DataTable byUser = _bus.ByUser();
            gridUser.DataSource = byUser;

            DataTable byCategory = _bus.ByCategory();
            gridCategory.DataSource = byCategory;

            DataTable byStatus = _bus.ByStatus();
            gridStatus.DataSource = byStatus;
        }
    }
}
