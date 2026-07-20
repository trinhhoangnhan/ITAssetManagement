using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Forms;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Controls
{
    public partial class uctTepDinhKem : DevExpress.XtraEditors.XtraUserControl
    {
        private readonly AttachmentBUS _bus = new AttachmentBUS();
        private string _objectType;
        private long _objectId;
        private bool _canUpload;
        private bool _canDelete;

        public uctTepDinhKem()
        {
            InitializeComponent();
        }

        public void SetContext(string objectType, long objectId, bool canEdit)
        {
            SetContext(objectType, objectId, objectId > 0, canEdit);
        }

        public void SetContext(string objectType, long objectId, bool canUpload, bool canDelete)
        {
            _objectType = objectType;
            _objectId = objectId;
            _canUpload = objectId > 0 && canUpload;
            _canDelete = objectId > 0 && canDelete;
            lblContext.Text = objectId > 0
                ? "Tệp/hình ảnh của hồ sơ #" + objectId
                : "Hãy lưu hồ sơ trước khi tải tệp/hình ảnh";
            btnUpload.Enabled = _canUpload;
            btnDelete.Enabled = _canDelete;
            txtDescription.Enabled = _canUpload;
            ReloadData();
        }

        public void ReloadData()
        {
            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            gridFiles.DataSource = string.IsNullOrWhiteSpace(_objectType) || _objectId <= 0
                ? null
                : _bus.Search(_objectType, _objectId);
        }

        private TepDinhKemDTO GetSelectedAttachment()
        {
            DataRow row = viewFiles.GetFocusedDataRow();
            if (row == null)
            {
                throw new InvalidOperationException("Chưa chọn tệp đính kèm.");
            }

            return new TepDinhKemDTO
            {
                TepDinhKemID = Convert.ToInt64(row["TepDinhKemID"]),
                LoaiDoiTuong = Convert.ToString(row["LoaiDoiTuong"]),
                DoiTuongID = Convert.ToInt64(row["DoiTuongID"]),
                TenFileGoc = Convert.ToString(row["TenFileGoc"]),
                TenFileLuu = Convert.ToString(row["TenFileLuu"]),
                DuongDanFtp = Convert.ToString(row["DuongDanFtp"]),
                MimeType = Convert.ToString(row["MimeType"]),
                KichThuocBytes = Convert.ToInt64(row["KichThuocBytes"]),
                IsImage = Convert.ToBoolean(row["IsImage"]),
                MoTa = Convert.ToString(row["MoTa"]),
                NgayTaiLen = Convert.ToDateTime(row["NgayTaiLen"]),
                NguoiTaiLen = Convert.ToString(row["NguoiTaiLen"]),
                RowVersion = row["RowVersion"] as byte[]
            };
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            RunSafe(delegate
            {
                if (_objectId <= 0)
                {
                    throw new InvalidOperationException("Hãy lưu hồ sơ trước khi tải tệp.");
                }

                if (!_canUpload)
                {
                    throw new InvalidOperationException("Hồ sơ hiện không cho phép tải thêm tệp.");
                }

                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Title = "Chọn file/hình ảnh biên bản";
                    dialog.Filter = "Tệp hỗ trợ|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff;*.webp;*.pdf;*.doc;*.docx;*.xls;*.xlsx;*.txt;*.zip|Tất cả tệp|*.*";
                    dialog.Multiselect = true;
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    foreach (string file in dialog.FileNames)
                    {
                        _bus.Upload(_objectType, _objectId, file, txtDescription.Text);
                    }

                    txtDescription.Text = string.Empty;
                    ReloadData();
                    UiHelper.ShowInfo("Đã tải lên " + dialog.FileNames.Length + " tệp.");
                }
            });
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            RunSafe(delegate
            {
                TepDinhKemDTO item = GetSelectedAttachment();
                string path = _bus.DownloadToTemp(item);
                if (item.IsImage)
                {
                    using (frmFileViewer viewer = new frmFileViewer(path, item.TenFileGoc))
                    {
                        viewer.ShowDialog(this);
                    }
                }
                else
                {
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                }
            });
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            RunSafe(delegate
            {
                TepDinhKemDTO item = GetSelectedAttachment();
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.FileName = item.TenFileGoc;
                    dialog.Filter = "Tất cả tệp|*.*";
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    _bus.Download(item, dialog.FileName);
                    UiHelper.ShowInfo("Đã tải file về: " + dialog.FileName);
                }
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            RunSafe(delegate
            {
                if (!_canDelete)
                {
                    throw new InvalidOperationException("Hồ sơ đã khóa, không thể xóa tệp đính kèm.");
                }

                TepDinhKemDTO item = GetSelectedAttachment();
                if (DevExpress.XtraEditors.XtraMessageBox.Show(
                    "Xóa tệp '" + item.TenFileGoc + "' khỏi FTP và hồ sơ?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                _bus.Delete(item);
                ReloadData();
            });
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RunSafe(ReloadData);
        }

        private void viewFiles_DoubleClick(object sender, EventArgs e)
        {
            if (viewFiles.FocusedRowHandle >= 0)
            {
                btnView_Click(sender, e);
            }
        }

        private static string FormatSize(long bytes)
        {
            if (bytes >= 1024L * 1024L)
            {
                return (bytes / 1024d / 1024d).ToString("N2") + " MB";
            }

            if (bytes >= 1024L)
            {
                return (bytes / 1024d).ToString("N1") + " KB";
            }

            return bytes + " B";
        }

        private void viewFiles_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column.FieldName == "KichThuocBytes" && e.Value != null && e.Value != DBNull.Value)
            {
                e.DisplayText = FormatSize(Convert.ToInt64(e.Value));
            }
        }

        private static void RunSafe(Action action)
        {
            try { action(); }
            catch (Exception ex) { UiHelper.ShowError(ex); }
        }
    }
}
