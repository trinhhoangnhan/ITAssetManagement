using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing.Printing;
using System.Linq;

namespace ITAssetManagement.UI.Helpers
{
    internal sealed class PrinterConfiguration
    {
        public string LabelPrinterName { get; set; }
        public string DocumentPrinterName { get; set; }
        public string DocumentPaperSourceName { get; set; }
        public int? DocumentPaperSourceRawKind { get; set; }
    }

    internal sealed class PaperSourceOption
    {
        public string SourceName { get; set; }
        public int RawKind { get; set; }

        public override string ToString()
        {
            return string.IsNullOrWhiteSpace(SourceName)
                ? "Khay giấy " + RawKind
                : SourceName;
        }
    }

    internal static class PrinterConfigurationStore
    {
        private const string LabelPrinterKey = "Printing.LabelPrinterName";
        private const string DocumentPrinterKey = "Printing.DocumentPrinterName";
        private const string DocumentTrayNameKey = "Printing.DocumentPaperSourceName";
        private const string DocumentTrayRawKindKey = "Printing.DocumentPaperSourceRawKind";

        public static PrinterConfiguration Load()
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            KeyValueConfigurationCollection settings = config.AppSettings.Settings;

            int rawKind;
            string rawKindText = GetValue(settings, DocumentTrayRawKindKey);

            return new PrinterConfiguration
            {
                LabelPrinterName = GetValue(settings, LabelPrinterKey),
                DocumentPrinterName = GetValue(settings, DocumentPrinterKey),
                DocumentPaperSourceName = GetValue(settings, DocumentTrayNameKey),
                DocumentPaperSourceRawKind = int.TryParse(rawKindText, out rawKind)
                    ? (int?)rawKind
                    : null
            };
        }

        public static void Save(PrinterConfiguration value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            KeyValueConfigurationCollection settings = config.AppSettings.Settings;

            SetValue(settings, LabelPrinterKey, value.LabelPrinterName);
            SetValue(settings, DocumentPrinterKey, value.DocumentPrinterName);
            SetValue(settings, DocumentTrayNameKey, value.DocumentPaperSourceName);
            SetValue(
                settings,
                DocumentTrayRawKindKey,
                value.DocumentPaperSourceRawKind.HasValue
                    ? value.DocumentPaperSourceRawKind.Value.ToString()
                    : string.Empty);

            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        public static IList<string> GetInstalledPrinters()
        {
            List<string> result = new List<string>();
            foreach (string printerName in PrinterSettings.InstalledPrinters)
            {
                if (!string.IsNullOrWhiteSpace(printerName))
                {
                    result.Add(printerName);
                }
            }

            return result
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        public static IList<PaperSourceOption> GetPaperSources(string printerName)
        {
            List<PaperSourceOption> result = new List<PaperSourceOption>();
            if (string.IsNullOrWhiteSpace(printerName))
            {
                return result;
            }

            PrinterSettings printerSettings = new PrinterSettings();
            printerSettings.PrinterName = printerName;
            if (!printerSettings.IsValid)
            {
                return result;
            }

            foreach (PaperSource source in printerSettings.PaperSources)
            {
                result.Add(new PaperSourceOption
                {
                    SourceName = source.SourceName,
                    RawKind = source.RawKind
                });
            }

            return result
                .GroupBy(x => x.RawKind)
                .Select(x => x.First())
                .OrderBy(x => x.SourceName, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        public static bool IsPrinterInstalled(string printerName)
        {
            if (string.IsNullOrWhiteSpace(printerName))
            {
                return false;
            }

            PrinterSettings printerSettings = new PrinterSettings();
            printerSettings.PrinterName = printerName;
            return printerSettings.IsValid;
        }

        public static PaperSource ResolveDocumentPaperSource(PrinterConfiguration configuration)
        {
            if (configuration == null || string.IsNullOrWhiteSpace(configuration.DocumentPrinterName))
            {
                return null;
            }

            PrinterSettings printerSettings = new PrinterSettings();
            printerSettings.PrinterName = configuration.DocumentPrinterName;
            if (!printerSettings.IsValid)
            {
                return null;
            }

            foreach (PaperSource source in printerSettings.PaperSources)
            {
                bool sameRawKind = configuration.DocumentPaperSourceRawKind.HasValue
                    && source.RawKind == configuration.DocumentPaperSourceRawKind.Value;
                bool sameName = !string.IsNullOrWhiteSpace(configuration.DocumentPaperSourceName)
                    && string.Equals(
                        source.SourceName,
                        configuration.DocumentPaperSourceName,
                        StringComparison.OrdinalIgnoreCase);

                if (sameRawKind || sameName)
                {
                    return source;
                }
            }

            return null;
        }

        private static string GetValue(KeyValueConfigurationCollection settings, string key)
        {
            KeyValueConfigurationElement item = settings[key];
            return item == null ? string.Empty : item.Value ?? string.Empty;
        }

        private static void SetValue(KeyValueConfigurationCollection settings, string key, string value)
        {
            string safeValue = value ?? string.Empty;
            KeyValueConfigurationElement item = settings[key];
            if (item == null)
            {
                settings.Add(key, safeValue);
            }
            else
            {
                item.Value = safeValue;
            }
        }
    }
}
