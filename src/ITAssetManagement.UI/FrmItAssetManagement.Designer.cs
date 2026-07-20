namespace ITAssetManagement
{
    partial class FrmItAssetManagement
    {
        private System.ComponentModel.IContainer _components = null;
        private DevExpress.XtraBars.Ribbon.RibbonControl _ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonPage _pageSystem;
        private DevExpress.XtraBars.Ribbon.RibbonPage _pageCatalog;
        private DevExpress.XtraBars.Ribbon.RibbonPage _pageAsset;
        private DevExpress.XtraBars.Ribbon.RibbonPage _pageReport;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup _groupConnection;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup _groupOrganization;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup _groupDeviceCatalog;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup _groupAsset;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup _groupReport;
        private DevExpress.XtraBars.BarButtonItem _btnConnection;
        private DevExpress.XtraBars.BarButtonItem _btnPrinterSettings;
        private DevExpress.XtraBars.BarButtonItem _btnFtpSettings;
        private DevExpress.XtraBars.BarButtonItem _btnExit;
        private DevExpress.XtraBars.BarButtonItem _btnToaNha;
        private DevExpress.XtraBars.BarButtonItem _btnDonVi;
        private DevExpress.XtraBars.BarButtonItem _btnDonViToaNha;
        private DevExpress.XtraBars.BarButtonItem _btnPhong;
        private DevExpress.XtraBars.BarButtonItem _btnNhanVien;
        private DevExpress.XtraBars.BarButtonItem _btnNhanVienDonVi;
        private DevExpress.XtraBars.BarButtonItem _btnChungLoai;
        private DevExpress.XtraBars.BarButtonItem _btnHang;
        private DevExpress.XtraBars.BarButtonItem _btnModel;
        private DevExpress.XtraBars.BarButtonItem _btnTrangThai;
        private DevExpress.XtraBars.BarButtonItem _btnTinhTrang;
        private DevExpress.XtraBars.BarButtonItem _btnHangMuc;
        private DevExpress.XtraBars.BarButtonItem _btnThietBi;
        private DevExpress.XtraBars.BarButtonItem _btnCapPhat;
        private DevExpress.XtraBars.BarButtonItem _btnThuHoi;
        private DevExpress.XtraBars.BarButtonItem _btnInNhan;
        private DevExpress.XtraBars.BarButtonItem _btnGhiNhanViTri;
        private DevExpress.XtraBars.BarButtonItem _btnBaoTri;
        private DevExpress.XtraBars.BarButtonItem _btnSuCo;
        private DevExpress.XtraBars.BarButtonItem _btnThanhLy;
        private DevExpress.XtraBars.BarButtonItem _btnNhacBaoTri;
        private DevExpress.XtraBars.BarButtonItem _btnBaoCao;
        private DevExpress.XtraBars.BarStaticItem _barVersion;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar _statusBar;
        private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager _mdiManager;
        private DevExpress.Utils.SvgImageCollection _ribbonSvgImages;
        protected override void Dispose(bool disposing)
        {
            if (disposing && _components != null)
            {
                _components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this._components = new System.ComponentModel.Container();
            this._ribbonSvgImages = new DevExpress.Utils.SvgImageCollection(this._components);
            this._ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this._btnConnection = new DevExpress.XtraBars.BarButtonItem();
            this._btnPrinterSettings = new DevExpress.XtraBars.BarButtonItem();
            this._btnFtpSettings = new DevExpress.XtraBars.BarButtonItem();
            this._btnExit = new DevExpress.XtraBars.BarButtonItem();
            this._btnToaNha = new DevExpress.XtraBars.BarButtonItem();
            this._btnDonVi = new DevExpress.XtraBars.BarButtonItem();
            this._btnDonViToaNha = new DevExpress.XtraBars.BarButtonItem();
            this._btnPhong = new DevExpress.XtraBars.BarButtonItem();
            this._btnNhanVien = new DevExpress.XtraBars.BarButtonItem();
            this._btnNhanVienDonVi = new DevExpress.XtraBars.BarButtonItem();
            this._btnChungLoai = new DevExpress.XtraBars.BarButtonItem();
            this._btnHang = new DevExpress.XtraBars.BarButtonItem();
            this._btnModel = new DevExpress.XtraBars.BarButtonItem();
            this._btnTrangThai = new DevExpress.XtraBars.BarButtonItem();
            this._btnTinhTrang = new DevExpress.XtraBars.BarButtonItem();
            this._btnHangMuc = new DevExpress.XtraBars.BarButtonItem();
            this._btnThietBi = new DevExpress.XtraBars.BarButtonItem();
            this._btnCapPhat = new DevExpress.XtraBars.BarButtonItem();
            this._btnThuHoi = new DevExpress.XtraBars.BarButtonItem();
            this._btnInNhan = new DevExpress.XtraBars.BarButtonItem();
            this._btnGhiNhanViTri = new DevExpress.XtraBars.BarButtonItem();
            this._btnBaoTri = new DevExpress.XtraBars.BarButtonItem();
            this._btnSuCo = new DevExpress.XtraBars.BarButtonItem();
            this._btnThanhLy = new DevExpress.XtraBars.BarButtonItem();
            this._btnNhacBaoTri = new DevExpress.XtraBars.BarButtonItem();
            this._btnBaoCao = new DevExpress.XtraBars.BarButtonItem();
            this._barVersion = new DevExpress.XtraBars.BarStaticItem();
            this._pageSystem = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this._groupConnection = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this._pageCatalog = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this._groupOrganization = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this._groupDeviceCatalog = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this._pageAsset = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this._groupAsset = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this._pageReport = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this._groupReport = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this._statusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this._mdiManager = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(this._components);
            ((System.ComponentModel.ISupportInitialize)(this._ribbonSvgImages)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._mdiManager)).BeginInit();
            this.SuspendLayout();
            // ribbon
            this._ribbon.ExpandCollapseItem.Id = 0;
            this._ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[]
            {
                this._ribbon.ExpandCollapseItem, this._btnConnection, this._btnPrinterSettings, this._btnFtpSettings, this._btnExit,
                this._btnToaNha, this._btnDonVi, this._btnDonViToaNha, this._btnPhong,
                this._btnNhanVien, this._btnNhanVienDonVi, this._btnChungLoai,
                this._btnHang, this._btnModel, this._btnTrangThai, this._btnTinhTrang,
                this._btnHangMuc, this._btnThietBi, this._btnCapPhat, this._btnThuHoi, this._btnInNhan, this._btnGhiNhanViTri, this._btnBaoTri, this._btnSuCo, this._btnThanhLy, this._btnNhacBaoTri, this._btnBaoCao, this._barVersion
            });
            this._ribbon.Location = new System.Drawing.Point(0, 0);
            this._ribbon.MaxItemId = 30;
            this._ribbon.Name = "ribbon";
            this._ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[]
            {
                this._pageSystem, this._pageCatalog, this._pageAsset, this._pageReport
            });
            this._ribbon.Size = new System.Drawing.Size(1400, 158);
            this._ribbon.StatusBar = this._statusBar;
            // buttons
            this._btnConnection.Caption = "Kết nối database";
            this._btnConnection.Id = 1;
            this._btnConnection.Name = "btnConnection";
            this._btnConnection.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnConnection_ItemClick);
            this._btnPrinterSettings.Caption = "Cài đặt máy in";
            this._btnPrinterSettings.Id = 26;
            this._btnPrinterSettings.Name = "btnPrinterSettings";
            this._btnPrinterSettings.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnPrinterSettings_ItemClick);
            this._btnFtpSettings.Caption = "Cấu hình FTP";
            this._btnFtpSettings.Id = 29;
            this._btnFtpSettings.Name = "btnFtpSettings";
            this._btnFtpSettings.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnFtpSettings_ItemClick);
            this._btnExit.Caption = "Thoát";
            this._btnExit.Id = 2;
            this._btnExit.Name = "btnExit";
            this._btnExit.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnExit_ItemClick);
            this._btnToaNha.Caption = "Tòa nhà / tầng";
            this._btnToaNha.Id = 3;
            this._btnToaNha.Name = "btnToaNha";
            this._btnToaNha.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnToaNha_ItemClick);
            this._btnDonVi.Caption = "Khoa / đơn vị";
            this._btnDonVi.Id = 4;
            this._btnDonVi.Name = "btnDonVi";
            this._btnDonVi.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnDonVi_ItemClick);
            this._btnDonViToaNha.Caption = "Đơn vị - tòa nhà";
            this._btnDonViToaNha.Id = 5;
            this._btnDonViToaNha.Name = "btnDonViToaNha";
            this._btnDonViToaNha.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnDonViToaNha_ItemClick);
            this._btnPhong.Caption = "Phòng / vị trí";
            this._btnPhong.Id = 6;
            this._btnPhong.Name = "btnPhong";
            this._btnPhong.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnPhong_ItemClick);
            this._btnNhanVien.Caption = "Nhân viên";
            this._btnNhanVien.Id = 7;
            this._btnNhanVien.Name = "btnNhanVien";
            this._btnNhanVien.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnNhanVien_ItemClick);
            this._btnNhanVienDonVi.Caption = "Nhân viên - đơn vị";
            this._btnNhanVienDonVi.Id = 8;
            this._btnNhanVienDonVi.Name = "btnNhanVienDonVi";
            this._btnNhanVienDonVi.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnNhanVienDonVi_ItemClick);
            this._btnChungLoai.Caption = "Chủng loại";
            this._btnChungLoai.Id = 9;
            this._btnChungLoai.Name = "btnChungLoai";
            this._btnChungLoai.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnChungLoai_ItemClick);
            this._btnHang.Caption = "Hãng sản xuất";
            this._btnHang.Id = 10;
            this._btnHang.Name = "btnHang";
            this._btnHang.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnHang_ItemClick);
            this._btnModel.Caption = "Model";
            this._btnModel.Id = 11;
            this._btnModel.Name = "btnModel";
            this._btnModel.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnModel_ItemClick);
            this._btnTrangThai.Caption = "Trạng thái";
            this._btnTrangThai.Id = 12;
            this._btnTrangThai.Name = "btnTrangThai";
            this._btnTrangThai.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnTrangThai_ItemClick);
            this._btnTinhTrang.Caption = "Tình trạng";
            this._btnTinhTrang.Id = 13;
            this._btnTinhTrang.Name = "btnTinhTrang";
            this._btnTinhTrang.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnTinhTrang_ItemClick);
            this._btnHangMuc.Caption = "Phần mềm / checklist";
            this._btnHangMuc.Id = 14;
            this._btnHangMuc.Name = "btnHangMuc";
            this._btnHangMuc.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnHangMuc_ItemClick);
            this._btnThietBi.Caption = "Danh sách thiết bị";
            this._btnThietBi.Id = 15;
            this._btnThietBi.Name = "btnThietBi";
            this._btnThietBi.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnThietBi_ItemClick);
            this._btnCapPhat.Caption = "Cấp phát thiết bị";
            this._btnCapPhat.Id = 17;
            this._btnCapPhat.Name = "btnCapPhat";
            this._btnCapPhat.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnCapPhat_ItemClick);
            this._btnThuHoi.Caption = "Thu hồi thiết bị";
            this._btnThuHoi.Id = 18;
            this._btnThuHoi.Name = "btnThuHoi";
            this._btnThuHoi.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnThuHoi_ItemClick);
            this._btnInNhan.Caption = "In nhãn thiết bị";
            this._btnInNhan.Id = 19;
            this._btnInNhan.Name = "btnInNhan";
            this._btnInNhan.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnInNhan_ItemClick);
            this._btnGhiNhanViTri.Caption = "Ghi nhận vị trí";
            this._btnGhiNhanViTri.Id = 21;
            this._btnGhiNhanViTri.Name = "btnGhiNhanViTri";
            this._btnGhiNhanViTri.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnGhiNhanViTri_ItemClick);
            this._btnBaoTri.Caption = "Bảo trì thiết bị";
            this._btnBaoTri.Id = 22;
            this._btnBaoTri.Name = "btnBaoTri";
            this._btnBaoTri.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnBaoTri_ItemClick);
            this._btnSuCo.Caption = "Sự cố - hư hỏng";
            this._btnSuCo.Id = 23;
            this._btnSuCo.Name = "btnSuCo";
            this._btnSuCo.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnSuCo_ItemClick);
            this._btnThanhLy.Caption = "Chuyển thanh lý";
            this._btnThanhLy.Id = 24;
            this._btnThanhLy.Name = "btnThanhLy";
            this._btnThanhLy.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnThanhLy_ItemClick);
            this._btnNhacBaoTri.Caption = "Nhắc bảo trì";
            this._btnNhacBaoTri.Id = 25;
            this._btnNhacBaoTri.Name = "btnNhacBaoTri";
            this._btnNhacBaoTri.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnNhacBaoTri_ItemClick);
            this._btnBaoCao.Caption = "Báo cáo - Dashboard";
            this._btnBaoCao.Id = 28;
            this._btnBaoCao.Name = "btnBaoCao";
            this._btnBaoCao.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnBaoCao_ItemClick);
            // SVG icons are centralized in a designer-owned collection for High-DPI rendering.
            this._ribbonSvgImages.Add("database", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.database.svg"));
            this._ribbonSvgImages.Add("printer", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.printer.svg"));
            this._ribbonSvgImages.Add("ftp", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.ftp.svg"));
            this._ribbonSvgImages.Add("exit", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.exit.svg"));
            this._ribbonSvgImages.Add("building", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.building.svg"));
            this._ribbonSvgImages.Add("department", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.department.svg"));
            this._ribbonSvgImages.Add("link", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.link.svg"));
            this._ribbonSvgImages.Add("room", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.room.svg"));
            this._ribbonSvgImages.Add("user", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.user.svg"));
            this._ribbonSvgImages.Add("category", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.category.svg"));
            this._ribbonSvgImages.Add("vendor", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.vendor.svg"));
            this._ribbonSvgImages.Add("model", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.model.svg"));
            this._ribbonSvgImages.Add("status", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.status.svg"));
            this._ribbonSvgImages.Add("checklist", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.checklist.svg"));
            this._ribbonSvgImages.Add("asset", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.asset.svg"));
            this._ribbonSvgImages.Add("allocate", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.allocate.svg"));
            this._ribbonSvgImages.Add("return", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.return.svg"));
            this._ribbonSvgImages.Add("label", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.label.svg"));
            this._ribbonSvgImages.Add("maintenance", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.maintenance.svg"));
            this._ribbonSvgImages.Add("warning", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.warning.svg"));
            this._ribbonSvgImages.Add("dashboard", new DevExpress.Utils.Svg.SvgImage(typeof(FrmItAssetManagement), "ITAssetManagement.Images.Ribbon.dashboard.svg"));
            this._btnConnection.ImageOptions.SvgImage = this._ribbonSvgImages["database"];
            this._btnPrinterSettings.ImageOptions.SvgImage = this._ribbonSvgImages["printer"];
            this._btnFtpSettings.ImageOptions.SvgImage = this._ribbonSvgImages["ftp"];
            this._btnExit.ImageOptions.SvgImage = this._ribbonSvgImages["exit"];
            this._btnToaNha.ImageOptions.SvgImage = this._ribbonSvgImages["building"];
            this._btnDonVi.ImageOptions.SvgImage = this._ribbonSvgImages["department"];
            this._btnDonViToaNha.ImageOptions.SvgImage = this._ribbonSvgImages["link"];
            this._btnPhong.ImageOptions.SvgImage = this._ribbonSvgImages["room"];
            this._btnNhanVien.ImageOptions.SvgImage = this._ribbonSvgImages["user"];
            this._btnNhanVienDonVi.ImageOptions.SvgImage = this._ribbonSvgImages["link"];
            this._btnChungLoai.ImageOptions.SvgImage = this._ribbonSvgImages["category"];
            this._btnHang.ImageOptions.SvgImage = this._ribbonSvgImages["vendor"];
            this._btnModel.ImageOptions.SvgImage = this._ribbonSvgImages["model"];
            this._btnTrangThai.ImageOptions.SvgImage = this._ribbonSvgImages["status"];
            this._btnTinhTrang.ImageOptions.SvgImage = this._ribbonSvgImages["status"];
            this._btnHangMuc.ImageOptions.SvgImage = this._ribbonSvgImages["checklist"];
            this._btnThietBi.ImageOptions.SvgImage = this._ribbonSvgImages["asset"];
            this._btnCapPhat.ImageOptions.SvgImage = this._ribbonSvgImages["allocate"];
            this._btnThuHoi.ImageOptions.SvgImage = this._ribbonSvgImages["return"];
            this._btnInNhan.ImageOptions.SvgImage = this._ribbonSvgImages["label"];
            this._btnGhiNhanViTri.ImageOptions.SvgImage = this._ribbonSvgImages["room"];
            this._btnBaoTri.ImageOptions.SvgImage = this._ribbonSvgImages["maintenance"];
            this._btnSuCo.ImageOptions.SvgImage = this._ribbonSvgImages["warning"];
            this._btnThanhLy.ImageOptions.SvgImage = this._ribbonSvgImages["return"];
            this._btnNhacBaoTri.ImageOptions.SvgImage = this._ribbonSvgImages["maintenance"];
            this._btnBaoCao.ImageOptions.SvgImage = this._ribbonSvgImages["dashboard"];
            this._btnConnection.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnPrinterSettings.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnFtpSettings.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnExit.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnToaNha.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnDonVi.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnDonViToaNha.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnPhong.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnNhanVien.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnNhanVienDonVi.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnChungLoai.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnHang.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnModel.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnTrangThai.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnTinhTrang.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnHangMuc.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnThietBi.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnCapPhat.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnThuHoi.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnInNhan.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnGhiNhanViTri.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnBaoTri.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnSuCo.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnThanhLy.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnNhacBaoTri.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._btnBaoCao.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this._barVersion.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this._barVersion.Id = 16;
            this._barVersion.Name = "barVersion";
            // pages
            this._pageSystem.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[]
            {
                this._groupConnection
            });
            this._pageSystem.Name = "pageSystem";
            this._pageSystem.Text = "Hệ thống";
            this._groupConnection.ItemLinks.Add(this._btnConnection);
            this._groupConnection.ItemLinks.Add(this._btnPrinterSettings);
            this._groupConnection.ItemLinks.Add(this._btnFtpSettings);
            this._groupConnection.ItemLinks.Add(this._btnExit);
            this._groupConnection.Name = "groupConnection";
            this._groupConnection.Text = "Cấu hình hệ thống";
            this._pageCatalog.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[]
            {
                this._groupOrganization, this._groupDeviceCatalog
            });
            this._pageCatalog.Name = "pageCatalog";
            this._pageCatalog.Text = "Danh mục";
            this._groupOrganization.ItemLinks.Add(this._btnToaNha);
            this._groupOrganization.ItemLinks.Add(this._btnDonVi);
            this._groupOrganization.ItemLinks.Add(this._btnDonViToaNha);
            this._groupOrganization.ItemLinks.Add(this._btnPhong);
            this._groupOrganization.ItemLinks.Add(this._btnNhanVien);
            this._groupOrganization.ItemLinks.Add(this._btnNhanVienDonVi);
            this._groupOrganization.Name = "groupOrganization";
            this._groupOrganization.Text = "Tổ chức - vị trí";
            this._groupDeviceCatalog.ItemLinks.Add(this._btnChungLoai);
            this._groupDeviceCatalog.ItemLinks.Add(this._btnHang);
            this._groupDeviceCatalog.ItemLinks.Add(this._btnModel);
            this._groupDeviceCatalog.ItemLinks.Add(this._btnTrangThai);
            this._groupDeviceCatalog.ItemLinks.Add(this._btnTinhTrang);
            this._groupDeviceCatalog.ItemLinks.Add(this._btnHangMuc);
            this._groupDeviceCatalog.Name = "groupDeviceCatalog";
            this._groupDeviceCatalog.Text = "Danh mục thiết bị";
            this._pageAsset.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[]
            {
                this._groupAsset
            });
            this._pageAsset.Name = "pageAsset";
            this._pageAsset.Text = "Thiết bị";
            this._groupAsset.ItemLinks.Add(this._btnThietBi);
            this._groupAsset.ItemLinks.Add(this._btnCapPhat);
            this._groupAsset.ItemLinks.Add(this._btnThuHoi);
            this._groupAsset.ItemLinks.Add(this._btnInNhan);
            this._groupAsset.ItemLinks.Add(this._btnGhiNhanViTri);
            this._groupAsset.ItemLinks.Add(this._btnBaoTri);
            this._groupAsset.ItemLinks.Add(this._btnSuCo);
            this._groupAsset.ItemLinks.Add(this._btnThanhLy);
            this._groupAsset.ItemLinks.Add(this._btnNhacBaoTri);
            this._groupAsset.Name = "groupAsset";
            this._groupAsset.Text = "Quản lý thiết bị";
            this._pageReport.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[]
            {
                this._groupReport
            });
            this._pageReport.Name = "pageReport";
            this._pageReport.Text = "Báo cáo";
            this._groupReport.ItemLinks.Add(this._btnBaoCao);
            this._groupReport.Name = "groupReport";
            this._groupReport.Text = "Báo cáo quản trị";
            // status
            this._statusBar.ItemLinks.Add(this._barVersion);
            this._statusBar.Location = new System.Drawing.Point(0, 822);
            this._statusBar.Name = "statusBar";
            this._statusBar.Ribbon = this._ribbon;
            this._statusBar.Size = new System.Drawing.Size(1400, 28);
            this._mdiManager.MdiParent = this;
            // form
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1400, 850);
            this.Controls.Add(this._statusBar);
            this.Controls.Add(this._ribbon);
            this.IsMdiContainer = true;
            this.Name = "FrmItAssetManagement";
            this.Ribbon = this._ribbon;
            this.StatusBar = this._statusBar;
            this.Text = "IT Asset Management";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this._ribbonSvgImages)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._mdiManager)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
