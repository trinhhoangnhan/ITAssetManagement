using System;
using System.Data;
using System.Windows.Forms;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Forms
{
    public partial class frmPhieuThietBi : DevExpress.XtraEditors.XtraForm
    {
        private readonly PhieuThietBiBUS _bus = new PhieuThietBiBUS();
        private readonly MasterDataBUS _master = new MasterDataBUS();
        private readonly ExtraMasterBUS _extra = new ExtraMasterBUS();
        private readonly string _loaiPhieu;
        private long _id;
        private byte[] _rowVersion;
        private string _trangThai = TrangThaiPhieuThietBi.Nhap;
        private DataTable _rooms;
        private DataTable _availableDevices;
        private DataTable _details;
        private DataTable _deviceStatuses;
        private bool _loading;
        private bool _editMode;

        public string LoaiPhieu => _loaiPhieu;

        public frmPhieuThietBi() : this(LoaiPhieuThietBi.CapPhat)
        {
        }

        public frmPhieuThietBi(string loaiPhieu)
        {
            InitializeComponent();
            _loaiPhieu = loaiPhieu == LoaiPhieuThietBi.ThuHoi ? LoaiPhieuThietBi.ThuHoi : LoaiPhieuThietBi.CapPhat;
            this.viewPhieu.FocusedRowChanged += this.viewPhieu_FocusedRowChanged;
            this.Load += this.frmPhieuThietBi_Load;
            this.lkNguoiSuDung.EditValueChanged += this.lkNguoiSuDung_EditValueChanged;
            this.lkDonVi.EditValueChanged += this.location_EditValueChanged;
            this.lkToaNha.EditValueChanged += this.location_EditValueChanged;
            this.lkPhong.EditValueChanged += this.lkPhong_EditValueChanged;
            ConfigureMode();
        }

        private bool IsConfirmed => string.Equals(_trangThai, TrangThaiPhieuThietBi.DaXacNhan, StringComparison.OrdinalIgnoreCase);

        private void ConfigureMode()
        {
            bool allocation = _loaiPhieu == LoaiPhieuThietBi.CapPhat;
            Text = allocation ? "Cấp phát thiết bị" : "Thu hồi thiết bị";
            grpInput.Text = allocation ? "Thông tin phiếu cấp phát" : "Thông tin phiếu thu hồi";
            lblNguoiSuDung.Text = allocation ? "Người nhận" : "Người đang dùng";
            lblNhanVienThucHien.Text = allocation ? "Nhân viên giao" : "Nhân viên thu hồi";
            btnConfirm.Text = allocation ? "Xác nhận giao" : "Xác nhận thu hồi";
            btnPrint.Text = allocation ? "In phiếu giao nhận" : "In phiếu thu hồi";
            colHuongXuTri.Visible = !allocation;
        }

        private void frmPhieuThietBi_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            RunSafe(delegate
            {
                LoadLookups();
                NewItem();
                LoadList();
            });
        }

        private void LoadLookups()
        {
            DataTable employees = _master.GetNhanVien();
            UiHelper.BindSearchLookup(lkNguoiSuDung, employees.Copy(), "NhanVienID", "HoTen", "-- Tìm người sử dụng --");
            UiHelper.BindSearchLookup(lkNhanVienThucHien, employees.Copy(), "NhanVienID", "HoTen", "-- Tìm nhân viên thực hiện --");
            UiHelper.BindSearchLookup(lkDonVi, _master.GetDonVi(), "DonViID", "TenDonVi", "-- Tìm khoa/phòng --");
            UiHelper.BindSearchLookup(lkToaNha, _master.GetToaNha(), "ToaNhaID", "TenToaNha", "-- Tìm tòa nhà --");
            _rooms = _master.GetPhong();
            DataTable conditions = _extra.GetTinhTrang();
            _deviceStatuses = _extra.GetTrangThai();
            repoHuongXuTri.DataSource = _deviceStatuses;
            repoHuongXuTri.ValueMember = "TrangThaiID";
            repoHuongXuTri.DisplayMember = "TenTrangThai";
            repoHuongXuTri.NullText = "-- Hướng xử trí --";
            repoTinhTrangSau.DataSource = conditions;
            repoTinhTrangSau.ValueMember = "TinhTrangID";
            repoTinhTrangSau.DisplayMember = "TenTinhTrang";
            repoTinhTrangSau.NullText = "-- Chọn --";
            repoTinhTrangSau.PopulateColumns();
            foreach (DevExpress.XtraEditors.Controls.LookUpColumnInfo col in repoTinhTrangSau.Columns)
            {
                col.Visible = col.FieldName == "TenTinhTrang";
            }

            cboTrangThaiLoc.Properties.Items.Clear();
            cboTrangThaiLoc.Properties.Items.AddRange(new object[] { "Tất cả", "Phiếu nháp", "Đã xác nhận" });
            cboTrangThaiLoc.SelectedIndex = 0;
        }

        private void LoadList()
        {
            string status = null;
            if (cboTrangThaiLoc.SelectedIndex == 1)
            {
                status = TrangThaiPhieuThietBi.Nhap;
            }

            if (cboTrangThaiLoc.SelectedIndex == 2)
            {
                status = TrangThaiPhieuThietBi.DaXacNhan;
            }

            gridPhieu.DataSource = _bus.Search(_loaiPhieu, txtTimPhieu.Text, null, null, status);
        }

        private void NewItem()
        {
            _loading = true;
            try
            {
                _id = 0;
                _rowVersion = null;
                _trangThai = TrangThaiPhieuThietBi.Nhap;
                _editMode = true;
                txtSoPhieu.Text = "(Tự động cấp khi lưu)";
                dtNgayPhieu.EditValue = DateTime.Now;
                txtTrangThai.Text = "Phiếu nháp";
                lkNguoiSuDung.EditValue = null;
                lkDonVi.EditValue = null;
                lkToaNha.EditValue = null;
                lkPhong.EditValue = null;
                lkNhanVienThucHien.EditValue = null;
                txtLyDo.Text = string.Empty;
                txtGhiChu.Text = string.Empty;
                _details = NewDetailTable();
                gridChiTiet.DataSource = _details;
                lkThietBi.EditValue = null;
                LoadAvailableDevices();
            }
            finally
            {
                _loading = false;
                UpdateButtons();
            }
        }

        private static DataTable NewDetailTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("PhieuChiTietID", typeof(long));
            table.Columns.Add("ThietBiID", typeof(long));
            table.Columns.Add("MaThietBi", typeof(string));
            table.Columns.Add("TenThietBi", typeof(string));
            table.Columns.Add("ServiceTag", typeof(string));
            table.Columns.Add("TinhTrangTruocID", typeof(short));
            table.Columns.Add("TinhTrangTruoc", typeof(string));
            table.Columns.Add("TinhTrangSauID", typeof(short));
            table.Columns.Add("TinhTrangSau", typeof(string));
            table.Columns.Add("HuongXuTriTrangThaiID", typeof(short));
            table.Columns.Add("HuongXuTri", typeof(string));
            table.Columns.Add("GhiChu", typeof(string));
            return table;
        }

        private void LoadSelected(long phieuId)
        {
            _loading = true;
            try
            {
                DataSet ds = _bus.GetById(phieuId);
                if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0)
                {
                    return;
                }

                DataRow h = ds.Tables[0].Rows[0];
                _id = Convert.ToInt64(h["PhieuID"]);
                _rowVersion = (byte[])h["RowVersion"];
                _trangThai = Convert.ToString(h["TrangThaiPhieu"]);
                _editMode = false;
                txtSoPhieu.Text = Convert.ToString(h["SoPhieu"]);
                dtNgayPhieu.EditValue = h["NgayPhieu"];
                txtTrangThai.Text = IsConfirmed ? "Đã xác nhận" : "Phiếu nháp";
                lkNguoiSuDung.EditValue = h["NguoiSuDungID"];
                lkDonVi.EditValue = h["DonViID"];
                lkToaNha.EditValue = h["ToaNhaID"];
                FilterRooms();
                lkPhong.EditValue = h["PhongID"];
                lkNhanVienThucHien.EditValue = h["NhanVienThucHienID"];
                txtLyDo.Text = UiHelper.Text(h, "LyDo");
                txtGhiChu.Text = UiHelper.Text(h, "GhiChu");
                _details = ds.Tables[1].Copy();
                gridChiTiet.DataSource = _details;
                LoadAvailableDevices();
            }
            finally
            {
                _loading = false;
                UpdateButtons();
            }
        }

        private PhieuThietBiDTO ReadForm()
        {
            viewChiTiet.PostEditor();
            viewChiTiet.UpdateCurrentRow();
            PhieuThietBiDTO dto = new PhieuThietBiDTO
            {
                PhieuID = _id,
                RowVersion = _rowVersion,
                SoPhieu = _id <= 0 ? null : txtSoPhieu.Text,
                LoaiPhieu = _loaiPhieu,
                NgayPhieu = dtNgayPhieu.EditValue == null ? DateTime.Now : Convert.ToDateTime(dtNgayPhieu.EditValue),
                NguoiSuDungID = lkNguoiSuDung.EditValue == null ? 0 : Convert.ToInt64(lkNguoiSuDung.EditValue),
                DonViID = lkDonVi.EditValue == null ? 0 : Convert.ToInt32(lkDonVi.EditValue),
                ToaNhaID = lkToaNha.EditValue == null ? 0 : Convert.ToInt32(lkToaNha.EditValue),
                PhongID = lkPhong.EditValue == null ? 0 : Convert.ToInt32(lkPhong.EditValue),
                NhanVienThucHienID = lkNhanVienThucHien.EditValue == null ? 0 : Convert.ToInt64(lkNhanVienThucHien.EditValue),
                LyDo = txtLyDo.Text,
                GhiChu = txtGhiChu.Text,
                TrangThaiPhieu = _trangThai
            };
            if (_details != null)
            {
                foreach (DataRow row in _details.Rows)
                {
                    if (row.RowState == DataRowState.Deleted)
                    {
                        continue;
                    }

                    dto.ChiTiet.Add(new PhieuThietBiChiTietDTO
                    {
                        PhieuChiTietID = UiHelper.NullableLong(row["PhieuChiTietID"]) ?? 0,
                        ThietBiID = Convert.ToInt64(row["ThietBiID"]),
                        MaThietBi = Convert.ToString(row["MaThietBi"]),
                        TenThietBi = Convert.ToString(row["TenThietBi"]),
                        ServiceTag = Convert.ToString(row["ServiceTag"]),
                        TinhTrangTruocID = UiHelper.NullableShort(row["TinhTrangTruocID"]),
                        TinhTrangSauID = UiHelper.NullableShort(row["TinhTrangSauID"]),
                        HuongXuTriTrangThaiID = UiHelper.NullableShort(row["HuongXuTriTrangThaiID"]),
                        GhiChu = Convert.ToString(row["GhiChu"])
                    });
                }
            }
            return dto;
        }

        private void EditItem()
        {
            if (_id <= 0)
            {
                throw new InvalidOperationException("Chưa chọn phiếu cần sửa.");
            }

            if (IsConfirmed)
            {
                throw new InvalidOperationException("Phiếu đã xác nhận, không được sửa.");
            }

            _editMode = true;
            UpdateButtons();
            lkNguoiSuDung.Focus();
        }

        private void SaveItem()
        {
            if (!_editMode)
            {
                throw new InvalidOperationException("Hãy nhấn Sửa trước khi cập nhật phiếu.");
            }

            if (IsConfirmed)
            {
                throw new InvalidOperationException("Phiếu đã xác nhận, không được sửa.");
            }

            PhieuThietBiDTO saved = _bus.Save(ReadForm());
            _id = saved.PhieuID;
            _rowVersion = saved.RowVersion;
            _trangThai = saved.TrangThaiPhieu;
            LoadList();
            viewPhieu.FocusedRowHandle = viewPhieu.LocateByValue("PhieuID", _id);
            LoadSelected(_id);
            UiHelper.ShowInfo("Đã lưu phiếu " + saved.SoPhieu + ".");
        }

        private void DeleteItem()
        {
            if (_id <= 0)
            {
                return;
            }

            if (IsConfirmed)
            {
                throw new InvalidOperationException("Phiếu đã xác nhận, không được xóa.");
            }

            if (!UiHelper.Confirm("Xóa phiếu nháp đang chọn?"))
            {
                return;
            }

            _bus.Delete(_id, _rowVersion);
            LoadList();
            NewItem();
        }

        private void ConfirmItem()
        {
            if (_editMode)
            {
                throw new InvalidOperationException("Hãy lưu các thay đổi trước khi xác nhận phiếu.");
            }

            if (_id <= 0)
            {
                throw new InvalidOperationException("Hãy lưu phiếu trước khi xác nhận.");
            }

            if (IsConfirmed)
            {
                return;
            }

            string message = _loaiPhieu == LoaiPhieuThietBi.CapPhat
                ? "Xác nhận đã giao thiết bị? Sau khi xác nhận sẽ không được sửa hoặc xóa phiếu."
                : "Xác nhận đã thu hồi thiết bị? Sau khi xác nhận sẽ không được sửa hoặc xóa phiếu.";
            if (!UiHelper.Confirm(message))
            {
                return;
            }

            _rowVersion = _bus.Confirm(_id, _rowVersion);
            _trangThai = TrangThaiPhieuThietBi.DaXacNhan;
            LoadList();
            LoadSelected(_id);
            UiHelper.ShowInfo(_loaiPhieu == LoaiPhieuThietBi.CapPhat ? "Đã xác nhận giao thiết bị." : "Đã xác nhận thu hồi thiết bị.");
        }

        private void PrintItem()
        {
            if (_id <= 0)
            {
                throw new InvalidOperationException("Phiếu chưa được lưu.");
            }

            MovementPrintService.ShowPreview(_bus.GetPrintData(_id), this);
        }

        private void AddDevice()
        {
            if (!_editMode)
            {
                throw new InvalidOperationException("Hãy nhấn Sửa trước khi thêm thiết bị.");
            }

            if (IsConfirmed)
            {
                return;
            }

            if (lkThietBi.EditValue == null)
            {
                throw new InvalidOperationException("Chưa chọn thiết bị theo serial/service tag.");
            }

            long id = Convert.ToInt64(lkThietBi.EditValue);
            if (_details.Select("ThietBiID=" + id).Length > 0)
            {
                throw new InvalidOperationException("Thiết bị đã có trong phiếu.");
            }

            DataRow[] rows = _availableDevices == null ? new DataRow[0] : _availableDevices.Select("ThietBiID=" + id);
            if (rows.Length == 0)
            {
                throw new InvalidOperationException("Thiết bị không còn hợp lệ để chọn. Hãy tải lại danh sách.");
            }

            DataRow source = rows[0];
            DataRow row = _details.NewRow();
            row["ThietBiID"] = id;
            row["MaThietBi"] = source["MaThietBi"];
            row["TenThietBi"] = source["TenThietBi"];
            row["ServiceTag"] = source["ServiceTag"];
            row["TinhTrangTruocID"] = source["TinhTrangID"];
            row["TinhTrangTruoc"] = source["TenTinhTrang"];
            row["TinhTrangSauID"] = source["TinhTrangID"];
            row["TinhTrangSau"] = source["TenTinhTrang"];
            if (_loaiPhieu == LoaiPhieuThietBi.ThuHoi && _deviceStatuses != null)
            {
                DataRow[] st = _deviceStatuses.Select("MaTrangThai='RETRIEVED'");
                if (st.Length > 0) { row["HuongXuTriTrangThaiID"] = st[0]["TrangThaiID"]; row["HuongXuTri"] = st[0]["TenTrangThai"]; }
            }
            _details.Rows.Add(row);

            if (_loaiPhieu == LoaiPhieuThietBi.ThuHoi && _details.Rows.Count == 1)
            {
                if (source["DonViHienTaiID"] != DBNull.Value)
                {
                    lkDonVi.EditValue = source["DonViHienTaiID"];
                }

                if (source["PhongHienTaiID"] != DBNull.Value)
                {
                    DataRow[] room = _rooms.Select("PhongID=" + Convert.ToInt32(source["PhongHienTaiID"]));
                    if (room.Length > 0 && room[0]["ToaNhaID"] != DBNull.Value)
                    {
                        lkToaNha.EditValue = room[0]["ToaNhaID"];
                    }

                    FilterRooms();
                    lkPhong.EditValue = source["PhongHienTaiID"];
                }
            }
            lkThietBi.EditValue = null;
        }

        private void RemoveDevice()
        {
            if (!_editMode)
            {
                throw new InvalidOperationException("Hãy nhấn Sửa trước khi bỏ thiết bị.");
            }

            if (IsConfirmed)
            {
                return;
            }

            DataRow row = viewChiTiet.GetFocusedDataRow();
            if (row != null)
            {
                row.Delete();
            }
        }

        private void LoadAvailableDevices()
        {
            long? userId = UiHelper.NullableLong(lkNguoiSuDung.EditValue);
            _availableDevices = _bus.SearchAvailableDevices(_loaiPhieu, userId, null);
            lkThietBi.Properties.DataSource = _availableDevices;
            lkThietBi.Properties.ValueMember = "ThietBiID";
            lkThietBi.Properties.DisplayMember = "ThietBiHienThi";
            lkThietBi.Properties.NullText = "-- Tìm theo mã hoặc serial/service tag --";
        }

        private void FilterRooms()
        {
            if (_rooms == null)
            {
                return;
            }

            DataView view = new DataView(_rooms);
            string filter = string.Empty;
            int? unitId = UiHelper.NullableInt(lkDonVi.EditValue);
            int? buildingId = UiHelper.NullableInt(lkToaNha.EditValue);
            if (unitId.HasValue)
            {
                filter = "(DonViID IS NULL OR DonViID=" + unitId.Value + ")";
            }

            if (buildingId.HasValue)
            {
                filter += (filter.Length > 0 ? " AND " : string.Empty) + "(ToaNhaID IS NULL OR ToaNhaID=" + buildingId.Value + ")";
            }

            view.RowFilter = filter;
            UiHelper.BindSearchLookup(lkPhong, view.ToTable(), "PhongID", "TenPhong", "-- Tìm phòng --");
        }

        private void UpdateButtons()
        {
            bool draft = !IsConfirmed;
            bool editing = draft && _editMode;
            grpInput.Enabled = editing;
            viewChiTiet.OptionsBehavior.Editable = editing;
            btnEdit.Enabled = draft && _id > 0 && !editing;
            btnSave.Enabled = editing;
            btnDelete.Enabled = draft && _id > 0;
            btnAddDevice.Enabled = editing;
            btnRemoveDevice.Enabled = editing;
            btnConfirm.Enabled = draft && _id > 0 && !editing;
            btnPrint.Enabled = _id > 0;
        }

        private void RunSafe(Action action)
        {
            try { action(); }
            catch (Exception ex) { UiHelper.ShowError(ex); }
        }

        private void viewPhieu_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (_loading)
            {
                return;
            }

            DataRow row = viewPhieu.GetFocusedDataRow();
            if (row == null)
            {
                return;
            }

            RunSafe(delegate { LoadSelected(Convert.ToInt64(row["PhieuID"])); });
        }

        private void lkNguoiSuDung_EditValueChanged(object sender, EventArgs e)
        {
            if (!_loading)
            {
                RunSafe(LoadAvailableDevices);
            }
        }

        private void location_EditValueChanged(object sender, EventArgs e)
        {
            if (!_loading)
            {
                FilterRooms();
            }
        }

        private void lkPhong_EditValueChanged(object sender, EventArgs e)
        {
            if (_loading || lkPhong.EditValue == null || _rooms == null)
            {
                return;
            }

            DataRow[] rows = _rooms.Select("PhongID=" + Convert.ToInt32(lkPhong.EditValue));
            if (rows.Length == 0)
            {
                return;
            }

            _loading = true;
            try
            {
                if (rows[0]["DonViID"] != DBNull.Value)
                {
                    lkDonVi.EditValue = rows[0]["DonViID"];
                }

                if (rows[0]["ToaNhaID"] != DBNull.Value)
                {
                    lkToaNha.EditValue = rows[0]["ToaNhaID"];
                }
            }
            finally { _loading = false; }
        }

        private void btnNew_Click(object sender, EventArgs e) { RunSafe(NewItem); }
        private void btnEdit_Click(object sender, EventArgs e) { RunSafe(EditItem); }
        private void btnSave_Click(object sender, EventArgs e) { RunSafe(SaveItem); }
        private void btnDelete_Click(object sender, EventArgs e) { RunSafe(DeleteItem); }
        private void btnAddDevice_Click(object sender, EventArgs e) { RunSafe(AddDevice); }
        private void btnRemoveDevice_Click(object sender, EventArgs e) { RunSafe(RemoveDevice); }
        private void btnConfirm_Click(object sender, EventArgs e) { RunSafe(ConfirmItem); }
        private void btnPrint_Click(object sender, EventArgs e) { RunSafe(PrintItem); }
        private void btnRefresh_Click(object sender, EventArgs e) { RunSafe(delegate { LoadList(); LoadAvailableDevices(); }); }
        private void btnClose_Click(object sender, EventArgs e) { Close(); }
        private void btnSearch_Click(object sender, EventArgs e) { RunSafe(LoadList); }
    }
}
