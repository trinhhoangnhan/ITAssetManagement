using System;
using System.Diagnostics;
using System.IO;

namespace ITAssetManagement.UI.Forms
{
    public partial class frmFileViewer : DevExpress.XtraEditors.XtraForm
    {
        private readonly string _filePath;

        public frmFileViewer(string filePath, string title)
        {
            InitializeComponent();
            _filePath = filePath;
            Text = string.IsNullOrWhiteSpace(title) ? "Xem hình ảnh" : title;
            using (System.Drawing.Image source = System.Drawing.Image.FromFile(filePath))
            {
                pictureEdit.Image = new System.Drawing.Bitmap(source);
            }
        }

        private void btnOpenExternal_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo(_filePath) { UseShellExecute = true });
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
