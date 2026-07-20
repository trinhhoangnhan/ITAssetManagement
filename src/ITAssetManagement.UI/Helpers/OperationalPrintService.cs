using System;
using System.Data;
using System.Windows.Forms;
using ITAssetManagement.UI.Reports;

namespace ITAssetManagement.UI.Helpers
{
    public static class OperationalPrintService
    {
        public static void ShowPreview(DataSet data, string title, IWin32Window owner)
        {
            if (data == null || data.Tables.Count == 0)
            {
                throw new InvalidOperationException("Không có dữ liệu để in phiếu.");
            }

            using (rptPhieuNghiepVu report = new rptPhieuNghiepVu())
            {
                report.BindData(data, title);
                ReportPrinterService.ShowPreview(report, ReportPrinterProfile.Document);
            }
        }

        public static void PrintDirect(DataSet data, string title, IWin32Window owner)
        {
            if (data == null || data.Tables.Count == 0)
            {
                throw new InvalidOperationException("Không có dữ liệu để in phiếu.");
            }

            using (rptPhieuNghiepVu report = new rptPhieuNghiepVu())
            {
                report.BindData(data, title);
                ReportPrinterService.PrintDirect(report, ReportPrinterProfile.Document);
            }
        }
    }
}
