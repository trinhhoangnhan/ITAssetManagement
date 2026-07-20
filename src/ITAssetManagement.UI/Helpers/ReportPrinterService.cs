using System;
using System.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace ITAssetManagement.UI.Helpers
{
    internal enum ReportPrinterProfile
    {
        Label,
        Document
    }

    internal static class ReportPrinterService
    {
        public static void ShowPreview(XtraReport report, ReportPrinterProfile profile)
        {
            if (report == null)
            {
                throw new ArgumentNullException(nameof(report));
            }

            PrinterConfiguration configuration = RequireConfiguration(profile);
            ReportPrintTool printTool = CreatePrintTool(report, configuration, profile);
            printTool.ShowRibbonPreviewDialog();
        }

        public static void PrintDirect(XtraReport report, ReportPrinterProfile profile)
        {
            if (report == null)
            {
                throw new ArgumentNullException(nameof(report));
            }

            PrinterConfiguration configuration = RequireConfiguration(profile);
            ReportPrintTool printTool = CreatePrintTool(report, configuration, profile);

            // Máy in được gán tại report.PrinterName và xác nhận lại trong StartPrint.
            printTool.Print();
        }

        public static PrinterConfiguration RequireConfiguration(ReportPrinterProfile profile)
        {
            PrinterConfiguration configuration = PrinterConfigurationStore.Load();
            string printerName = GetPrinterName(configuration, profile);
            string displayName = profile == ReportPrinterProfile.Label
                ? "máy in nhãn"
                : "máy in văn bản";

            if (string.IsNullOrWhiteSpace(printerName))
            {
                throw new InvalidOperationException(
                    "Chưa cấu hình " + displayName + ". Vui lòng mở Hệ thống > Cài đặt máy in.");
            }

            if (!PrinterConfigurationStore.IsPrinterInstalled(printerName))
            {
                throw new InvalidOperationException(
                    "Máy in đã cấu hình không còn tồn tại hoặc chưa sẵn sàng: " + printerName
                    + ". Vui lòng cấu hình lại tại Hệ thống > Cài đặt máy in.");
            }

            return configuration;
        }

        private static ReportPrintTool CreatePrintTool(
            XtraReport report,
            PrinterConfiguration configuration,
            ReportPrinterProfile profile)
        {
            string printerName = GetPrinterName(configuration, profile);

            // PrinterName phải được đặt trước khi report tạo document.
            report.PrinterName = printerName;

            ReportPrintTool printTool = new ReportPrintTool(report);
            printTool.PrintingSystem.StartPrint += new PrintDocumentEventHandler(
                delegate (object sender, PrintDocumentEventArgs e)
                {
                    ApplyPrintDocumentSettings(e, configuration, profile);
                });

            return printTool;
        }

        private static void ApplyPrintDocumentSettings(
            PrintDocumentEventArgs e,
            PrinterConfiguration configuration,
            ReportPrinterProfile profile)
        {
            if (e == null || e.PrintDocument == null)
            {
                throw new InvalidOperationException("Không lấy được PrintDocument từ DevExpress PrintingSystem.");
            }

            string printerName = GetPrinterName(configuration, profile);
            PrintDocument printDocument = e.PrintDocument;
            printDocument.PrinterSettings.PrinterName = printerName;

            if (!printDocument.PrinterSettings.IsValid)
            {
                throw new InvalidOperationException(
                    "Máy in không hợp lệ hoặc driver chưa sẵn sàng: " + printerName + ".");
            }

            if (profile != ReportPrinterProfile.Document)
            {
                return;
            }

            if (!configuration.DocumentPaperSourceRawKind.HasValue
                && string.IsNullOrWhiteSpace(configuration.DocumentPaperSourceName))
            {
                return;
            }

            // Quan trọng: lấy PaperSource từ chính PrinterSettings của PrintDocument
            // đang in, không tái sử dụng đối tượng PaperSource được tạo từ PrinterSettings khác.
            PaperSource source = FindPaperSource(
                printDocument.PrinterSettings,
                configuration.DocumentPaperSourceRawKind,
                configuration.DocumentPaperSourceName);

            if (source == null)
            {
                throw new InvalidOperationException(
                    "Không tìm thấy khay giấy '" + configuration.DocumentPaperSourceName
                    + "' trên máy in " + printerName
                    + ". Vui lòng mở Hệ thống > Cài đặt máy in và chọn lại khay giấy.");
            }

            try
            {
                printDocument.DefaultPageSettings.PaperSource = source;
                printDocument.PrinterSettings.DefaultPageSettings.PaperSource = source;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Driver máy in không chấp nhận khay giấy '" + source.SourceName
                    + "'. Vui lòng chọn lại khay trong Hệ thống > Cài đặt máy in hoặc cập nhật driver máy in.",
                    ex);
            }
        }

        private static PaperSource FindPaperSource(
            PrinterSettings printerSettings,
            int? rawKind,
            string sourceName)
        {
            if (printerSettings == null || !printerSettings.IsValid)
            {
                return null;
            }

            PaperSource byName = null;
            foreach (PaperSource source in printerSettings.PaperSources)
            {
                if (rawKind.HasValue && source.RawKind == rawKind.Value)
                {
                    return source;
                }

                if (!string.IsNullOrWhiteSpace(sourceName)
                    && string.Equals(source.SourceName, sourceName, StringComparison.OrdinalIgnoreCase))
                {
                    byName = source;
                }
            }

            return byName;
        }

        private static string GetPrinterName(
            PrinterConfiguration configuration,
            ReportPrinterProfile profile)
        {
            return profile == ReportPrinterProfile.Label
                ? configuration.LabelPrinterName
                : configuration.DocumentPrinterName;
        }
    }
}
