# Static validation v1.9.3

- Normal WinForms Designer files under `Forms`: no `DevExpress.Drawing.DXFont` remains.
- XtraReport Designer files keep `DXFont` intentionally.
- `frmCrudBase.Designer.cs` owns the single inherited `viewMain.FocusedRowChanged` subscription.
- 12 catalog Designer files do not re-subscribe the inherited event.
- 12 catalog code-behind files override `OnMainFocusedRowChanged(DataRow row)`.
- 26 Ribbon items have Designer SVG assignments.
- All operational Ribbon items have explicit `Name` values.
- No database upgrade is required.
