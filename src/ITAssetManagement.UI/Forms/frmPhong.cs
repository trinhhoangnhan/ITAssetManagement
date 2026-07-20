using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
namespace ITAssetManagement.UI.Forms
{
    public partial class frmPhong : frmCrudBase
    {
        protected override string CatalogKey => "PHONG"; private readonly MasterDataBUS _bus = new MasterDataBUS(); private int _id; public frmPhong() { InitializeComponent(); }
        protected override void LoadData() { UiHelper.BindLookup(lkUnit, _bus.GetDonVi(), "DonViID", "TenDonVi"); UiHelper.BindLookup(lkBuilding, _bus.GetToaNha(), "ToaNhaID", "TenToaNha"); gridMain.DataSource = _bus.GetPhong(chkIncludeInactive.Checked); viewMain.BestFitColumns(); }
        protected override void NewItem() { _id = 0; txtCode.Text = txtName.Text = txtLocation.Text = txtSourceType.Text = txtNote.Text = ""; lkUnit.EditValue = null; lkBuilding.EditValue = null; chkActive.Checked = true; txtCode.Focus(); }
        protected override void SaveItem() { _id = _bus.Save(new PhongDTO { PhongID = _id, MaPhong = txtCode.Text, TenPhong = txtName.Text, DonViID = UiHelper.NullableInt(lkUnit.EditValue), ToaNhaID = UiHelper.NullableInt(lkBuilding.EditValue), DiaDiem = txtLocation.Text, LoaiPhongNguon = txtSourceType.Text, GhiChu = txtNote.Text, IsActive = chkActive.Checked }); LoadData(); viewMain.FocusedRowHandle = viewMain.LocateByValue("PhongID", _id); UiHelper.ShowInfo("Đã lưu phòng."); }
        protected override void DeleteItem() { if (_id > 0 && UiHelper.Confirm("Ngừng sử dụng phòng đang chọn?")) { _bus.DeletePhong(_id); LoadData(); NewItem(); } }
        protected override void OnMainFocusedRowChanged(DataRow r) { _id = Convert.ToInt32(r["PhongID"]); txtCode.Text = UiHelper.Text(r, "MaPhong"); txtName.Text = UiHelper.Text(r, "TenPhong"); lkUnit.EditValue = UiHelper.DbValue(r, "DonViID"); lkBuilding.EditValue = UiHelper.DbValue(r, "ToaNhaID"); txtLocation.Text = UiHelper.Text(r, "DiaDiem"); txtSourceType.Text = UiHelper.Text(r, "LoaiPhongNguon"); txtNote.Text = UiHelper.Text(r, "GhiChu"); chkActive.Checked = UiHelper.Bool(r, "IsActive", true); }
    }
}
