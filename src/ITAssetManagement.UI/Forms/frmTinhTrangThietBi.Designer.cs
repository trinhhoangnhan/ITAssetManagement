namespace ITAssetManagement.UI.Forms
{
    partial class frmTinhTrangThietBi
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.GroupControl grpEditor;
        private DevExpress.XtraEditors.LabelControl lblTxtCode;
        private DevExpress.XtraEditors.TextEdit txtCode;
        private DevExpress.XtraEditors.LabelControl lblTxtName;
        private DevExpress.XtraEditors.TextEdit txtName;
        private DevExpress.XtraEditors.LabelControl lblSpnOrder;
        private DevExpress.XtraEditors.SpinEdit spnOrder;
        private DevExpress.XtraEditors.CheckEdit chkActive;
        private DevExpress.XtraGrid.Columns.GridColumn colTinhTrangID;
        private DevExpress.XtraGrid.Columns.GridColumn colMaTinhTrang;
        private DevExpress.XtraGrid.Columns.GridColumn colTenTinhTrang;
        private DevExpress.XtraGrid.Columns.GridColumn colThuTu;
        private DevExpress.XtraGrid.Columns.GridColumn colIsActive;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpEditor = new DevExpress.XtraEditors.GroupControl();
            this.lblTxtCode = new DevExpress.XtraEditors.LabelControl();
            this.txtCode = new DevExpress.XtraEditors.TextEdit();
            this.lblTxtName = new DevExpress.XtraEditors.LabelControl();
            this.txtName = new DevExpress.XtraEditors.TextEdit();
            this.lblSpnOrder = new DevExpress.XtraEditors.LabelControl();
            this.spnOrder = new DevExpress.XtraEditors.SpinEdit();
            this.chkActive = new DevExpress.XtraEditors.CheckEdit();
            this.colTinhTrangID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMaTinhTrang = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenTinhTrang = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colThuTu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsActive = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grpEditor)).BeginInit();
            this.grpEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnOrder.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkActive.Properties)).BeginInit();
            this.SuspendLayout();
            this.grpEditor.AppearanceCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpEditor.AppearanceCaption.Options.UseFont = true;
            this.grpEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpEditor.Location = new System.Drawing.Point(0, 0);
            this.grpEditor.Name = "grpEditor";
            this.grpEditor.Size = new System.Drawing.Size(1160, 150);
            this.grpEditor.TabIndex = 0;
            this.grpEditor.Text = "Thông tin nhập liệu";
            this.lblTxtCode.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTxtCode.Appearance.Options.UseFont = true;
            this.lblTxtCode.Location = new System.Drawing.Point(18, 38);
            this.lblTxtCode.Name = "lblTxtCode";
            this.lblTxtCode.Text = "Mã tình trạng";
            this.grpEditor.Controls.Add(this.lblTxtCode);
            this.txtCode.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCode.Properties.Appearance.Options.UseFont = true;
            this.txtCode.Location = new System.Drawing.Point(140, 34);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(390, 30);
            this.txtCode.TabIndex = 0;
            this.grpEditor.Controls.Add(this.txtCode);
            this.lblTxtName.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTxtName.Appearance.Options.UseFont = true;
            this.lblTxtName.Location = new System.Drawing.Point(570, 38);
            this.lblTxtName.Name = "lblTxtName";
            this.lblTxtName.Text = "Tên tình trạng";
            this.grpEditor.Controls.Add(this.lblTxtName);
            this.txtName.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.Properties.Appearance.Options.UseFont = true;
            this.txtName.Location = new System.Drawing.Point(700, 34);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(420, 30);
            this.txtName.TabIndex = 1;
            this.txtName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpEditor.Controls.Add(this.txtName);
            this.lblSpnOrder.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSpnOrder.Appearance.Options.UseFont = true;
            this.lblSpnOrder.Location = new System.Drawing.Point(18, 78);
            this.lblSpnOrder.Name = "lblSpnOrder";
            this.lblSpnOrder.Text = "Thứ tự";
            this.grpEditor.Controls.Add(this.lblSpnOrder);
            this.spnOrder.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.spnOrder.Properties.Appearance.Options.UseFont = true;
            this.spnOrder.Location = new System.Drawing.Point(140, 74);
            this.spnOrder.Name = "spnOrder";
            this.spnOrder.Size = new System.Drawing.Size(390, 30);
            this.spnOrder.TabIndex = 2;
            this.spnOrder.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnOrder.Properties.IsFloatValue = false;
            this.spnOrder.Properties.Mask.EditMask = "N00";
            this.grpEditor.Controls.Add(this.spnOrder);
            this.chkActive.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkActive.Properties.Appearance.Options.UseFont = true;
            this.chkActive.Location = new System.Drawing.Point(700, 74);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(420, 28);
            this.chkActive.TabIndex = 3;
            this.chkActive.Properties.Caption = "Đang sử dụng";
            this.chkActive.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpEditor.Controls.Add(this.chkActive);
            this.viewMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.colTinhTrangID, this.colMaTinhTrang, this.colTenTinhTrang, this.colThuTu, this.colIsActive});
            this.colTinhTrangID.Caption = "ID";
            this.colTinhTrangID.FieldName = "TinhTrangID";
            this.colTinhTrangID.Name = "colTinhTrangID";
            this.colTinhTrangID.OptionsColumn.AllowEdit = false;
            this.colTinhTrangID.Width = 70;
            this.colMaTinhTrang.Caption = "Mã tình trạng";
            this.colMaTinhTrang.FieldName = "MaTinhTrang";
            this.colMaTinhTrang.Name = "colMaTinhTrang";
            this.colMaTinhTrang.OptionsColumn.AllowEdit = false;
            this.colMaTinhTrang.Width = 140;
            this.colMaTinhTrang.Visible = true;
            this.colMaTinhTrang.VisibleIndex = 0;
            this.colTenTinhTrang.Caption = "Tên tình trạng";
            this.colTenTinhTrang.FieldName = "TenTinhTrang";
            this.colTenTinhTrang.Name = "colTenTinhTrang";
            this.colTenTinhTrang.OptionsColumn.AllowEdit = false;
            this.colTenTinhTrang.Width = 260;
            this.colTenTinhTrang.Visible = true;
            this.colTenTinhTrang.VisibleIndex = 1;
            this.colThuTu.Caption = "Thứ tự";
            this.colThuTu.FieldName = "ThuTu";
            this.colThuTu.Name = "colThuTu";
            this.colThuTu.OptionsColumn.AllowEdit = false;
            this.colThuTu.Width = 70;
            this.colThuTu.Visible = true;
            this.colThuTu.VisibleIndex = 2;
            this.colIsActive.Caption = "Đang dùng";
            this.colIsActive.FieldName = "IsActive";
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.OptionsColumn.AllowEdit = false;
            this.colIsActive.Width = 90;
            this.colIsActive.Visible = true;
            this.colIsActive.VisibleIndex = 3;
            this.viewMain.OptionsView.ColumnAutoWidth = false;
            this.splitMain.SplitterPosition = 158;
            this.editHost.Controls.Add(this.grpEditor);
            this.Text = "Danh mục tình trạng thiết bị";
            ((System.ComponentModel.ISupportInitialize)(this.chkActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnOrder.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpEditor)).EndInit();
            this.grpEditor.ResumeLayout(false);
            this.grpEditor.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion
    }
}
