namespace ITAssetManagement.UI.Forms
{
    partial class frmHangSanXuat
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.GroupControl grpEditor;
        private DevExpress.XtraEditors.LabelControl lblTxtCode;
        private DevExpress.XtraEditors.TextEdit txtCode;
        private DevExpress.XtraEditors.LabelControl lblTxtName;
        private DevExpress.XtraEditors.TextEdit txtName;
        private DevExpress.XtraEditors.CheckEdit chkActive;
        private DevExpress.XtraGrid.Columns.GridColumn colHangSanXuatID;
        private DevExpress.XtraGrid.Columns.GridColumn colMaHang;
        private DevExpress.XtraGrid.Columns.GridColumn colTenHang;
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
            this.chkActive = new DevExpress.XtraEditors.CheckEdit();
            this.colHangSanXuatID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMaHang = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenHang = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsActive = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grpEditor)).BeginInit();
            this.grpEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).BeginInit();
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
            this.lblTxtCode.Text = "Mã hãng";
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
            this.lblTxtName.Text = "Tên hãng";
            this.grpEditor.Controls.Add(this.lblTxtName);
            this.txtName.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.Properties.Appearance.Options.UseFont = true;
            this.txtName.Location = new System.Drawing.Point(700, 34);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(420, 30);
            this.txtName.TabIndex = 1;
            this.txtName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpEditor.Controls.Add(this.txtName);
            this.chkActive.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkActive.Properties.Appearance.Options.UseFont = true;
            this.chkActive.Location = new System.Drawing.Point(140, 74);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(390, 28);
            this.chkActive.TabIndex = 2;
            this.chkActive.Properties.Caption = "Đang sử dụng";
            this.grpEditor.Controls.Add(this.chkActive);
            this.viewMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.colHangSanXuatID, this.colMaHang, this.colTenHang, this.colIsActive});
            this.colHangSanXuatID.Caption = "ID";
            this.colHangSanXuatID.FieldName = "HangSanXuatID";
            this.colHangSanXuatID.Name = "colHangSanXuatID";
            this.colHangSanXuatID.OptionsColumn.AllowEdit = false;
            this.colHangSanXuatID.Width = 70;
            this.colMaHang.Caption = "Mã hãng";
            this.colMaHang.FieldName = "MaHang";
            this.colMaHang.Name = "colMaHang";
            this.colMaHang.OptionsColumn.AllowEdit = false;
            this.colMaHang.Width = 140;
            this.colMaHang.Visible = true;
            this.colMaHang.VisibleIndex = 0;
            this.colTenHang.Caption = "Tên hãng sản xuất";
            this.colTenHang.FieldName = "TenHang";
            this.colTenHang.Name = "colTenHang";
            this.colTenHang.OptionsColumn.AllowEdit = false;
            this.colTenHang.Width = 300;
            this.colTenHang.Visible = true;
            this.colTenHang.VisibleIndex = 1;
            this.colIsActive.Caption = "Đang dùng";
            this.colIsActive.FieldName = "IsActive";
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.OptionsColumn.AllowEdit = false;
            this.colIsActive.Width = 90;
            this.colIsActive.Visible = true;
            this.colIsActive.VisibleIndex = 2;
            this.viewMain.OptionsView.ColumnAutoWidth = false;
            this.splitMain.SplitterPosition = 158;
            this.editHost.Controls.Add(this.grpEditor);
            this.Text = "Danh mục hãng sản xuất";
            ((System.ComponentModel.ISupportInitialize)(this.chkActive.Properties)).EndInit();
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
