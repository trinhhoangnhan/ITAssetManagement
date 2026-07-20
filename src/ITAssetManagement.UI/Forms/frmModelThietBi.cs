using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
namespace ITAssetManagement.UI.Forms
{
    public partial class frmModelThietBi : frmCrudBase
    {
        protected override string CatalogKey => "MODEL"; private readonly MasterDataBUS _bus = new MasterDataBUS(); private long _id; public frmModelThietBi() { InitializeComponent(); }
        protected override void LoadData() { UiHelper.BindLookup(lkCategory, _bus.GetChungLoai(), "ChungLoaiID", "TenChungLoai"); UiHelper.BindLookup(lkManufacturer, _bus.GetHangSanXuat(), "HangSanXuatID", "TenHang"); gridMain.DataSource = _bus.GetModel(chkIncludeInactive.Checked); viewMain.BestFitColumns(); }
        protected override void NewItem() { _id = 0; lkCategory.EditValue = lkManufacturer.EditValue = null; txtCode.Text = txtName.Text = txtDescription.Text = txtJson.Text = ""; spnWarranty.EditValue = null; chkActive.Checked = true; }
        protected override void SaveItem() { _id = _bus.Save(new ModelThietBiDTO { ModelID = _id, ChungLoaiID = Convert.ToInt32(lkCategory.EditValue), HangSanXuatID = UiHelper.NullableInt(lkManufacturer.EditValue), MaModel = txtCode.Text, TenModel = txtName.Text, MoTa = txtDescription.Text, BaoHanhMacDinhThang = UiHelper.NullableShort(spnWarranty.EditValue), ThongSoJson = string.IsNullOrWhiteSpace(txtJson.Text) ? null : txtJson.Text, IsActive = chkActive.Checked }); LoadData(); viewMain.FocusedRowHandle = viewMain.LocateByValue("ModelID", _id); UiHelper.ShowInfo("Đã lưu model."); }
        protected override void DeleteItem() { if (_id > 0 && UiHelper.Confirm("Ngừng sử dụng model đang chọn?")) { _bus.DeleteModel(_id); LoadData(); NewItem(); } }
        protected override void OnMainFocusedRowChanged(DataRow r) { _id = Convert.ToInt64(r["ModelID"]); lkCategory.EditValue = r["ChungLoaiID"]; lkManufacturer.EditValue = UiHelper.DbValue(r, "HangSanXuatID"); txtCode.Text = UiHelper.Text(r, "MaModel"); txtName.Text = UiHelper.Text(r, "TenModel"); txtDescription.Text = UiHelper.Text(r, "MoTa"); spnWarranty.EditValue = UiHelper.DbValue(r, "BaoHanhMacDinhThang"); txtJson.Text = UiHelper.Text(r, "ThongSoJson"); chkActive.Checked = UiHelper.Bool(r, "IsActive", true); }
    }
}
