using System;
using System.ComponentModel;
using System.Windows.Forms;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Forms
{
    [DesignerCategory("Form")]
    public partial class frmDatabaseConnection : DevExpress.XtraEditors.XtraForm
    {
        private readonly ConnectionBUS _bus = new ConnectionBUS();
        private readonly bool _startupMode;
        public frmDatabaseConnection()
            : this(false)
        {
        }

        public frmDatabaseConnection(bool startupMode)
        {
            InitializeComponent();
            _startupMode = startupMode;
        }
        private void frmDatabaseConnection_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            try
            {
                ConnectionSettingDTO x = _bus.Load();
                txtServer.Text = x.ServerName;
                txtDatabase.Text = string.IsNullOrWhiteSpace(x.DatabaseName) ? "ITAssetManagement" : x.DatabaseName;
                cboAuthentication.SelectedIndex = x.UseWindowsAuthentication ? 0 : 1;
                txtUser.Text = x.UserName;
                txtPassword.Text = x.Password;
                chkTrustCertificate.Checked = x.TrustServerCertificate;
                spnTimeout.Value = x.ConnectTimeout <= 0 ? 15 : x.ConnectTimeout;
                UpdateAuthenticationControls();
            }
            catch (Exception ex) { UiHelper.ShowError(ex); }
        }
        private ConnectionSettingDTO ReadForm() => new ConnectionSettingDTO
        {
            ServerName = txtServer.Text,
            DatabaseName = txtDatabase.Text,
            UseWindowsAuthentication = cboAuthentication.SelectedIndex == 0,
            UserName = txtUser.Text,
            Password = txtPassword.Text,
            TrustServerCertificate = chkTrustCertificate.Checked,
            ConnectTimeout = Convert.ToInt32(spnTimeout.Value)
        };
        private void cboAuthentication_SelectedIndexChanged(object sender, EventArgs e) => UpdateAuthenticationControls();
        private void UpdateAuthenticationControls()
        {
            bool sqlAuth = cboAuthentication.SelectedIndex == 1;
            txtUser.Enabled = sqlAuth;
            txtPassword.Enabled = sqlAuth;
        }
        private void btnTest_Click(object sender, EventArgs e)
        {
            try { _bus.Test(ReadForm()); UiHelper.ShowInfo("Kết nối SQL Server thành công."); }
            catch (Exception ex) { UiHelper.ShowError(ex); }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ConnectionSettingDTO x = ReadForm();
                _bus.Test(x);
                _bus.Save(x);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { UiHelper.ShowError(ex); }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (_startupMode)
            {
                DialogResult = DialogResult.Cancel;
            }

            Close();
        }
    }
}
