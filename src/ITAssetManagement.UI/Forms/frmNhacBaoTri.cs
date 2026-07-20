using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Forms
{
    public partial class frmNhacBaoTri : DevExpress.XtraEditors.XtraForm
    {
        private readonly OperationalBUS _bus = new OperationalBUS();
        private long _id;
        private bool _loading;

        public frmNhacBaoTri()
        {
            InitializeComponent();
        }

        private void frmNhacBaoTri_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            RunSafe(delegate
            {
                UiHelper.BindSearchLookup(lkThietBi, _bus.SearchDevice(null), "ThietBiID", "ThietBiHienThi", "-- Chọn thiết bị --");
                LoadData();
                NewItem();
            });
        }

        private void LoadData()
        {
            gridMain.DataSource = _bus.SearchMaintenanceReminder();
        }

        private void NewItem()
        {
            _loading = true;
            try
            {
                _id = 0;
                lkThietBi.EditValue = null;
                spChuKy.Value = 6;
                spNhac.Value = 7;
                dtGanNhat.EditValue = null;
                dtKeTiep.EditValue = DateTime.Today.AddMonths(6);
                chkActive.Checked = true;
                lblRecordStatus.Text = "Đang tạo cấu hình nhắc bảo trì mới";
                lkThietBi.Enabled = true;
                attachmentPanel.SetContext(LoaiDoiTuongTepDinhKem.CauHinhBaoTri, 0, false);
                lkThietBi.Focus();
            }
            finally { _loading = false; }
        }

        private void LoadSelectedRow()
        {
            DataRow row = viewMain.GetFocusedDataRow();
            if (row == null)
            {
                return;
            }

            _loading = true;
            try
            {
                _id = Convert.ToInt64(row["CauHinhBaoTriID"]);
                lkThietBi.EditValue = row["ThietBiID"];
                spChuKy.Value = Convert.ToDecimal(row["ChuKyThang"]);
                spNhac.Value = Convert.ToDecimal(row["NhacTruocNgay"]);
                dtGanNhat.EditValue = row["NgayBaoTriGanNhat"] == DBNull.Value ? null : row["NgayBaoTriGanNhat"];
                dtKeTiep.EditValue = row["NgayBaoTriKeTiep"];
                chkActive.Checked = row.Table.Columns.Contains("IsActive") ? Convert.ToBoolean(row["IsActive"]) : true;
                lblRecordStatus.Text = string.Format("Cấu hình #{0} | {1} | {2}", _id, row["MaThietBi"], row["TrangThaiNhac"]);
                lkThietBi.Enabled = false;
                attachmentPanel.SetContext(LoaiDoiTuongTepDinhKem.CauHinhBaoTri, _id, true, true);
            }
            finally { _loading = false; }
        }

        private void Save()
        {
            ValidateInput();
            _id = _bus.SaveMaintenanceConfig(new CauHinhBaoTriDTO
            {
                CauHinhBaoTriID = _id,
                ThietBiID = Convert.ToInt64(lkThietBi.EditValue),
                ChuKyThang = Convert.ToInt32(spChuKy.Value),
                NgayBaoTriGanNhat = dtGanNhat.EditValue == null ? (DateTime?)null : dtGanNhat.DateTime.Date,
                NgayBaoTriKeTiep = dtKeTiep.DateTime.Date,
                NhacTruocNgay = Convert.ToInt32(spNhac.Value),
                IsActive = chkActive.Checked
            });
            LoadData();
            FocusRecord(_id);
            UiHelper.ShowInfo("Đã lưu cấu hình nhắc bảo trì.");
        }

        private void ValidateInput()
        {
            if (lkThietBi.EditValue == null)
            {
                throw new ArgumentException("Chưa chọn thiết bị.");
            }

            if (spChuKy.Value <= 0)
            {
                throw new ArgumentException("Chu kỳ bảo trì phải lớn hơn 0 tháng.");
            }

            if (dtKeTiep.EditValue == null)
            {
                throw new ArgumentException("Chưa nhập ngày bảo trì tiếp theo.");
            }

            if (spNhac.Value < 0)
            {
                throw new ArgumentException("Số ngày nhắc trước không được âm.");
            }

            if (dtGanNhat.EditValue != null && dtKeTiep.DateTime.Date < dtGanNhat.DateTime.Date)
            {
                throw new ArgumentException("Ngày bảo trì tiếp theo không thể nhỏ hơn ngày bảo trì gần nhất.");
            }
        }

        private void RecalculateNextDate()
        {
            if (_loading || dtGanNhat.EditValue == null || spChuKy.Value <= 0)
            {
                return;
            }

            dtKeTiep.EditValue = dtGanNhat.DateTime.Date.AddMonths(Convert.ToInt32(spChuKy.Value));
        }

        private void FocusRecord(long id)
        {
            int handle = viewMain.LocateByValue("CauHinhBaoTriID", id);
            if (handle >= 0)
            {
                viewMain.FocusedRowHandle = handle;
                viewMain.SelectRow(handle);
                LoadSelectedRow();
            }
        }

        private void viewMain_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (!_loading)
            {
                RunSafe(LoadSelectedRow);
            }
        }

        private void dtGanNhat_EditValueChanged(object sender, EventArgs e) { RecalculateNextDate(); }
        private void spChuKy_EditValueChanged(object sender, EventArgs e) { RecalculateNextDate(); }
        private void btnNew_Click(object sender, EventArgs e) { RunSafe(NewItem); }
        private void btnSave_Click(object sender, EventArgs e) { RunSafe(Save); }
        private void btnRefresh_Click(object sender, EventArgs e) { RunSafe(LoadData); }
        private void btnClose_Click(object sender, EventArgs e) { Close(); }

        private static void RunSafe(Action action)
        {
            try { action(); }
            catch (Exception ex) { UiHelper.ShowError(ex); }
        }
    }
}
