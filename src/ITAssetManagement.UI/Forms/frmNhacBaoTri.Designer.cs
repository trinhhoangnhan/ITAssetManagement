namespace ITAssetManagement.UI.Forms
{
    partial class frmNhacBaoTri
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.SplitContainerControl splitMain;
        private DevExpress.XtraEditors.GroupControl grpInput;
        private DevExpress.XtraEditors.LabelControl lblThietBi;
        private DevExpress.XtraEditors.LabelControl lblChuKy;
        private DevExpress.XtraEditors.LabelControl lblGanNhat;
        private DevExpress.XtraEditors.LabelControl lblKeTiep;
        private DevExpress.XtraEditors.LabelControl lblNhacTruoc;
        private DevExpress.XtraEditors.LabelControl lblRecordStatus;
        private DevExpress.XtraEditors.SearchLookUpEdit lkThietBi;
        private DevExpress.XtraGrid.Views.Grid.GridView viewThietBi;
        private DevExpress.XtraGrid.Columns.GridColumn colLookupMa;
        private DevExpress.XtraGrid.Columns.GridColumn colLookupTen;
        private DevExpress.XtraGrid.Columns.GridColumn colLookupServiceTag;
        private DevExpress.XtraEditors.SpinEdit spChuKy;
        private DevExpress.XtraEditors.SpinEdit spNhac;
        private DevExpress.XtraEditors.DateEdit dtGanNhat;
        private DevExpress.XtraEditors.DateEdit dtKeTiep;
        private DevExpress.XtraEditors.CheckEdit chkActive;
        private DevExpress.XtraEditors.SplitContainerControl splitContent;
        private DevExpress.XtraGrid.GridControl gridMain;
        private DevExpress.XtraGrid.Views.Grid.GridView viewMain;
        private DevExpress.XtraGrid.Columns.GridColumn colMaThietBi;
        private DevExpress.XtraGrid.Columns.GridColumn colTenThietBi;
        private DevExpress.XtraGrid.Columns.GridColumn colServiceTag;
        private DevExpress.XtraGrid.Columns.GridColumn colChuKy;
        private DevExpress.XtraGrid.Columns.GridColumn colNgayKeTiep;
        private DevExpress.XtraGrid.Columns.GridColumn colSoNgayConLai;
        private DevExpress.XtraGrid.Columns.GridColumn colTrangThaiNhac;
        private ITAssetManagement.UI.Controls.uctTepDinhKem attachmentPanel;
        private DevExpress.XtraEditors.PanelControl pnlButtons;
        private DevExpress.XtraEditors.SimpleButton btnNew;
        private DevExpress.XtraEditors.SimpleButton btnSave;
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
            this.lblChuKy = new DevExpress.XtraEditors.LabelControl();
            this.lblGanNhat = new DevExpress.XtraEditors.LabelControl();
            this.lblKeTiep = new DevExpress.XtraEditors.LabelControl();
            this.lblNhacTruoc = new DevExpress.XtraEditors.LabelControl();
            this.lblRecordStatus = new DevExpress.XtraEditors.LabelControl();
            this.lkThietBi = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewThietBi = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colLookupMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLookupTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLookupServiceTag = new DevExpress.XtraGrid.Columns.GridColumn();
            this.spChuKy = new DevExpress.XtraEditors.SpinEdit();
            this.spNhac = new DevExpress.XtraEditors.SpinEdit();
            this.dtGanNhat = new DevExpress.XtraEditors.DateEdit();
            this.dtKeTiep = new DevExpress.XtraEditors.DateEdit();
            this.chkActive = new DevExpress.XtraEditors.CheckEdit();
            this.splitContent = new DevExpress.XtraEditors.SplitContainerControl();
            this.gridMain = new DevExpress.XtraGrid.GridControl();
            this.viewMain = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMaThietBi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenThietBi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colServiceTag = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colChuKy = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNgayKeTiep = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSoNgayConLai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTrangThaiNhac = new DevExpress.XtraGrid.Columns.GridColumn();
            this.attachmentPanel = new ITAssetManagement.UI.Controls.uctTepDinhKem();
            this.pnlButtons = new DevExpress.XtraEditors.PanelControl();
            this.btnNew = new DevExpress.XtraEditors.SimpleButton();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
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
            ((System.ComponentModel.ISupportInitialize)(this.spChuKy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spNhac.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGanNhat.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGanNhat.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtKeTiep.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtKeTiep.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContent.Panel1)).BeginInit();
            this.splitContent.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContent.Panel2)).BeginInit();
            this.splitContent.Panel2.SuspendLayout();
            this.splitContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlButtons)).BeginInit();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();

            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Horizontal = false;
            this.splitMain.IsSplitterFixed = false;
            this.splitMain.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.None;
            this.splitMain.SplitterPosition = 195;
            this.splitMain.Panel1.Controls.Add(this.grpInput);
            this.splitMain.Panel2.Controls.Add(this.splitContent);

            this.grpInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpInput.Text = "Cấu hình lịch bảo trì định kỳ";
            this.grpInput.AppearanceCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInput.AppearanceCaption.Options.UseFont = true;
            this.grpInput.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblThietBi, this.lblChuKy, this.lblGanNhat, this.lblKeTiep, this.lblNhacTruoc, this.lblRecordStatus, this.lkThietBi, this.spChuKy, this.spNhac, this.dtGanNhat, this.dtKeTiep, this.chkActive });

            this.lblThietBi.Location = new System.Drawing.Point(20, 48); this.lblThietBi.Text = "Thiết bị (*)";
            this.lkThietBi.Location = new System.Drawing.Point(135, 44); this.lkThietBi.Size = new System.Drawing.Size(390, 30); this.lkThietBi.Properties.DisplayMember = "ThietBiHienThi"; this.lkThietBi.Properties.ValueMember = "ThietBiID"; this.lkThietBi.Properties.PopupView = this.viewThietBi;
            this.viewThietBi.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colLookupMa, this.colLookupTen, this.colLookupServiceTag }); this.viewThietBi.OptionsBehavior.Editable = false; this.viewThietBi.OptionsView.ShowAutoFilterRow = true; this.viewThietBi.OptionsView.ShowGroupPanel = false;
            this.colLookupMa.Caption = "Mã thiết bị"; this.colLookupMa.FieldName = "MaThietBi"; this.colLookupMa.Visible = true; this.colLookupMa.VisibleIndex = 0; this.colLookupMa.Width = 110;
            this.colLookupTen.Caption = "Tên thiết bị"; this.colLookupTen.FieldName = "TenThietBi"; this.colLookupTen.Visible = true; this.colLookupTen.VisibleIndex = 1; this.colLookupTen.Width = 220;
            this.colLookupServiceTag.Caption = "Service Tag"; this.colLookupServiceTag.FieldName = "ServiceTag"; this.colLookupServiceTag.Visible = true; this.colLookupServiceTag.VisibleIndex = 2; this.colLookupServiceTag.Width = 130;

            this.lblChuKy.Location = new System.Drawing.Point(550, 48); this.lblChuKy.Text = "Chu kỳ (tháng) (*)";
            this.spChuKy.Location = new System.Drawing.Point(690, 44); this.spChuKy.Size = new System.Drawing.Size(90, 30); this.spChuKy.Properties.IsFloatValue = false; this.spChuKy.Properties.MinValue = 1; this.spChuKy.Properties.MaxValue = 120; this.spChuKy.EditValue = 6; this.spChuKy.EditValueChanged += new System.EventHandler(this.spChuKy_EditValueChanged);
            this.lblNhacTruoc.Location = new System.Drawing.Point(805, 48); this.lblNhacTruoc.Text = "Nhắc trước (ngày)";
            this.spNhac.Location = new System.Drawing.Point(940, 44); this.spNhac.Size = new System.Drawing.Size(90, 30); this.spNhac.Properties.IsFloatValue = false; this.spNhac.Properties.MinValue = 0; this.spNhac.Properties.MaxValue = 365; this.spNhac.EditValue = 7;
            this.chkActive.Location = new System.Drawing.Point(1060, 45); this.chkActive.Properties.Caption = "Đang áp dụng"; this.chkActive.Checked = true;

            this.lblGanNhat.Location = new System.Drawing.Point(20, 100); this.lblGanNhat.Text = "Bảo trì gần nhất";
            this.dtGanNhat.Location = new System.Drawing.Point(135, 96); this.dtGanNhat.Size = new System.Drawing.Size(180, 30); this.dtGanNhat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) }); this.dtGanNhat.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) }); this.dtGanNhat.EditValueChanged += new System.EventHandler(this.dtGanNhat_EditValueChanged);
            this.lblKeTiep.Location = new System.Drawing.Point(345, 100); this.lblKeTiep.Text = "Bảo trì tiếp theo (*)";
            this.dtKeTiep.Location = new System.Drawing.Point(500, 96); this.dtKeTiep.Size = new System.Drawing.Size(180, 30); this.dtKeTiep.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) }); this.dtKeTiep.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this.lblRecordStatus.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.lblRecordStatus.Appearance.ForeColor = System.Drawing.Color.SteelBlue; this.lblRecordStatus.Appearance.Options.UseFont = true; this.lblRecordStatus.Appearance.Options.UseForeColor = true; this.lblRecordStatus.Location = new System.Drawing.Point(20, 151); this.lblRecordStatus.Text = "Đang tạo cấu hình nhắc bảo trì mới";

            this.splitContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContent.Horizontal = true;
            this.splitContent.IsSplitterFixed = false;
            this.splitContent.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.None;
            this.splitContent.SplitterPosition = 790;
            this.splitContent.Panel1.Controls.Add(this.gridMain);
            this.splitContent.Panel2.Controls.Add(this.attachmentPanel);
            this.gridMain.Dock = System.Windows.Forms.DockStyle.Fill; this.gridMain.MainView = this.viewMain; this.gridMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewMain });
            this.viewMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colMaThietBi, this.colTenThietBi, this.colServiceTag, this.colChuKy, this.colNgayKeTiep, this.colSoNgayConLai, this.colTrangThaiNhac }); this.viewMain.OptionsBehavior.Editable = false; this.viewMain.OptionsBehavior.AutoPopulateColumns = false; this.viewMain.OptionsView.ShowAutoFilterRow = true; this.viewMain.OptionsView.ShowGroupPanel = false; this.viewMain.RowHeight = 28; this.viewMain.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.viewMain_FocusedRowChanged);
            this.colMaThietBi.Caption = "Mã thiết bị"; this.colMaThietBi.FieldName = "MaThietBi"; this.colMaThietBi.Visible = true; this.colMaThietBi.VisibleIndex = 0; this.colMaThietBi.Width = 110;
            this.colTenThietBi.Caption = "Tên thiết bị"; this.colTenThietBi.FieldName = "TenThietBi"; this.colTenThietBi.Visible = true; this.colTenThietBi.VisibleIndex = 1; this.colTenThietBi.Width = 200;
            this.colServiceTag.Caption = "Service Tag"; this.colServiceTag.FieldName = "ServiceTag"; this.colServiceTag.Visible = true; this.colServiceTag.VisibleIndex = 2; this.colServiceTag.Width = 120;
            this.colChuKy.Caption = "Chu kỳ"; this.colChuKy.FieldName = "ChuKyThang"; this.colChuKy.Visible = true; this.colChuKy.VisibleIndex = 3; this.colChuKy.Width = 75;
            this.colNgayKeTiep.Caption = "Ngày tiếp theo"; this.colNgayKeTiep.FieldName = "NgayBaoTriKeTiep"; this.colNgayKeTiep.DisplayFormat.FormatString = "dd/MM/yyyy"; this.colNgayKeTiep.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime; this.colNgayKeTiep.Visible = true; this.colNgayKeTiep.VisibleIndex = 4; this.colNgayKeTiep.Width = 105;
            this.colSoNgayConLai.Caption = "Số ngày còn"; this.colSoNgayConLai.FieldName = "SoNgayConLai"; this.colSoNgayConLai.Visible = true; this.colSoNgayConLai.VisibleIndex = 5; this.colSoNgayConLai.Width = 85;
            this.colTrangThaiNhac.Caption = "Trạng thái nhắc"; this.colTrangThaiNhac.FieldName = "TrangThaiNhac"; this.colTrangThaiNhac.Visible = true; this.colTrangThaiNhac.VisibleIndex = 6; this.colTrangThaiNhac.Width = 110;
            this.attachmentPanel.Dock = System.Windows.Forms.DockStyle.Fill;

            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom; this.pnlButtons.Height = 62; this.pnlButtons.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnNew, this.btnSave, this.btnRefresh, this.btnClose });
            this.btnNew.Location = new System.Drawing.Point(480, 13); this.btnNew.Size = new System.Drawing.Size(110, 36); this.btnNew.Text = "Thêm mới"; this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            this.btnSave.Location = new System.Drawing.Point(600, 13); this.btnSave.Size = new System.Drawing.Size(120, 36); this.btnSave.Text = "Lưu cấu hình"; this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnRefresh.Location = new System.Drawing.Point(730, 13); this.btnRefresh.Size = new System.Drawing.Size(110, 36); this.btnRefresh.Text = "Reload"; this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.btnClose.Location = new System.Drawing.Point(850, 13); this.btnClose.Size = new System.Drawing.Size(110, 36); this.btnClose.Text = "Đóng"; this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; this.ClientSize = new System.Drawing.Size(1420, 760); this.Controls.Add(this.splitMain); this.Controls.Add(this.pnlButtons); this.Font = new System.Drawing.Font("Segoe UI", 10F); this.MinimumSize = new System.Drawing.Size(1180, 680); this.Name = "frmNhacBaoTri"; this.Text = "Nhắc bảo trì định kỳ"; this.Load += new System.EventHandler(this.frmNhacBaoTri_Load);

            ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel1)).EndInit(); this.splitMain.Panel1.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel2)).EndInit(); this.splitMain.Panel2.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit(); this.splitMain.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.grpInput)).EndInit(); this.grpInput.ResumeLayout(false); this.grpInput.PerformLayout(); ((System.ComponentModel.ISupportInitialize)(this.lkThietBi.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.viewThietBi)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.spChuKy.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.spNhac.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.dtGanNhat.Properties.CalendarTimeProperties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.dtGanNhat.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.dtKeTiep.Properties.CalendarTimeProperties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.dtKeTiep.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.chkActive.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.splitContent.Panel1)).EndInit(); this.splitContent.Panel1.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.splitContent.Panel2)).EndInit(); this.splitContent.Panel2.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.splitContent)).EndInit(); this.splitContent.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.gridMain)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.viewMain)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.pnlButtons)).EndInit(); this.pnlButtons.ResumeLayout(false); this.ResumeLayout(false);
        }
    }
}
