using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
namespace ITAssetManagement.UI.Forms
{
    public partial class frmTrangThaiThietBi : frmCrudBase
    {
        protected override string CatalogKey => "TRANGTHAI"; private readonly ExtraMasterBUS _bus = new ExtraMasterBUS(); private short _id; public frmTrangThaiThietBi() { InitializeComponent(); }
        protected override void LoadData() { gridMain.DataSource = _bus.GetTrangThai(chkIncludeInactive.Checked); viewMain.BestFitColumns(); }
        protected override void NewItem() { _id = 0; txtCode.Text = txtName.Text = ""; chkTerminal.Checked = false; chkActive.Checked = true; spnOrder.Value = 0; }
        protected override void SaveItem() { _id = _bus.Save(new TrangThaiThietBiDTO { TrangThaiID = _id, MaTrangThai = txtCode.Text, TenTrangThai = txtName.Text, IsTerminal = chkTerminal.Checked, ThuTu = Convert.ToInt32(spnOrder.Value), IsActive = chkActive.Checked }); LoadData(); viewMain.FocusedRowHandle = viewMain.LocateByValue("TrangThaiID", _id); UiHelper.ShowInfo("Đã lưu trạng thái."); }
        protected override void DeleteItem() { if (_id > 0 && UiHelper.Confirm("Ngừng sử dụng trạng thái này?")) { _bus.DeleteTrangThai(_id); LoadData(); NewItem(); } }
        protected override void OnMainFocusedRowChanged(DataRow r) { _id = Convert.ToInt16(r["TrangThaiID"]); txtCode.Text = UiHelper.Text(r, "MaTrangThai"); txtName.Text = UiHelper.Text(r, "TenTrangThai"); chkTerminal.Checked = UiHelper.Bool(r, "IsTerminal"); spnOrder.Value = Convert.ToDecimal(r["ThuTu"]); chkActive.Checked = UiHelper.Bool(r, "IsActive", true); }
    }
}
