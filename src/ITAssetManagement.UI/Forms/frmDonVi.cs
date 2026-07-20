using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
namespace ITAssetManagement.UI.Forms
{
    public partial class frmDonVi : frmCrudBase
    {
        protected override string CatalogKey => "DONVI"; private readonly MasterDataBUS _bus = new MasterDataBUS(); private int _id; public frmDonVi() { InitializeComponent(); }
        protected override void LoadData() { gridMain.DataSource = _bus.GetDonVi(chkIncludeInactive.Checked); viewMain.BestFitColumns(); }
        protected override void NewItem() { _id = 0; txtCode.Text = txtName.Text = txtShort.Text = txtBhytCode.Text = txtBhytName.Text = txtDescription.Text = ""; chkActive.Checked = true; txtCode.Focus(); }
        protected override void SaveItem() { _id = _bus.Save(new DonViDTO { DonViID = _id, MaDonVi = txtCode.Text, TenDonVi = txtName.Text, TenVietTat = txtShort.Text, MaBHYT = txtBhytCode.Text, TenBHYT = txtBhytName.Text, MoTa = txtDescription.Text, IsActive = chkActive.Checked }); LoadData(); viewMain.FocusedRowHandle = viewMain.LocateByValue("DonViID", _id); UiHelper.ShowInfo("Đã lưu đơn vị."); }
        protected override void DeleteItem() { if (_id > 0 && UiHelper.Confirm("Ngừng sử dụng đơn vị đang chọn?")) { _bus.DeleteDonVi(_id); LoadData(); NewItem(); } }
        protected override void OnMainFocusedRowChanged(DataRow r) { _id = Convert.ToInt32(r["DonViID"]); txtCode.Text = UiHelper.Text(r, "MaDonVi"); txtName.Text = UiHelper.Text(r, "TenDonVi"); txtShort.Text = UiHelper.Text(r, "TenVietTat"); txtBhytCode.Text = UiHelper.Text(r, "MaBHYT"); txtBhytName.Text = UiHelper.Text(r, "TenBHYT"); txtDescription.Text = UiHelper.Text(r, "MoTa"); chkActive.Checked = UiHelper.Bool(r, "IsActive", true); }
    }
}
