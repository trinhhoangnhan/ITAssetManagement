using System;
using System.Data;
using System.Windows.Forms;
using ITAssetManagement.UI.Reports;

namespace ITAssetManagement.UI.Helpers
{
    internal static class MovementPrintService
    {
        public static void ShowPreview(DataSet data, IWin32Window owner)
        {
            if (data == null || data.Tables.Count < 2 || data.Tables[0].Rows.Count == 0)
            {
                throw new InvalidOperationException("Không có dữ liệu để in phiếu.");
            }

            using (rptPhieuThietBi report = new rptPhieuThietBi(data))
            {
                ReportPrinterService.ShowPreview(report, ReportPrinterProfile.Document);
            }
        }

        public static void PrintDirect(DataSet data, IWin32Window owner)
        {
            if (data == null || data.Tables.Count < 2 || data.Tables[0].Rows.Count == 0)
            {
                throw new InvalidOperationException("Không có dữ liệu để in phiếu.");
            }

            using (rptPhieuThietBi report = new rptPhieuThietBi(data))
            {
                ReportPrinterService.PrintDirect(report, ReportPrinterProfile.Document);
            }
        }
    }
}
