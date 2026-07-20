namespace ITAssetManagement.UI.Reports
{
    partial class rptNhanThietBi
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        public DevExpress.XtraReports.UI.XRLabel lblTen;
        public DevExpress.XtraReports.UI.XRBarCode barCode;
        public DevExpress.XtraReports.UI.XRLabel lblNgay;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DevExpress.XtraPrinting.BarCode.Code128Generator code128Generator1 = new DevExpress.XtraPrinting.BarCode.Code128Generator();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.lblTen = new DevExpress.XtraReports.UI.XRLabel();
            this.barCode = new DevExpress.XtraReports.UI.XRBarCode();
            this.lblNgay = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.Detail.Borders = DevExpress.XtraPrinting.BorderSide.All;
            this.Detail.BorderWidth = 2F;
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.lblTen,
            this.barCode,
            this.lblNgay});
            this.Detail.HeightF = 97F;
            this.Detail.KeepTogether = true;
            this.Detail.Name = "Detail";
            this.Detail.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBandExceptLastEntry;
            // 
            // lblTen
            // 
            this.lblTen.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.lblTen.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
            this.lblTen.BorderWidth = 1F;
            this.lblTen.CanGrow = false;
            this.lblTen.CanShrink = false;
            this.lblTen.Font = new DevExpress.Drawing.DXFont("Arial", 19F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblTen.LocationFloat = new DevExpress.Utils.PointFloat(4F, 4F);
            this.lblTen.Multiline = true;
            this.lblTen.Name = "lblTen";
            this.lblTen.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblTen.SizeF = new System.Drawing.SizeF(189F, 50F);
            this.lblTen.StylePriority.UseBorderDashStyle = false;
            this.lblTen.StylePriority.UseBorders = false;
            this.lblTen.StylePriority.UseBorderWidth = false;
            this.lblTen.StylePriority.UseFont = false;
            this.lblTen.StylePriority.UsePadding = false;
            this.lblTen.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.lblTen.WordWrap = false;
            // 
            // barCode
            // 
            this.barCode.AutoModule = true;
            this.barCode.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.barCode.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
            this.barCode.BorderWidth = 1F;
            this.barCode.LocationFloat = new DevExpress.Utils.PointFloat(4F, 54F);
            this.barCode.Name = "barCode";
            this.barCode.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.barCode.ShowText = false;
            this.barCode.SizeF = new System.Drawing.SizeF(189F, 23F);
            this.barCode.StylePriority.UseBorderDashStyle = false;
            this.barCode.StylePriority.UseBorders = false;
            this.barCode.StylePriority.UseBorderWidth = false;
            this.barCode.StylePriority.UsePadding = false;
            this.barCode.Symbology = code128Generator1;
            this.barCode.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // lblNgay
            // 
            this.lblNgay.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblNgay.CanGrow = false;
            this.lblNgay.CanShrink = false;
            this.lblNgay.Font = new DevExpress.Drawing.DXFont("Arial", 7F);
            this.lblNgay.LocationFloat = new DevExpress.Utils.PointFloat(4F, 77F);
            this.lblNgay.Multiline = true;
            this.lblNgay.Name = "lblNgay";
            this.lblNgay.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblNgay.SizeF = new System.Drawing.SizeF(189F, 16F);
            this.lblNgay.StylePriority.UseBorders = false;
            this.lblNgay.StylePriority.UseFont = false;
            this.lblNgay.StylePriority.UsePadding = false;
            this.lblNgay.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.lblNgay.WordWrap = false;
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 0F;
            this.TopMargin.Name = "TopMargin";
            // 
            // BottomMargin
            // 
            this.BottomMargin.HeightF = 0F;
            this.BottomMargin.Name = "BottomMargin";
            // 
            // rptNhanThietBi
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.TopMargin,
            this.Detail,
            this.BottomMargin});
            this.Dpi = 100F;
            this.Font = new DevExpress.Drawing.DXFont("Arial", 9.75F);
            this.Margins = new DevExpress.Drawing.DXMargins(0F, 0F, 0F, 0F);
            this.PageHeight = 98;
            this.PageWidth = 197;
            this.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
            this.PrintOnEmptyDataSource = false;
            this.RequestParameters = false;
            this.Version = "23.2";
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
        }
    }
}
