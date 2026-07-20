using System;
using System.Data;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;
namespace ITAssetManagement.UI.Forms
{
    public partial class frmDonViToaNha : frmCrudBase
    {
        protected override string CatalogKey => "DONVI_TOANHA"; private readonly ExtraMasterBUS _bus = new ExtraMasterBUS(); private readonly MasterDataBUS _master = new MasterDataBUS(); private int _unitId, _buildingId; public frmDonViToaNha() { InitializeComponent(); }
        protected override void LoadData() { UiHelper.BindLookup(lkUnit, _master.GetDonVi(), "DonViID", "TenDonVi"); UiHelper.BindLookup(lkBuilding, _master.GetToaNha(), "ToaNhaID", "TenToaNha"); gridMain.DataSource = _bus.GetDonViToaNha(); viewMain.BestFitColumns(); }
        protected override void NewItem() { _unitId = _buildingId = 0; lkUnit.EditValue = lkBuilding.EditValue = null; chkPrimary.Checked = false; }
        protected override void SaveItem() { _unitId = Convert.ToInt32(lkUnit.EditValue); _buildingId = Convert.ToInt32(lkBuilding.EditValue); _bus.Save(new DonViToaNhaDTO { DonViID = _unitId, ToaNhaID = _buildingId, IsPrimary = chkPrimary.Checked }); LoadData(); UiHelper.ShowInfo("Đã lưu liên kết đơn vị - tòa nhà."); }
        protected override void DeleteItem() { if (_unitId > 0 && _buildingId > 0 && UiHelper.Confirm("Xóa liên kết đang chọn?")) { _bus.DeleteDonViToaNha(_unitId, _buildingId); LoadData(); NewItem(); } }
        protected override void OnMainFocusedRowChanged(DataRow r) { _unitId = Convert.ToInt32(r["DonViID"]); _buildingId = Convert.ToInt32(r["ToaNhaID"]); lkUnit.EditValue = _unitId; lkBuilding.EditValue = _buildingId; chkPrimary.Checked = UiHelper.Bool(r, "IsPrimary"); }
    }
}
