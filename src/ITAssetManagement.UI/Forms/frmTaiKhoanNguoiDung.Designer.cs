namespace ITAssetManagement.UI.Forms
{
    partial class frmTaiKhoanNguoiDung
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.chkActive = new DevExpress.XtraEditors.CheckEdit();
            this.lbl8 = new DevExpress.XtraEditors.LabelControl();
            this.txtNote = new DevExpress.XtraEditors.MemoEdit();
            this.lbl7 = new DevExpress.XtraEditors.LabelControl();
            this.txtEmail = new DevExpress.XtraEditors.TextEdit();
            this.lbl6 = new DevExpress.XtraEditors.LabelControl();
            this.txtDomain = new DevExpress.XtraEditors.TextEdit();
            this.lbl5 = new DevExpress.XtraEditors.LabelControl();
            this.txtDisplay = new DevExpress.XtraEditors.TextEdit();
            this.lbl4 = new DevExpress.XtraEditors.LabelControl();
            this.txtLogin = new DevExpress.XtraEditors.TextEdit();
            this.lbl3 = new DevExpress.XtraEditors.LabelControl();
            this.cboType = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lbl2 = new DevExpress.XtraEditors.LabelControl();
            this.lkEmployee = new DevExpress.XtraEditors.LookUpEdit();
            this.lbl1 = new DevExpress.XtraEditors.LabelControl();
            this.tableEditor = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.pnlToolbar)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkIncludeInactive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel2)).BeginInit();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.editHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNote.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmail.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDomain.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDisplay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLogin.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkEmployee.Properties)).BeginInit();
            this.tableEditor.SuspendLayout();
            this.SuspendLayout();
            // 
            // chkIncludeInactive
            // 
            // 
            // splitMain
            // 
            this.splitMain.Horizontal = true;
            this.splitMain.SplitterPosition = 598;
            // 
            // editHost
            // 
            this.editHost.Controls.Add(this.tableEditor);
            this.editHost.Size = new System.Drawing.Size(574, 613);
            // 
            // chkActive
            // 
            this.chkActive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkActive.Location = new System.Drawing.Point(175, 259);
            this.chkActive.Name = "chkActive";
            this.chkActive.Properties.Caption = "Đang sử dụng";
            this.chkActive.Size = new System.Drawing.Size(384, 24);
            this.chkActive.TabIndex = 7;
            // 
            // lbl8
            // 
            this.lbl8.Location = new System.Drawing.Point(15, 259);
            this.lbl8.Name = "lbl8";
            this.lbl8.Size = new System.Drawing.Size(0, 16);
            this.lbl8.TabIndex = 7;
            // 
            // txtNote
            // 
            this.txtNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNote.Location = new System.Drawing.Point(175, 183);
            this.txtNote.MinimumSize = new System.Drawing.Size(0, 70);
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(384, 70);
            this.txtNote.TabIndex = 6;
            // 
            // lbl7
            // 
            this.lbl7.Location = new System.Drawing.Point(15, 183);
            this.lbl7.Name = "lbl7";
            this.lbl7.Size = new System.Drawing.Size(42, 16);
            this.lbl7.TabIndex = 6;
            this.lbl7.Text = "Ghi chú";
            // 
            // txtEmail
            // 
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.Location = new System.Drawing.Point(175, 155);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(384, 22);
            this.txtEmail.TabIndex = 5;
            // 
            // lbl6
            // 
            this.lbl6.Location = new System.Drawing.Point(15, 155);
            this.lbl6.Name = "lbl6";
            this.lbl6.Size = new System.Drawing.Size(31, 16);
            this.lbl6.TabIndex = 5;
            this.lbl6.Text = "Email";
            // 
            // txtDomain
            // 
            this.txtDomain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDomain.Location = new System.Drawing.Point(175, 127);
            this.txtDomain.Name = "txtDomain";
            this.txtDomain.Size = new System.Drawing.Size(384, 22);
            this.txtDomain.TabIndex = 4;
            // 
            // lbl5
            // 
            this.lbl5.Location = new System.Drawing.Point(15, 127);
            this.lbl5.Name = "lbl5";
            this.lbl5.Size = new System.Drawing.Size(43, 16);
            this.lbl5.TabIndex = 4;
            this.lbl5.Text = "Domain";
            // 
            // txtDisplay
            // 
            this.txtDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDisplay.Location = new System.Drawing.Point(175, 99);
            this.txtDisplay.Name = "txtDisplay";
            this.txtDisplay.Size = new System.Drawing.Size(384, 22);
            this.txtDisplay.TabIndex = 3;
            // 
            // lbl4
            // 
            this.lbl4.Location = new System.Drawing.Point(15, 99);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(68, 16);
            this.lbl4.TabIndex = 3;
            this.lbl4.Text = "Tên hiển thị";
            // 
            // txtLogin
            // 
            this.txtLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogin.Location = new System.Drawing.Point(175, 71);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(384, 22);
            this.txtLogin.TabIndex = 2;
            // 
            // lbl3
            // 
            this.lbl3.Location = new System.Drawing.Point(15, 71);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(86, 16);
            this.lbl3.TabIndex = 2;
            this.lbl3.Text = "Tên đăng nhập";
            // 
            // cboType
            // 
            this.cboType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboType.Location = new System.Drawing.Point(175, 43);
            this.cboType.Name = "cboType";
            this.cboType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboType.Size = new System.Drawing.Size(384, 22);
            this.cboType.TabIndex = 1;
            // 
            // lbl2
            // 
            this.lbl2.Location = new System.Drawing.Point(15, 43);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(79, 16);
            this.lbl2.TabIndex = 1;
            this.lbl2.Text = "Loại tài khoản";
            // 
            // lkEmployee
            // 
            this.lkEmployee.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lkEmployee.Location = new System.Drawing.Point(175, 15);
            this.lkEmployee.Name = "lkEmployee";
            this.lkEmployee.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkEmployee.Properties.NullText = "";
            this.lkEmployee.Size = new System.Drawing.Size(384, 22);
            this.lkEmployee.TabIndex = 0;
            // 
            // lbl1
            // 
            this.lbl1.Location = new System.Drawing.Point(15, 15);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(56, 16);
            this.lbl1.TabIndex = 0;
            this.lbl1.Text = "Nhân viên";
            // 
            // tableEditor
            // 
            this.tableEditor.AutoSize = true;
            this.tableEditor.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableEditor.ColumnCount = 2;
            this.tableEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableEditor.Controls.Add(this.lbl1, 0, 0);
            this.tableEditor.Controls.Add(this.lkEmployee, 1, 0);
            this.tableEditor.Controls.Add(this.lbl2, 0, 1);
            this.tableEditor.Controls.Add(this.cboType, 1, 1);
            this.tableEditor.Controls.Add(this.lbl3, 0, 2);
            this.tableEditor.Controls.Add(this.txtLogin, 1, 2);
            this.tableEditor.Controls.Add(this.lbl4, 0, 3);
            this.tableEditor.Controls.Add(this.txtDisplay, 1, 3);
            this.tableEditor.Controls.Add(this.lbl5, 0, 4);
            this.tableEditor.Controls.Add(this.txtDomain, 1, 4);
            this.tableEditor.Controls.Add(this.lbl6, 0, 5);
            this.tableEditor.Controls.Add(this.txtEmail, 1, 5);
            this.tableEditor.Controls.Add(this.lbl7, 0, 6);
            this.tableEditor.Controls.Add(this.txtNote, 1, 6);
            this.tableEditor.Controls.Add(this.lbl8, 0, 7);
            this.tableEditor.Controls.Add(this.chkActive, 1, 7);
            this.tableEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableEditor.Location = new System.Drawing.Point(0, 0);
            this.tableEditor.Margin = new System.Windows.Forms.Padding(0);
            this.tableEditor.Name = "tableEditor";
            this.tableEditor.Padding = new System.Windows.Forms.Padding(12);
            this.tableEditor.RowCount = 8;
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.Size = new System.Drawing.Size(574, 298);
            this.tableEditor.TabIndex = 0;
            // 
            // frmTaiKhoanNguoiDung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Name = "frmTaiKhoanNguoiDung";
            this.Text = "Tài khoản người dùng";
            ((System.ComponentModel.ISupportInitialize)(this.pnlToolbar)).EndInit();
            this.pnlToolbar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chkIncludeInactive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel2)).EndInit();
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.editHost.ResumeLayout(false);
            this.editHost.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNote.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmail.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDomain.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDisplay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLogin.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkEmployee.Properties)).EndInit();
            this.tableEditor.ResumeLayout(false);
            this.tableEditor.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableEditor;
        private DevExpress.XtraEditors.LabelControl lbl1;
        private DevExpress.XtraEditors.LookUpEdit lkEmployee;
        private DevExpress.XtraEditors.LabelControl lbl2;
        private DevExpress.XtraEditors.ComboBoxEdit cboType;
        private DevExpress.XtraEditors.LabelControl lbl3;
        private DevExpress.XtraEditors.TextEdit txtLogin;
        private DevExpress.XtraEditors.LabelControl lbl4;
        private DevExpress.XtraEditors.TextEdit txtDisplay;
        private DevExpress.XtraEditors.LabelControl lbl5;
        private DevExpress.XtraEditors.TextEdit txtDomain;
        private DevExpress.XtraEditors.LabelControl lbl6;
        private DevExpress.XtraEditors.TextEdit txtEmail;
        private DevExpress.XtraEditors.LabelControl lbl7;
        private DevExpress.XtraEditors.MemoEdit txtNote;
        private DevExpress.XtraEditors.LabelControl lbl8;
        private DevExpress.XtraEditors.CheckEdit chkActive;
    }
}
