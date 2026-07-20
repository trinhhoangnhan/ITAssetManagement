using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Forms
{
    public partial class frmPrinterSettings : DevExpress.XtraEditors.XtraForm
    {
        private IList<PaperSourceOption> _paperSources = new List<PaperSourceOption>();
        private bool _loading;

        public frmPrinterSettings()
        {
            InitializeComponent();
        }

        private void frmPrinterSettings_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            RunSafe(LoadSettings);
        }

        private void LoadSettings()
        {
            _loading = true;
            try
            {
                PrinterConfiguration current = PrinterConfigurationStore.Load();
                LoadPrinters();

                SelectComboValue(cboLabelPrinter, current.LabelPrinterName);
                SelectComboValue(cboDocumentPrinter, current.DocumentPrinterName);
                LoadDocumentTrays(current.DocumentPaperSourceRawKind, current.DocumentPaperSourceName);
                UpdateStatusText();
            }
            finally
            {
                _loading = false;
            }
        }

        private void LoadPrinters()
        {
            IList<string> printers = PrinterConfigurationStore.GetInstalledPrinters();

            cboLabelPrinter.Properties.Items.Clear();
            cboDocumentPrinter.Properties.Items.Clear();
            foreach (string printer in printers)
            {
                cboLabelPrinter.Properties.Items.Add(printer);
                cboDocumentPrinter.Properties.Items.Add(printer);
            }
        }

        private void LoadDocumentTrays(int? selectedRawKind = null, string selectedName = null)
        {
            string printerName = Convert.ToString(cboDocumentPrinter.EditValue);
            _paperSources = PrinterConfigurationStore.GetPaperSources(printerName);

            cboDocumentTray.Properties.Items.Clear();
            foreach (PaperSourceOption item in _paperSources)
            {
                cboDocumentTray.Properties.Items.Add(item);
            }

            PaperSourceOption selected = _paperSources.FirstOrDefault(x =>
                selectedRawKind.HasValue && x.RawKind == selectedRawKind.Value);
            if (selected == null && !string.IsNullOrWhiteSpace(selectedName))
            {
                selected = _paperSources.FirstOrDefault(x => string.Equals(
                    x.SourceName,
                    selectedName,
                    StringComparison.OrdinalIgnoreCase));
            }

            cboDocumentTray.EditValue = selected;
            if (selected == null && _paperSources.Count > 0)
            {
                cboDocumentTray.SelectedIndex = 0;
            }
        }

        private void SaveSettings()
        {
            string labelPrinter = Convert.ToString(cboLabelPrinter.EditValue).Trim();
            string documentPrinter = Convert.ToString(cboDocumentPrinter.EditValue).Trim();

            if (string.IsNullOrWhiteSpace(labelPrinter))
            {
                throw new InvalidOperationException("Vui lòng chọn máy in nhãn.");
            }

            if (string.IsNullOrWhiteSpace(documentPrinter))
            {
                throw new InvalidOperationException("Vui lòng chọn máy in văn bản.");
            }

            if (!PrinterConfigurationStore.IsPrinterInstalled(labelPrinter))
            {
                throw new InvalidOperationException("Máy in nhãn không tồn tại hoặc chưa sẵn sàng.");
            }

            if (!PrinterConfigurationStore.IsPrinterInstalled(documentPrinter))
            {
                throw new InvalidOperationException("Máy in văn bản không tồn tại hoặc chưa sẵn sàng.");
            }

            PaperSourceOption paperSource = cboDocumentTray.EditValue as PaperSourceOption;
            if (_paperSources.Count > 0 && paperSource == null)
            {
                throw new InvalidOperationException("Vui lòng chọn khay giấy cho máy in văn bản.");
            }

            PrinterConfigurationStore.Save(new PrinterConfiguration
            {
                LabelPrinterName = labelPrinter,
                DocumentPrinterName = documentPrinter,
                DocumentPaperSourceName = paperSource == null ? string.Empty : paperSource.SourceName,
                DocumentPaperSourceRawKind = paperSource == null ? (int?)null : paperSource.RawKind
            });

            UiHelper.ShowInfo("Đã lưu cấu hình máy in.");
            DialogResult = DialogResult.OK;
            Close();
        }

        private void UpdateStatusText()
        {
            lblStatus.Text = "Máy in nhãn được dùng cho nhãn 50 × 25 mm. "
                + "Máy in văn bản và khay giấy được dùng cho phiếu cấp phát, thu hồi, bảo trì và sự cố.";
        }

        private static void SelectComboValue(DevExpress.XtraEditors.ComboBoxEdit combo, string value)
        {
            combo.EditValue = null;
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            for (int i = 0; i < combo.Properties.Items.Count; i++)
            {
                if (string.Equals(
                    Convert.ToString(combo.Properties.Items[i]),
                    value,
                    StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }

            // Giữ lại tên máy in đã cấu hình để người dùng thấy máy in cũ
            // ngay cả khi driver hiện không được cài trên máy.
            combo.Properties.Items.Add(value);
            combo.EditValue = value;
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

        private void cboDocumentPrinter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            RunSafe(delegate { LoadDocumentTrays(); });
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RunSafe(LoadSettings);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            RunSafe(SaveSettings);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
