using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Forms
{
    public partial class frmBaoTriThietBi : DevExpress.XtraEditors.XtraForm
    {
        private readonly OperationalBUS _bus = new OperationalBUS();
        private readonly MasterDataBUS _master = new MasterDataBUS();
        private readonly ExtraMasterBUS _extra = new ExtraMasterBUS();
        private long _id;
        private byte[] _rowVersion;
        private string _status;
        private bool _loading;

        public frmBaoTriThietBi()
        {
            InitializeComponent();
        }

        private void frmBaoTriThietBi_Load(object sender, EventArgs e)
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
            UiHelper.BindSearchLookup(lkNhanVien, _master.GetNhanVien(), "NhanVienID", "HoTen", "-- Chọn nhân viên bảo trì --");
            DataTable conditions = _extra.GetTinhTrang();
            UiHelper.BindSearchLookup(lkTinhTrangTruoc, conditions.Copy(), "TinhTrangID", "TenTinhTrang", "-- Tình trạng trước --");
            UiHelper.BindSearchLookup(lkTinhTrangSau, conditions.Copy(), "TinhTrangID", "TenTinhTrang", "-- Tình trạng sau --");
        }

        private void LoadData()
        {
            gridMain.DataSource = _bus.SearchMaintenance(NormalizeKeyword(txtSearch.Text));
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
                lkNhanVien.EditValue = null;
                lkTinhTrangTruoc.EditValue = null;
                lkTinhTrangSau.EditValue = null;
                dtNgay.EditValue = DateTime.Now;
                dtNgayTiepTheo.EditValue = null;
                txtNoiDung.Text = string.Empty;
                txtGhiChu.Text = string.Empty;
                lblRecordStatus.Text = "Đang tạo phiếu bảo trì mới";
                SetInputEnabled(true);
                attachmentPanel.SetContext(LoaiDoiTuongTepDinhKem.BaoTri, 0, false);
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
                _id = Convert.ToInt64(row["BaoTriID"]);
                _rowVersion = row["RowVersion"] as byte[];
                _status = Convert.ToString(row["TrangThaiPhieu"]);
                lkThietBi.EditValue = row["ThietBiID"];
                lkNhanVien.EditValue = row["NhanVienBaoTriID"];
                lkTinhTrangTruoc.EditValue = DbValue(row, "TinhTrangTruocID");
                lkTinhTrangSau.EditValue = DbValue(row, "TinhTrangSauID");
                dtNgay.EditValue = row["NgayBaoTri"];
                dtNgayTiepTheo.EditValue = DbValue(row, "NgayBaoTriTiepTheo");
                txtNoiDung.Text = Convert.ToString(row["NoiDungBaoTri"]);
                txtGhiChu.Text = Convert.ToString(row["GhiChu"]);
                string soPhieu = Convert.ToString(row["SoPhieu"]);
                lblRecordStatus.Text = string.Format("Phiếu: {0} | Trạng thái: {1}", soPhieu, _status);
                bool editable = string.Equals(_status, TrangThaiPhieuNghiepVu.Moi, StringComparison.OrdinalIgnoreCase);
                SetInputEnabled(editable);
                attachmentPanel.SetContext(LoaiDoiTuongTepDinhKem.BaoTri, _id, true, editable);
            }
            finally { _loading = false; }
        }

        private void SetInputEnabled(bool enabled)
        {
            lkThietBi.Enabled = enabled && _id == 0;
            lkNhanVien.Enabled = enabled;
            lkTinhTrangTruoc.Enabled = enabled;
            lkTinhTrangSau.Enabled = enabled;
            dtNgay.Enabled = enabled;
            dtNgayTiepTheo.Enabled = enabled;
            txtNoiDung.Enabled = enabled;
            txtGhiChu.Enabled = enabled;
            btnSave.Enabled = enabled;
            btnConfirm.Enabled = _id > 0 && enabled;
        }

        private void Save()
        {
            ValidateInput();
            _id = _bus.SaveMaintenance(new BaoTriThietBiDTO
            {
                BaoTriID = _id,
                ThietBiID = Convert.ToInt64(lkThietBi.EditValue),
                NgayBaoTri = Convert.ToDateTime(dtNgay.EditValue),
                NhanVienBaoTriID = Convert.ToInt64(lkNhanVien.EditValue),
                TinhTrangTruocID = ToNullableShort(lkTinhTrangTruoc.EditValue),
                TinhTrangSauID = ToNullableShort(lkTinhTrangSau.EditValue),
                NoiDungBaoTri = txtNoiDung.Text.Trim(),
                GhiChu = NullIfWhiteSpace(txtGhiChu.Text),
                NgayBaoTriTiepTheo = dtNgayTiepTheo.EditValue == null ? (DateTime?)null : dtNgayTiepTheo.DateTime.Date,
                RowVersion = _rowVersion
            });
            LoadData();
            FocusRecord(_id);
            UiHelper.ShowInfo("Đã lưu phiếu bảo trì.");
        }

        private void Confirm()
        {
            if (_id <= 0)
            {
                throw new InvalidOperationException("Chưa chọn phiếu bảo trì.");
            }

            ValidateInput();
            _rowVersion = _bus.ConfirmMaintenance(_id, _rowVersion);
            LoadData();
            FocusRecord(_id);
            UiHelper.ShowInfo("Đã xác nhận phiếu bảo trì.");
        }

        private void Print()
        {
            if (_id <= 0)
            {
                throw new InvalidOperationException("Chưa chọn phiếu bảo trì.");
            }

            OperationalPrintService.ShowPreview(_bus.GetMaintenancePrint(_id), "PHIẾU GHI NHẬN BẢO TRÌ", this);
        }

        private void ValidateInput()
        {
            if (lkThietBi.EditValue == null)
            {
                throw new ArgumentException("Chưa chọn thiết bị.");
            }

            if (dtNgay.EditValue == null)
            {
                throw new ArgumentException("Chưa nhập ngày bảo trì.");
            }

            if (lkNhanVien.EditValue == null)
            {
                throw new ArgumentException("Chưa chọn nhân viên bảo trì.");
            }

            if (string.IsNullOrWhiteSpace(txtNoiDung.Text))
            {
                throw new ArgumentException("Chưa nhập nội dung bảo trì.");
            }

            if (lkTinhTrangSau.EditValue == null)
            {
                throw new ArgumentException("Chưa chọn tình trạng thiết bị sau bảo trì.");
            }
        }

        private void FocusRecord(long id)
        {
            int handle = viewMain.LocateByValue("BaoTriID", id);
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

        private static short? ToNullableShort(object value)
        {
            return value == null || value == DBNull.Value ? (short?)null : Convert.ToInt16(value);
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
