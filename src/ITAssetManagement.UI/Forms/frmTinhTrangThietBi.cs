using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
namespace ITAssetManagement.UI.Forms
{
    public partial class frmTinhTrangThietBi : frmCrudBase
    {
        protected override string CatalogKey => "TINHTRANG"; private readonly ExtraMasterBUS _bus = new ExtraMasterBUS(); private short _id; public frmTinhTrangThietBi() { InitializeComponent(); }
        protected override void LoadData() { gridMain.DataSource = _bus.GetTinhTrang(chkIncludeInactive.Checked); viewMain.BestFitColumns(); }
        protected override void NewItem() { _id = 0; txtCode.Text = txtName.Text = ""; chkActive.Checked = true; spnOrder.Value = 0; }
        protected override void SaveItem() { _id = _bus.Save(new TinhTrangThietBiDTO { TinhTrangID = _id, MaTinhTrang = txtCode.Text, TenTinhTrang = txtName.Text, ThuTu = Convert.ToInt32(spnOrder.Value), IsActive = chkActive.Checked }); LoadData(); viewMain.FocusedRowHandle = viewMain.LocateByValue("TinhTrangID", _id); UiHelper.ShowInfo("Đã lưu tình trạng."); }
        protected override void DeleteItem() { if (_id > 0 && UiHelper.Confirm("Ngừng sử dụng tình trạng này?")) { _bus.DeleteTinhTrang(_id); LoadData(); NewItem(); } }
        protected override void OnMainFocusedRowChanged(DataRow r) { _id = Convert.ToInt16(r["TinhTrangID"]); txtCode.Text = UiHelper.Text(r, "MaTinhTrang"); txtName.Text = UiHelper.Text(r, "TenTinhTrang"); spnOrder.Value = Convert.ToDecimal(r["ThuTu"]); chkActive.Checked = UiHelper.Bool(r, "IsActive", true); }
    }
}
