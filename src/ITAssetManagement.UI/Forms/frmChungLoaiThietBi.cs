using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
namespace ITAssetManagement.UI.Forms
{
    public partial class frmChungLoaiThietBi : frmCrudBase
    {
        protected override string CatalogKey => "CHUNGLOAI"; private readonly MasterDataBUS _bus = new MasterDataBUS(); private int _id; public frmChungLoaiThietBi() { InitializeComponent(); }
        protected override void LoadData() { gridMain.DataSource = _bus.GetChungLoai(chkIncludeInactive.Checked); viewMain.BestFitColumns(); }
        protected override void NewItem() { _id = 0; txtCode.Text = txtName.Text = txtPrefix.Text = ""; chkComputer.Checked = chkDisplay.Checked = chkNetwork.Checked = false; chkActive.Checked = true; spnOrder.Value = 0; txtCode.Focus(); }
        protected override void SaveItem() { _id = _bus.Save(new ChungLoaiThietBiDTO { ChungLoaiID = _id, MaChungLoai = txtCode.Text, TenChungLoai = txtName.Text, TienToMaTaiSan = txtPrefix.Text, LaMayTinh = chkComputer.Checked, LaThietBiHienThi = chkDisplay.Checked, CoKetNoiMang = chkNetwork.Checked, IsActive = chkActive.Checked, ThuTu = Convert.ToInt32(spnOrder.Value) }); LoadData(); viewMain.FocusedRowHandle = viewMain.LocateByValue("ChungLoaiID", _id); UiHelper.ShowInfo("Đã lưu chủng loại."); }
        protected override void DeleteItem() { if (_id > 0 && UiHelper.Confirm("Ngừng sử dụng chủng loại đang chọn?")) { _bus.DeleteChungLoai(_id); LoadData(); NewItem(); } }
        protected override void OnMainFocusedRowChanged(DataRow r) { _id = Convert.ToInt32(r["ChungLoaiID"]); txtCode.Text = UiHelper.Text(r, "MaChungLoai"); txtName.Text = UiHelper.Text(r, "TenChungLoai"); txtPrefix.Text = UiHelper.Text(r, "TienToMaTaiSan"); chkComputer.Checked = UiHelper.Bool(r, "LaMayTinh"); chkDisplay.Checked = UiHelper.Bool(r, "LaThietBiHienThi"); chkNetwork.Checked = UiHelper.Bool(r, "CoKetNoiMang"); chkActive.Checked = UiHelper.Bool(r, "IsActive", true); spnOrder.Value = Convert.ToDecimal(r["ThuTu"]); }
    }
}
