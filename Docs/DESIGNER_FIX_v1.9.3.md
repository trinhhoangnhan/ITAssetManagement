# ITAssetManagement v1.9.3 - Designer compatibility fix

## Ribbon images
- Uses the user-provided `frmITAsset_Management.Designer.cs` as the baseline.
- All Ribbon menu images are assigned in `InitializeComponent()` through `ImageOptions.SvgImage`.
- Every operational Ribbon item now has an explicit `Name` so the WinForms Designer can persist it reliably.

## DXFont error
- Replaced `DevExpress.Drawing.DXFont` with `System.Drawing.Font` in normal WinForms Designer files under `Forms`.
- XtraReport Designer files retain `DXFont`, because report controls use DevExpress drawing types.

## FocusedRowChanged error
- `frmCrudBase.Designer.cs` registers `viewMain.FocusedRowChanged` exactly once.
- Derived catalog Designer files no longer re-register the inherited GridView event.
- `frmCrudBase` dispatches the selected `DataRow` through `OnMainFocusedRowChanged(DataRow row)`; each catalog form overrides this method.

No database changes are required.
