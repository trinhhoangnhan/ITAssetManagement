using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
namespace ITAssetManagement.UI.Forms
{
    public partial class frmHangSanXuat : frmCrudBase
    {
        protected override string CatalogKey => "HANGSANXUAT"; private readonly MasterDataBUS _bus = new MasterDataBUS(); private int _id; public frmHangSanXuat() { InitializeComponent(); }
        protected override void LoadData() { gridMain.DataSource = _bus.GetHangSanXuat(chkIncludeInactive.Checked); viewMain.BestFitColumns(); }
        protected override void NewItem() { _id = 0; txtCode.Text = txtName.Text = ""; chkActive.Checked = true; txtCode.Focus(); }
        protected override void SaveItem() { _id = _bus.Save(new HangSanXuatDTO { HangSanXuatID = _id, MaHang = txtCode.Text, TenHang = txtName.Text, IsActive = chkActive.Checked }); LoadData(); viewMain.FocusedRowHandle = viewMain.LocateByValue("HangSanXuatID", _id); UiHelper.ShowInfo("Đã lưu hãng sản xuất."); }
        protected override void DeleteItem() { if (_id > 0 && UiHelper.Confirm("Ngừng sử dụng hãng đang chọn?")) { _bus.DeleteHangSanXuat(_id); LoadData(); NewItem(); } }
        protected override void OnMainFocusedRowChanged(DataRow r) { _id = Convert.ToInt32(r["HangSanXuatID"]); txtCode.Text = UiHelper.Text(r, "MaHang"); txtName.Text = UiHelper.Text(r, "TenHang"); chkActive.Checked = UiHelper.Bool(r, "IsActive", true); }
    }
}
