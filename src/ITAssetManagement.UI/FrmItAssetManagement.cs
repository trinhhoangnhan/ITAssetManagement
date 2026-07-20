using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using ITAssetManagement.DTO;
using ITAssetManagement.UI.Forms;
using ITAssetManagement.UI.Infrastructure;

namespace ITAssetManagement
{
    /// <summary>
    /// Hosts the application Ribbon navigation and MDI workspace.
    /// </summary>
    [DesignerCategory("Form")]
    public partial class FrmItAssetManagement : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        private readonly ApplicationServices _services;

        /// <summary>
        /// Initializes a new instance of the <see cref="FrmItAssetManagement"/> class for the designer.
        /// </summary>
        public FrmItAssetManagement()
            : this(ApplicationServices.Current)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FrmItAssetManagement"/> class.
        /// </summary>
        /// <param name="services">The application service container.</param>
        internal FrmItAssetManagement(ApplicationServices services)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            InitializeComponent();
            Text = $"IT Asset Management v{VersionInfo.Current}";
            _barVersion.Caption = $"Phiên bản {VersionInfo.Current}";
        }

        private void OpenMdi<TForm>(Func<TForm> formFactory)
            where TForm : Form
        {
            if (formFactory == null)
            {
                throw new ArgumentNullException(nameof(formFactory));
            }

            TForm currentForm = MdiChildren.OfType<TForm>().FirstOrDefault();

            if (currentForm == null)
            {
                currentForm = formFactory();
                currentForm.MdiParent = this;
                currentForm.Show();
                return;
            }

            currentForm.Activate();

            if (currentForm.WindowState == FormWindowState.Minimized)
            {
                currentForm.WindowState = FormWindowState.Normal;
            }
        }

        private void OpenMovement(string voucherType)
        {
            FrmPhieuThietBi currentForm = MdiChildren
                .OfType<FrmPhieuThietBi>()
                .FirstOrDefault(form => form.LoaiPhieu == voucherType);

            if (currentForm == null)
            {
                currentForm = new FrmPhieuThietBi(
                    _services.PhieuThietBiBus,
                    _services.MasterDataBus,
                    _services.ExtraMasterBus,
                    voucherType)
                {
                    MdiParent = this
                };

                currentForm.Show();
                return;
            }

            currentForm.Activate();

            if (currentForm.WindowState == FormWindowState.Minimized)
            {
                currentForm.WindowState = FormWindowState.Normal;
            }
        }

        private void BtnConnection_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (FrmDatabaseConnection form = new FrmDatabaseConnection(
                _services.ConnectionBus,
                false))
            {
                form.ShowDialog(this);
            }
        }

        private void BtnPrinterSettings_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (FrmPrinterSettings form = new FrmPrinterSettings())
            {
                form.ShowDialog(this);
            }
        }

        private void BtnFtpSettings_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (FrmFtpSettings form = new FrmFtpSettings(_services.FtpBus))
            {
                form.ShowDialog(this);
            }
        }

        private void BtnExit_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Close();
        }

        private void BtnToaNha_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmToaNha(_services.MasterDataBus));
        }

        private void BtnDonVi_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmDonVi(_services.MasterDataBus));
        }

        private void BtnDonViToaNha_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmDonViToaNha(
                _services.ExtraMasterBus,
                _services.MasterDataBus));
        }

        private void BtnPhong_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmPhong(_services.MasterDataBus));
        }

        private void BtnNhanVien_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmNhanVien(_services.MasterDataBus));
        }

        private void BtnNhanVienDonVi_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmNhanVienDonVi(
                _services.ExtraMasterBus,
                _services.MasterDataBus));
        }

        private void BtnChungLoai_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmChungLoaiThietBi(_services.MasterDataBus));
        }

        private void BtnHang_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmHangSanXuat(_services.MasterDataBus));
        }

        private void BtnModel_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmModelThietBi(_services.MasterDataBus));
        }

        private void BtnTrangThai_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmTrangThaiThietBi(_services.ExtraMasterBus));
        }

        private void BtnTinhTrang_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmTinhTrangThietBi(_services.ExtraMasterBus));
        }

        private void BtnHangMuc_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmHangMucCauHinh(
                _services.ExtraMasterBus,
                _services.MasterDataBus));
        }

        private void BtnThietBi_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmThietBi(
                _services.ThietBiBus,
                _services.MasterDataBus));
        }

        private void BtnCapPhat_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMovement(LoaiPhieuThietBi.CapPhat);
        }

        private void BtnThuHoi_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMovement(LoaiPhieuThietBi.ThuHoi);
        }

        private void BtnInNhan_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmInNhanThietBi(_services.PhieuThietBiBus));
        }

        private void BtnGhiNhanViTri_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmGhiNhanViTri(
                _services.OperationalBus,
                _services.MasterDataBus));
        }

        private void BtnBaoTri_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmBaoTriThietBi(
                _services.OperationalBus,
                _services.MasterDataBus,
                _services.ExtraMasterBus));
        }

        private void BtnSuCo_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmSuCoThietBi(
                _services.OperationalBus,
                _services.MasterDataBus,
                _services.ExtraMasterBus));
        }

        private void BtnThanhLy_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmThanhLyThietBi(
                _services.OperationalBus,
                _services.MasterDataBus));
        }

        private void BtnNhacBaoTri_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmNhacBaoTri(_services.OperationalBus));
        }

        private void BtnBaoCao_ItemClick(
            object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdi(() => new FrmBaoCaoThietBi(_services.ReportBus));
        }
    }
}
