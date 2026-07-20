namespace ITAssetManagement.UI.Forms
{
    partial class frmToaNha
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.GroupControl grpEditor;
        private DevExpress.XtraEditors.LabelControl lblTxtCode;
        private DevExpress.XtraEditors.TextEdit txtCode;
        private DevExpress.XtraEditors.LabelControl lblTxtName;
        private DevExpress.XtraEditors.TextEdit txtName;
        private DevExpress.XtraEditors.LabelControl lblTxtNote;
        private DevExpress.XtraEditors.MemoEdit txtNote;
        private DevExpress.XtraEditors.CheckEdit chkActive;
        private DevExpress.XtraGrid.Columns.GridColumn colToaNhaID;
        private DevExpress.XtraGrid.Columns.GridColumn colMaToaNha;
        private DevExpress.XtraGrid.Columns.GridColumn colTenToaNha;
        private DevExpress.XtraGrid.Columns.GridColumn colGhiChu;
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
            this.lblTxtNote = new DevExpress.XtraEditors.LabelControl();
            this.txtNote = new DevExpress.XtraEditors.MemoEdit();
            this.chkActive = new DevExpress.XtraEditors.CheckEdit();
            this.colToaNhaID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMaToaNha = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenToaNha = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGhiChu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsActive = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grpEditor)).BeginInit();
            this.grpEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNote.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkActive.Properties)).BeginInit();
            this.SuspendLayout();
            this.grpEditor.AppearanceCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpEditor.AppearanceCaption.Options.UseFont = true;
            this.grpEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpEditor.Location = new System.Drawing.Point(0, 0);
            this.grpEditor.Name = "grpEditor";
            this.grpEditor.Size = new System.Drawing.Size(1160, 210);
            this.grpEditor.TabIndex = 0;
            this.grpEditor.Text = "Thông tin nhập liệu";
            this.lblTxtCode.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTxtCode.Appearance.Options.UseFont = true;
            this.lblTxtCode.Location = new System.Drawing.Point(18, 38);
            this.lblTxtCode.Name = "lblTxtCode";
            this.lblTxtCode.Text = "Mã tòa nhà";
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
            this.lblTxtName.Text = "Tên tòa nhà / tầng";
            this.grpEditor.Controls.Add(this.lblTxtName);
            this.txtName.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.Properties.Appearance.Options.UseFont = true;
            this.txtName.Location = new System.Drawing.Point(700, 34);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(420, 30);
            this.txtName.TabIndex = 1;
            this.txtName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpEditor.Controls.Add(this.txtName);
            this.lblTxtNote.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTxtNote.Appearance.Options.UseFont = true;
            this.lblTxtNote.Location = new System.Drawing.Point(18, 78);
            this.lblTxtNote.Name = "lblTxtNote";
            this.lblTxtNote.Text = "Ghi chú";
            this.grpEditor.Controls.Add(this.lblTxtNote);
            this.txtNote.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNote.Properties.Appearance.Options.UseFont = true;
            this.txtNote.Location = new System.Drawing.Point(130, 74);
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(990, 78);
            this.txtNote.TabIndex = 2;
            this.txtNote.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpEditor.Controls.Add(this.txtNote);
            this.chkActive.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkActive.Properties.Appearance.Options.UseFont = true;
            this.chkActive.Location = new System.Drawing.Point(140, 154);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(390, 28);
            this.chkActive.TabIndex = 3;
            this.chkActive.Properties.Caption = "Đang sử dụng";
            this.grpEditor.Controls.Add(this.chkActive);
            this.viewMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.colToaNhaID, this.colMaToaNha, this.colTenToaNha, this.colGhiChu, this.colIsActive});
            this.colToaNhaID.Caption = "ID";
            this.colToaNhaID.FieldName = "ToaNhaID";
            this.colToaNhaID.Name = "colToaNhaID";
            this.colToaNhaID.OptionsColumn.AllowEdit = false;
            this.colToaNhaID.Width = 70;
            this.colMaToaNha.Caption = "Mã tòa nhà";
            this.colMaToaNha.FieldName = "MaToaNha";
            this.colMaToaNha.Name = "colMaToaNha";
            this.colMaToaNha.OptionsColumn.AllowEdit = false;
            this.colMaToaNha.Width = 130;
            this.colMaToaNha.Visible = true;
            this.colMaToaNha.VisibleIndex = 0;
            this.colTenToaNha.Caption = "Tên tòa nhà / tầng";
            this.colTenToaNha.FieldName = "TenToaNha";
            this.colTenToaNha.Name = "colTenToaNha";
            this.colTenToaNha.OptionsColumn.AllowEdit = false;
            this.colTenToaNha.Width = 280;
            this.colTenToaNha.Visible = true;
            this.colTenToaNha.VisibleIndex = 1;
            this.colGhiChu.Caption = "Ghi chú";
            this.colGhiChu.FieldName = "GhiChu";
            this.colGhiChu.Name = "colGhiChu";
            this.colGhiChu.OptionsColumn.AllowEdit = false;
            this.colGhiChu.Width = 360;
            this.colGhiChu.Visible = true;
            this.colGhiChu.VisibleIndex = 2;
            this.colIsActive.Caption = "Đang dùng";
            this.colIsActive.FieldName = "IsActive";
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.OptionsColumn.AllowEdit = false;
            this.colIsActive.Width = 90;
            this.colIsActive.Visible = true;
            this.colIsActive.VisibleIndex = 3;
            this.viewMain.OptionsView.ColumnAutoWidth = false;
            this.splitMain.SplitterPosition = 218;
            this.editHost.Controls.Add(this.grpEditor);
            this.Text = "Danh mục tòa nhà / tầng";
            ((System.ComponentModel.ISupportInitialize)(this.chkActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNote.Properties)).EndInit();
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
