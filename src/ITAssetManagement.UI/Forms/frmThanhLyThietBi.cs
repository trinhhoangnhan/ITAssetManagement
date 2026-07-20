using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Forms
{
    public partial class frmThanhLyThietBi : DevExpress.XtraEditors.XtraForm
    {
        private readonly OperationalBUS _bus = new OperationalBUS();
        private readonly MasterDataBUS _master = new MasterDataBUS();
        private long _id;
        private byte[] _rowVersion;
        private string _status;
        private bool _loading;

        public frmThanhLyThietBi()
        {
            InitializeComponent();
        }

        private void frmThanhLyThietBi_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            RunSafe(delegate
            {
                UiHelper.BindSearchLookup(lkThietBi, _bus.SearchDevice(null), "ThietBiID", "ThietBiHienThi", "-- Chọn thiết bị --");
                UiHelper.BindSearchLookup(lkNhanVienDeXuat, _master.GetNhanVien(), "NhanVienID", "HoTen", "-- Chọn nhân viên đề xuất --");
                LoadData();
                NewItem();
            });
        }

        private void LoadData()
        {
            gridMain.DataSource = _bus.SearchLiquidation(NormalizeKeyword(txtSearch.Text));
        }

        private void NewItem()
        {
            _loading = true;
            try
            {
                _id = 0;
                _rowVersion = null;
                _status = TrangThaiPhieuNghiepVu.Moi;
                lkThietBi.EditValue = null;
                lkNhanVienDeXuat.EditValue = null;
                dtNgay.EditValue = DateTime.Now;
                txtLyDo.Text = string.Empty;
                txtGhiChu.Text = string.Empty;
                lblRecordStatus.Text = "Đang tạo phiếu đề xuất thanh lý mới";
                SetInputEnabled(true);
                attachmentPanel.SetContext(LoaiDoiTuongTepDinhKem.ThanhLy, 0, false);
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
                _id = Convert.ToInt64(row["ThanhLyID"]);
                _rowVersion = row["RowVersion"] as byte[];
                _status = Convert.ToString(row["TrangThaiPhieu"]);
                lkThietBi.EditValue = row["ThietBiID"];
                lkNhanVienDeXuat.EditValue = row["NhanVienDeXuatID"];
                dtNgay.EditValue = row["NgayDeXuat"];
                txtLyDo.Text = Convert.ToString(row["LyDoThanhLy"]);
                txtGhiChu.Text = Convert.ToString(row["GhiChu"]);
                lblRecordStatus.Text = string.Format("Phiếu: {0} | Trạng thái: {1}", row["SoPhieu"], _status);
                bool editable = string.Equals(_status, TrangThaiPhieuNghiepVu.Moi, StringComparison.OrdinalIgnoreCase);
                SetInputEnabled(editable);
                attachmentPanel.SetContext(LoaiDoiTuongTepDinhKem.ThanhLy, _id, true, editable);
            }
            finally { _loading = false; }
        }

        private void SetInputEnabled(bool enabled)
        {
            lkThietBi.Enabled = enabled && _id == 0;
            lkNhanVienDeXuat.Enabled = enabled;
            dtNgay.Enabled = enabled;
            txtLyDo.Enabled = enabled;
            txtGhiChu.Enabled = enabled;
            btnSave.Enabled = enabled;
            btnConfirm.Enabled = _id > 0 && enabled;
        }

        private void Save()
        {
            ValidateInput();
            _id = _bus.SaveLiquidation(new ThanhLyThietBiDTO
            {
                ThanhLyID = _id,
                ThietBiID = Convert.ToInt64(lkThietBi.EditValue),
                NgayDeXuat = Convert.ToDateTime(dtNgay.EditValue),
                NhanVienDeXuatID = Convert.ToInt64(lkNhanVienDeXuat.EditValue),
                LyDoThanhLy = txtLyDo.Text.Trim(),
                GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim(),
                RowVersion = _rowVersion
            });
            LoadData();
            FocusRecord(_id);
            UiHelper.ShowInfo("Đã lưu phiếu đề xuất thanh lý.");
        }

        private void Confirm()
        {
            if (_id <= 0)
            {
                throw new InvalidOperationException("Chưa chọn phiếu thanh lý.");
            }

            ValidateInput();
            _rowVersion = _bus.ConfirmLiquidation(_id, _rowVersion);
            LoadData();
            FocusRecord(_id);
            UiHelper.ShowInfo("Đã xác nhận chuyển thiết bị sang chờ thanh lý.");
        }

        private void ValidateInput()
        {
            if (lkThietBi.EditValue == null)
            {
                throw new ArgumentException("Chưa chọn thiết bị cần chuyển thanh lý.");
            }

            if (dtNgay.EditValue == null)
            {
                throw new ArgumentException("Chưa nhập ngày đề xuất.");
            }

            if (lkNhanVienDeXuat.EditValue == null)
            {
                throw new ArgumentException("Chưa chọn nhân viên đề xuất.");
            }

            if (string.IsNullOrWhiteSpace(txtLyDo.Text))
            {
                throw new ArgumentException("Chưa nhập lý do chuyển thanh lý.");
            }
        }

        private void FocusRecord(long id)
        {
            int handle = viewMain.LocateByValue("ThanhLyID", id);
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

        private void txtSearch_EditValueChanged(object sender, EventArgs e)
        {
            if (!_loading)
            {
                RunSafe(LoadData);
            }
        }

        private void btnNew_Click(object sender, EventArgs e) { RunSafe(NewItem); }
        private void btnSave_Click(object sender, EventArgs e) { RunSafe(Save); }
        private void btnConfirm_Click(object sender, EventArgs e) { RunSafe(Confirm); }
        private void btnRefresh_Click(object sender, EventArgs e) { RunSafe(LoadData); }
        private void btnClose_Click(object sender, EventArgs e) { Close(); }

        private static string NormalizeKeyword(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static void RunSafe(Action action)
        {
            try { action(); }
            catch (Exception ex) { UiHelper.ShowError(ex); }
        }
    }
}
