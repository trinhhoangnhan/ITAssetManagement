using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
using ITAssetManagement.UI.Reports;

namespace ITAssetManagement.UI.Forms
{
    public partial class frmGhiNhanViTri : XtraForm
    {
        private readonly OperationalBUS _bus = new OperationalBUS();
        private readonly MasterDataBUS _master = new MasterDataBUS();
        private long _id;
        private byte[] _rowVersion;
        private DataTable _items;
        private ScreenMode _screenMode;
        private string _currentStatus;
        private string _currentVoucherNumber;
        private bool _ignoreRecordSelection;
        private bool _updatingLocationLookups;
        private DataTable _allDonVi;
        private DataTable _allToaNha;
        private DataTable _allPhong;

        private enum ScreenMode
        {
            CreatingNew,
            ViewingExisting
        }

        public frmGhiNhanViTri()
        {
            InitializeComponent();
            Load += frmGhiNhanViTri_Load;
            viewMain.RowClick += viewMain_RowClick;
            viewMain.KeyDown += viewMain_KeyDown;
            lkToaNha.EditValueChanged += lkToaNha_EditValueChanged;
            lkDonVi.EditValueChanged += lkDonVi_EditValueChanged;
            lkPhong.EditValueChanged += lkPhong_EditValueChanged;
        }

        private void frmGhiNhanViTri_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            RunSafe(delegate
            {
                _allDonVi = _master.GetDonVi();
                _allToaNha = _master.GetToaNha();
                _allPhong = _master.GetPhong();
                BindInitialLocationLookups();

                UiHelper.BindSearchLookup(
                    lkNguoiSuDung,
                    _master.GetNhanVien(),
                    "NhanVienID",
                    "HoTen",
                    "-- Chọn người sử dụng --");

                UiHelper.BindSearchLookup(
                    lkNhanVien,
                    _master.GetNhanVien(),
                    "NhanVienID",
                    "HoTen",
                    "-- Chọn nhân viên ghi nhận --");

                LoadList();
                NewItem();
            });
        }

        private static DataTable CreateItemTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("ThietBiID", typeof(long));
            table.Columns.Add("MaThietBi", typeof(string));
            table.Columns.Add("TenThietBi", typeof(string));
            table.Columns.Add("ServiceTag", typeof(string));
            table.Columns.Add("NgayNhapKho", typeof(DateTime));
            return table;
        }

        private void NewItem()
        {
            _screenMode = ScreenMode.CreatingNew;
            _id = 0;
            _rowVersion = null;
            _currentStatus = TrangThaiPhieuNghiepVu.Moi;
            _currentVoucherNumber = null;
            _items = CreateItemTable();
            gridItems.DataSource = _items;

            txtScan.Text = string.Empty;
            dtNgay.EditValue = DateTime.Now;
            ResetLocationLookups();
            txtViTri.Text = string.Empty;
            lkNguoiSuDung.EditValue = null;
            lkNhanVien.EditValue = null;
            txtGhiChu.Text = string.Empty;
            lblWarning.Text = "Đang tạo phiếu mới. Quét mã thiết bị hoặc Service Tag để thêm vào danh sách.";

            ClearRecordSelection();
            ApplyScreenState();
            txtScan.Focus();
        }

        private void AddScannedDevice()
        {
            string keyword = (txtScan.Text ?? string.Empty).Trim();
            if (keyword.Length == 0)
            {
                return;
            }

            DataTable result = _bus.FindDeviceForLocation(keyword);
            if (result.Rows.Count == 0)
            {
                throw new InvalidOperationException(
                    "Không tìm thấy thiết bị có mã hoặc Service Tag: " + keyword);
            }

            DataRow source = result.Rows[0];
            long deviceId = Convert.ToInt64(source["ThietBiID"]);

            if (Convert.ToBoolean(source["DaGhiNhanViTri"]))
            {
                string message = BuildExistingLocationMessage(source);
                lblWarning.Text = message.Replace(Environment.NewLine, " | ");
                XtraMessageBox.Show(
                    message,
                    "Thiết bị đã được ghi nhận vị trí",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtScan.SelectAll();
                txtScan.Focus();
                return;
            }

            if (_items.AsEnumerable().Any(row => row.Field<long>("ThietBiID") == deviceId))
            {
                lblWarning.Text = "Thiết bị đã có trong danh sách hiện tại: "
                    + Convert.ToString(source["MaThietBi"]);
                txtScan.SelectAll();
                txtScan.Focus();
                return;
            }

            DataRow item = _items.NewRow();
            item["ThietBiID"] = deviceId;
            item["MaThietBi"] = source["MaThietBi"];
            item["TenThietBi"] = source["TenThietBi"];
            item["ServiceTag"] = source["ServiceTag"];
            item["NgayNhapKho"] = source["NgayNhapKho"] == DBNull.Value
                ? (object)DBNull.Value
                : source["NgayNhapKho"];
            _items.Rows.Add(item);

            int rowHandle = viewItems.LocateByValue("ThietBiID", deviceId);
            if (rowHandle >= 0)
            {
                viewItems.FocusedRowHandle = rowHandle;
                viewItems.SelectRow(rowHandle);
            }

            lblWarning.Text = "Đã thêm thiết bị: "
                + Convert.ToString(source["MaThietBi"])
                + " - "
                + Convert.ToString(source["TenThietBi"]);

            txtScan.Text = string.Empty;
            txtScan.Focus();
        }

        private static string BuildExistingLocationMessage(DataRow row)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("Thiết bị không được thêm vì đã tồn tại trong phiếu ghi nhận vị trí.");
            builder.AppendLine("Mã thiết bị: " + SafeText(row, "MaThietBi"));
            builder.AppendLine("Tên thiết bị: " + SafeText(row, "TenThietBi"));
            builder.AppendLine("Service Tag: " + SafeText(row, "ServiceTag"));
            builder.AppendLine("Số phiếu ghi nhận: " + EmptyAsDash(SafeText(row, "SoPhieuGhiNhan")));
            builder.AppendLine("Trạng thái phiếu: " + EmptyAsDash(SafeText(row, "TrangThaiPhieuGhiNhan")));
            builder.AppendLine("Ngày ghi nhận: " + FormatDate(row, "NgayGhiNhan"));
            builder.AppendLine("Khoa/phòng: " + EmptyAsDash(SafeText(row, "TenDonViGhiNhan")));
            builder.AppendLine("Tòa nhà: " + EmptyAsDash(SafeText(row, "TenToaNhaGhiNhan")));
            builder.AppendLine("Phòng: " + EmptyAsDash(SafeText(row, "TenPhongGhiNhan")));
            builder.AppendLine("Vị trí: " + EmptyAsDash(SafeText(row, "ViTriGhiNhan")));
            builder.AppendLine("Người sử dụng: " + EmptyAsDash(SafeText(row, "NguoiSuDungGhiNhan")));
            return builder.ToString().TrimEnd();
        }

        private static string FormatDate(DataRow row, string columnName)
        {
            if (row == null
                || !row.Table.Columns.Contains(columnName)
                || row[columnName] == DBNull.Value)
            {
                return "--";
            }

            DateTime value;
            return DateTime.TryParse(Convert.ToString(row[columnName]), out value)
                ? value.ToString("dd/MM/yyyy HH:mm")
                : EmptyAsDash(Convert.ToString(row[columnName]));
        }

        private static string SafeText(DataRow row, string columnName)
        {
            if (row == null
                || !row.Table.Columns.Contains(columnName)
                || row[columnName] == DBNull.Value)
            {
                return string.Empty;
            }

            return Convert.ToString(row[columnName]).Trim();
        }

        private static string EmptyAsDash(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "--" : value;
        }

        private void BindInitialLocationLookups()
        {
            _updatingLocationLookups = true;
            try
            {
                BindLocationLookup(lkToaNha, _allToaNha, "ToaNhaID", "TenToaNha", "-- Chọn tầng / tòa nhà --", null);
                BindLocationLookup(lkDonVi, _allDonVi, "DonViID", "TenDonVi", "-- Chọn khoa/phòng --", null);
                BindLocationLookup(lkPhong, _allPhong, "PhongID", "TenPhong", "-- Chọn phòng / vị trí lắp --", null);
            }
            finally
            {
                _updatingLocationLookups = false;
            }
        }

        private void ResetLocationLookups()
        {
            if (_allPhong == null)
            {
                lkDonVi.EditValue = null;
                lkToaNha.EditValue = null;
                lkPhong.EditValue = null;
                return;
            }

            BindInitialLocationLookups();
        }

        private void ApplySavedLocation(object donViId, object toaNhaId, object phongId)
        {
            _updatingLocationLookups = true;
            try
            {
                DataTable donVi = FilterDonViByToaNha(ToNullableInt(toaNhaId));
                DataTable phong = FilterPhong(ToNullableInt(toaNhaId), ToNullableInt(donViId));

                BindLocationLookup(lkToaNha, _allToaNha, "ToaNhaID", "TenToaNha", "-- Chọn tầng / tòa nhà --", toaNhaId);
                BindLocationLookup(lkDonVi, donVi, "DonViID", "TenDonVi", "-- Chọn khoa/phòng --", donViId);
                BindLocationLookup(lkPhong, phong, "PhongID", "TenPhong", "-- Chọn phòng / vị trí lắp --", phongId);
            }
            finally
            {
                _updatingLocationLookups = false;
            }
        }

        private void FilterByToaNha()
        {
            int? toaNhaId = UiHelper.NullableInt(lkToaNha.EditValue);
            int? currentDonViId = UiHelper.NullableInt(lkDonVi.EditValue);
            int? currentPhongId = UiHelper.NullableInt(lkPhong.EditValue);

            _updatingLocationLookups = true;
            try
            {
                DataTable donVi = FilterDonViByToaNha(toaNhaId);
                if (!ContainsId(donVi, "DonViID", currentDonViId))
                {
                    currentDonViId = null;
                }

                DataTable phong = FilterPhong(toaNhaId, currentDonViId);
                if (!ContainsId(phong, "PhongID", currentPhongId))
                {
                    currentPhongId = null;
                }

                BindLocationLookup(lkDonVi, donVi, "DonViID", "TenDonVi", "-- Chọn khoa/phòng --", currentDonViId);
                BindLocationLookup(lkPhong, phong, "PhongID", "TenPhong", "-- Chọn phòng / vị trí lắp --", currentPhongId);
            }
            finally
            {
                _updatingLocationLookups = false;
            }
        }

        private void FilterByDonVi()
        {
            int? donViId = UiHelper.NullableInt(lkDonVi.EditValue);
            int? toaNhaId = UiHelper.NullableInt(lkToaNha.EditValue);
            int? currentPhongId = UiHelper.NullableInt(lkPhong.EditValue);

            _updatingLocationLookups = true;
            try
            {
                if (!donViId.HasValue)
                {
                    BindLocationLookup(
                        lkToaNha,
                        _allToaNha,
                        "ToaNhaID",
                        "TenToaNha",
                        "-- Chọn tầng / tòa nhà --",
                        toaNhaId);
                }
                // Khi chưa chọn tầng/tòa nhà, chỉ hiển thị các tầng/tòa nhà có phòng thuộc khoa/phòng này.
                else if (!toaNhaId.HasValue)
                {
                    DataTable toaNha = FilterToaNhaByDonVi(donViId);
                    BindLocationLookup(lkToaNha, toaNha, "ToaNhaID", "TenToaNha", "-- Chọn tầng / tòa nhà --", null);
                    if (toaNha.Rows.Count == 1)
                    {
                        toaNhaId = Convert.ToInt32(toaNha.Rows[0]["ToaNhaID"]);
                        lkToaNha.EditValue = toaNhaId.Value;
                    }
                }

                DataTable phong = FilterPhong(toaNhaId, donViId);
                if (!ContainsId(phong, "PhongID", currentPhongId))
                {
                    currentPhongId = null;
                }

                BindLocationLookup(lkPhong, phong, "PhongID", "TenPhong", "-- Chọn phòng / vị trí lắp --", currentPhongId);
            }
            finally
            {
                _updatingLocationLookups = false;
            }
        }

        private void ApplyLocationFromSelectedRoom()
        {
            int? phongId = UiHelper.NullableInt(lkPhong.EditValue);
            if (!phongId.HasValue || _allPhong == null)
            {
                return;
            }

            DataRow room = _allPhong.AsEnumerable()
                .FirstOrDefault(x => x.Field<int>("PhongID") == phongId.Value);
            if (room == null)
            {
                return;
            }

            object donViId = room["DonViID"] == DBNull.Value ? null : room["DonViID"];
            object toaNhaId = room["ToaNhaID"] == DBNull.Value ? null : room["ToaNhaID"];
            ApplySavedLocation(donViId, toaNhaId, phongId.Value);
        }

        private DataTable FilterDonViByToaNha(int? toaNhaId)
        {
            if (!toaNhaId.HasValue || _allPhong == null)
            {
                return _allDonVi.Copy();
            }

            HashSet<int> ids = new HashSet<int>(
                _allPhong.AsEnumerable()
                    .Where(x => x["ToaNhaID"] != DBNull.Value
                        && Convert.ToInt32(x["ToaNhaID"]) == toaNhaId.Value
                        && x["DonViID"] != DBNull.Value)
                    .Select(x => Convert.ToInt32(x["DonViID"])));

            return CopyRows(_allDonVi, row => ids.Contains(Convert.ToInt32(row["DonViID"])));
        }

        private DataTable FilterToaNhaByDonVi(int? donViId)
        {
            if (!donViId.HasValue || _allPhong == null)
            {
                return _allToaNha.Copy();
            }

            HashSet<int> ids = new HashSet<int>(
                _allPhong.AsEnumerable()
                    .Where(x => x["DonViID"] != DBNull.Value
                        && Convert.ToInt32(x["DonViID"]) == donViId.Value
                        && x["ToaNhaID"] != DBNull.Value)
                    .Select(x => Convert.ToInt32(x["ToaNhaID"])));

            return CopyRows(_allToaNha, row => ids.Contains(Convert.ToInt32(row["ToaNhaID"])));
        }

        private DataTable FilterPhong(int? toaNhaId, int? donViId)
        {
            if (_allPhong == null)
            {
                return new DataTable();
            }

            return CopyRows(
                _allPhong,
                row => (!toaNhaId.HasValue
                        || (row["ToaNhaID"] != DBNull.Value
                            && Convert.ToInt32(row["ToaNhaID"]) == toaNhaId.Value))
                    && (!donViId.HasValue
                        || (row["DonViID"] != DBNull.Value
                            && Convert.ToInt32(row["DonViID"]) == donViId.Value)));
        }

        private static DataTable CopyRows(DataTable source, Func<DataRow, bool> predicate)
        {
            DataTable result = source.Clone();
            foreach (DataRow row in source.Rows.Cast<DataRow>().Where(predicate))
            {
                result.ImportRow(row);
            }

            return result;
        }

        private static bool ContainsId(DataTable table, string columnName, int? value)
        {
            return value.HasValue
                && table.AsEnumerable().Any(row => row[columnName] != DBNull.Value
                    && Convert.ToInt32(row[columnName]) == value.Value);
        }

        private static int? ToNullableInt(object value)
        {
            return value == null || value == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(value);
        }

        private static void BindLocationLookup(
            SearchLookUpEdit lookup,
            DataTable data,
            string valueMember,
            string displayMember,
            string nullText,
            object selectedValue)
        {
            UiHelper.BindSearchLookup(lookup, data, valueMember, displayMember, nullText);
            lookup.EditValue = selectedValue;
        }

        private void CheckLocation()
        {
            if (lkPhong.EditValue == null)
            {
                lblWarning.Text = "Chưa chọn phòng để kiểm tra vị trí.";
                return;
            }

            DataTable table = _bus.CheckLocation(Convert.ToInt32(lkPhong.EditValue));
            lblWarning.Text = table.Rows.Count == 0
                ? "Phòng chưa có thiết bị được ghi nhận vị trí."
                : "Cảnh báo: phòng này hiện có " + table.Rows.Count
                  + " thiết bị đã được ghi nhận vị trí.";
        }

        private void ValidateRequiredInput()
        {
            List<string> missing = new List<string>();
            Control firstInvalidControl = null;

            if (dtNgay.EditValue == null)
            {
                missing.Add("ngày ghi nhận");
                firstInvalidControl = dtNgay;
            }

            ValidateLookup(lkDonVi, "khoa/phòng", missing, ref firstInvalidControl);
            ValidateLookup(lkToaNha, "tòa nhà", missing, ref firstInvalidControl);
            ValidateLookup(lkPhong, "phòng", missing, ref firstInvalidControl);

            if (string.IsNullOrWhiteSpace(txtViTri.Text))
            {
                missing.Add("vị trí lắp máy");
                if (firstInvalidControl == null)
                {
                    firstInvalidControl = txtViTri;
                }
            }

            ValidateLookup(lkNguoiSuDung, "người sử dụng", missing, ref firstInvalidControl);
            ValidateLookup(lkNhanVien, "nhân viên ghi nhận", missing, ref firstInvalidControl);

            if (_items == null || _items.Rows.Count == 0)
            {
                missing.Add("ít nhất một thiết bị");
                if (firstInvalidControl == null)
                {
                    firstInvalidControl = txtScan;
                }
            }

            if (missing.Count == 0)
            {
                return;
            }

            if (firstInvalidControl != null)
            {
                firstInvalidControl.Focus();
            }

            throw new ArgumentException(
                "Vui lòng nhập đầy đủ các thông tin bắt buộc: "
                + string.Join(", ", missing)
                + ".");
        }

        private static void ValidateLookup(
            SearchLookUpEdit lookup,
            string displayName,
            ICollection<string> missing,
            ref Control firstInvalidControl)
        {
            if (lookup.EditValue != null && lookup.EditValue != DBNull.Value)
            {
                return;
            }

            missing.Add(displayName);
            if (firstInvalidControl == null)
            {
                firstInvalidControl = lookup;
            }
        }

        private void SaveItem()
        {
            if (_screenMode != ScreenMode.CreatingNew)
            {
                throw new InvalidOperationException(
                    "Bạn đang xem phiếu đã lưu. Hãy nhấn Thêm mới để tạo phiếu mới.");
            }

            ValidateRequiredInput();

            GhiNhanViTriDTO dto = new GhiNhanViTriDTO
            {
                PhieuGhiNhanID = _id,
                RowVersion = _rowVersion,
                NgayGhiNhan = Convert.ToDateTime(dtNgay.EditValue),
                DonViID = Convert.ToInt32(lkDonVi.EditValue),
                ToaNhaID = Convert.ToInt32(lkToaNha.EditValue),
                PhongID = Convert.ToInt32(lkPhong.EditValue),
                ViTriLapMay = txtViTri.Text.Trim(),
                NguoiSuDungID = Convert.ToInt64(lkNguoiSuDung.EditValue),
                NhanVienGhiNhanID = Convert.ToInt64(lkNhanVien.EditValue),
                GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text)
                    ? null
                    : txtGhiChu.Text.Trim()
            };

            foreach (DataRow row in _items.Rows)
            {
                dto.ThietBiIDs.Add(Convert.ToInt64(row["ThietBiID"]));
            }

            _id = _bus.SaveLocation(dto);
            LoadList(_id);
            LoadRecord(_id);
            UiHelper.ShowInfo("Đã lưu phiếu ghi nhận vị trí. Phiếu đang ở trạng thái NEW và có thể xác nhận.");
        }

        private void ConfirmItem()
        {
            if (_screenMode != ScreenMode.ViewingExisting
                || !string.Equals(_currentStatus, TrangThaiPhieuNghiepVu.Moi, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Chỉ phiếu trạng thái NEW mới được xác nhận.");
            }

            if (_id <= 0)
            {
                throw new InvalidOperationException("Phiếu chưa được lưu.");
            }

            if (XtraMessageBox.Show(
                    "Xác nhận phiếu " + EmptyAsDash(_currentVoucherNumber)
                    + "? Sau khi xác nhận, thông tin vị trí sẽ được cập nhật cho thiết bị.",
                    "Xác nhận phiếu ghi nhận vị trí",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            if (_rowVersion == null)
            {
                throw new InvalidOperationException("Không có RowVersion của phiếu. Vui lòng tải lại dữ liệu.");
            }

            _rowVersion = _bus.ConfirmLocation(_id, _rowVersion);
            LoadList(_id);
            LoadRecord(_id);
            UiHelper.ShowInfo("Đã xác nhận phiếu ghi nhận vị trí. Phiếu có thể chuyển thành phiếu cấp phát.");
        }

        private void ImportAllocation()
        {
            if (_screenMode != ScreenMode.ViewingExisting
                || !string.Equals(_currentStatus, TrangThaiPhieuNghiepVu.DaXacNhan, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Chỉ phiếu đã xác nhận mới được chuyển thành phiếu cấp phát.");
            }

            if (_id <= 0)
            {
                throw new InvalidOperationException("Chưa chọn phiếu ghi nhận vị trí.");
            }

            if (XtraMessageBox.Show(
                    "Chuyển phiếu " + EmptyAsDash(_currentVoucherNumber)
                    + " thành phiếu cấp phát IMPORT?",
                    "Chuyển phiếu cấp phát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            if (_rowVersion == null)
            {
                throw new InvalidOperationException("Không có RowVersion của phiếu. Vui lòng tải lại dữ liệu.");
            }

            long allocationId = _bus.ImportAllocation(_id, _rowVersion);
            LoadList(_id);
            LoadRecord(_id);
            UiHelper.ShowInfo("Đã tạo phiếu cấp phát IMPORT, ID: " + allocationId);
        }

        private void LoadRecord(long id)
        {
            if (id <= 0)
            {
                return;
            }

            DataSet data = _bus.GetLocationRecord(id);
            if (data.Tables.Count == 0 || data.Tables[0].Rows.Count == 0)
            {
                throw new InvalidOperationException("Không tìm thấy phiếu ghi nhận vị trí.");
            }

            DataRow header = data.Tables[0].Rows[0];
            _screenMode = ScreenMode.ViewingExisting;
            _id = Convert.ToInt64(header["PhieuGhiNhanID"]);
            _rowVersion = header.Table.Columns.Contains("RowVersion")
                && header["RowVersion"] != DBNull.Value
                    ? (byte[])header["RowVersion"]
                    : null;
            _currentStatus = SafeText(header, "TrangThaiPhieu");
            _currentVoucherNumber = SafeText(header, "SoPhieu");

            dtNgay.EditValue = header["NgayGhiNhan"] == DBNull.Value
                ? (object)null
                : Convert.ToDateTime(header["NgayGhiNhan"]);
            ApplySavedLocation(
                NullableInt(header, "DonViID"),
                NullableInt(header, "ToaNhaID"),
                NullableInt(header, "PhongID"));
            txtViTri.Text = SafeText(header, "ViTriLapMay");
            lkNguoiSuDung.EditValue = NullableLong(header, "NguoiSuDungID");
            lkNhanVien.EditValue = NullableLong(header, "NhanVienGhiNhanID");
            txtGhiChu.Text = SafeText(header, "GhiChu");
            txtScan.Text = string.Empty;

            _items = CreateItemTable();
            if (data.Tables.Count > 1)
            {
                foreach (DataRow source in data.Tables[1].Rows)
                {
                    DataRow item = _items.NewRow();
                    item["ThietBiID"] = Convert.ToInt64(source["ThietBiID"]);
                    item["MaThietBi"] = source["MaThietBi"];
                    item["TenThietBi"] = source["TenThietBi"];
                    item["ServiceTag"] = source["ServiceTag"];
                    item["NgayNhapKho"] = source.Table.Columns.Contains("NgayNhapKho")
                        && source["NgayNhapKho"] != DBNull.Value
                            ? source["NgayNhapKho"]
                            : (object)DBNull.Value;
                    _items.Rows.Add(item);
                }
            }

            gridItems.DataSource = _items;
            viewItems.ClearSelection();
            lblWarning.Text = "Đang xem phiếu " + EmptyAsDash(_currentVoucherNumber)
                + " - trạng thái " + EmptyAsDash(_currentStatus) + ".";
            ApplyScreenState();
        }

        private static object NullableInt(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? (object)Convert.ToInt32(row[columnName])
                : null;
        }

        private static object NullableLong(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? (object)Convert.ToInt64(row[columnName])
                : null;
        }

        private void ApplyScreenState()
        {
            bool creating = _screenMode == ScreenMode.CreatingNew;
            bool viewingSavedRecord = !creating && _id > 0;
            bool isNewStatus = string.Equals(
                _currentStatus,
                TrangThaiPhieuNghiepVu.Moi,
                StringComparison.OrdinalIgnoreCase);
            bool isConfirmedStatus = string.Equals(
                _currentStatus,
                TrangThaiPhieuNghiepVu.DaXacNhan,
                StringComparison.OrdinalIgnoreCase);

            SetInputReadOnly(!creating);
            txtScan.Enabled = creating;

            btnSave.Enabled = creating;

            // Phiếu NEW: hiển thị và cho phép xác nhận.
            btnConfirm.Visible = viewingSavedRecord && isNewStatus;
            btnConfirm.Enabled = btnConfirm.Visible;

            // Phiếu đã lưu luôn nhìn thấy nút chuyển cấp phát,
            // nhưng chỉ phiếu CONFIRMED mới được phép thực hiện.
            btnImport.Visible = viewingSavedRecord;
            btnImport.Enabled = viewingSavedRecord && isConfirmedStatus;

            btnPrintLabels.Enabled = _items != null && _items.Rows.Count > 0;

            lblMode.Text = creating
                ? "CHẾ ĐỘ: TẠO PHIẾU MỚI"
                : "CHẾ ĐỘ: XEM PHIẾU " + EmptyAsDash(_currentVoucherNumber)
                  + " [" + EmptyAsDash(_currentStatus) + "]";

            lblMode.Appearance.ForeColor = creating
                ? System.Drawing.Color.DarkGreen
                : System.Drawing.Color.DarkBlue;
            grpInput.Text = creating
                ? "Thông tin phiếu mới"
                : "Thông tin phiếu đã lưu - chỉ xem";
            grpItems.Text = creating
                ? "Danh sách thiết bị đang ghi nhận - check chọn dòng cần in nhãn"
                : "Danh sách thiết bị của phiếu - check chọn dòng cần in nhãn";
        }

        private void SetInputReadOnly(bool readOnly)
        {
            dtNgay.Properties.ReadOnly = readOnly;
            lkDonVi.Properties.ReadOnly = readOnly;
            lkToaNha.Properties.ReadOnly = readOnly;
            lkPhong.Properties.ReadOnly = readOnly;
            txtViTri.Properties.ReadOnly = readOnly;
            lkNguoiSuDung.Properties.ReadOnly = readOnly;
            lkNhanVien.Properties.ReadOnly = readOnly;
            txtGhiChu.Properties.ReadOnly = readOnly;
        }

        private bool HasUnsavedNewData()
        {
            if (_screenMode != ScreenMode.CreatingNew)
            {
                return false;
            }

            return (_items != null && _items.Rows.Count > 0)
                || lkDonVi.EditValue != null
                || lkToaNha.EditValue != null
                || lkPhong.EditValue != null
                || lkNguoiSuDung.EditValue != null
                || lkNhanVien.EditValue != null
                || !string.IsNullOrWhiteSpace(txtViTri.Text)
                || !string.IsNullOrWhiteSpace(txtGhiChu.Text);
        }

        private void ClearRecordSelection()
        {
            _ignoreRecordSelection = true;
            try
            {
                viewMain.ClearSelection();
                viewMain.FocusedRowHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle;
            }
            finally
            {
                _ignoreRecordSelection = false;
            }
        }

        private void SelectRecord(long id)
        {
            if (id <= 0)
            {
                return;
            }

            int rowHandle = viewMain.LocateByValue("PhieuGhiNhanID", id);
            if (rowHandle < 0)
            {
                return;
            }

            _ignoreRecordSelection = true;
            try
            {
                viewMain.FocusedRowHandle = rowHandle;
                viewMain.SelectRow(rowHandle);
            }
            finally
            {
                _ignoreRecordSelection = false;
            }
        }

        private List<NhanThietBiDTO> GetSelectedLabelItems()
        {
            viewItems.PostEditor();
            int[] handles = viewItems.GetSelectedRows();
            if (handles == null || handles.Length == 0)
            {
                throw new InvalidOperationException(
                    "Vui lòng check chọn ít nhất một thiết bị trong danh sách để in nhãn.");
            }

            List<NhanThietBiDTO> result = new List<NhanThietBiDTO>();
            foreach (int handle in handles)
            {
                if (handle < 0)
                {
                    continue;
                }

                DataRow row = viewItems.GetDataRow(handle);
                if (row == null)
                {
                    continue;
                }

                result.Add(new NhanThietBiDTO
                {
                    ThietBiID = Convert.ToInt64(row["ThietBiID"]),
                    MaThietBi = Convert.ToString(row["MaThietBi"]),
                    TenThietBi = Convert.ToString(row["TenThietBi"]),
                    ServiceTag = Convert.ToString(row["ServiceTag"]),
                    NgayNhapKho = UiHelper.NullableDate(row["NgayNhapKho"])
                });
            }

            return result;
        }

        private void PrintSelectedLabels()
        {
            List<NhanThietBiDTO> items = GetSelectedLabelItems();
            using (rptNhanThietBi report = new rptNhanThietBi())
            {
                report.BindData(items);
                ReportPrinterService.PrintDirect(report, ReportPrinterProfile.Label);
            }
        }

        private void LoadList(long selectedId = 0)
        {
            string keyword = string.IsNullOrWhiteSpace(txtSearch.Text)
                ? null
                : txtSearch.Text.Trim();

            _ignoreRecordSelection = true;
            try
            {
                gridMain.DataSource = _bus.SearchLocationRecords(keyword);
                viewMain.ClearSelection();
                viewMain.FocusedRowHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle;
            }
            finally
            {
                _ignoreRecordSelection = false;
            }

            if (selectedId > 0)
            {
                SelectRecord(selectedId);
            }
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

        private void OpenSavedRecordFromGrid(int rowHandle)
        {
            if (_ignoreRecordSelection || rowHandle < 0)
            {
                return;
            }

            DataRow row = viewMain.GetDataRow(rowHandle);
            if (row == null
                || !row.Table.Columns.Contains("PhieuGhiNhanID")
                || row["PhieuGhiNhanID"] == DBNull.Value)
            {
                return;
            }

            long selectedId = Convert.ToInt64(row["PhieuGhiNhanID"]);

            if (HasUnsavedNewData()
                && XtraMessageBox.Show(
                    "Phiếu mới đang nhập chưa được lưu. Bạn có muốn bỏ dữ liệu đang nhập để xem phiếu đã chọn?",
                    "Dữ liệu chưa lưu",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                ClearRecordSelection();
                return;
            }

            // Luôn đọc lại phiếu từ database khi người dùng click chọn.
            // Nhờ đó cả header, danh sách thiết bị, RowVersion và trạng thái nút
            // đều phản ánh dữ liệu mới nhất, kể cả khi click lại cùng một dòng.
            LoadRecord(selectedId);
            SelectRecord(selectedId);
        }

        private void viewMain_RowClick(
            object sender,
            DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
            {
                return;
            }

            RunSafe(delegate { OpenSavedRecordFromGrid(e.RowHandle); });
        }

        private void viewMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.Handled = true;
            e.SuppressKeyPress = true;
            RunSafe(delegate
            {
                OpenSavedRecordFromGrid(viewMain.FocusedRowHandle);
            });
        }

        private void txtScan_Validated(object sender, EventArgs e)
        {
            RunSafe(AddScannedDevice);
        }

        private void txtScan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.Handled = true;
            e.SuppressKeyPress = true;
            RunSafe(AddScannedDevice);
        }

        private void lkToaNha_EditValueChanged(object sender, EventArgs e)
        {
            if (_updatingLocationLookups)
            {
                return;
            }

            RunSafe(FilterByToaNha);
        }

        private void lkDonVi_EditValueChanged(object sender, EventArgs e)
        {
            if (_updatingLocationLookups)
            {
                return;
            }

            RunSafe(FilterByDonVi);
        }

        private void lkPhong_EditValueChanged(object sender, EventArgs e)
        {
            if (_updatingLocationLookups)
            {
                return;
            }

            RunSafe(delegate
            {
                ApplyLocationFromSelectedRoom();
                CheckLocation();
            });
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            RunSafe(delegate
            {
                if (HasUnsavedNewData()
                    && XtraMessageBox.Show(
                        "Bỏ dữ liệu phiếu mới đang nhập?",
                        "Tạo phiếu mới",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                NewItem();
            });
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            RunSafe(SaveItem);
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            RunSafe(ConfirmItem);
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            RunSafe(ImportAllocation);
        }

        private void btnPrintLabels_Click(object sender, EventArgs e)
        {
            RunSafe(PrintSelectedLabels);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RunSafe(delegate
            {
                LoadList(_screenMode == ScreenMode.ViewingExisting ? _id : 0);
            });
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
