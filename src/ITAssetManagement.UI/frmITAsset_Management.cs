using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Forms;

namespace ITAssetManagement
{
    [DesignerCategory("Form")]
    public partial class frmITAsset_Management : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public frmITAsset_Management()
        {
            InitializeComponent();
            Text = "IT Asset Management v" + VersionInfo.Current;
            barVersion.Caption = "Phiên bản " + VersionInfo.Current;
        }

        private void OpenMdi<T>() where T : Form, new()
        {
            T current = MdiChildren.OfType<T>().FirstOrDefault();
            if (current == null)
            {
                current = new T { MdiParent = this };
                current.Show();
            }
            else
            {
                current.Activate();
                if (current.WindowState == FormWindowState.Minimized)
                {
                    current.WindowState = FormWindowState.Normal;
                }
            }
        }


        private void OpenMovement(string loaiPhieu)
        {
            frmPhieuThietBi current = MdiChildren.OfType<frmPhieuThietBi>().FirstOrDefault(x => x.LoaiPhieu == loaiPhieu);
            if (current == null)
            {
                current = new frmPhieuThietBi(loaiPhieu) { MdiParent = this };
                current.Show();
            }
            else
            {
                current.Activate();
                if (current.WindowState == FormWindowState.Minimized)
                {
                    current.WindowState = FormWindowState.Normal;
                }
            }
        }

        private void btnConnection_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (frmDatabaseConnection form = new frmDatabaseConnection())
            {
                form.ShowDialog(this);
            }
        }

        private void btnPrinterSettings_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (frmPrinterSettings form = new frmPrinterSettings())
            {
                form.ShowDialog(this);
            }
        }
        private void btnFtpSettings_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (frmFtpSettings form = new frmFtpSettings())
            {
                form.ShowDialog(this);
            }
        }
        private void btnExit_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) => Close();
        private void btnToaNha_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmToaNha>();
        private void btnDonVi_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmDonVi>();
        private void btnDonViToaNha_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmDonViToaNha>();
        private void btnPhong_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmPhong>();
        private void btnNhanVien_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmNhanVien>();
        private void btnNhanVienDonVi_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmNhanVienDonVi>();
        private void btnChungLoai_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmChungLoaiThietBi>();
        private void btnHang_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmHangSanXuat>();
        private void btnModel_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmModelThietBi>();
        private void btnTrangThai_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmTrangThaiThietBi>();
        private void btnTinhTrang_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmTinhTrangThietBi>();
        private void btnHangMuc_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmHangMucCauHinh>();
        private void btnThietBi_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmThietBi>();
        private void btnCapPhat_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMovement(LoaiPhieuThietBi.CapPhat);
        private void btnThuHoi_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMovement(LoaiPhieuThietBi.ThuHoi);
        private void btnInNhan_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmInNhanThietBi>();
        private void btnGhiNhanViTri_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmGhiNhanViTri>();
        private void btnBaoTri_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmBaoTriThietBi>();
        private void btnSuCo_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmSuCoThietBi>();
        private void btnThanhLy_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmThanhLyThietBi>();
        private void btnNhacBaoTri_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmNhacBaoTri>();
        private void btnBaoCao_ItemClick(object s, DevExpress.XtraBars.ItemClickEventArgs e) => OpenMdi<frmBaoCaoThietBi>();
    }
}
