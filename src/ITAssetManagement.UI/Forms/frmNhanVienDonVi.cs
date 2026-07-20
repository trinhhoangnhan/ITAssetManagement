using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
namespace ITAssetManagement.UI.Forms
{
    public partial class frmNhanVienDonVi : frmCrudBase
    {
        protected override string CatalogKey => "NHANVIEN_DONVI"; private readonly ExtraMasterBUS _bus = new ExtraMasterBUS(); private readonly MasterDataBUS _master = new MasterDataBUS(); private long _employeeId; private int _unitId; public frmNhanVienDonVi() { InitializeComponent(); }
        protected override void LoadData() { DataTable e = _master.GetNhanVien(); if (!e.Columns.Contains("Display")) { e.Columns.Add("Display", typeof(string)); } foreach (DataRow r in e.Rows) { r["Display"] = r["MaNhanVien"] + " - " + r["HoTen"]; } UiHelper.BindLookup(lkEmployee, e, "NhanVienID", "Display"); UiHelper.BindLookup(lkUnit, _master.GetDonVi(), "DonViID", "TenDonVi"); gridMain.DataSource = _bus.GetNhanVienDonVi(); viewMain.BestFitColumns(); }
        protected override void NewItem() { _employeeId = 0; _unitId = 0; lkEmployee.EditValue = lkUnit.EditValue = null; chkPrimary.Checked = false; dtFrom.EditValue = dtTo.EditValue = null; }
        protected override void SaveItem() { _employeeId = Convert.ToInt64(lkEmployee.EditValue); _unitId = Convert.ToInt32(lkUnit.EditValue); _bus.Save(new NhanVienDonViDTO { NhanVienID = _employeeId, DonViID = _unitId, IsPrimary = chkPrimary.Checked, TuNgay = UiHelper.NullableDate(dtFrom.EditValue), DenNgay = UiHelper.NullableDate(dtTo.EditValue) }); LoadData(); UiHelper.ShowInfo("Đã lưu phân bổ nhân viên."); }
        protected override void DeleteItem() { if (_employeeId > 0 && _unitId > 0 && UiHelper.Confirm("Xóa liên kết nhân viên - đơn vị?")) { _bus.DeleteNhanVienDonVi(_employeeId, _unitId); LoadData(); NewItem(); } }
        protected override void OnMainFocusedRowChanged(DataRow r) { _employeeId = Convert.ToInt64(r["NhanVienID"]); _unitId = Convert.ToInt32(r["DonViID"]); lkEmployee.EditValue = _employeeId; lkUnit.EditValue = _unitId; chkPrimary.Checked = UiHelper.Bool(r, "IsPrimary"); dtFrom.EditValue = UiHelper.DbValue(r, "TuNgay"); dtTo.EditValue = UiHelper.DbValue(r, "DenNgay"); }
    }
}
