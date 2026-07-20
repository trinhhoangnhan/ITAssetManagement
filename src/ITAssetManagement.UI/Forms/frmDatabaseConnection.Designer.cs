namespace ITAssetManagement.UI.Forms
{
    partial class frmDatabaseConnection
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.GroupControl grpConnection;
        private DevExpress.XtraEditors.LabelControl lblServer;
        private DevExpress.XtraEditors.LabelControl lblDatabase;
        private DevExpress.XtraEditors.LabelControl lblAuthentication;
        private DevExpress.XtraEditors.LabelControl lblUser;
        private DevExpress.XtraEditors.LabelControl lblPassword;
        private DevExpress.XtraEditors.LabelControl lblTimeout;
        private DevExpress.XtraEditors.TextEdit txtServer;
        private DevExpress.XtraEditors.TextEdit txtDatabase;
        private DevExpress.XtraEditors.ComboBoxEdit cboAuthentication;
        private DevExpress.XtraEditors.TextEdit txtUser;
        private DevExpress.XtraEditors.TextEdit txtPassword;
        private DevExpress.XtraEditors.CheckEdit chkTrustCertificate;
        private DevExpress.XtraEditors.SpinEdit spnTimeout;
        private DevExpress.XtraEditors.PanelControl panelButtons;
        private DevExpress.XtraEditors.SimpleButton btnTest;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpConnection = new DevExpress.XtraEditors.GroupControl();
            this.lblServer = new DevExpress.XtraEditors.LabelControl();
            this.lblDatabase = new DevExpress.XtraEditors.LabelControl();
            this.lblAuthentication = new DevExpress.XtraEditors.LabelControl();
            this.lblUser = new DevExpress.XtraEditors.LabelControl();
            this.lblPassword = new DevExpress.XtraEditors.LabelControl();
            this.lblTimeout = new DevExpress.XtraEditors.LabelControl();
            this.txtServer = new DevExpress.XtraEditors.TextEdit();
            this.txtDatabase = new DevExpress.XtraEditors.TextEdit();
            this.cboAuthentication = new DevExpress.XtraEditors.ComboBoxEdit();
            this.txtUser = new DevExpress.XtraEditors.TextEdit();
            this.txtPassword = new DevExpress.XtraEditors.TextEdit();
            this.chkTrustCertificate = new DevExpress.XtraEditors.CheckEdit();
            this.spnTimeout = new DevExpress.XtraEditors.SpinEdit();
            this.panelButtons = new DevExpress.XtraEditors.PanelControl();
            this.btnTest = new DevExpress.XtraEditors.SimpleButton();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnCancel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grpConnection)).BeginInit();
            this.grpConnection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtServer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDatabase.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboAuthentication.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUser.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkTrustCertificate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnTimeout.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelButtons)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            this.grpConnection.Controls.AddRange(new System.Windows.Forms.Control[] {this.lblServer,this.txtServer,this.lblDatabase,this.txtDatabase,this.lblAuthentication,this.cboAuthentication,this.lblUser,this.txtUser,this.lblPassword,this.txtPassword,this.chkTrustCertificate,this.lblTimeout,this.spnTimeout});
            this.grpConnection.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpConnection.Location = new System.Drawing.Point(12,12);
            this.grpConnection.Name = "grpConnection";
            this.grpConnection.Size = new System.Drawing.Size(596,300);
            this.grpConnection.Text = "Thông tin kết nối SQL Server";
            this.lblServer.Location=new System.Drawing.Point(20,42);
            this.lblServer.Text="Máy chủ SQL";
            this.txtServer.Location=new System.Drawing.Point(155,38);
            this.txtServer.Size=new System.Drawing.Size(415,24);
            this.txtServer.Name="txtServer";
            this.lblDatabase.Location=new System.Drawing.Point(20,82);
            this.lblDatabase.Text="Database";
            this.txtDatabase.Location=new System.Drawing.Point(155,78);
            this.txtDatabase.Size=new System.Drawing.Size(415,24);
            this.txtDatabase.Name="txtDatabase";
            this.lblAuthentication.Location=new System.Drawing.Point(20,122);
            this.lblAuthentication.Text="Kiểu xác thực";
            this.cboAuthentication.Location=new System.Drawing.Point(155,118);
            this.cboAuthentication.Size=new System.Drawing.Size(415,24);
            this.cboAuthentication.Name="cboAuthentication";
            this.cboAuthentication.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[]{new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboAuthentication.Properties.Items.AddRange(new object[]{"Windows Authentication","SQL Server Authentication"});
            this.cboAuthentication.Properties.TextEditStyle=DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboAuthentication.SelectedIndexChanged += new System.EventHandler(this.cboAuthentication_SelectedIndexChanged);
            this.lblUser.Location=new System.Drawing.Point(20,162);
            this.lblUser.Text="Tài khoản";
            this.txtUser.Location=new System.Drawing.Point(155,158);
            this.txtUser.Size=new System.Drawing.Size(415,24);
            this.txtUser.Name="txtUser";
            this.lblPassword.Location=new System.Drawing.Point(20,202);
            this.lblPassword.Text="Mật khẩu";
            this.txtPassword.Location=new System.Drawing.Point(155,198);
            this.txtPassword.Size=new System.Drawing.Size(415,24);
            this.txtPassword.Name="txtPassword";
            this.txtPassword.Properties.UseSystemPasswordChar=true;
            this.chkTrustCertificate.Location=new System.Drawing.Point(155,234);
            this.chkTrustCertificate.Name="chkTrustCertificate";
            this.chkTrustCertificate.Properties.Caption="Trust server certificate";
            this.lblTimeout.Location=new System.Drawing.Point(20,270);
            this.lblTimeout.Text="Timeout (giây)";
            this.spnTimeout.Location=new System.Drawing.Point(155,266);
            this.spnTimeout.Size=new System.Drawing.Size(120,24);
            this.spnTimeout.Name="spnTimeout";
            this.spnTimeout.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[]{new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnTimeout.Properties.IsFloatValue=false;
            this.spnTimeout.Properties.Mask.EditMask="N00";
            this.spnTimeout.Properties.MinValue=3;
            this.spnTimeout.Properties.MaxValue=120;
            this.panelButtons.Controls.AddRange(new System.Windows.Forms.Control[]{this.btnCancel,this.btnSave,this.btnTest});
            this.panelButtons.Dock=System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location=new System.Drawing.Point(12,326);
            this.panelButtons.Name="panelButtons";
            this.panelButtons.Size=new System.Drawing.Size(596,56);
            this.btnTest.Location=new System.Drawing.Point(250,12);
            this.btnTest.Size=new System.Drawing.Size(100,32);
            this.btnTest.Text="Kiểm tra";
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            this.btnSave.Location=new System.Drawing.Point(356,12);
            this.btnSave.Size=new System.Drawing.Size(120,32);
            this.btnSave.Text="Lưu kết nối";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnCancel.Location=new System.Drawing.Point(482,12);
            this.btnCancel.Size=new System.Drawing.Size(100,32);
            this.btnCancel.Text="Đóng";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.AcceptButton=this.btnSave;
            this.AutoScaleDimensions=new System.Drawing.SizeF(7F,16F);
            this.AutoScaleMode=System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize=new System.Drawing.Size(620,394);
            this.Controls.Add(this.grpConnection);
            this.Controls.Add(this.panelButtons);
            this.FormBorderStyle=System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox=false;
            this.MinimizeBox=false;
            this.Name="frmDatabaseConnection";
            this.Padding=new System.Windows.Forms.Padding(12);
            this.StartPosition=System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text="Cấu hình kết nối cơ sở dữ liệu";
            this.Load += new System.EventHandler(this.frmDatabaseConnection_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grpConnection)).EndInit();
            this.grpConnection.ResumeLayout(false);
            this.grpConnection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtServer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDatabase.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboAuthentication.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUser.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkTrustCertificate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnTimeout.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelButtons)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        #endregion
    }
}
