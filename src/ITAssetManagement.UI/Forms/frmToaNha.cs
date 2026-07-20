using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
namespace ITAssetManagement.UI.Forms
{
    public partial class frmToaNha : frmCrudBase
    {
        protected override string CatalogKey => "TOANHA";
        private readonly MasterDataBUS _bus = new MasterDataBUS(); private int _id;
        public frmToaNha() { InitializeComponent(); }
        protected override void LoadData() { gridMain.DataSource = _bus.GetToaNha(chkIncludeInactive.Checked); viewMain.BestFitColumns(); }
        protected override void NewItem() { _id = 0; txtCode.Text = ""; txtName.Text = ""; txtNote.Text = ""; chkActive.Checked = true; txtCode.Focus(); }
        protected override void SaveItem() { _id = _bus.Save(new ToaNhaDTO { ToaNhaID = _id, MaToaNha = txtCode.Text, TenToaNha = txtName.Text, GhiChu = txtNote.Text, IsActive = chkActive.Checked }); LoadData(); viewMain.FocusedRowHandle = viewMain.LocateByValue("ToaNhaID", _id); UiHelper.ShowInfo("Đã lưu tòa nhà."); }
        protected override void DeleteItem() { if (_id <= 0) { return; } if (UiHelper.Confirm("Ngừng sử dụng tòa nhà đang chọn?")) { _bus.DeleteToaNha(_id); LoadData(); NewItem(); } }
        protected override void OnMainFocusedRowChanged(DataRow r) { _id = Convert.ToInt32(r["ToaNhaID"]); txtCode.Text = UiHelper.Text(r, "MaToaNha"); txtName.Text = UiHelper.Text(r, "TenToaNha"); txtNote.Text = UiHelper.Text(r, "GhiChu"); chkActive.Checked = UiHelper.Bool(r, "IsActive", true); }
    }
}
