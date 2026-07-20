using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Forms
{
    public partial class frmSuCoThietBi : DevExpress.XtraEditors.XtraForm
    {
        private readonly OperationalBUS _bus = new OperationalBUS();
        private readonly MasterDataBUS _master = new MasterDataBUS();
        private readonly ExtraMasterBUS _extra = new ExtraMasterBUS();
        private long _id;
        private byte[] _rowVersion;
        private string _status;
        private bool _loading;

        public frmSuCoThietBi()
        {
            InitializeComponent();
        }

        private void frmSuCoThietBi_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            RunSafe(delegate
            {
                BindLookups();
                LoadData();
                NewItem();
            });
        }

        private void BindLookups()
        {
            UiHelper.BindSearchLookup(lkThietBi, _bus.SearchDevice(null), "ThietBiID", "ThietBiHienThi", "-- Chọn thiết bị --");
            DataTable employees = _master.GetNhanVien();
            UiHelper.BindSearchLookup(lkNguoiBao, employees.Copy(), "NhanVienID", "HoTen", "-- Người báo sự cố --");
            UiHelper.BindSearchLookup(lkNhanVienTiepNhan, employees.Copy(), "NhanVienID", "HoTen", "-- Nhân viên tiếp nhận --");
            UiHelper.BindSearchLookup(lkHuongXuTri, _extra.GetTrangThai(), "TrangThaiID", "TenTrangThai", "-- Hướng xử trí --");
        }

        private void LoadData()
        {
            gridMain.DataSource = _bus.SearchIncident(NormalizeKeyword(txtSearch.Text));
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
                lkNguoiBao.EditValue = null;
                lkNhanVienTiepNhan.EditValue = null;
                lkHuongXuTri.EditValue = null;
                dtNgay.EditValue = DateTime.Now;
                txtMoTa.Text = string.Empty;
                txtKetQua.Text = string.Empty;
                txtGhiChu.Text = string.Empty;
                lblRecordStatus.Text = "Đang tạo phiếu sự cố mới";
                SetInputEnabled(true);
                attachmentPanel.SetContext(LoaiDoiTuongTepDinhKem.SuCo, 0, false);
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
                _id = Convert.ToInt64(row["SuCoID"]);
                _rowVersion = row["RowVersion"] as byte[];
                _status = Convert.ToString(row["TrangThaiPhieu"]);
                lkThietBi.EditValue = row["ThietBiID"];
                lkNguoiBao.EditValue = DbValue(row, "NguoiBaoID");
                lkNhanVienTiepNhan.EditValue = DbValue(row, "NhanVienTiepNhanID");
                lkHuongXuTri.EditValue = row["HuongXuTriTrangThaiID"];
                dtNgay.EditValue = row["NgaySuCo"];
                txtMoTa.Text = Convert.ToString(row["MoTaSuCo"]);
                txtKetQua.Text = Convert.ToString(row["KetQuaXuLy"]);
                txtGhiChu.Text = Convert.ToString(row["GhiChu"]);
                lblRecordStatus.Text = string.Format("Phiếu: {0} | Trạng thái: {1}", row["SoPhieu"], _status);
                bool editable = string.Equals(_status, TrangThaiPhieuNghiepVu.Moi, StringComparison.OrdinalIgnoreCase);
                SetInputEnabled(editable);
                attachmentPanel.SetContext(LoaiDoiTuongTepDinhKem.SuCo, _id, true, editable);
            }
            finally { _loading = false; }
        }

        private void SetInputEnabled(bool enabled)
        {
            lkThietBi.Enabled = enabled && _id == 0;
            lkNguoiBao.Enabled = enabled;
            lkNhanVienTiepNhan.Enabled = enabled;
            lkHuongXuTri.Enabled = enabled;
            dtNgay.Enabled = enabled;
            txtMoTa.Enabled = enabled;
            txtKetQua.Enabled = enabled;
            txtGhiChu.Enabled = enabled;
            btnSave.Enabled = enabled;
            btnConfirm.Enabled = _id > 0 && enabled;
        }

        private void Save()
        {
            ValidateInput();
            _id = _bus.SaveIncident(new SuCoThietBiDTO
            {
                SuCoID = _id,
                ThietBiID = Convert.ToInt64(lkThietBi.EditValue),
                NgaySuCo = Convert.ToDateTime(dtNgay.EditValue),
                NguoiBaoID = Convert.ToInt64(lkNguoiBao.EditValue),
                NhanVienTiepNhanID = Convert.ToInt64(lkNhanVienTiepNhan.EditValue),
                MoTaSuCo = txtMoTa.Text.Trim(),
                HuongXuTriTrangThaiID = Convert.ToInt16(lkHuongXuTri.EditValue),
                KetQuaXuLy = NullIfWhiteSpace(txtKetQua.Text),
                GhiChu = NullIfWhiteSpace(txtGhiChu.Text),
                RowVersion = _rowVersion
            });
            LoadData();
            FocusRecord(_id);
            UiHelper.ShowInfo("Đã lưu phiếu sự cố.");
        }

        private void Confirm()
        {
            if (_id <= 0)
            {
                throw new InvalidOperationException("Chưa chọn phiếu sự cố.");
            }

            ValidateInput();
            _rowVersion = _bus.ConfirmIncident(_id, _rowVersion);
            LoadData();
            FocusRecord(_id);
            UiHelper.ShowInfo("Đã xác nhận phiếu sự cố.");
        }

        private void Print()
        {
            if (_id <= 0)
            {
                throw new InvalidOperationException("Chưa chọn phiếu sự cố.");
            }

            OperationalPrintService.ShowPreview(_bus.GetIncidentPrint(_id), "PHIẾU GHI NHẬN SỰ CỐ - HƯ HỎNG", this);
        }

        private void ValidateInput()
        {
            if (lkThietBi.EditValue == null)
            {
                throw new ArgumentException("Chưa chọn thiết bị xảy ra sự cố.");
            }

            if (dtNgay.EditValue == null)
            {
                throw new ArgumentException("Chưa nhập ngày xảy ra sự cố.");
            }

            if (lkNguoiBao.EditValue == null)
            {
                throw new ArgumentException("Chưa chọn người báo sự cố.");
            }

            if (lkNhanVienTiepNhan.EditValue == null)
            {
                throw new ArgumentException("Chưa chọn nhân viên tiếp nhận.");
            }

            if (string.IsNullOrWhiteSpace(txtMoTa.Text))
            {
                throw new ArgumentException("Chưa nhập mô tả sự cố.");
            }

            if (lkHuongXuTri.EditValue == null)
            {
                throw new ArgumentException("Chưa chọn hướng xử trí.");
            }
        }

        private void FocusRecord(long id)
        {
            int handle = viewMain.LocateByValue("SuCoID", id);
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
        private void btnPrint_Click(object sender, EventArgs e) { RunSafe(Print); }
        private void btnRefresh_Click(object sender, EventArgs e) { RunSafe(LoadData); }
        private void btnClose_Click(object sender, EventArgs e) { Close(); }

        private static object DbValue(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value ? row[column] : null;
        }

        private static string NormalizeKeyword(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static string NullIfWhiteSpace(string value)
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
