using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
namespace ITAssetManagement.UI.Forms
{
    public partial class frmNhanVien : frmCrudBase
    {
        protected override string CatalogKey => "NHANVIEN"; private readonly MasterDataBUS _bus = new MasterDataBUS(); private long _id; public frmNhanVien() { InitializeComponent(); }
        protected override void LoadData() { gridMain.DataSource = _bus.GetNhanVien(chkIncludeInactive.Checked); viewMain.BestFitColumns(); }
        protected override void NewItem() { _id = 0; txtCode.Text = txtName.Text = txtEmail.Text = txtPhone.Text = txtJobCode.Text = txtTitle.Text = ""; dtBirth.EditValue = null; cboGender.SelectedIndex = 0; chkActive.Checked = true; txtCode.Focus(); }
        protected override void SaveItem() { byte? gender = cboGender.SelectedIndex <= 0 ? (byte?)null : (byte)cboGender.SelectedIndex; _id = _bus.Save(new NhanVienDTO { NhanVienID = _id, MaNhanVien = txtCode.Text, HoTen = txtName.Text, NgaySinh = UiHelper.NullableDate(dtBirth.EditValue), GioiTinh = gender, Email = txtEmail.Text, SoDienThoai = txtPhone.Text, MaChucVu = txtJobCode.Text, ChucDanh = txtTitle.Text, IsActive = chkActive.Checked }); LoadData(); viewMain.FocusedRowHandle = viewMain.LocateByValue("NhanVienID", _id); UiHelper.ShowInfo("Đã lưu nhân viên."); }
        protected override void DeleteItem() { if (_id > 0 && UiHelper.Confirm("Ngừng sử dụng nhân viên đang chọn?")) { _bus.DeleteNhanVien(_id); LoadData(); NewItem(); } }
        protected override void OnMainFocusedRowChanged(DataRow r) { _id = Convert.ToInt64(r["NhanVienID"]); txtCode.Text = UiHelper.Text(r, "MaNhanVien"); txtName.Text = UiHelper.Text(r, "HoTen"); dtBirth.EditValue = UiHelper.DbValue(r, "NgaySinh"); cboGender.SelectedIndex = r["GioiTinh"] == DBNull.Value ? 0 : Convert.ToInt32(r["GioiTinh"]); txtEmail.Text = UiHelper.Text(r, "Email"); txtPhone.Text = UiHelper.Text(r, "SoDienThoai"); txtJobCode.Text = UiHelper.Text(r, "MaChucVu"); txtTitle.Text = UiHelper.Text(r, "ChucDanh"); chkActive.Checked = UiHelper.Bool(r, "IsActive", true); }
    }
}
