namespace ITAssetManagement.UI.Forms
{
    partial class frmGhiNhanViTri
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.SplitContainer splitRight;
        private DevExpress.XtraEditors.GroupControl grpInput;
        private DevExpress.XtraEditors.LabelControl lblScan;
        private DevExpress.XtraEditors.LabelControl lblNgay;
        private DevExpress.XtraEditors.LabelControl lblDonVi;
        private DevExpress.XtraEditors.LabelControl lblToaNha;
        private DevExpress.XtraEditors.LabelControl lblPhong;
        private DevExpress.XtraEditors.LabelControl lblViTri;
        private DevExpress.XtraEditors.LabelControl lblNguoiSuDung;
        private DevExpress.XtraEditors.LabelControl lblNhanVien;
        private DevExpress.XtraEditors.LabelControl lblGhiChu;
        private DevExpress.XtraEditors.LabelControl lblWarning;
        private DevExpress.XtraEditors.LabelControl lblMode;
        private DevExpress.XtraEditors.TextEdit txtScan;
        private DevExpress.XtraEditors.DateEdit dtNgay;
        private DevExpress.XtraEditors.SearchLookUpEdit lkDonVi;
        private DevExpress.XtraGrid.Views.Grid.GridView viewDonViLookup;
        private DevExpress.XtraGrid.Columns.GridColumn colDonViMa;
        private DevExpress.XtraGrid.Columns.GridColumn colDonViTen;
        private DevExpress.XtraGrid.Columns.GridColumn colDonViVietTat;
        private DevExpress.XtraEditors.SearchLookUpEdit lkToaNha;
        private DevExpress.XtraGrid.Views.Grid.GridView viewToaNhaLookup;
        private DevExpress.XtraGrid.Columns.GridColumn colToaNhaMa;
        private DevExpress.XtraGrid.Columns.GridColumn colToaNhaTen;
        private DevExpress.XtraEditors.SearchLookUpEdit lkPhong;
        private DevExpress.XtraGrid.Views.Grid.GridView viewPhongLookup;
        private DevExpress.XtraGrid.Columns.GridColumn colPhongMa;
        private DevExpress.XtraGrid.Columns.GridColumn colPhongTen;
        private DevExpress.XtraGrid.Columns.GridColumn colPhongToaNha;
        private DevExpress.XtraGrid.Columns.GridColumn colPhongDonVi;
        private DevExpress.XtraGrid.Columns.GridColumn colPhongDiaDiem;
        private DevExpress.XtraEditors.TextEdit txtViTri;
        private DevExpress.XtraEditors.SearchLookUpEdit lkNguoiSuDung;
        private DevExpress.XtraGrid.Views.Grid.GridView viewNguoiSuDungLookup;
        private DevExpress.XtraGrid.Columns.GridColumn colNguoiDungMa;
        private DevExpress.XtraGrid.Columns.GridColumn colNguoiDungTen;
        private DevExpress.XtraGrid.Columns.GridColumn colNguoiDungChucDanh;
        private DevExpress.XtraGrid.Columns.GridColumn colNguoiDungDonVi;
        private DevExpress.XtraEditors.SearchLookUpEdit lkNhanVien;
        private DevExpress.XtraGrid.Views.Grid.GridView viewNhanVienLookup;
        private DevExpress.XtraGrid.Columns.GridColumn colNhanVienMa;
        private DevExpress.XtraGrid.Columns.GridColumn colNhanVienTen;
        private DevExpress.XtraGrid.Columns.GridColumn colNhanVienChucDanh;
        private DevExpress.XtraGrid.Columns.GridColumn colNhanVienDonVi;
        private DevExpress.XtraEditors.MemoEdit txtGhiChu;

        private DevExpress.XtraEditors.GroupControl grpItems;
        private DevExpress.XtraGrid.GridControl gridItems;
        private DevExpress.XtraGrid.Views.Grid.GridView viewItems;
        private DevExpress.XtraGrid.Columns.GridColumn colItemMa;
        private DevExpress.XtraGrid.Columns.GridColumn colItemTen;
        private DevExpress.XtraGrid.Columns.GridColumn colItemServiceTag;
        private DevExpress.XtraGrid.Columns.GridColumn colItemNgayNhap;

        private DevExpress.XtraEditors.GroupControl grpRecords;
        private DevExpress.XtraEditors.PanelControl pnlSearch;
        private DevExpress.XtraEditors.LabelControl lblSearch;
        private DevExpress.XtraEditors.TextEdit txtSearch;
        private DevExpress.XtraGrid.GridControl gridMain;
        private DevExpress.XtraGrid.Views.Grid.GridView viewMain;
        private DevExpress.XtraGrid.Columns.GridColumn colPhieuSo;
        private DevExpress.XtraGrid.Columns.GridColumn colPhieuNgay;
        private DevExpress.XtraGrid.Columns.GridColumn colPhieuDonVi;
        private DevExpress.XtraGrid.Columns.GridColumn colPhieuToaNha;
        private DevExpress.XtraGrid.Columns.GridColumn colPhieuPhong;
        private DevExpress.XtraGrid.Columns.GridColumn colPhieuViTri;
        private DevExpress.XtraGrid.Columns.GridColumn colPhieuNguoiDung;
        private DevExpress.XtraGrid.Columns.GridColumn colPhieuNhanVien;
        private DevExpress.XtraGrid.Columns.GridColumn colPhieuTrangThai;

        private DevExpress.XtraEditors.PanelControl pnlButtons;
        private DevExpress.XtraEditors.SimpleButton btnNew;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnConfirm;
        private DevExpress.XtraEditors.SimpleButton btnImport;
        private DevExpress.XtraEditors.SimpleButton btnPrintLabels;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.SimpleButton btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.splitRight = new System.Windows.Forms.SplitContainer();
            this.grpInput = new DevExpress.XtraEditors.GroupControl();
            this.lblScan = new DevExpress.XtraEditors.LabelControl();
            this.lblNgay = new DevExpress.XtraEditors.LabelControl();
            this.lblDonVi = new DevExpress.XtraEditors.LabelControl();
            this.lblToaNha = new DevExpress.XtraEditors.LabelControl();
            this.lblPhong = new DevExpress.XtraEditors.LabelControl();
            this.lblViTri = new DevExpress.XtraEditors.LabelControl();
            this.lblNguoiSuDung = new DevExpress.XtraEditors.LabelControl();
            this.lblNhanVien = new DevExpress.XtraEditors.LabelControl();
            this.lblGhiChu = new DevExpress.XtraEditors.LabelControl();
            this.lblWarning = new DevExpress.XtraEditors.LabelControl();
            this.lblMode = new DevExpress.XtraEditors.LabelControl();
            this.txtScan = new DevExpress.XtraEditors.TextEdit();
            this.dtNgay = new DevExpress.XtraEditors.DateEdit();
            this.lkDonVi = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewDonViLookup = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colDonViMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDonViTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDonViVietTat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lkToaNha = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewToaNhaLookup = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colToaNhaMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colToaNhaTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lkPhong = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewPhongLookup = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colPhongMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhongTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhongToaNha = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhongDonVi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhongDiaDiem = new DevExpress.XtraGrid.Columns.GridColumn();
            this.txtViTri = new DevExpress.XtraEditors.TextEdit();
            this.lkNguoiSuDung = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewNguoiSuDungLookup = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNguoiDungMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNguoiDungTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNguoiDungChucDanh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNguoiDungDonVi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lkNhanVien = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewNhanVienLookup = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNhanVienMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNhanVienTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNhanVienChucDanh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNhanVienDonVi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.txtGhiChu = new DevExpress.XtraEditors.MemoEdit();
            this.grpItems = new DevExpress.XtraEditors.GroupControl();
            this.gridItems = new DevExpress.XtraGrid.GridControl();
            this.viewItems = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colItemMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colItemTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colItemServiceTag = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colItemNgayNhap = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grpRecords = new DevExpress.XtraEditors.GroupControl();
            this.gridMain = new DevExpress.XtraGrid.GridControl();
            this.viewMain = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colPhieuSo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhieuNgay = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhieuDonVi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhieuToaNha = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhieuPhong = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhieuViTri = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhieuNguoiDung = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhieuNhanVien = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhieuTrangThai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlSearch = new DevExpress.XtraEditors.PanelControl();
            this.lblSearch = new DevExpress.XtraEditors.LabelControl();
            this.txtSearch = new DevExpress.XtraEditors.TextEdit();
            this.pnlButtons = new DevExpress.XtraEditors.PanelControl();
            this.btnNew = new DevExpress.XtraEditors.SimpleButton();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnConfirm = new DevExpress.XtraEditors.SimpleButton();
            this.btnImport = new DevExpress.XtraEditors.SimpleButton();
            this.btnPrintLabels = new DevExpress.XtraEditors.SimpleButton();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).BeginInit();
            this.splitRight.Panel1.SuspendLayout();
            this.splitRight.Panel2.SuspendLayout();
            this.splitRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpInput)).BeginInit();
            this.grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtScan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtNgay.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtNgay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkDonVi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewDonViLookup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkToaNha.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewToaNhaLookup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkPhong.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewPhongLookup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtViTri.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkNguoiSuDung.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewNguoiSuDungLookup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkNhanVien.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewNhanVienLookup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGhiChu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpItems)).BeginInit();
            this.grpItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpRecords)).BeginInit();
            this.grpRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSearch)).BeginInit();
            this.pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSearch.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlButtons)).BeginInit();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
            //
            // splitMain
            //
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.splitMain.Location = new System.Drawing.Point(0, 0);
            this.splitMain.Name = "splitMain";
            this.splitMain.Panel1.Controls.Add(this.grpRecords);
            this.splitMain.Panel1MinSize = 300;
            this.splitMain.Panel2.Controls.Add(this.splitRight);
            this.splitMain.Panel2MinSize = 650;
            this.splitMain.Size = new System.Drawing.Size(1280, 758);
            this.splitMain.SplitterDistance = 385;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 0;
            //
            // splitRight
            //
            this.splitRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitRight.Location = new System.Drawing.Point(0, 0);
            this.splitRight.Name = "splitRight";
            this.splitRight.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitRight.Panel1.Controls.Add(this.grpInput);
            this.splitRight.Panel1MinSize = 300;
            this.splitRight.Panel2.Controls.Add(this.grpItems);
            this.splitRight.Panel2MinSize = 220;
            this.splitRight.Size = new System.Drawing.Size(889, 758);
            this.splitRight.SplitterDistance = 330;
            this.splitRight.SplitterWidth = 6;
            this.splitRight.TabIndex = 0;
            //
            // grpInput
            //
            this.grpInput.Controls.Add(this.lblScan);
            this.grpInput.Controls.Add(this.lblNgay);
            this.grpInput.Controls.Add(this.lblDonVi);
            this.grpInput.Controls.Add(this.lblToaNha);
            this.grpInput.Controls.Add(this.lblPhong);
            this.grpInput.Controls.Add(this.lblViTri);
            this.grpInput.Controls.Add(this.lblNguoiSuDung);
            this.grpInput.Controls.Add(this.lblNhanVien);
            this.grpInput.Controls.Add(this.lblGhiChu);
            this.grpInput.Controls.Add(this.lblWarning);
            this.grpInput.Controls.Add(this.lblMode);
            this.grpInput.Controls.Add(this.txtScan);
            this.grpInput.Controls.Add(this.dtNgay);
            this.grpInput.Controls.Add(this.lkDonVi);
            this.grpInput.Controls.Add(this.lkToaNha);
            this.grpInput.Controls.Add(this.lkPhong);
            this.grpInput.Controls.Add(this.txtViTri);
            this.grpInput.Controls.Add(this.lkNguoiSuDung);
            this.grpInput.Controls.Add(this.lkNhanVien);
            this.grpInput.Controls.Add(this.txtGhiChu);
            this.grpInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpInput.Location = new System.Drawing.Point(0, 0);
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new System.Drawing.Size(889, 330);
            this.grpInput.TabIndex = 0;
            this.grpInput.Text = "Thông tin ghi nhận vị trí";
            //
            // lblMode
            //
            this.lblMode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMode.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblMode.Appearance.Options.UseFont = true;
            this.lblMode.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblMode.Location = new System.Drawing.Point(500, 31);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(371, 20);
            this.lblMode.Text = "CHẾ ĐỘ: TẠO PHIẾU MỚI";
            this.lblMode.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            //
            // lblScan
            //
            this.lblScan.Location = new System.Drawing.Point(18, 32);
            this.lblScan.Name = "lblScan";
            this.lblScan.Size = new System.Drawing.Size(188, 16);
            this.lblScan.Text = "Mã thiết bị / Service Tag (*)";
            //
            // txtScan
            //
            this.txtScan.Location = new System.Drawing.Point(18, 53);
            this.txtScan.Name = "txtScan";
            this.txtScan.Properties.NullValuePrompt = "Quét hoặc nhập mã rồi nhấn Enter";
            this.txtScan.Size = new System.Drawing.Size(270, 24);
            this.txtScan.TabIndex = 0;
            this.txtScan.ToolTip = "Quét Service Tag hoặc mã thiết bị";
            this.txtScan.Validated += new System.EventHandler(this.txtScan_Validated);
            this.txtScan.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtScan_KeyDown);
            //
            // lblNgay
            //
            this.lblNgay.Location = new System.Drawing.Point(305, 32);
            this.lblNgay.Name = "lblNgay";
            this.lblNgay.Size = new System.Drawing.Size(105, 16);
            this.lblNgay.Text = "Ngày ghi nhận (*)";
            //
            // dtNgay
            //
            this.dtNgay.EditValue = null;
            this.dtNgay.Location = new System.Drawing.Point(305, 53);
            this.dtNgay.Name = "dtNgay";
            this.dtNgay.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtNgay.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtNgay.Properties.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.dtNgay.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtNgay.Properties.EditFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.dtNgay.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtNgay.Properties.Mask.EditMask = "dd/MM/yyyy HH:mm";
            this.dtNgay.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.dtNgay.Size = new System.Drawing.Size(180, 24);
            this.dtNgay.TabIndex = 1;
            //
            // lblDonVi
            //
            this.lblDonVi.Location = new System.Drawing.Point(18, 91);
            this.lblDonVi.Name = "lblDonVi";
            this.lblDonVi.Size = new System.Drawing.Size(91, 16);
            this.lblDonVi.Text = "Khoa/phòng (*)";
            //
            // lkDonVi
            //
            this.lkDonVi.Location = new System.Drawing.Point(18, 112);
            this.lkDonVi.Name = "lkDonVi";
            this.lkDonVi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkDonVi.Properties.PopupView = this.viewDonViLookup;
            this.lkDonVi.Size = new System.Drawing.Size(270, 24);
            this.lkDonVi.TabIndex = 2;
            //
            // viewDonViLookup
            //
            this.viewDonViLookup.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                this.colDonViMa,
                this.colDonViTen,
                this.colDonViVietTat});
            this.viewDonViLookup.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.viewDonViLookup.Name = "viewDonViLookup";
            this.viewDonViLookup.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewDonViLookup.OptionsView.ShowAutoFilterRow = true;
            this.viewDonViLookup.OptionsView.ShowGroupPanel = false;
            //
            // colDonViMa
            //
            this.colDonViMa.Caption = "Mã đơn vị";
            this.colDonViMa.FieldName = "MaDonVi";
            this.colDonViMa.Name = "colDonViMa";
            this.colDonViMa.Visible = true;
            this.colDonViMa.VisibleIndex = 0;
            this.colDonViMa.Width = 100;
            //
            // colDonViTen
            //
            this.colDonViTen.Caption = "Tên khoa/phòng";
            this.colDonViTen.FieldName = "TenDonVi";
            this.colDonViTen.Name = "colDonViTen";
            this.colDonViTen.Visible = true;
            this.colDonViTen.VisibleIndex = 1;
            this.colDonViTen.Width = 260;
            //
            // colDonViVietTat
            //
            this.colDonViVietTat.Caption = "Tên viết tắt";
            this.colDonViVietTat.FieldName = "TenVietTat";
            this.colDonViVietTat.Name = "colDonViVietTat";
            this.colDonViVietTat.Visible = true;
            this.colDonViVietTat.VisibleIndex = 2;
            this.colDonViVietTat.Width = 120;
            //
            // lblToaNha
            //
            this.lblToaNha.Location = new System.Drawing.Point(305, 91);
            this.lblToaNha.Name = "lblToaNha";
            this.lblToaNha.Size = new System.Drawing.Size(78, 16);
            this.lblToaNha.Text = "Tầng / tòa nhà (*)";
            //
            // lkToaNha
            //
            this.lkToaNha.Location = new System.Drawing.Point(305, 112);
            this.lkToaNha.Name = "lkToaNha";
            this.lkToaNha.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkToaNha.Properties.PopupView = this.viewToaNhaLookup;
            this.lkToaNha.Size = new System.Drawing.Size(220, 24);
            this.lkToaNha.TabIndex = 3;
            //
            // viewToaNhaLookup
            //
            this.viewToaNhaLookup.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                this.colToaNhaMa,
                this.colToaNhaTen});
            this.viewToaNhaLookup.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.viewToaNhaLookup.Name = "viewToaNhaLookup";
            this.viewToaNhaLookup.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewToaNhaLookup.OptionsView.ShowAutoFilterRow = true;
            this.viewToaNhaLookup.OptionsView.ShowGroupPanel = false;
            //
            // colToaNhaMa
            //
            this.colToaNhaMa.Caption = "Mã tòa nhà";
            this.colToaNhaMa.FieldName = "MaToaNha";
            this.colToaNhaMa.Name = "colToaNhaMa";
            this.colToaNhaMa.Visible = true;
            this.colToaNhaMa.VisibleIndex = 0;
            this.colToaNhaMa.Width = 110;
            //
            // colToaNhaTen
            //
            this.colToaNhaTen.Caption = "Tầng / tòa nhà";
            this.colToaNhaTen.FieldName = "TenToaNha";
            this.colToaNhaTen.Name = "colToaNhaTen";
            this.colToaNhaTen.Visible = true;
            this.colToaNhaTen.VisibleIndex = 1;
            this.colToaNhaTen.Width = 240;
            //
            // lblPhong
            //
            this.lblPhong.Location = new System.Drawing.Point(542, 91);
            this.lblPhong.Name = "lblPhong";
            this.lblPhong.Size = new System.Drawing.Size(59, 16);
            this.lblPhong.Text = "Phòng / vị trí lắp (*)";
            //
            // lkPhong
            //
            this.lkPhong.Location = new System.Drawing.Point(542, 112);
            this.lkPhong.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.lkPhong.Name = "lkPhong";
            this.lkPhong.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkPhong.Properties.PopupView = this.viewPhongLookup;
            this.lkPhong.Size = new System.Drawing.Size(330, 24);
            this.lkPhong.TabIndex = 4;
            //
            // viewPhongLookup
            //
            this.viewPhongLookup.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                this.colPhongMa,
                this.colPhongTen,
                this.colPhongToaNha,
                this.colPhongDonVi,
                this.colPhongDiaDiem});
            this.viewPhongLookup.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.viewPhongLookup.Name = "viewPhongLookup";
            this.viewPhongLookup.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewPhongLookup.OptionsView.ShowAutoFilterRow = true;
            this.viewPhongLookup.OptionsView.ShowGroupPanel = false;
            //
            // colPhongMa
            //
            this.colPhongMa.Caption = "Mã phòng";
            this.colPhongMa.FieldName = "MaPhong";
            this.colPhongMa.Name = "colPhongMa";
            this.colPhongMa.Visible = true;
            this.colPhongMa.VisibleIndex = 0;
            this.colPhongMa.Width = 100;
            //
            // colPhongTen
            //
            this.colPhongTen.Caption = "Tên phòng";
            this.colPhongTen.FieldName = "TenPhong";
            this.colPhongTen.Name = "colPhongTen";
            this.colPhongTen.Visible = true;
            this.colPhongTen.VisibleIndex = 1;
            this.colPhongTen.Width = 180;
            //
            // colPhongToaNha
            //
            this.colPhongToaNha.Caption = "Tòa nhà";
            this.colPhongToaNha.FieldName = "TenToaNha";
            this.colPhongToaNha.Name = "colPhongToaNha";
            this.colPhongToaNha.Visible = true;
            this.colPhongToaNha.VisibleIndex = 2;
            this.colPhongToaNha.Width = 150;
            //
            // colPhongDonVi
            //
            this.colPhongDonVi.Caption = "Khoa/phòng";
            this.colPhongDonVi.FieldName = "TenDonVi";
            this.colPhongDonVi.Name = "colPhongDonVi";
            this.colPhongDonVi.Visible = true;
            this.colPhongDonVi.VisibleIndex = 3;
            this.colPhongDonVi.Width = 190;
            //
            // colPhongDiaDiem
            //
            this.colPhongDiaDiem.Caption = "Địa điểm";
            this.colPhongDiaDiem.FieldName = "DiaDiem";
            this.colPhongDiaDiem.Name = "colPhongDiaDiem";
            this.colPhongDiaDiem.Visible = true;
            this.colPhongDiaDiem.VisibleIndex = 4;
            this.colPhongDiaDiem.Width = 160;
            //
            // lblViTri
            //
            this.lblViTri.Location = new System.Drawing.Point(18, 150);
            this.lblViTri.Name = "lblViTri";
            this.lblViTri.Size = new System.Drawing.Size(120, 16);
            this.lblViTri.Text = "Vị trí lắp máy (*)";
            //
            // txtViTri
            //
            this.txtViTri.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtViTri.Location = new System.Drawing.Point(18, 171);
            this.txtViTri.Name = "txtViTri";
            this.txtViTri.Properties.NullValuePrompt = "Ví dụ: bàn số 2, góc trái cửa ra vào...";
            this.txtViTri.Size = new System.Drawing.Size(400, 24);
            this.txtViTri.TabIndex = 5;
            //
            // lblNguoiSuDung
            //
            this.lblNguoiSuDung.Location = new System.Drawing.Point(435, 150);
            this.lblNguoiSuDung.Name = "lblNguoiSuDung";
            this.lblNguoiSuDung.Size = new System.Drawing.Size(116, 16);
            this.lblNguoiSuDung.Text = "Người sử dụng (*)";
            //
            // lkNguoiSuDung
            //
            this.lkNguoiSuDung.Location = new System.Drawing.Point(435, 171);
            this.lkNguoiSuDung.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.lkNguoiSuDung.Name = "lkNguoiSuDung";
            this.lkNguoiSuDung.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkNguoiSuDung.Properties.PopupView = this.viewNguoiSuDungLookup;
            this.lkNguoiSuDung.Size = new System.Drawing.Size(400, 24);
            this.lkNguoiSuDung.TabIndex = 6;
            //
            // viewNguoiSuDungLookup
            //
            this.viewNguoiSuDungLookup.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                this.colNguoiDungMa,
                this.colNguoiDungTen,
                this.colNguoiDungChucDanh,
                this.colNguoiDungDonVi});
            this.viewNguoiSuDungLookup.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.viewNguoiSuDungLookup.Name = "viewNguoiSuDungLookup";
            this.viewNguoiSuDungLookup.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewNguoiSuDungLookup.OptionsView.ShowAutoFilterRow = true;
            this.viewNguoiSuDungLookup.OptionsView.ShowGroupPanel = false;
            //
            // colNguoiDungMa
            //
            this.colNguoiDungMa.Caption = "Mã nhân viên";
            this.colNguoiDungMa.FieldName = "MaNhanVien";
            this.colNguoiDungMa.Name = "colNguoiDungMa";
            this.colNguoiDungMa.Visible = true;
            this.colNguoiDungMa.VisibleIndex = 0;
            this.colNguoiDungMa.Width = 100;
            //
            // colNguoiDungTen
            //
            this.colNguoiDungTen.Caption = "Họ tên";
            this.colNguoiDungTen.FieldName = "HoTen";
            this.colNguoiDungTen.Name = "colNguoiDungTen";
            this.colNguoiDungTen.Visible = true;
            this.colNguoiDungTen.VisibleIndex = 1;
            this.colNguoiDungTen.Width = 190;
            //
            // colNguoiDungChucDanh
            //
            this.colNguoiDungChucDanh.Caption = "Chức danh";
            this.colNguoiDungChucDanh.FieldName = "ChucDanh";
            this.colNguoiDungChucDanh.Name = "colNguoiDungChucDanh";
            this.colNguoiDungChucDanh.Visible = true;
            this.colNguoiDungChucDanh.VisibleIndex = 2;
            this.colNguoiDungChucDanh.Width = 160;
            //
            // colNguoiDungDonVi
            //
            this.colNguoiDungDonVi.Caption = "Đơn vị chính";
            this.colNguoiDungDonVi.FieldName = "DonViChinh";
            this.colNguoiDungDonVi.Name = "colNguoiDungDonVi";
            this.colNguoiDungDonVi.Visible = true;
            this.colNguoiDungDonVi.VisibleIndex = 3;
            this.colNguoiDungDonVi.Width = 180;
            //
            // lblNhanVien
            //
            this.lblNhanVien.Location = new System.Drawing.Point(18, 209);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(147, 16);
            this.lblNhanVien.Text = "Nhân viên ghi nhận (*)";
            //
            // lkNhanVien
            //
            this.lkNhanVien.Location = new System.Drawing.Point(18, 230);
            this.lkNhanVien.Name = "lkNhanVien";
            this.lkNhanVien.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkNhanVien.Properties.PopupView = this.viewNhanVienLookup;
            this.lkNhanVien.Size = new System.Drawing.Size(400, 24);
            this.lkNhanVien.TabIndex = 7;
            //
            // viewNhanVienLookup
            //
            this.viewNhanVienLookup.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                this.colNhanVienMa,
                this.colNhanVienTen,
                this.colNhanVienChucDanh,
                this.colNhanVienDonVi});
            this.viewNhanVienLookup.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.viewNhanVienLookup.Name = "viewNhanVienLookup";
            this.viewNhanVienLookup.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewNhanVienLookup.OptionsView.ShowAutoFilterRow = true;
            this.viewNhanVienLookup.OptionsView.ShowGroupPanel = false;
            //
            // colNhanVienMa
            //
            this.colNhanVienMa.Caption = "Mã nhân viên";
            this.colNhanVienMa.FieldName = "MaNhanVien";
            this.colNhanVienMa.Name = "colNhanVienMa";
            this.colNhanVienMa.Visible = true;
            this.colNhanVienMa.VisibleIndex = 0;
            this.colNhanVienMa.Width = 100;
            //
            // colNhanVienTen
            //
            this.colNhanVienTen.Caption = "Họ tên";
            this.colNhanVienTen.FieldName = "HoTen";
            this.colNhanVienTen.Name = "colNhanVienTen";
            this.colNhanVienTen.Visible = true;
            this.colNhanVienTen.VisibleIndex = 1;
            this.colNhanVienTen.Width = 190;
            //
            // colNhanVienChucDanh
            //
            this.colNhanVienChucDanh.Caption = "Chức danh";
            this.colNhanVienChucDanh.FieldName = "ChucDanh";
            this.colNhanVienChucDanh.Name = "colNhanVienChucDanh";
            this.colNhanVienChucDanh.Visible = true;
            this.colNhanVienChucDanh.VisibleIndex = 2;
            this.colNhanVienChucDanh.Width = 160;
            //
            // colNhanVienDonVi
            //
            this.colNhanVienDonVi.Caption = "Đơn vị chính";
            this.colNhanVienDonVi.FieldName = "DonViChinh";
            this.colNhanVienDonVi.Name = "colNhanVienDonVi";
            this.colNhanVienDonVi.Visible = true;
            this.colNhanVienDonVi.VisibleIndex = 3;
            this.colNhanVienDonVi.Width = 180;
            //
            // lblGhiChu
            //
            this.lblGhiChu.Location = new System.Drawing.Point(435, 209);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(47, 16);
            this.lblGhiChu.Text = "Ghi chú";
            //
            // txtGhiChu
            //
            this.txtGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGhiChu.Location = new System.Drawing.Point(435, 230);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(437, 50);
            this.txtGhiChu.TabIndex = 8;
            //
            // lblWarning
            //
            this.lblWarning.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWarning.Appearance.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblWarning.Appearance.Options.UseForeColor = true;
            this.lblWarning.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblWarning.Location = new System.Drawing.Point(18, 294);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new System.Drawing.Size(853, 22);
            this.lblWarning.Text = "Thông tin cảnh báo vị trí";
            //
            // grpItems
            //
            this.grpItems.Controls.Add(this.gridItems);
            this.grpItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpItems.Location = new System.Drawing.Point(0, 0);
            this.grpItems.Name = "grpItems";
            this.grpItems.Size = new System.Drawing.Size(889, 422);
            this.grpItems.TabIndex = 1;
            this.grpItems.Text = "Danh sách thiết bị quét - check chọn dòng cần in nhãn";
            //
            // gridItems
            //
            this.gridItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridItems.Location = new System.Drawing.Point(2, 28);
            this.gridItems.MainView = this.viewItems;
            this.gridItems.Name = "gridItems";
            this.gridItems.Size = new System.Drawing.Size(885, 392);
            this.gridItems.TabIndex = 0;
            this.gridItems.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
                this.viewItems});
            //
            // viewItems
            //
            this.viewItems.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                this.colItemMa,
                this.colItemTen,
                this.colItemServiceTag,
                this.colItemNgayNhap});
            this.viewItems.GridControl = this.gridItems;
            this.viewItems.Name = "viewItems";
            this.viewItems.OptionsBehavior.Editable = false;
            this.viewItems.OptionsSelection.MultiSelect = true;
            this.viewItems.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            this.viewItems.OptionsView.ShowAutoFilterRow = true;
            this.viewItems.OptionsView.ShowGroupPanel = false;
            //
            // colItemMa
            //
            this.colItemMa.Caption = "Mã thiết bị";
            this.colItemMa.FieldName = "MaThietBi";
            this.colItemMa.Name = "colItemMa";
            this.colItemMa.Visible = true;
            this.colItemMa.VisibleIndex = 0;
            this.colItemMa.Width = 130;
            //
            // colItemTen
            //
            this.colItemTen.Caption = "Tên thiết bị";
            this.colItemTen.FieldName = "TenThietBi";
            this.colItemTen.Name = "colItemTen";
            this.colItemTen.Visible = true;
            this.colItemTen.VisibleIndex = 1;
            this.colItemTen.Width = 330;
            //
            // colItemServiceTag
            //
            this.colItemServiceTag.Caption = "Service Tag";
            this.colItemServiceTag.FieldName = "ServiceTag";
            this.colItemServiceTag.Name = "colItemServiceTag";
            this.colItemServiceTag.Visible = true;
            this.colItemServiceTag.VisibleIndex = 2;
            this.colItemServiceTag.Width = 220;
            //
            // colItemNgayNhap
            //
            this.colItemNgayNhap.Caption = "Ngày nhập kho";
            this.colItemNgayNhap.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.colItemNgayNhap.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colItemNgayNhap.FieldName = "NgayNhapKho";
            this.colItemNgayNhap.Name = "colItemNgayNhap";
            this.colItemNgayNhap.Visible = true;
            this.colItemNgayNhap.VisibleIndex = 3;
            this.colItemNgayNhap.Width = 120;
            //
            // grpRecords
            //
            this.grpRecords.Controls.Add(this.gridMain);
            this.grpRecords.Controls.Add(this.pnlSearch);
            this.grpRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRecords.Location = new System.Drawing.Point(0, 0);
            this.grpRecords.Name = "grpRecords";
            this.grpRecords.Size = new System.Drawing.Size(385, 758);
            this.grpRecords.TabIndex = 2;
            this.grpRecords.Text = "Danh sách phiếu ghi nhận vị trí";
            //
            // pnlSearch
            //
            this.pnlSearch.Controls.Add(this.lblSearch);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(2, 28);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(381, 74);
            this.pnlSearch.TabIndex = 0;
            //
            // lblSearch
            //
            this.lblSearch.Location = new System.Drawing.Point(12, 12);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(113, 16);
            this.lblSearch.Text = "Số phiếu / Service Tag";
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(12, 36);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Properties.NullValuePrompt = "Nhập số phiếu, mã thiết bị hoặc Service Tag";
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Size = new System.Drawing.Size(357, 24);
            this.txtSearch.TabIndex = 0;
            //
            // gridMain
            //
            this.gridMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMain.Location = new System.Drawing.Point(2, 102);
            this.gridMain.MainView = this.viewMain;
            this.gridMain.Name = "gridMain";
            this.gridMain.Size = new System.Drawing.Size(381, 654);
            this.gridMain.TabIndex = 1;
            this.gridMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
                this.viewMain});
            //
            // viewMain
            //
            this.viewMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                this.colPhieuSo,
                this.colPhieuNgay,
                this.colPhieuDonVi,
                this.colPhieuToaNha,
                this.colPhieuPhong,
                this.colPhieuViTri,
                this.colPhieuNguoiDung,
                this.colPhieuNhanVien,
                this.colPhieuTrangThai});
            this.viewMain.GridControl = this.gridMain;
            this.viewMain.Name = "viewMain";
            this.viewMain.OptionsBehavior.AutoPopulateColumns = false;
            this.viewMain.OptionsBehavior.Editable = false;
            this.viewMain.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewMain.OptionsView.ShowAutoFilterRow = true;
            this.viewMain.OptionsView.ShowGroupPanel = false;
            //
            // colPhieuSo
            //
            this.colPhieuSo.Caption = "Số phiếu";
            this.colPhieuSo.FieldName = "SoPhieu";
            this.colPhieuSo.Name = "colPhieuSo";
            this.colPhieuSo.Visible = true;
            this.colPhieuSo.VisibleIndex = 0;
            this.colPhieuSo.Width = 100;
            //
            // colPhieuNgay
            //
            this.colPhieuNgay.Caption = "Ngày ghi nhận";
            this.colPhieuNgay.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.colPhieuNgay.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colPhieuNgay.FieldName = "NgayGhiNhan";
            this.colPhieuNgay.Name = "colPhieuNgay";
            this.colPhieuNgay.Visible = true;
            this.colPhieuNgay.VisibleIndex = 1;
            this.colPhieuNgay.Width = 110;
            //
            // colPhieuDonVi
            //
            this.colPhieuDonVi.Caption = "Khoa/phòng";
            this.colPhieuDonVi.FieldName = "TenDonVi";
            this.colPhieuDonVi.Name = "colPhieuDonVi";
            this.colPhieuDonVi.Visible = true;
            this.colPhieuDonVi.VisibleIndex = 2;
            this.colPhieuDonVi.Width = 145;
            //
            // colPhieuToaNha
            //
            this.colPhieuToaNha.Caption = "Tòa nhà";
            this.colPhieuToaNha.FieldName = "TenToaNha";
            this.colPhieuToaNha.Name = "colPhieuToaNha";
            this.colPhieuToaNha.Visible = false;
            this.colPhieuToaNha.VisibleIndex = -1;
            this.colPhieuToaNha.Width = 120;
            //
            // colPhieuPhong
            //
            this.colPhieuPhong.Caption = "Phòng";
            this.colPhieuPhong.FieldName = "TenPhong";
            this.colPhieuPhong.Name = "colPhieuPhong";
            this.colPhieuPhong.Visible = true;
            this.colPhieuPhong.VisibleIndex = 3;
            this.colPhieuPhong.Width = 105;
            //
            // colPhieuViTri
            //
            this.colPhieuViTri.Caption = "Vị trí lắp máy";
            this.colPhieuViTri.FieldName = "ViTriLapMay";
            this.colPhieuViTri.Name = "colPhieuViTri";
            this.colPhieuViTri.Visible = false;
            this.colPhieuViTri.VisibleIndex = -1;
            this.colPhieuViTri.Width = 180;
            //
            // colPhieuNguoiDung
            //
            this.colPhieuNguoiDung.Caption = "Người sử dụng";
            this.colPhieuNguoiDung.FieldName = "NguoiSuDung";
            this.colPhieuNguoiDung.Name = "colPhieuNguoiDung";
            this.colPhieuNguoiDung.Visible = false;
            this.colPhieuNguoiDung.VisibleIndex = -1;
            this.colPhieuNguoiDung.Width = 160;
            //
            // colPhieuNhanVien
            //
            this.colPhieuNhanVien.Caption = "Nhân viên ghi nhận";
            this.colPhieuNhanVien.FieldName = "NhanVienGhiNhan";
            this.colPhieuNhanVien.Name = "colPhieuNhanVien";
            this.colPhieuNhanVien.Visible = false;
            this.colPhieuNhanVien.VisibleIndex = -1;
            this.colPhieuNhanVien.Width = 160;
            //
            // colPhieuTrangThai
            //
            this.colPhieuTrangThai.Caption = "Trạng thái";
            this.colPhieuTrangThai.FieldName = "TrangThaiPhieu";
            this.colPhieuTrangThai.Name = "colPhieuTrangThai";
            this.colPhieuTrangThai.Visible = true;
            this.colPhieuTrangThai.VisibleIndex = 4;
            this.colPhieuTrangThai.Width = 90;
            //
            // pnlButtons
            //
            this.pnlButtons.Controls.Add(this.btnNew);
            this.pnlButtons.Controls.Add(this.btnSave);
            this.pnlButtons.Controls.Add(this.btnConfirm);
            this.pnlButtons.Controls.Add(this.btnImport);
            this.pnlButtons.Controls.Add(this.btnPrintLabels);
            this.pnlButtons.Controls.Add(this.btnRefresh);
            this.pnlButtons.Controls.Add(this.btnClose);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(0, 758);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(1280, 62);
            this.pnlButtons.TabIndex = 3;
            //
            // btnNew
            //
            this.btnNew.Location = new System.Drawing.Point(170, 13);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(105, 34);
            this.btnNew.TabIndex = 0;
            this.btnNew.Text = "Thêm mới";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(285, 13);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(105, 34);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Lưu phiếu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnConfirm
            //
            this.btnConfirm.Location = new System.Drawing.Point(400, 13);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(105, 34);
            this.btnConfirm.TabIndex = 2;
            this.btnConfirm.Text = "Xác nhận";
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            //
            // btnImport
            //
            this.btnImport.Location = new System.Drawing.Point(515, 13);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(165, 34);
            this.btnImport.TabIndex = 3;
            this.btnImport.Text = "Chuyển phiếu cấp phát";
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            //
            // btnPrintLabels
            //
            this.btnPrintLabels.Location = new System.Drawing.Point(690, 13);
            this.btnPrintLabels.Name = "btnPrintLabels";
            this.btnPrintLabels.Size = new System.Drawing.Size(135, 34);
            this.btnPrintLabels.TabIndex = 4;
            this.btnPrintLabels.Text = "In nhãn đã chọn";
            this.btnPrintLabels.Click += new System.EventHandler(this.btnPrintLabels_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(835, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(105, 34);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Tải lại";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // btnClose
            //
            this.btnClose.Location = new System.Drawing.Point(950, 13);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(105, 34);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Đóng";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // frmGhiNhanViTri
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 820);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlButtons);
            this.MinimumSize = new System.Drawing.Size(1120, 760);
            this.Name = "frmGhiNhanViTri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ghi nhận vị trí thiết bị";
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.splitRight.Panel1.ResumeLayout(false);
            this.splitRight.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).EndInit();
            this.splitRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpInput)).EndInit();
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtScan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtNgay.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtNgay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkDonVi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewDonViLookup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkToaNha.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewToaNhaLookup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkPhong.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewPhongLookup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtViTri.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkNguoiSuDung.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewNguoiSuDungLookup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkNhanVien.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewNhanVienLookup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGhiChu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpItems)).EndInit();
            this.grpItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpRecords)).EndInit();
            this.grpRecords.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSearch)).EndInit();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSearch.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlButtons)).EndInit();
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
