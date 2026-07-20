namespace ITAssetManagement.UI.Forms
{
    partial class frmSuCoThietBi
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.SplitContainerControl splitMain;
        private DevExpress.XtraEditors.GroupControl grpInput;
        private DevExpress.XtraEditors.LabelControl lblThietBi;
        private DevExpress.XtraEditors.LabelControl lblNgay;
        private DevExpress.XtraEditors.LabelControl lblNguoiBao;
        private DevExpress.XtraEditors.LabelControl lblNhanVienTiepNhan;
        private DevExpress.XtraEditors.LabelControl lblHuongXuTri;
        private DevExpress.XtraEditors.LabelControl lblMoTa;
        private DevExpress.XtraEditors.LabelControl lblKetQua;
        private DevExpress.XtraEditors.LabelControl lblGhiChu;
        private DevExpress.XtraEditors.LabelControl lblRecordStatus;
        private DevExpress.XtraEditors.SearchLookUpEdit lkThietBi;
        private DevExpress.XtraGrid.Views.Grid.GridView viewThietBi;
        private DevExpress.XtraGrid.Columns.GridColumn colThietBiMa;
        private DevExpress.XtraGrid.Columns.GridColumn colThietBiTen;
        private DevExpress.XtraGrid.Columns.GridColumn colThietBiServiceTag;
        private DevExpress.XtraEditors.SearchLookUpEdit lkNguoiBao;
        private DevExpress.XtraGrid.Views.Grid.GridView viewNguoiBao;
        private DevExpress.XtraGrid.Columns.GridColumn colNguoiBaoMa;
        private DevExpress.XtraGrid.Columns.GridColumn colNguoiBaoTen;
        private DevExpress.XtraGrid.Columns.GridColumn colNguoiBaoChucDanh;
        private DevExpress.XtraEditors.SearchLookUpEdit lkNhanVienTiepNhan;
        private DevExpress.XtraGrid.Views.Grid.GridView viewNhanVienTiepNhan;
        private DevExpress.XtraGrid.Columns.GridColumn colTiepNhanMa;
        private DevExpress.XtraGrid.Columns.GridColumn colTiepNhanTen;
        private DevExpress.XtraGrid.Columns.GridColumn colTiepNhanChucDanh;
        private DevExpress.XtraEditors.SearchLookUpEdit lkHuongXuTri;
        private DevExpress.XtraGrid.Views.Grid.GridView viewHuongXuTri;
        private DevExpress.XtraGrid.Columns.GridColumn colTrangThaiMa;
        private DevExpress.XtraGrid.Columns.GridColumn colTrangThaiTen;
        private DevExpress.XtraEditors.DateEdit dtNgay;
        private DevExpress.XtraEditors.MemoEdit txtMoTa;
        private DevExpress.XtraEditors.MemoEdit txtKetQua;
        private DevExpress.XtraEditors.MemoEdit txtGhiChu;
        private DevExpress.XtraEditors.SplitContainerControl splitContent;
        private DevExpress.XtraEditors.PanelControl pnlList;
        private DevExpress.XtraEditors.PanelControl pnlSearch;
        private DevExpress.XtraEditors.LabelControl lblSearch;
        private DevExpress.XtraEditors.TextEdit txtSearch;
        private DevExpress.XtraGrid.GridControl gridMain;
        private DevExpress.XtraGrid.Views.Grid.GridView viewMain;
        private DevExpress.XtraGrid.Columns.GridColumn colSoPhieu;
        private DevExpress.XtraGrid.Columns.GridColumn colNgaySuCo;
        private DevExpress.XtraGrid.Columns.GridColumn colMaThietBi;
        private DevExpress.XtraGrid.Columns.GridColumn colTenThietBi;
        private DevExpress.XtraGrid.Columns.GridColumn colHuongXuTri;
        private DevExpress.XtraGrid.Columns.GridColumn colTrangThaiPhieu;
        private ITAssetManagement.UI.Controls.uctTepDinhKem attachmentPanel;
        private DevExpress.XtraEditors.PanelControl pnlButtons;
        private DevExpress.XtraEditors.SimpleButton btnNew;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnConfirm;
        private DevExpress.XtraEditors.SimpleButton btnPrint;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.SimpleButton btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.splitMain = new DevExpress.XtraEditors.SplitContainerControl();
            this.grpInput = new DevExpress.XtraEditors.GroupControl();
            this.lblThietBi = new DevExpress.XtraEditors.LabelControl();
            this.lblNgay = new DevExpress.XtraEditors.LabelControl();
            this.lblNguoiBao = new DevExpress.XtraEditors.LabelControl();
            this.lblNhanVienTiepNhan = new DevExpress.XtraEditors.LabelControl();
            this.lblHuongXuTri = new DevExpress.XtraEditors.LabelControl();
            this.lblMoTa = new DevExpress.XtraEditors.LabelControl();
            this.lblKetQua = new DevExpress.XtraEditors.LabelControl();
            this.lblGhiChu = new DevExpress.XtraEditors.LabelControl();
            this.lblRecordStatus = new DevExpress.XtraEditors.LabelControl();
            this.lkThietBi = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewThietBi = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colThietBiMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colThietBiTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colThietBiServiceTag = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lkNguoiBao = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewNguoiBao = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNguoiBaoMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNguoiBaoTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNguoiBaoChucDanh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lkNhanVienTiepNhan = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewNhanVienTiepNhan = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colTiepNhanMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTiepNhanTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTiepNhanChucDanh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lkHuongXuTri = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewHuongXuTri = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colTrangThaiMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTrangThaiTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.dtNgay = new DevExpress.XtraEditors.DateEdit();
            this.txtMoTa = new DevExpress.XtraEditors.MemoEdit();
            this.txtKetQua = new DevExpress.XtraEditors.MemoEdit();
            this.txtGhiChu = new DevExpress.XtraEditors.MemoEdit();
            this.splitContent = new DevExpress.XtraEditors.SplitContainerControl();
            this.pnlList = new DevExpress.XtraEditors.PanelControl();
            this.pnlSearch = new DevExpress.XtraEditors.PanelControl();
            this.lblSearch = new DevExpress.XtraEditors.LabelControl();
            this.txtSearch = new DevExpress.XtraEditors.TextEdit();
            this.gridMain = new DevExpress.XtraGrid.GridControl();
            this.viewMain = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colSoPhieu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNgaySuCo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMaThietBi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenThietBi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colHuongXuTri = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTrangThaiPhieu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.attachmentPanel = new ITAssetManagement.UI.Controls.uctTepDinhKem();
            this.pnlButtons = new DevExpress.XtraEditors.PanelControl();
            this.btnNew = new DevExpress.XtraEditors.SimpleButton();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnConfirm = new DevExpress.XtraEditors.SimpleButton();
            this.btnPrint = new DevExpress.XtraEditors.SimpleButton();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel1)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel2)).BeginInit();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpInput)).BeginInit();
            this.grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkThietBi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewThietBi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkNguoiBao.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewNguoiBao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkNhanVienTiepNhan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewNhanVienTiepNhan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkHuongXuTri.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewHuongXuTri)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtNgay.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtNgay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMoTa.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKetQua.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGhiChu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContent.Panel1)).BeginInit();
            this.splitContent.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContent.Panel2)).BeginInit();
            this.splitContent.Panel2.SuspendLayout();
            this.splitContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlList)).BeginInit();
            this.pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSearch)).BeginInit();
            this.pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSearch.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlButtons)).BeginInit();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();

            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Horizontal = false;
            this.splitMain.IsSplitterFixed = false;
            this.splitMain.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.None;
            this.splitMain.SplitterPosition = 330;
            this.splitMain.Panel1.Controls.Add(this.grpInput);
            this.splitMain.Panel2.Controls.Add(this.splitContent);

            this.grpInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpInput.Text = "Thông tin ghi nhận sự cố - hư hỏng";
            this.grpInput.AppearanceCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInput.AppearanceCaption.Options.UseFont = true;
            this.grpInput.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblThietBi, this.lblNgay, this.lblNguoiBao, this.lblNhanVienTiepNhan, this.lblHuongXuTri, this.lblMoTa, this.lblKetQua, this.lblGhiChu, this.lblRecordStatus, this.lkThietBi, this.lkNguoiBao, this.lkNhanVienTiepNhan, this.lkHuongXuTri, this.dtNgay, this.txtMoTa, this.txtKetQua, this.txtGhiChu });

            this.lblThietBi.Location = new System.Drawing.Point(20, 46); this.lblThietBi.Text = "Thiết bị (*)";
            this.lkThietBi.Location = new System.Drawing.Point(140, 42); this.lkThietBi.Size = new System.Drawing.Size(360, 30); this.lkThietBi.Properties.DisplayMember = "ThietBiHienThi"; this.lkThietBi.Properties.ValueMember = "ThietBiID"; this.lkThietBi.Properties.PopupView = this.viewThietBi;
            this.viewThietBi.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colThietBiMa, this.colThietBiTen, this.colThietBiServiceTag }); this.viewThietBi.OptionsBehavior.Editable = false; this.viewThietBi.OptionsView.ShowAutoFilterRow = true; this.viewThietBi.OptionsView.ShowGroupPanel = false;
            this.colThietBiMa.Caption = "Mã thiết bị"; this.colThietBiMa.FieldName = "MaThietBi"; this.colThietBiMa.Visible = true; this.colThietBiMa.VisibleIndex = 0; this.colThietBiMa.Width = 110;
            this.colThietBiTen.Caption = "Tên thiết bị"; this.colThietBiTen.FieldName = "TenThietBi"; this.colThietBiTen.Visible = true; this.colThietBiTen.VisibleIndex = 1; this.colThietBiTen.Width = 220;
            this.colThietBiServiceTag.Caption = "Service Tag"; this.colThietBiServiceTag.FieldName = "ServiceTag"; this.colThietBiServiceTag.Visible = true; this.colThietBiServiceTag.VisibleIndex = 2; this.colThietBiServiceTag.Width = 130;

            this.lblNgay.Location = new System.Drawing.Point(520, 46); this.lblNgay.Text = "Ngày sự cố (*)";
            this.dtNgay.Location = new System.Drawing.Point(630, 42); this.dtNgay.Size = new System.Drawing.Size(165, 30); this.dtNgay.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) }); this.dtNgay.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });

            this.lblHuongXuTri.Location = new System.Drawing.Point(815, 46); this.lblHuongXuTri.Text = "Hướng xử trí (*)";
            this.lkHuongXuTri.Location = new System.Drawing.Point(940, 42); this.lkHuongXuTri.Size = new System.Drawing.Size(320, 30); this.lkHuongXuTri.Properties.DisplayMember = "TenTrangThai"; this.lkHuongXuTri.Properties.ValueMember = "TrangThaiID"; this.lkHuongXuTri.Properties.PopupView = this.viewHuongXuTri;
            this.viewHuongXuTri.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colTrangThaiMa, this.colTrangThaiTen }); this.viewHuongXuTri.OptionsBehavior.Editable = false; this.viewHuongXuTri.OptionsView.ShowAutoFilterRow = true; this.viewHuongXuTri.OptionsView.ShowGroupPanel = false;
            this.colTrangThaiMa.Caption = "Mã trạng thái"; this.colTrangThaiMa.FieldName = "MaTrangThai"; this.colTrangThaiMa.Visible = true; this.colTrangThaiMa.VisibleIndex = 0; this.colTrangThaiMa.Width = 120;
            this.colTrangThaiTen.Caption = "Tên trạng thái"; this.colTrangThaiTen.FieldName = "TenTrangThai"; this.colTrangThaiTen.Visible = true; this.colTrangThaiTen.VisibleIndex = 1; this.colTrangThaiTen.Width = 200;

            this.lblNguoiBao.Location = new System.Drawing.Point(20, 93); this.lblNguoiBao.Text = "Người báo (*)";
            this.lkNguoiBao.Location = new System.Drawing.Point(140, 89); this.lkNguoiBao.Size = new System.Drawing.Size(360, 30); this.lkNguoiBao.Properties.DisplayMember = "HoTen"; this.lkNguoiBao.Properties.ValueMember = "NhanVienID"; this.lkNguoiBao.Properties.PopupView = this.viewNguoiBao;
            this.viewNguoiBao.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colNguoiBaoMa, this.colNguoiBaoTen, this.colNguoiBaoChucDanh }); this.viewNguoiBao.OptionsBehavior.Editable = false; this.viewNguoiBao.OptionsView.ShowAutoFilterRow = true; this.viewNguoiBao.OptionsView.ShowGroupPanel = false;
            this.colNguoiBaoMa.Caption = "Mã NV"; this.colNguoiBaoMa.FieldName = "MaNhanVien"; this.colNguoiBaoMa.Visible = true; this.colNguoiBaoMa.VisibleIndex = 0; this.colNguoiBaoMa.Width = 100;
            this.colNguoiBaoTen.Caption = "Họ tên"; this.colNguoiBaoTen.FieldName = "HoTen"; this.colNguoiBaoTen.Visible = true; this.colNguoiBaoTen.VisibleIndex = 1; this.colNguoiBaoTen.Width = 180;
            this.colNguoiBaoChucDanh.Caption = "Chức danh"; this.colNguoiBaoChucDanh.FieldName = "ChucDanh"; this.colNguoiBaoChucDanh.Visible = true; this.colNguoiBaoChucDanh.VisibleIndex = 2; this.colNguoiBaoChucDanh.Width = 150;

            this.lblNhanVienTiepNhan.Location = new System.Drawing.Point(520, 93); this.lblNhanVienTiepNhan.Text = "Nhân viên tiếp nhận (*)";
            this.lkNhanVienTiepNhan.Location = new System.Drawing.Point(685, 89); this.lkNhanVienTiepNhan.Size = new System.Drawing.Size(360, 30); this.lkNhanVienTiepNhan.Properties.DisplayMember = "HoTen"; this.lkNhanVienTiepNhan.Properties.ValueMember = "NhanVienID"; this.lkNhanVienTiepNhan.Properties.PopupView = this.viewNhanVienTiepNhan;
            this.viewNhanVienTiepNhan.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colTiepNhanMa, this.colTiepNhanTen, this.colTiepNhanChucDanh }); this.viewNhanVienTiepNhan.OptionsBehavior.Editable = false; this.viewNhanVienTiepNhan.OptionsView.ShowAutoFilterRow = true; this.viewNhanVienTiepNhan.OptionsView.ShowGroupPanel = false;
            this.colTiepNhanMa.Caption = "Mã NV"; this.colTiepNhanMa.FieldName = "MaNhanVien"; this.colTiepNhanMa.Visible = true; this.colTiepNhanMa.VisibleIndex = 0; this.colTiepNhanMa.Width = 100;
            this.colTiepNhanTen.Caption = "Họ tên"; this.colTiepNhanTen.FieldName = "HoTen"; this.colTiepNhanTen.Visible = true; this.colTiepNhanTen.VisibleIndex = 1; this.colTiepNhanTen.Width = 180;
            this.colTiepNhanChucDanh.Caption = "Chức danh"; this.colTiepNhanChucDanh.FieldName = "ChucDanh"; this.colTiepNhanChucDanh.Visible = true; this.colTiepNhanChucDanh.VisibleIndex = 2; this.colTiepNhanChucDanh.Width = 150;

            this.lblMoTa.Location = new System.Drawing.Point(20, 143); this.lblMoTa.Text = "Mô tả sự cố (*)";
            this.txtMoTa.Location = new System.Drawing.Point(140, 139); this.txtMoTa.Size = new System.Drawing.Size(520, 94);
            this.lblKetQua.Location = new System.Drawing.Point(680, 143); this.lblKetQua.Text = "Kết quả xử lý";
            this.txtKetQua.Location = new System.Drawing.Point(785, 139); this.txtKetQua.Size = new System.Drawing.Size(475, 94);
            this.lblGhiChu.Location = new System.Drawing.Point(20, 248); this.lblGhiChu.Text = "Ghi chú";
            this.txtGhiChu.Location = new System.Drawing.Point(140, 244); this.txtGhiChu.Size = new System.Drawing.Size(1120, 50);
            this.lblRecordStatus.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.lblRecordStatus.Appearance.ForeColor = System.Drawing.Color.SteelBlue; this.lblRecordStatus.Appearance.Options.UseFont = true; this.lblRecordStatus.Appearance.Options.UseForeColor = true; this.lblRecordStatus.Location = new System.Drawing.Point(20, 305); this.lblRecordStatus.Text = "Đang tạo phiếu sự cố mới";

            this.splitContent.Dock = System.Windows.Forms.DockStyle.Fill; this.splitContent.Horizontal = true; this.splitContent.IsSplitterFixed = false; this.splitContent.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.None; this.splitContent.SplitterPosition = 760; this.splitContent.Panel1.Controls.Add(this.pnlList); this.splitContent.Panel2.Controls.Add(this.attachmentPanel);
            this.pnlList.Dock = System.Windows.Forms.DockStyle.Fill; this.pnlList.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder; this.pnlList.Controls.Add(this.gridMain); this.pnlList.Controls.Add(this.pnlSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top; this.pnlSearch.Height = 52; this.pnlSearch.Controls.Add(this.lblSearch); this.pnlSearch.Controls.Add(this.txtSearch);
            this.lblSearch.Location = new System.Drawing.Point(12, 17); this.lblSearch.Text = "Tìm mã/Service Tag";
            this.txtSearch.Location = new System.Drawing.Point(145, 12); this.txtSearch.Size = new System.Drawing.Size(330, 30); this.txtSearch.Properties.NullValuePrompt = "Nhập mã thiết bị hoặc Service Tag"; this.txtSearch.EditValueChanged += new System.EventHandler(this.txtSearch_EditValueChanged);
            this.gridMain.Dock = System.Windows.Forms.DockStyle.Fill; this.gridMain.MainView = this.viewMain; this.gridMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewMain });
            this.viewMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colSoPhieu, this.colNgaySuCo, this.colMaThietBi, this.colTenThietBi, this.colHuongXuTri, this.colTrangThaiPhieu }); this.viewMain.OptionsBehavior.Editable = false; this.viewMain.OptionsBehavior.AutoPopulateColumns = false; this.viewMain.OptionsView.ShowAutoFilterRow = true; this.viewMain.OptionsView.ShowGroupPanel = false; this.viewMain.RowHeight = 28; this.viewMain.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.viewMain_FocusedRowChanged);
            this.colSoPhieu.Caption = "Số phiếu"; this.colSoPhieu.FieldName = "SoPhieu"; this.colSoPhieu.Visible = true; this.colSoPhieu.VisibleIndex = 0; this.colSoPhieu.Width = 110;
            this.colNgaySuCo.Caption = "Ngày sự cố"; this.colNgaySuCo.FieldName = "NgaySuCo"; this.colNgaySuCo.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm"; this.colNgaySuCo.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime; this.colNgaySuCo.Visible = true; this.colNgaySuCo.VisibleIndex = 1; this.colNgaySuCo.Width = 125;
            this.colMaThietBi.Caption = "Mã thiết bị"; this.colMaThietBi.FieldName = "MaThietBi"; this.colMaThietBi.Visible = true; this.colMaThietBi.VisibleIndex = 2; this.colMaThietBi.Width = 105;
            this.colTenThietBi.Caption = "Tên thiết bị"; this.colTenThietBi.FieldName = "TenThietBi"; this.colTenThietBi.Visible = true; this.colTenThietBi.VisibleIndex = 3; this.colTenThietBi.Width = 180;
            this.colHuongXuTri.Caption = "Hướng xử trí"; this.colHuongXuTri.FieldName = "HuongXuTri"; this.colHuongXuTri.Visible = true; this.colHuongXuTri.VisibleIndex = 4; this.colHuongXuTri.Width = 145;
            this.colTrangThaiPhieu.Caption = "Trạng thái"; this.colTrangThaiPhieu.FieldName = "TrangThaiPhieu"; this.colTrangThaiPhieu.Visible = true; this.colTrangThaiPhieu.VisibleIndex = 5; this.colTrangThaiPhieu.Width = 95;
            this.attachmentPanel.Dock = System.Windows.Forms.DockStyle.Fill;

            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom; this.pnlButtons.Height = 62; this.pnlButtons.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnNew, this.btnSave, this.btnConfirm, this.btnPrint, this.btnRefresh, this.btnClose });
            this.btnNew.Location = new System.Drawing.Point(320, 13); this.btnNew.Size = new System.Drawing.Size(110, 36); this.btnNew.Text = "Thêm mới"; this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            this.btnSave.Location = new System.Drawing.Point(440, 13); this.btnSave.Size = new System.Drawing.Size(110, 36); this.btnSave.Text = "Lưu"; this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnConfirm.Location = new System.Drawing.Point(560, 13); this.btnConfirm.Size = new System.Drawing.Size(110, 36); this.btnConfirm.Text = "Xác nhận"; this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            this.btnPrint.Location = new System.Drawing.Point(680, 13); this.btnPrint.Size = new System.Drawing.Size(110, 36); this.btnPrint.Text = "In phiếu"; this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            this.btnRefresh.Location = new System.Drawing.Point(800, 13); this.btnRefresh.Size = new System.Drawing.Size(110, 36); this.btnRefresh.Text = "Reload"; this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.btnClose.Location = new System.Drawing.Point(920, 13); this.btnClose.Size = new System.Drawing.Size(110, 36); this.btnClose.Text = "Đóng"; this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; this.ClientSize = new System.Drawing.Size(1420, 860); this.Controls.Add(this.splitMain); this.Controls.Add(this.pnlButtons); this.Font = new System.Drawing.Font("Segoe UI", 10F); this.MinimumSize = new System.Drawing.Size(1180, 760); this.Name = "frmSuCoThietBi"; this.Text = "Ghi nhận sự cố - hư hỏng"; this.Load += new System.EventHandler(this.frmSuCoThietBi_Load);

            ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel1)).EndInit(); this.splitMain.Panel1.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel2)).EndInit(); this.splitMain.Panel2.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit(); this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpInput)).EndInit(); this.grpInput.ResumeLayout(false); this.grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkThietBi.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.viewThietBi)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.lkNguoiBao.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.viewNguoiBao)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.lkNhanVienTiepNhan.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.viewNhanVienTiepNhan)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.lkHuongXuTri.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.viewHuongXuTri)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.dtNgay.Properties.CalendarTimeProperties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.dtNgay.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtMoTa.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtKetQua.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtGhiChu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContent.Panel1)).EndInit(); this.splitContent.Panel1.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.splitContent.Panel2)).EndInit(); this.splitContent.Panel2.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.splitContent)).EndInit(); this.splitContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlList)).EndInit(); this.pnlList.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.pnlSearch)).EndInit(); this.pnlSearch.ResumeLayout(false); this.pnlSearch.PerformLayout(); ((System.ComponentModel.ISupportInitialize)(this.txtSearch.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.gridMain)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.viewMain)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.pnlButtons)).EndInit(); this.pnlButtons.ResumeLayout(false); this.ResumeLayout(false);
        }
    }
}
