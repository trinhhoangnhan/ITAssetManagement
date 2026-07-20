namespace ITAssetManagement.UI.Forms
{
    partial class frmInNhanThietBi
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.PanelControl pnlInput;
        private DevExpress.XtraEditors.LabelControl lblKeyword;
        private DevExpress.XtraEditors.TextEdit txtKeyword;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraGrid.GridControl gridLabels;
        private DevExpress.XtraGrid.Views.Grid.GridView viewLabels;
        private DevExpress.XtraGrid.Columns.GridColumn colThietBiID;
        private DevExpress.XtraGrid.Columns.GridColumn colMaThietBi;
        private DevExpress.XtraGrid.Columns.GridColumn colTenThietBi;
        private DevExpress.XtraGrid.Columns.GridColumn colTenChungLoai;
        private DevExpress.XtraGrid.Columns.GridColumn colServiceTag;
        private DevExpress.XtraGrid.Columns.GridColumn colNgayNhapKho;
        private DevExpress.XtraEditors.PanelControl pnlButtons;
        private DevExpress.XtraEditors.SimpleButton btnPreview;
        private DevExpress.XtraEditors.SimpleButton btnPrint;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.SimpleButton btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlInput = new DevExpress.XtraEditors.PanelControl();
            this.lblKeyword = new DevExpress.XtraEditors.LabelControl();
            this.txtKeyword = new DevExpress.XtraEditors.TextEdit();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.gridLabels = new DevExpress.XtraGrid.GridControl();
            this.viewLabels = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colThietBiID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMaThietBi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenThietBi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenChungLoai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colServiceTag = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNgayNhapKho = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlButtons = new DevExpress.XtraEditors.PanelControl();
            this.btnPreview = new DevExpress.XtraEditors.SimpleButton();
            this.btnPrint = new DevExpress.XtraEditors.SimpleButton();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.pnlInput)).BeginInit();
            this.pnlInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtKeyword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLabels)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewLabels)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlButtons)).BeginInit();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();

            this.pnlInput.Controls.Add(this.lblKeyword);
            this.pnlInput.Controls.Add(this.txtKeyword);
            this.pnlInput.Controls.Add(this.btnSearch);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInput.Location = new System.Drawing.Point(0, 0);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Size = new System.Drawing.Size(1184, 64);
            this.pnlInput.TabIndex = 0;
            this.lblKeyword.Location = new System.Drawing.Point(25, 25);
            this.lblKeyword.Name = "lblKeyword";
            this.lblKeyword.Text = "Mã thiết bị hoặc Service Tag";
            this.txtKeyword.Location = new System.Drawing.Point(175, 20);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(500, 24);
            this.btnSearch.Location = new System.Drawing.Point(690, 18);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 30);
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.gridLabels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridLabels.Location = new System.Drawing.Point(0, 64);
            this.gridLabels.MainView = this.viewLabels;
            this.gridLabels.Name = "gridLabels";
            this.gridLabels.Size = new System.Drawing.Size(1184, 547);
            this.gridLabels.TabIndex = 1;
            this.gridLabels.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewLabels });
            this.viewLabels.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colThietBiID, this.colMaThietBi, this.colTenThietBi, this.colTenChungLoai, this.colServiceTag, this.colNgayNhapKho });
            this.viewLabels.GridControl = this.gridLabels;
            this.viewLabels.Name = "viewLabels";
            this.viewLabels.OptionsBehavior.Editable = false;
            this.viewLabels.OptionsSelection.MultiSelect = true;
            this.viewLabels.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            this.viewLabels.OptionsView.ColumnAutoWidth = false;
            this.viewLabels.OptionsView.ShowAutoFilterRow = true;
            this.viewLabels.OptionsView.ShowGroupPanel = false;
            this.colThietBiID.FieldName = "ThietBiID";
            this.colThietBiID.Name = "colThietBiID";
            this.colMaThietBi.Caption = "Mã thiết bị";
            this.colMaThietBi.FieldName = "MaThietBi";
            this.colMaThietBi.Name = "colMaThietBi";
            this.colMaThietBi.Visible = true;
            this.colMaThietBi.VisibleIndex = 0;
            this.colMaThietBi.Width = 130;
            this.colTenThietBi.Caption = "Tên thiết bị";
            this.colTenThietBi.FieldName = "TenThietBi";
            this.colTenThietBi.Name = "colTenThietBi";
            this.colTenThietBi.Visible = true;
            this.colTenThietBi.VisibleIndex = 1;
            this.colTenThietBi.Width = 280;
            this.colTenChungLoai.Caption = "Chủng loại";
            this.colTenChungLoai.FieldName = "TenChungLoai";
            this.colTenChungLoai.Name = "colTenChungLoai";
            this.colTenChungLoai.Visible = true;
            this.colTenChungLoai.VisibleIndex = 2;
            this.colTenChungLoai.Width = 180;
            this.colServiceTag.Caption = "Service Tag";
            this.colServiceTag.FieldName = "ServiceTag";
            this.colServiceTag.Name = "colServiceTag";
            this.colServiceTag.Visible = true;
            this.colServiceTag.VisibleIndex = 3;
            this.colServiceTag.Width = 160;
            this.colNgayNhapKho.Caption = "Ngày nhập hàng";
            this.colNgayNhapKho.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.colNgayNhapKho.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colNgayNhapKho.FieldName = "NgayNhapKho";
            this.colNgayNhapKho.Name = "colNgayNhapKho";
            this.colNgayNhapKho.Visible = true;
            this.colNgayNhapKho.VisibleIndex = 4;
            this.colNgayNhapKho.Width = 120;

            this.pnlButtons.Controls.Add(this.btnPreview);
            this.pnlButtons.Controls.Add(this.btnPrint);
            this.pnlButtons.Controls.Add(this.btnRefresh);
            this.pnlButtons.Controls.Add(this.btnClose);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(0, 611);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(1184, 50);
            this.pnlButtons.TabIndex = 2;
            this.btnPreview.Location = new System.Drawing.Point(350, 9);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(120, 32);
            this.btnPreview.TabIndex = 0;
            this.btnPreview.Text = "Xem nhãn";
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            this.btnPrint.Location = new System.Drawing.Point(480, 9);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(160, 32);
            this.btnPrint.TabIndex = 1;
            this.btnPrint.Text = "In ngay 50 x 25 mm";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            this.btnRefresh.Location = new System.Drawing.Point(650, 9);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 32);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Tải lại";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.btnClose.Location = new System.Drawing.Point(760, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Đóng";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Controls.Add(this.gridLabels);
            this.Controls.Add(this.pnlInput);
            this.Controls.Add(this.pnlButtons);
            this.MinimumSize = new System.Drawing.Size(850, 500);
            this.Name = "frmInNhanThietBi";
            this.Text = "In nhãn thiết bị 50 x 25 mm";
            ((System.ComponentModel.ISupportInitialize)(this.pnlButtons)).EndInit();
            this.pnlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.viewLabels)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLabels)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKeyword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlInput)).EndInit();
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
