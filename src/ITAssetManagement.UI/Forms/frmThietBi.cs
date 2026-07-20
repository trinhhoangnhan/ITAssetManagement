using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DevExpress.XtraEditors;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Forms
{
    [DesignerCategory("Form")]
    public partial class frmThietBi : XtraForm
    {
        private readonly ThietBiBUS _bus = new ThietBiBUS();
        private readonly MasterDataBUS _master = new MasterDataBUS();
        private long _id;
        private byte[] _rowVersion;
        private bool _loading;
        private DataTable _models;
        private DataTable _rooms;
        private DataTable _cards;
        private DataTable _checklist;
        private DataTable _attributes;

        public frmThietBi()
        {
            InitializeComponent();
            this.viewAssets.FocusedRowChanged += this.viewAssets_FocusedRowChanged;
        }

        private void frmThietBi_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            RunSafe(() =>
            {
                LoadLookups();
                LoadList();
                NewItem();
            });
        }

        private void LoadLookups()
        {
            DataTable categories = _master.GetChungLoai();
            UiHelper.BindLookup(lkCategory, categories.Copy(), "ChungLoaiID", "TenChungLoai");
            UiHelper.BindLookup(lkFilterCategory, categories.Copy(), "ChungLoaiID", "TenChungLoai");
            UiHelper.BindLookup(lkManufacturer, _master.GetHangSanXuat(), "HangSanXuatID", "TenHang");
            _models = _master.GetModel();
            UiHelper.BindLookup(lkModel, _models, "ModelID", "TenModel");
            DataTable statuses = _master.GetTrangThai();
            UiHelper.BindLookup(lkStatus, statuses.Copy(), "TrangThaiID", "TenTrangThai");
            UiHelper.BindLookup(lkFilterStatus, statuses.Copy(), "TrangThaiID", "TenTrangThai");
            UiHelper.BindLookup(lkCondition, _master.GetTinhTrang(), "TinhTrangID", "TenTinhTrang");

            DataTable employees = _master.GetNhanVien();
            if (!employees.Columns.Contains("NhanVienHienThi"))
            {
                employees.Columns.Add("NhanVienHienThi", typeof(string));
            }

            foreach (DataRow r in employees.Rows)
            {
                r["NhanVienHienThi"] = string.Format("{0} - {1}", r["MaNhanVien"], r["HoTen"]);
            }

            UiHelper.BindLookup(lkEmployee, employees, "NhanVienID", "NhanVienHienThi");

            UiHelper.BindLookup(lkUnit, _master.GetDonVi(), "DonViID", "TenDonVi");
            _rooms = _master.GetPhong();
            if (!_rooms.Columns.Contains("PhongHienThi"))
            {
                _rooms.Columns.Add("PhongHienThi", typeof(string));
            }

            foreach (DataRow r in _rooms.Rows)
            {
                r["PhongHienThi"] = string.Format("{0} - {1}", r["MaPhong"], r["TenPhong"]);
            }

            BindRooms(null);
        }

        private void LoadList()
        {
            int? category = UiHelper.NullableInt(lkFilterCategory.EditValue);
            short? status = UiHelper.NullableShort(lkFilterStatus.EditValue);
            gridAssets.DataSource = _bus.Search(txtSearch.Text, category, status, chkIncludeInactive.Checked);
            viewAssets.BestFitColumns();
        }

        private void NewItem()
        {
            _loading = true;
            try
            {
                _id = 0; _rowVersion = null;
                txtAssetCode.Text = txtAssetName.Text = txtServiceTag.Text = txtConfig.Text = txtLocationText.Text = txtNote.Text = string.Empty;
                lkCategory.EditValue = lkManufacturer.EditValue = lkModel.EditValue = lkEmployee.EditValue = lkUnit.EditValue = lkRoom.EditValue = null;
                lkStatus.EditValue = FindLookupValue(lkStatus, "MaTrangThai", "STOCK", "TrangThaiID");
                lkCondition.EditValue = FindLookupValue(lkCondition, "MaTinhTrang", "UNKNOWN", "TinhTrangID");
                dtStock.EditValue = dtPurchase.EditValue = dtWarrantyEnd.EditValue = dtAssignment.EditValue = null;
                spnWarranty.EditValue = null; chkActive.Checked = true;
                ClearComputer(); ClearDisplay();
                CreateCardsTable();
                CreateChecklistTable(null);
                CreateAttributesTable();
                tabDetails.SelectedTabPage = tabGeneral;
                txtAssetCode.Focus();
            }
            finally { _loading = false; }
        }

        private static object FindLookupValue(LookUpEdit edit, string codeColumn, string code, string idColumn)
        {
            DataTable table = edit.Properties.DataSource as DataTable;
            if (table == null)
            {
                return null;
            }

            DataRow row = table.AsEnumerable().FirstOrDefault(x => string.Equals(Convert.ToString(x[codeColumn]), code, StringComparison.OrdinalIgnoreCase));
            return row == null ? null : row[idColumn];
        }

        private void LoadAsset(long id)
        {
            _loading = true;
            try
            {
                DataSet ds = _bus.GetById(id);
                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    return;
                }

                DataRow r = ds.Tables[0].Rows[0];
                _id = Convert.ToInt64(r["ThietBiID"]); _rowVersion = (byte[])r["RowVersion"];
                txtAssetCode.Text = UiHelper.Text(r, "MaThietBi"); txtAssetName.Text = UiHelper.Text(r, "TenThietBi");
                lkCategory.EditValue = r["ChungLoaiID"]; FilterModels();
                lkManufacturer.EditValue = UiHelper.DbValue(r, "HangSanXuatID"); lkModel.EditValue = UiHelper.DbValue(r, "ModelID");
                txtServiceTag.Text = UiHelper.Text(r, "ServiceTag"); txtConfig.Text = UiHelper.Text(r, "MoTaCauHinh");
                dtStock.EditValue = UiHelper.DbValue(r, "NgayNhapKho"); dtPurchase.EditValue = UiHelper.DbValue(r, "NgayMua"); spnWarranty.EditValue = UiHelper.DbValue(r, "BaoHanhThang"); dtWarrantyEnd.EditValue = UiHelper.DbValue(r, "NgayHetBaoHanh");
                lkStatus.EditValue = r["TrangThaiID"]; lkCondition.EditValue = UiHelper.DbValue(r, "TinhTrangID");
                lkEmployee.EditValue = UiHelper.DbValue(r, "NhanVienHienTaiID"); lkUnit.EditValue = UiHelper.DbValue(r, "DonViHienTaiID"); BindRooms(UiHelper.NullableInt(r["DonViHienTaiID"])); lkRoom.EditValue = UiHelper.DbValue(r, "PhongHienTaiID");
                txtLocationText.Text = UiHelper.Text(r, "ViTriHienTaiText"); dtAssignment.EditValue = UiHelper.DbValue(r, "NgayBanGiaoHienTai"); txtNote.Text = UiHelper.Text(r, "GhiChu"); chkActive.Checked = UiHelper.Bool(r, "IsActive", true);

                FillComputer(ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0 ? ds.Tables[1].Rows[0] : null);
                FillDisplay(ds.Tables.Count > 2 && ds.Tables[2].Rows.Count > 0 ? ds.Tables[2].Rows[0] : null);
                _cards = ds.Tables.Count > 3 ? ds.Tables[3].Copy() : NewCardsTable(); gridCards.DataSource = _cards;
                _checklist = ds.Tables.Count > 4 ? ds.Tables[4].Copy() : NewChecklistTable(); EnsureChecklistColumns(_checklist); gridChecklist.DataSource = _checklist;
                _attributes = ds.Tables.Count > 5 ? ds.Tables[5].Copy() : NewAttributesTable(); gridAttributes.DataSource = _attributes;
                ConfigureChildGrids();
            }
            finally { _loading = false; }
        }

        private ThietBiDTO ReadForm()
        {
            ThietBiDTO x = new ThietBiDTO
            {
                ThietBiID = _id,
                RowVersion = _rowVersion,
                MaThietBi = txtAssetCode.Text,
                TenThietBi = txtAssetName.Text,
                ChungLoaiID = lkCategory.EditValue == null ? 0 : Convert.ToInt32(lkCategory.EditValue),
                HangSanXuatID = UiHelper.NullableInt(lkManufacturer.EditValue),
                ModelID = UiHelper.NullableLong(lkModel.EditValue),
                ServiceTag = txtServiceTag.Text,
                MoTaCauHinh = txtConfig.Text,
                NgayNhapKho = UiHelper.NullableDate(dtStock.EditValue),
                NgayMua = UiHelper.NullableDate(dtPurchase.EditValue),
                BaoHanhThang = UiHelper.NullableShort(spnWarranty.EditValue),
                NgayHetBaoHanh = UiHelper.NullableDate(dtWarrantyEnd.EditValue),
                TrangThaiID = lkStatus.EditValue == null ? (short)0 : Convert.ToInt16(lkStatus.EditValue),
                TinhTrangID = UiHelper.NullableShort(lkCondition.EditValue),
                NhanVienHienTaiID = UiHelper.NullableLong(lkEmployee.EditValue),
                DonViHienTaiID = UiHelper.NullableInt(lkUnit.EditValue),
                PhongHienTaiID = UiHelper.NullableInt(lkRoom.EditValue),
                ViTriHienTaiText = txtLocationText.Text,
                NgayBanGiaoHienTai = UiHelper.NullableDate(dtAssignment.EditValue),
                GhiChu = txtNote.Text,
                IsActive = chkActive.Checked,
                ChiTietMayTinh = new ChiTietMayTinhDTO
                {
                    TenMayTinh = txtComputerName.Text,
                    CPUText = txtCpu.Text,
                    RAM_GB = UiHelper.NullableDecimal(spnRam.EditValue),
                    RAMText = txtRamText.Text,
                    Storage_GB = UiHelper.NullableDecimal(spnStorage.EditValue),
                    StorageText = txtStorageText.Text,
                    OSName = txtOs.Text,
                    OSVersion = txtOsVersion.Text,
                    DomainName = txtDomain.Text,
                    IsDomainJoined = chkDomainJoined.Checked,
                    CheDoCapIP = string.IsNullOrWhiteSpace(cboIpMode.Text) ? null : cboIpMode.Text,
                    GhiChu = txtComputerNote.Text
                },
                ChiTietManHinh = new ChiTietManHinhDTO { KichThuocInch = UiHelper.NullableDecimal(spnScreenSize.EditValue), DoPhanGiai = txtResolution.Text, CongKetNoi = txtPorts.Text, GhiChu = txtDisplayNote.Text }
            };
            if (_cards != null)
            {
                foreach (DataRow r in _cards.Rows)
                {
                    if (r.RowState == DataRowState.Deleted || string.IsNullOrWhiteSpace(Convert.ToString(r["LoaiCard"])))
                    {
                        continue;
                    }

                    x.CardMang.Add(new CardMangDTO { LoaiCard = Convert.ToString(r["LoaiCard"]), MacAddress = Convert.ToString(r["MacAddress"]), IPAddress = Convert.ToString(r["IPAddress"]), IsDHCP = r["IsDHCP"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(r["IsDHCP"]), IsPrimary = r["IsPrimary"] != DBNull.Value && Convert.ToBoolean(r["IsPrimary"]), GhiChu = Convert.ToString(r["GhiChu"]) });
                }
            }

            if (_checklist != null)
            {
                foreach (DataRow r in _checklist.Rows)
                {
                    if (r.RowState == DataRowState.Deleted)
                    {
                        continue;
                    }

                    x.HangMucCauHinh.Add(new ThietBiHangMucDTO { HangMucID = Convert.ToInt32(r["HangMucID"]), MaHangMuc = Convert.ToString(r["MaHangMuc"]), TenHangMuc = Convert.ToString(r["TenHangMuc"]), TrangThai = string.IsNullOrWhiteSpace(Convert.ToString(r["TrangThai"])) ? "PENDING" : Convert.ToString(r["TrangThai"]), PhienBan = Convert.ToString(r["PhienBan"]), NgayHoanThanh = UiHelper.NullableDate(r["NgayHoanThanh"]), NguoiThucHienID = UiHelper.NullableLong(r["NguoiThucHienID"]), GhiChu = Convert.ToString(r["GhiChu"]) });
                }
            }

            if (_attributes != null)
            {
                foreach (DataRow r in _attributes.Rows)
                {
                    if (r.RowState == DataRowState.Deleted || string.IsNullOrWhiteSpace(Convert.ToString(r["MaThuocTinh"])))
                    {
                        continue;
                    }

                    x.ThuocTinhMoRong.Add(new ThuocTinhThietBiDTO { MaThuocTinh = Convert.ToString(r["MaThuocTinh"]), TenThuocTinh = Convert.ToString(r["TenThuocTinh"]), GiaTriChuoi = Convert.ToString(r["GiaTriChuoi"]), GiaTriSo = UiHelper.NullableDecimal(r["GiaTriSo"]), GiaTriNgay = UiHelper.NullableDate(r["GiaTriNgay"]), GiaTriBit = r["GiaTriBit"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(r["GiaTriBit"]), DonViTinh = Convert.ToString(r["DonViTinh"]), ThuTu = r["ThuTu"] == DBNull.Value ? 0 : Convert.ToInt32(r["ThuTu"]) });
                }
            }

            return x;
        }

        private void SaveItem()
        {
            ThietBiDTO saved = _bus.Save(ReadForm());
            _id = saved.ThietBiID; _rowVersion = saved.RowVersion;
            LoadList();
            viewAssets.FocusedRowHandle = viewAssets.LocateByValue("ThietBiID", _id);
            UiHelper.ShowInfo("Đã lưu thiết bị.");
        }

        private void DeleteItem()
        {
            if (_id <= 0)
            {
                return;
            }

            if (!UiHelper.Confirm("Ngừng sử dụng thiết bị đang chọn?"))
            {
                return;
            }

            _bus.Delete(_id, _rowVersion); LoadList(); NewItem();
        }

        private void FilterModels()
        {
            if (_models == null)
            {
                return;
            }

            DataView view = new DataView(_models);
            int? category = UiHelper.NullableInt(lkCategory.EditValue);
            view.RowFilter = category.HasValue ? "ChungLoaiID=" + category.Value : "1=0";
            lkModel.Properties.DataSource = view;
        }
        private void BindRooms(int? unitId)
        {
            if (_rooms == null)
            {
                return;
            }

            DataView view = new DataView(_rooms); view.RowFilter = unitId.HasValue ? "DonViID=" + unitId.Value : string.Empty;
            lkRoom.Properties.DataSource = view; lkRoom.Properties.ValueMember = "PhongID"; lkRoom.Properties.DisplayMember = "PhongHienThi"; lkRoom.Properties.NullText = "-- Chọn --";
        }

        private DataTable NewCardsTable()
        {
            DataTable t = new DataTable(); t.Columns.Add("CardMangID", typeof(long)); t.Columns.Add("LoaiCard", typeof(string)); t.Columns.Add("MacAddress", typeof(string)); t.Columns.Add("IPAddress", typeof(string)); t.Columns.Add("IsDHCP", typeof(bool)); t.Columns.Add("IsPrimary", typeof(bool)); t.Columns.Add("GhiChu", typeof(string)); return t;
        }
        private void CreateCardsTable() { _cards = NewCardsTable(); gridCards.DataSource = _cards; ConfigureChildGrids(); }
        private DataTable NewChecklistTable()
        {
            DataTable t = new DataTable(); t.Columns.Add("HangMucID", typeof(int)); t.Columns.Add("MaHangMuc", typeof(string)); t.Columns.Add("TenHangMuc", typeof(string)); t.Columns.Add("LoaiHangMuc", typeof(string)); t.Columns.Add("TrangThai", typeof(string)); t.Columns.Add("PhienBan", typeof(string)); t.Columns.Add("NgayHoanThanh", typeof(DateTime)); t.Columns.Add("NguoiThucHienID", typeof(long)); t.Columns.Add("GhiChu", typeof(string)); return t;
        }
        private void CreateChecklistTable(int? categoryId)
        {
            if (!categoryId.HasValue) { _checklist = NewChecklistTable(); gridChecklist.DataSource = _checklist; ConfigureChildGrids(); return; }
            DataTable source = _master.GetHangMucCauHinh(categoryId); EnsureChecklistColumns(source);
            foreach (DataRow r in source.Rows)
            {
                if (r["TrangThai"] == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(r["TrangThai"])))
                {
                    r["TrangThai"] = "PENDING";
                }
            }

            _checklist = source; gridChecklist.DataSource = _checklist; ConfigureChildGrids();
        }
        private static void EnsureChecklistColumns(DataTable t)
        {
            if (!t.Columns.Contains("TrangThai"))
            {
                t.Columns.Add("TrangThai", typeof(string));
            }

            if (!t.Columns.Contains("PhienBan"))
            {
                t.Columns.Add("PhienBan", typeof(string));
            }

            if (!t.Columns.Contains("NgayHoanThanh"))
            {
                t.Columns.Add("NgayHoanThanh", typeof(DateTime));
            }

            if (!t.Columns.Contains("NguoiThucHienID"))
            {
                t.Columns.Add("NguoiThucHienID", typeof(long));
            }

            if (!t.Columns.Contains("GhiChu"))
            {
                t.Columns.Add("GhiChu", typeof(string));
            }
        }

        private DataTable NewAttributesTable()
        {
            DataTable t = new DataTable(); t.Columns.Add("MaThuocTinh", typeof(string)); t.Columns.Add("TenThuocTinh", typeof(string)); t.Columns.Add("GiaTriChuoi", typeof(string)); t.Columns.Add("GiaTriSo", typeof(decimal)); t.Columns.Add("GiaTriNgay", typeof(DateTime)); t.Columns.Add("GiaTriBit", typeof(bool)); t.Columns.Add("DonViTinh", typeof(string)); t.Columns.Add("ThuTu", typeof(int)); return t;
        }
        private void CreateAttributesTable() { _attributes = NewAttributesTable(); gridAttributes.DataSource = _attributes; ConfigureChildGrids(); }
        private void ConfigureChildGrids()
        {
            viewCards.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom; viewCards.OptionsView.ShowGroupPanel = false; viewCards.BestFitColumns();
            if (viewCards.Columns["CardMangID"] != null)
            {
                viewCards.Columns["CardMangID"].Visible = false;
            }

            if (viewCards.Columns["LoaiCard"] != null)
            {
                viewCards.Columns["LoaiCard"].ColumnEdit = repoCardType;
            }

            viewChecklist.OptionsView.ShowGroupPanel = false; viewChecklist.BestFitColumns();
            foreach (string c in new[] { "HangMucID", "MaHangMuc", "TenHangMuc", "LoaiHangMuc" })
            {
                if (viewChecklist.Columns[c] != null)
                {
                    viewChecklist.Columns[c].OptionsColumn.AllowEdit = false;
                }
            }

            if (viewChecklist.Columns["HangMucID"] != null)
            {
                viewChecklist.Columns["HangMucID"].Visible = false;
            }

            if (viewChecklist.Columns["TrangThai"] != null)
            {
                viewChecklist.Columns["TrangThai"].ColumnEdit = repoChecklistStatus;
            }

            viewAttributes.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom; viewAttributes.OptionsView.ShowGroupPanel = false; viewAttributes.BestFitColumns();
        }

        private void FillComputer(DataRow r)
        {
            ClearComputer(); if (r == null)
            {
                return;
            }

            txtComputerName.Text = UiHelper.Text(r, "TenMayTinh"); txtCpu.Text = UiHelper.Text(r, "CPUText"); spnRam.EditValue = UiHelper.DbValue(r, "RAM_GB"); txtRamText.Text = UiHelper.Text(r, "RAMText"); spnStorage.EditValue = UiHelper.DbValue(r, "Storage_GB"); txtStorageText.Text = UiHelper.Text(r, "StorageText"); txtOs.Text = UiHelper.Text(r, "OSName"); txtOsVersion.Text = UiHelper.Text(r, "OSVersion"); txtDomain.Text = UiHelper.Text(r, "DomainName"); chkDomainJoined.Checked = UiHelper.Bool(r, "IsDomainJoined"); cboIpMode.Text = UiHelper.Text(r, "CheDoCapIP"); txtComputerNote.Text = UiHelper.Text(r, "GhiChu");
        }
        private void ClearComputer() { txtComputerName.Text = txtCpu.Text = txtRamText.Text = txtStorageText.Text = txtOs.Text = txtOsVersion.Text = txtDomain.Text = txtComputerNote.Text = string.Empty; spnRam.EditValue = spnStorage.EditValue = null; chkDomainJoined.Checked = false; cboIpMode.SelectedIndex = 0; }
        private void FillDisplay(DataRow r) { ClearDisplay(); if (r == null) { return; } spnScreenSize.EditValue = UiHelper.DbValue(r, "KichThuocInch"); txtResolution.Text = UiHelper.Text(r, "DoPhanGiai"); txtPorts.Text = UiHelper.Text(r, "CongKetNoi"); txtDisplayNote.Text = UiHelper.Text(r, "GhiChu"); }
        private void ClearDisplay() { spnScreenSize.EditValue = null; txtResolution.Text = txtPorts.Text = txtDisplayNote.Text = string.Empty; }
        private void CalculateWarrantyEnd()
        {
            if (_loading || dtPurchase.EditValue == null || spnWarranty.EditValue == null)
            {
                return;
            }

            dtWarrantyEnd.EditValue = Convert.ToDateTime(dtPurchase.EditValue).AddMonths(Convert.ToInt32(spnWarranty.Value));
        }
        private void RunSafe(Action action) { try { action(); } catch (Exception ex) { UiHelper.ShowError(ex); } }

        private void btnNew_Click(object sender, EventArgs e) => RunSafe(NewItem);
        private void btnSave_Click(object sender, EventArgs e) => RunSafe(SaveItem);
        private void btnDelete_Click(object sender, EventArgs e) => RunSafe(DeleteItem);
        private void btnRefresh_Click(object sender, EventArgs e) => RunSafe(LoadList);
        private void txtSearch_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.Enter)
            {
                RunSafe(LoadList);
            }
        }
        private void viewAssets_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (_loading)
            {
                return;
            }

            DataRow r = viewAssets.GetFocusedDataRow(); if (r != null)
            {
                RunSafe(() => LoadAsset(Convert.ToInt64(r["ThietBiID"])));
            }
        }
        private void lkCategory_EditValueChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            FilterModels(); lkModel.EditValue = null; if (_id == 0)
            {
                RunSafe(() => CreateChecklistTable(UiHelper.NullableInt(lkCategory.EditValue)));
            }
        }
        private void lkUnit_EditValueChanged(object sender, EventArgs e) { if (_loading) { return; } BindRooms(UiHelper.NullableInt(lkUnit.EditValue)); lkRoom.EditValue = null; }
        private void warranty_EditValueChanged(object sender, EventArgs e) => CalculateWarrantyEnd();
        private void btnAddCard_Click(object sender, EventArgs e) { if (_cards == null) { CreateCardsTable(); } DataRow r = _cards.NewRow(); r["LoaiCard"] = "LAN"; r["IsPrimary"] = _cards.Rows.Count == 0; _cards.Rows.Add(r); }
        private void btnDeleteCard_Click(object sender, EventArgs e) { viewCards.DeleteSelectedRows(); }
    }
}
