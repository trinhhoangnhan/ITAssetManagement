using System;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Forms
{
    [DesignerCategory("Form")]
    public partial class frmCrudBase : XtraForm
    {
        private readonly CatalogTransferBUS _catalogTransfer = new CatalogTransferBUS();
        private bool _isNewMode = true;
        private bool _loading;

        public frmCrudBase()
        {
            InitializeComponent();
        }

        protected virtual string CatalogKey => null;
        protected virtual void LoadData() { }
        protected virtual void NewItem() { }
        protected virtual void SaveItem() { }
        protected virtual void DeleteItem() { }
        protected virtual void OnMainFocusedRowChanged(DataRow row) { }

        protected void SetNewMode()
        {
            _isNewMode = true;
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        protected void SetEditMode()
        {
            _isNewMode = false;
            btnSave.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        protected void RunSafe(Action action)
        {
            try { action(); }
            catch (Exception ex) { UiHelper.ShowError(ex); }
        }

        private void viewMain_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (_loading || viewMain.FocusedRowHandle < 0)
            {
                return;
            }

            DataRow row = UiHelper.CurrentRow(viewMain);
            if (row == null)
            {
                return;
            }

            OnMainFocusedRowChanged(row);
            SetEditMode();
        }

        private void frmCrudBase_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            RunSafe(delegate
            {
                _loading = true;
                try { LoadData(); NewItem(); SetNewMode(); }
                finally { _loading = false; }
                UpdateTransferButtons();
            });
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            RunSafe(delegate { NewItem(); SetNewMode(); });
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_isNewMode)
            {
                return;
            }

            RunSafe(delegate { SaveItem(); SetEditMode(); });
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_isNewMode)
            {
                return;
            }

            RunSafe(delegate { SaveItem(); SetEditMode(); });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_isNewMode)
            {
                return;
            }

            RunSafe(delegate { DeleteItem(); SetNewMode(); });
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RunSafe(delegate { _loading = true; try { LoadData(); } finally { _loading = false; } });
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();

        private void chkIncludeInactive_CheckedChanged(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            RunSafe(delegate { _loading = true; try { LoadData(); } finally { _loading = false; } });
        }

        private void btnExportTemplate_Click(object sender, EventArgs e)
        {
            RunSafe(delegate
            {
                CatalogTemplateDefinition definition = CatalogTemplateRegistry.Get(CatalogKey);
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                    dialog.FileName = "Template_" + CatalogKey + ".xlsx";
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    SimpleXlsxService.WriteTemplate(dialog.FileName, definition);
                    UiHelper.ShowInfo("Đã xuất file mẫu:\n" + dialog.FileName);
                }
            });
        }

        private void btnExportData_Click(object sender, EventArgs e)
        {
            RunSafe(delegate
            {
                CatalogTemplateDefinition definition = CatalogTemplateRegistry.Get(CatalogKey);
                DataTable data = _catalogTransfer.GetExportData(CatalogKey, chkIncludeInactive.Checked);
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                    dialog.FileName = "DanhMuc_" + CatalogKey + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    SimpleXlsxService.WriteData(dialog.FileName, definition.Title, data);
                    UiHelper.ShowInfo("Đã xuất " + data.Rows.Count + " dòng dữ liệu.");
                }
            });
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            RunSafe(delegate
            {
                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    DataTable data = SimpleXlsxService.ReadData(dialog.FileName);
                    ValidateTemplate(data, CatalogTemplateRegistry.Get(CatalogKey));
                    CatalogImportResult result = _catalogTransfer.Import(CatalogKey, data);
                    LoadData();
                    string message = "Import hoàn tất.\nThêm mới: " + result.Inserted + "\nCập nhật: " + result.Updated + "\nLỗi: " + result.Failed;
                    if (result.Errors.Count > 0)
                    {
                        string log = Path.ChangeExtension(dialog.FileName, ".import-errors.txt");
                        File.WriteAllLines(log, result.Errors);
                        message += "\nChi tiết lỗi: " + log;
                    }
                    UiHelper.ShowInfo(message);
                }
            });
        }

        private static void ValidateTemplate(DataTable table, CatalogTemplateDefinition definition)
        {
            foreach (CatalogFieldDefinition field in definition.Fields)
            {
                if (!table.Columns.Contains(field.Name))
                {
                    throw new InvalidDataException("File import thiếu cột '" + field.Name + "'. Hãy xuất lại file template mới nhất.");
                }
            }
        }

        private void UpdateTransferButtons()
        {
            bool enabled = !string.IsNullOrWhiteSpace(CatalogKey);
            btnExportTemplate.Enabled = enabled;
            btnImport.Enabled = enabled;
            btnExportData.Enabled = enabled;
        }
    }
}
