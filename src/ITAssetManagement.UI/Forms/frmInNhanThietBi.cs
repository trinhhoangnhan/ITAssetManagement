using System;
using System.Collections.Generic;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
using ITAssetManagement.UI.Reports;

namespace ITAssetManagement.UI.Forms
{
    public partial class frmInNhanThietBi : DevExpress.XtraEditors.XtraForm
    {
        private readonly PhieuThietBiBUS _bus = new PhieuThietBiBUS();

        public frmInNhanThietBi()
        {
            InitializeComponent();
            this.Load += this.frmInNhanThietBi_Load;
            this.txtKeyword.Validated += this.txtKeyword_Validated;
        }

        private void frmInNhanThietBi_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            RunSafe(LoadData);
        }

        private void LoadData()
        {
            gridLabels.DataSource = _bus.SearchLabels(NormalizeKeyword());
        }

        private string NormalizeKeyword()
        {
            return string.IsNullOrWhiteSpace(txtKeyword.Text)
                ? null
                : txtKeyword.Text.Trim();
        }

        private List<NhanThietBiDTO> GetSelectedItems()
        {
            viewLabels.PostEditor();

            int[] handles = viewLabels.GetSelectedRows();
            if (handles == null || handles.Length == 0)
            {
                int focused = viewLabels.FocusedRowHandle;
                if (focused >= 0)
                {
                    handles = new[] { focused };
                }
            }

            List<NhanThietBiDTO> items = new List<NhanThietBiDTO>();
            if (handles == null)
            {
                return items;
            }

            foreach (int handle in handles)
            {
                if (handle < 0)
                {
                    continue;
                }

                DataRow row = viewLabels.GetDataRow(handle);
                if (row == null)
                {
                    continue;
                }

                items.Add(new NhanThietBiDTO
                {
                    ThietBiID = Convert.ToInt64(row["ThietBiID"]),
                    MaThietBi = Convert.ToString(row["MaThietBi"]),
                    TenThietBi = Convert.ToString(row["TenThietBi"]),
                    ServiceTag = Convert.ToString(row["ServiceTag"]),
                    NgayNhapKho = UiHelper.NullableDate(row["NgayNhapKho"])
                });
            }

            return items;
        }

        private rptNhanThietBi CreateSelectedReport()
        {
            List<NhanThietBiDTO> items = GetSelectedItems();
            if (items.Count == 0)
            {
                throw new InvalidOperationException("Vui lòng chọn ít nhất một thiết bị để xem hoặc in nhãn.");
            }

            rptNhanThietBi report = new rptNhanThietBi();
            report.BindData(items);
            return report;
        }

        private void PreviewSelected()
        {
            using (rptNhanThietBi report = CreateSelectedReport())
            {
                ReportPrinterService.ShowPreview(report, ReportPrinterProfile.Label);
            }
        }

        private void PrintSelected()
        {
            using (rptNhanThietBi report = CreateSelectedReport())
            {
                // Gửi thẳng tới máy in nhãn đã cấu hình, không mở Preview
                // và không hiển thị PrintDialog.
                ReportPrinterService.PrintDirect(report, ReportPrinterProfile.Label);
            }
        }

        private void FilterAndSelectValidatedKeyword()
        {
            string keyword = NormalizeKeyword();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return;
            }

            LoadData();
            viewLabels.ClearSelection();
            if (viewLabels.DataRowCount > 0)
            {
                viewLabels.SelectAll();
                viewLabels.FocusedRowHandle = 0;
            }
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

        private void txtKeyword_Validated(object sender, EventArgs e)
        {
            // Khi người dùng chưa nhập mã/Service Tag thì không truy vấn,
            // không thay đổi danh sách và không tự chọn dòng.
            RunSafe(FilterAndSelectValidatedKeyword);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            RunSafe(delegate
            {
                LoadData();
                viewLabels.ClearSelection();
                if (!string.IsNullOrWhiteSpace(NormalizeKeyword()) && viewLabels.DataRowCount > 0)
                {
                    viewLabels.SelectAll();
                }
            });
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            RunSafe(PreviewSelected);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            RunSafe(PrintSelected);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtKeyword.Text = string.Empty;
            RunSafe(delegate
            {
                LoadData();
                viewLabels.ClearSelection();
            });
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
