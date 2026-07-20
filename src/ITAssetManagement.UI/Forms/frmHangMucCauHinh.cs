
using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
namespace ITAssetManagement.UI.Forms
{
    public partial class frmHangMucCauHinh : frmCrudBase
    {
        protected override string CatalogKey => "HANGMUC"; private readonly ExtraMasterBUS _bus = new ExtraMasterBUS(); private readonly MasterDataBUS _master = new MasterDataBUS(); private int _id; public frmHangMucCauHinh() { InitializeComponent(); }
        protected override void LoadData() { UiHelper.BindLookup(lkCategory, _master.GetChungLoai(), "ChungLoaiID", "TenChungLoai"); gridMain.DataSource = _bus.GetHangMuc(chkIncludeInactive.Checked); viewMain.BestFitColumns(); }
        protected override void NewItem() { _id = 0; txtCode.Text = txtName.Text = ""; cboType.SelectedIndex = 0; lkCategory.EditValue = null; spnOrder.Value = 0; chkActive.Checked = true; }
        protected override void SaveItem() { _id = _bus.Save(new HangMucCauHinhDTO { HangMucID = _id, MaHangMuc = txtCode.Text, TenHangMuc = txtName.Text, LoaiHangMuc = cboType.Text, ChungLoaiID = UiHelper.NullableInt(lkCategory.EditValue), ThuTu = Convert.ToInt32(spnOrder.Value), IsActive = chkActive.Checked }); LoadData(); viewMain.FocusedRowHandle = viewMain.LocateByValue("HangMucID", _id); UiHelper.ShowInfo("Đã lưu hạng mục."); }
        protected override void DeleteItem() { if (_id > 0 && UiHelper.Confirm("Ngừng sử dụng hạng mục này?")) { _bus.DeleteHangMuc(_id); LoadData(); NewItem(); } }
        protected override void OnMainFocusedRowChanged(DataRow r) { _id = Convert.ToInt32(r["HangMucID"]); txtCode.Text = UiHelper.Text(r, "MaHangMuc"); txtName.Text = UiHelper.Text(r, "TenHangMuc"); cboType.Text = UiHelper.Text(r, "LoaiHangMuc"); lkCategory.EditValue = UiHelper.DbValue(r, "ChungLoaiID"); spnOrder.Value = Convert.ToDecimal(r["ThuTu"]); chkActive.Checked = UiHelper.Bool(r, "IsActive", true); }
    }
}
