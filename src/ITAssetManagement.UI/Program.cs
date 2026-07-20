using System;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using ITAssetManagement.BUS;
using ITAssetManagement.UI.Forms;

namespace ITAssetManagement
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            string repairedConfigBackup;
            bool repairedLegacyConfig = ConnectionBUS.RepairLegacyProtectedConfig(out repairedConfigBackup);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            SkinManager.EnableFormSkins();
            UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");

            if (repairedLegacyConfig)
            {
                MessageBox.Show(
                    "Ứng dụng đã sửa cấu hình kết nối được mã hóa theo định dạng cũ không tương thích. " +
                    "Vui lòng nhập lại kết nối một lần. File cấu hình cũ đã được sao lưu tại:\n" + repairedConfigBackup,
                    "Sửa cấu hình kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            ConnectionBUS connectionBus = new ConnectionBUS();
            bool connected = false;
            if (connectionBus.HasSavedConnectionString())
            {
                try
                {
                    connectionBus.Test(connectionBus.Load());
                    connected = true;
                }
                catch
                {
                    connected = false;
                }
            }

            // Chỉ mở màn hình cấu hình khi App.config chưa có connectionString
            // hoặc thông tin đã lưu không còn kết nối được.
            if (!connected)
            {
                using (frmDatabaseConnection form = new frmDatabaseConnection(true))
                {
                    if (form.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }
            }
            Application.Run(new frmITAsset_Management());
        }
    }
}
