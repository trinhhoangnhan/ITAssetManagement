namespace ITAssetManagement.UI.Forms
{
    partial class frmDonViToaNha
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.GroupControl grpEditor;
        private DevExpress.XtraEditors.LabelControl lblLkUnit;
        private DevExpress.XtraEditors.LookUpEdit lkUnit;
        private DevExpress.XtraEditors.LabelControl lblLkBuilding;
        private DevExpress.XtraEditors.LookUpEdit lkBuilding;
        private DevExpress.XtraEditors.CheckEdit chkPrimary;
        private DevExpress.XtraGrid.Columns.GridColumn colDonViID;
        private DevExpress.XtraGrid.Columns.GridColumn colMaDonVi;
        private DevExpress.XtraGrid.Columns.GridColumn colTenDonVi;
        private DevExpress.XtraGrid.Columns.GridColumn colToaNhaID;
        private DevExpress.XtraGrid.Columns.GridColumn colMaToaNha;
        private DevExpress.XtraGrid.Columns.GridColumn colTenToaNha;
        private DevExpress.XtraGrid.Columns.GridColumn colIsPrimary;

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
            this.lblLkUnit = new DevExpress.XtraEditors.LabelControl();
            this.lkUnit = new DevExpress.XtraEditors.LookUpEdit();
            this.lblLkBuilding = new DevExpress.XtraEditors.LabelControl();
            this.lkBuilding = new DevExpress.XtraEditors.LookUpEdit();
            this.chkPrimary = new DevExpress.XtraEditors.CheckEdit();
            this.colDonViID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMaDonVi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenDonVi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colToaNhaID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMaToaNha = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenToaNha = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsPrimary = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grpEditor)).BeginInit();
            this.grpEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkUnit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkBuilding.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPrimary.Properties)).BeginInit();
            this.SuspendLayout();
            this.grpEditor.AppearanceCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpEditor.AppearanceCaption.Options.UseFont = true;
            this.grpEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpEditor.Location = new System.Drawing.Point(0, 0);
            this.grpEditor.Name = "grpEditor";
            this.grpEditor.Size = new System.Drawing.Size(1160, 150);
            this.grpEditor.TabIndex = 0;
            this.grpEditor.Text = "Thông tin nhập liệu";
            this.lblLkUnit.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLkUnit.Appearance.Options.UseFont = true;
            this.lblLkUnit.Location = new System.Drawing.Point(18, 38);
            this.lblLkUnit.Name = "lblLkUnit";
            this.lblLkUnit.Text = "Khoa / đơn vị";
            this.grpEditor.Controls.Add(this.lblLkUnit);
            this.lkUnit.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lkUnit.Properties.Appearance.Options.UseFont = true;
            this.lkUnit.Location = new System.Drawing.Point(140, 34);
            this.lkUnit.Name = "lkUnit";
            this.lkUnit.Size = new System.Drawing.Size(390, 30);
            this.lkUnit.TabIndex = 0;
            this.lkUnit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkUnit.Properties.NullText = "-- Chọn --";
            this.lkUnit.Properties.ShowHeader = false;
            this.grpEditor.Controls.Add(this.lkUnit);
            this.lblLkBuilding.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLkBuilding.Appearance.Options.UseFont = true;
            this.lblLkBuilding.Location = new System.Drawing.Point(570, 38);
            this.lblLkBuilding.Name = "lblLkBuilding";
            this.lblLkBuilding.Text = "Tòa nhà / tầng";
            this.grpEditor.Controls.Add(this.lblLkBuilding);
            this.lkBuilding.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lkBuilding.Properties.Appearance.Options.UseFont = true;
            this.lkBuilding.Location = new System.Drawing.Point(700, 34);
            this.lkBuilding.Name = "lkBuilding";
            this.lkBuilding.Size = new System.Drawing.Size(420, 30);
            this.lkBuilding.TabIndex = 1;
            this.lkBuilding.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkBuilding.Properties.NullText = "-- Chọn --";
            this.lkBuilding.Properties.ShowHeader = false;
            this.lkBuilding.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpEditor.Controls.Add(this.lkBuilding);
            this.chkPrimary.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkPrimary.Properties.Appearance.Options.UseFont = true;
            this.chkPrimary.Location = new System.Drawing.Point(140, 74);
            this.chkPrimary.Name = "chkPrimary";
            this.chkPrimary.Size = new System.Drawing.Size(390, 28);
            this.chkPrimary.TabIndex = 2;
            this.chkPrimary.Properties.Caption = "Là tòa nhà chính";
            this.grpEditor.Controls.Add(this.chkPrimary);
            this.viewMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.colDonViID, this.colMaDonVi, this.colTenDonVi, this.colToaNhaID, this.colMaToaNha, this.colTenToaNha, this.colIsPrimary});
            this.colDonViID.Caption = "Đơn vị ID";
            this.colDonViID.FieldName = "DonViID";
            this.colDonViID.Name = "colDonViID";
            this.colDonViID.OptionsColumn.AllowEdit = false;
            this.colDonViID.Width = 80;
            this.colMaDonVi.Caption = "Mã đơn vị";
            this.colMaDonVi.FieldName = "MaDonVi";
            this.colMaDonVi.Name = "colMaDonVi";
            this.colMaDonVi.OptionsColumn.AllowEdit = false;
            this.colMaDonVi.Width = 110;
            this.colMaDonVi.Visible = true;
            this.colMaDonVi.VisibleIndex = 0;
            this.colTenDonVi.Caption = "Tên đơn vị";
            this.colTenDonVi.FieldName = "TenDonVi";
            this.colTenDonVi.Name = "colTenDonVi";
            this.colTenDonVi.OptionsColumn.AllowEdit = false;
            this.colTenDonVi.Width = 260;
            this.colTenDonVi.Visible = true;
            this.colTenDonVi.VisibleIndex = 1;
            this.colToaNhaID.Caption = "Tòa nhà ID";
            this.colToaNhaID.FieldName = "ToaNhaID";
            this.colToaNhaID.Name = "colToaNhaID";
            this.colToaNhaID.OptionsColumn.AllowEdit = false;
            this.colToaNhaID.Width = 80;
            this.colMaToaNha.Caption = "Mã tòa nhà";
            this.colMaToaNha.FieldName = "MaToaNha";
            this.colMaToaNha.Name = "colMaToaNha";
            this.colMaToaNha.OptionsColumn.AllowEdit = false;
            this.colMaToaNha.Width = 120;
            this.colMaToaNha.Visible = true;
            this.colMaToaNha.VisibleIndex = 2;
            this.colTenToaNha.Caption = "Tên tòa nhà / tầng";
            this.colTenToaNha.FieldName = "TenToaNha";
            this.colTenToaNha.Name = "colTenToaNha";
            this.colTenToaNha.OptionsColumn.AllowEdit = false;
            this.colTenToaNha.Width = 220;
            this.colTenToaNha.Visible = true;
            this.colTenToaNha.VisibleIndex = 3;
            this.colIsPrimary.Caption = "Chính";
            this.colIsPrimary.FieldName = "IsPrimary";
            this.colIsPrimary.Name = "colIsPrimary";
            this.colIsPrimary.OptionsColumn.AllowEdit = false;
            this.colIsPrimary.Width = 80;
            this.colIsPrimary.Visible = true;
            this.colIsPrimary.VisibleIndex = 4;
            this.viewMain.OptionsView.ColumnAutoWidth = false;
            this.splitMain.SplitterPosition = 158;
            this.editHost.Controls.Add(this.grpEditor);
            this.btnDelete.Text = "Xóa liên kết";
            this.chkIncludeInactive.Visible = false;
            this.Text = "Liên kết đơn vị - tòa nhà";
            ((System.ComponentModel.ISupportInitialize)(this.chkPrimary.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkBuilding.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkUnit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpEditor)).EndInit();
            this.grpEditor.ResumeLayout(false);
            this.grpEditor.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion
    }
}
