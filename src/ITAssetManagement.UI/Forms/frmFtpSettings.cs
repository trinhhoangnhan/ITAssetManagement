using System;
using ITAssetManagement.BUS;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Forms
{
    public partial class frmFtpSettings : DevExpress.XtraEditors.XtraForm
    {
        private readonly FtpBUS _bus = new FtpBUS();

        public frmFtpSettings()
        {
            InitializeComponent();
        }

        private void frmFtpSettings_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            RunSafe(LoadSettings);
        }

        private void LoadSettings()
        {
            FtpConfigurationDTO value = _bus.Load();
            txtHost.Text = value.Host;
            spPort.Value = value.Port;
            txtUserName.Text = value.UserName;
            txtPassword.Text = value.Password;
            txtRootPath.Text = value.RootPath;
            chkPassive.Checked = value.UsePassive;
            chkSsl.Checked = value.EnableSsl;
            spTimeout.Value = value.TimeoutSeconds;
            lblStatus.Text = value.IsConfigured ? "Đã có cấu hình FTP." : "Chưa cấu hình FTP.";
        }

        private FtpConfigurationDTO ReadSettings()
        {
            return new FtpConfigurationDTO
            {
                Host = txtHost.Text,
                Port = Convert.ToInt32(spPort.Value),
                UserName = txtUserName.Text,
                Password = txtPassword.Text,
                RootPath = txtRootPath.Text,
                UsePassive = chkPassive.Checked,
                EnableSsl = chkSsl.Checked,
                TimeoutSeconds = Convert.ToInt32(spTimeout.Value)
            };
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            RunSafe(delegate
            {
                lblStatus.Text = "Đang kiểm tra kết nối FTP...";
                _bus.Test(ReadSettings());
                lblStatus.Text = "Kết nối FTP thành công.";
                UiHelper.ShowInfo("Kết nối FTP thành công và thư mục gốc có thể truy cập.");
            });
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            RunSafe(delegate
            {
                FtpConfigurationDTO value = ReadSettings();
                _bus.Test(value);
                _bus.Save(value);
                lblStatus.Text = "Đã lưu cấu hình FTP.";
                UiHelper.ShowInfo("Đã lưu cấu hình FTP. Mật khẩu được mã hóa bằng Windows DPAPI.");
            });
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private static void RunSafe(Action action)
        {
            try { action(); }
            catch (Exception ex) { UiHelper.ShowError(ex); }
        }
    }
}
