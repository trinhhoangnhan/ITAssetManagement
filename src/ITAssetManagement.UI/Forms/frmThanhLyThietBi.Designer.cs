namespace ITAssetManagement.UI.Forms
{
    partial class frmThanhLyThietBi
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.SplitContainerControl splitMain;
        private DevExpress.XtraEditors.GroupControl grpInput;
        private DevExpress.XtraEditors.LabelControl lblThietBi;
        private DevExpress.XtraEditors.LabelControl lblNgay;
        private DevExpress.XtraEditors.LabelControl lblNhanVien;
        private DevExpress.XtraEditors.LabelControl lblLyDo;
        private DevExpress.XtraEditors.LabelControl lblGhiChu;
        private DevExpress.XtraEditors.LabelControl lblRecordStatus;
        private DevExpress.XtraEditors.SearchLookUpEdit lkThietBi;
        private DevExpress.XtraGrid.Views.Grid.GridView viewThietBi;
        private DevExpress.XtraGrid.Columns.GridColumn colLookupMaThietBi;
        private DevExpress.XtraGrid.Columns.GridColumn colLookupTenThietBi;
        private DevExpress.XtraGrid.Columns.GridColumn colLookupServiceTag;
        private DevExpress.XtraEditors.SearchLookUpEdit lkNhanVienDeXuat;
        private DevExpress.XtraGrid.Views.Grid.GridView viewNhanVien;
        private DevExpress.XtraGrid.Columns.GridColumn colLookupMaNhanVien;
        private DevExpress.XtraGrid.Columns.GridColumn colLookupHoTen;
        private DevExpress.XtraGrid.Columns.GridColumn colLookupChucDanh;
        private DevExpress.XtraEditors.DateEdit dtNgay;
        private DevExpress.XtraEditors.MemoEdit txtLyDo;
        private DevExpress.XtraEditors.MemoEdit txtGhiChu;
        private DevExpress.XtraEditors.SplitContainerControl splitContent;
        private DevExpress.XtraEditors.PanelControl pnlList;
        private DevExpress.XtraEditors.PanelControl pnlSearch;
        private DevExpress.XtraEditors.LabelControl lblSearch;
        private DevExpress.XtraEditors.TextEdit txtSearch;
        private DevExpress.XtraGrid.GridControl gridMain;
        private DevExpress.XtraGrid.Views.Grid.GridView viewMain;
        private DevExpress.XtraGrid.Columns.GridColumn colSoPhieu;
        private DevExpress.XtraGrid.Columns.GridColumn colNgayDeXuat;
        private DevExpress.XtraGrid.Columns.GridColumn colMaThietBi;
        private DevExpress.XtraGrid.Columns.GridColumn colTenThietBi;
        private DevExpress.XtraGrid.Columns.GridColumn colNhanVienDeXuat;
        private DevExpress.XtraGrid.Columns.GridColumn colTrangThaiPhieu;
        private ITAssetManagement.UI.Controls.uctTepDinhKem attachmentPanel;
        private DevExpress.XtraEditors.PanelControl pnlButtons;
        private DevExpress.XtraEditors.SimpleButton btnNew;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnConfirm;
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
            this.lblNhanVien = new DevExpress.XtraEditors.LabelControl();
            this.lblLyDo = new DevExpress.XtraEditors.LabelControl();
            this.lblGhiChu = new DevExpress.XtraEditors.LabelControl();
            this.lblRecordStatus = new DevExpress.XtraEditors.LabelControl();
            this.lkThietBi = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewThietBi = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colLookupMaThietBi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLookupTenThietBi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLookupServiceTag = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lkNhanVienDeXuat = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewNhanVien = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colLookupMaNhanVien = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLookupHoTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLookupChucDanh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.dtNgay = new DevExpress.XtraEditors.DateEdit();
            this.txtLyDo = new DevExpress.XtraEditors.MemoEdit();
            this.txtGhiChu = new DevExpress.XtraEditors.MemoEdit();
            this.splitContent = new DevExpress.XtraEditors.SplitContainerControl();
            this.pnlList = new DevExpress.XtraEditors.PanelControl();
            this.pnlSearch = new DevExpress.XtraEditors.PanelControl();
            this.lblSearch = new DevExpress.XtraEditors.LabelControl();
            this.txtSearch = new DevExpress.XtraEditors.TextEdit();
            this.gridMain = new DevExpress.XtraGrid.GridControl();
            this.viewMain = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colSoPhieu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNgayDeXuat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMaThietBi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenThietBi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNhanVienDeXuat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTrangThaiPhieu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.attachmentPanel = new ITAssetManagement.UI.Controls.uctTepDinhKem();
            this.pnlButtons = new DevExpress.XtraEditors.PanelControl();
            this.btnNew = new DevExpress.XtraEditors.SimpleButton();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnConfirm = new DevExpress.XtraEditors.SimpleButton();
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
            ((System.ComponentModel.ISupportInitialize)(this.lkNhanVienDeXuat.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewNhanVien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtNgay.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtNgay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLyDo.Properties)).BeginInit();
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
            this.splitMain.SplitterPosition = 270;
            this.splitMain.Panel1.Controls.Add(this.grpInput);
            this.splitMain.Panel2.Controls.Add(this.splitContent);

            this.grpInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpInput.Text = "Thông tin đề xuất chuyển thanh lý";
            this.grpInput.AppearanceCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInput.AppearanceCaption.Options.UseFont = true;
            this.grpInput.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblThietBi, this.lblNgay, this.lblNhanVien, this.lblLyDo, this.lblGhiChu, this.lblRecordStatus, this.lkThietBi, this.lkNhanVienDeXuat, this.dtNgay, this.txtLyDo, this.txtGhiChu });

            this.lblThietBi.Location = new System.Drawing.Point(20, 48); this.lblThietBi.Text = "Thiết bị (*)";
            this.lkThietBi.Location = new System.Drawing.Point(140, 44); this.lkThietBi.Size = new System.Drawing.Size(390, 30); this.lkThietBi.Properties.DisplayMember = "ThietBiHienThi"; this.lkThietBi.Properties.ValueMember = "ThietBiID"; this.lkThietBi.Properties.PopupView = this.viewThietBi;
            this.viewThietBi.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colLookupMaThietBi, this.colLookupTenThietBi, this.colLookupServiceTag }); this.viewThietBi.OptionsBehavior.Editable = false; this.viewThietBi.OptionsView.ShowAutoFilterRow = true; this.viewThietBi.OptionsView.ShowGroupPanel = false;
            this.colLookupMaThietBi.Caption = "Mã thiết bị"; this.colLookupMaThietBi.FieldName = "MaThietBi"; this.colLookupMaThietBi.Visible = true; this.colLookupMaThietBi.VisibleIndex = 0; this.colLookupMaThietBi.Width = 110;
            this.colLookupTenThietBi.Caption = "Tên thiết bị"; this.colLookupTenThietBi.FieldName = "TenThietBi"; this.colLookupTenThietBi.Visible = true; this.colLookupTenThietBi.VisibleIndex = 1; this.colLookupTenThietBi.Width = 220;
            this.colLookupServiceTag.Caption = "Service Tag"; this.colLookupServiceTag.FieldName = "ServiceTag"; this.colLookupServiceTag.Visible = true; this.colLookupServiceTag.VisibleIndex = 2; this.colLookupServiceTag.Width = 130;

            this.lblNgay.Location = new System.Drawing.Point(550, 48); this.lblNgay.Text = "Ngày đề xuất (*)";
            this.dtNgay.Location = new System.Drawing.Point(680, 44); this.dtNgay.Size = new System.Drawing.Size(170, 30); this.dtNgay.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) }); this.dtNgay.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });

            this.lblNhanVien.Location = new System.Drawing.Point(875, 48); this.lblNhanVien.Text = "Nhân viên đề xuất (*)";
            this.lkNhanVienDeXuat.Location = new System.Drawing.Point(1025, 44); this.lkNhanVienDeXuat.Size = new System.Drawing.Size(250, 30); this.lkNhanVienDeXuat.Properties.DisplayMember = "HoTen"; this.lkNhanVienDeXuat.Properties.ValueMember = "NhanVienID"; this.lkNhanVienDeXuat.Properties.PopupView = this.viewNhanVien;
            this.viewNhanVien.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colLookupMaNhanVien, this.colLookupHoTen, this.colLookupChucDanh }); this.viewNhanVien.OptionsBehavior.Editable = false; this.viewNhanVien.OptionsView.ShowAutoFilterRow = true; this.viewNhanVien.OptionsView.ShowGroupPanel = false;
            this.colLookupMaNhanVien.Caption = "Mã NV"; this.colLookupMaNhanVien.FieldName = "MaNhanVien"; this.colLookupMaNhanVien.Visible = true; this.colLookupMaNhanVien.VisibleIndex = 0; this.colLookupMaNhanVien.Width = 100;
            this.colLookupHoTen.Caption = "Họ tên"; this.colLookupHoTen.FieldName = "HoTen"; this.colLookupHoTen.Visible = true; this.colLookupHoTen.VisibleIndex = 1; this.colLookupHoTen.Width = 180;
            this.colLookupChucDanh.Caption = "Chức danh"; this.colLookupChucDanh.FieldName = "ChucDanh"; this.colLookupChucDanh.Visible = true; this.colLookupChucDanh.VisibleIndex = 2; this.colLookupChucDanh.Width = 150;

            this.lblLyDo.Location = new System.Drawing.Point(20, 101); this.lblLyDo.Text = "Lý do thanh lý (*)";
            this.txtLyDo.Location = new System.Drawing.Point(140, 97); this.txtLyDo.Size = new System.Drawing.Size(590, 105);
            this.lblGhiChu.Location = new System.Drawing.Point(750, 101); this.lblGhiChu.Text = "Ghi chú";
            this.txtGhiChu.Location = new System.Drawing.Point(825, 97); this.txtGhiChu.Size = new System.Drawing.Size(450, 105);
            this.lblRecordStatus.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.lblRecordStatus.Appearance.ForeColor = System.Drawing.Color.SteelBlue; this.lblRecordStatus.Appearance.Options.UseFont = true; this.lblRecordStatus.Appearance.Options.UseForeColor = true; this.lblRecordStatus.Location = new System.Drawing.Point(20, 222); this.lblRecordStatus.Text = "Đang tạo phiếu đề xuất thanh lý mới";

            this.splitContent.Dock = System.Windows.Forms.DockStyle.Fill; this.splitContent.Horizontal = true; this.splitContent.IsSplitterFixed = false; this.splitContent.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.None; this.splitContent.SplitterPosition = 760; this.splitContent.Panel1.Controls.Add(this.pnlList); this.splitContent.Panel2.Controls.Add(this.attachmentPanel);
            this.pnlList.Dock = System.Windows.Forms.DockStyle.Fill; this.pnlList.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder; this.pnlList.Controls.Add(this.gridMain); this.pnlList.Controls.Add(this.pnlSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top; this.pnlSearch.Height = 52; this.pnlSearch.Controls.Add(this.lblSearch); this.pnlSearch.Controls.Add(this.txtSearch);
            this.lblSearch.Location = new System.Drawing.Point(12, 17); this.lblSearch.Text = "Tìm mã/Service Tag";
            this.txtSearch.Location = new System.Drawing.Point(145, 12); this.txtSearch.Size = new System.Drawing.Size(330, 30); this.txtSearch.Properties.NullValuePrompt = "Nhập mã thiết bị hoặc Service Tag"; this.txtSearch.EditValueChanged += new System.EventHandler(this.txtSearch_EditValueChanged);
            this.gridMain.Dock = System.Windows.Forms.DockStyle.Fill; this.gridMain.MainView = this.viewMain; this.gridMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewMain });
            this.viewMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colSoPhieu, this.colNgayDeXuat, this.colMaThietBi, this.colTenThietBi, this.colNhanVienDeXuat, this.colTrangThaiPhieu }); this.viewMain.OptionsBehavior.Editable = false; this.viewMain.OptionsBehavior.AutoPopulateColumns = false; this.viewMain.OptionsView.ShowAutoFilterRow = true; this.viewMain.OptionsView.ShowGroupPanel = false; this.viewMain.RowHeight = 28; this.viewMain.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.viewMain_FocusedRowChanged);
            this.colSoPhieu.Caption = "Số phiếu"; this.colSoPhieu.FieldName = "SoPhieu"; this.colSoPhieu.Visible = true; this.colSoPhieu.VisibleIndex = 0; this.colSoPhieu.Width = 110;
            this.colNgayDeXuat.Caption = "Ngày đề xuất"; this.colNgayDeXuat.FieldName = "NgayDeXuat"; this.colNgayDeXuat.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm"; this.colNgayDeXuat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime; this.colNgayDeXuat.Visible = true; this.colNgayDeXuat.VisibleIndex = 1; this.colNgayDeXuat.Width = 125;
            this.colMaThietBi.Caption = "Mã thiết bị"; this.colMaThietBi.FieldName = "MaThietBi"; this.colMaThietBi.Visible = true; this.colMaThietBi.VisibleIndex = 2; this.colMaThietBi.Width = 105;
            this.colTenThietBi.Caption = "Tên thiết bị"; this.colTenThietBi.FieldName = "TenThietBi"; this.colTenThietBi.Visible = true; this.colTenThietBi.VisibleIndex = 3; this.colTenThietBi.Width = 180;
            this.colNhanVienDeXuat.Caption = "Người đề xuất"; this.colNhanVienDeXuat.FieldName = "NhanVienDeXuat"; this.colNhanVienDeXuat.Visible = true; this.colNhanVienDeXuat.VisibleIndex = 4; this.colNhanVienDeXuat.Width = 145;
            this.colTrangThaiPhieu.Caption = "Trạng thái"; this.colTrangThaiPhieu.FieldName = "TrangThaiPhieu"; this.colTrangThaiPhieu.Visible = true; this.colTrangThaiPhieu.VisibleIndex = 5; this.colTrangThaiPhieu.Width = 95;
            this.attachmentPanel.Dock = System.Windows.Forms.DockStyle.Fill;

            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom; this.pnlButtons.Height = 62; this.pnlButtons.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnNew, this.btnSave, this.btnConfirm, this.btnRefresh, this.btnClose });
            this.btnNew.Location = new System.Drawing.Point(410, 13); this.btnNew.Size = new System.Drawing.Size(110, 36); this.btnNew.Text = "Thêm mới"; this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            this.btnSave.Location = new System.Drawing.Point(530, 13); this.btnSave.Size = new System.Drawing.Size(110, 36); this.btnSave.Text = "Lưu"; this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnConfirm.Location = new System.Drawing.Point(650, 13); this.btnConfirm.Size = new System.Drawing.Size(110, 36); this.btnConfirm.Text = "Xác nhận"; this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            this.btnRefresh.Location = new System.Drawing.Point(770, 13); this.btnRefresh.Size = new System.Drawing.Size(110, 36); this.btnRefresh.Text = "Reload"; this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.btnClose.Location = new System.Drawing.Point(890, 13); this.btnClose.Size = new System.Drawing.Size(110, 36); this.btnClose.Text = "Đóng"; this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; this.ClientSize = new System.Drawing.Size(1420, 820); this.Controls.Add(this.splitMain); this.Controls.Add(this.pnlButtons); this.Font = new System.Drawing.Font("Segoe UI", 10F); this.MinimumSize = new System.Drawing.Size(1180, 720); this.Name = "frmThanhLyThietBi"; this.Text = "Ghi nhận thiết bị chuyển thanh lý"; this.Load += new System.EventHandler(this.frmThanhLyThietBi_Load);

            ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel1)).EndInit(); this.splitMain.Panel1.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel2)).EndInit(); this.splitMain.Panel2.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit(); this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpInput)).EndInit(); this.grpInput.ResumeLayout(false); this.grpInput.PerformLayout(); ((System.ComponentModel.ISupportInitialize)(this.lkThietBi.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.viewThietBi)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.lkNhanVienDeXuat.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.viewNhanVien)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.dtNgay.Properties.CalendarTimeProperties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.dtNgay.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtLyDo.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtGhiChu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContent.Panel1)).EndInit(); this.splitContent.Panel1.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.splitContent.Panel2)).EndInit(); this.splitContent.Panel2.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.splitContent)).EndInit(); this.splitContent.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.pnlList)).EndInit(); this.pnlList.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.pnlSearch)).EndInit(); this.pnlSearch.ResumeLayout(false); this.pnlSearch.PerformLayout(); ((System.ComponentModel.ISupportInitialize)(this.txtSearch.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.gridMain)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.viewMain)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.pnlButtons)).EndInit(); this.pnlButtons.ResumeLayout(false); this.ResumeLayout(false);
        }
    }
}
