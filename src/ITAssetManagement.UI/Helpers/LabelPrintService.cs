using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using ITAssetManagement.DTO;

namespace ITAssetManagement.UI.Helpers
{
    internal static class LabelPrintService
    {
        private static int MmToHundredthInch(float millimeters)
        {
            return (int)Math.Round(millimeters / 25.4f * 100f);
        }

        public static void ShowPreview(IEnumerable<NhanThietBiDTO> source, IWin32Window owner)
        {
            List<NhanThietBiDTO> items = source == null ? new List<NhanThietBiDTO>() : source.Where(x => x != null).ToList();
            if (items.Count == 0) throw new InvalidOperationException("Chưa chọn thiết bị cần in nhãn.");

            int index = 0;
            using (PrintDocument document = new PrintDocument())
            {
                document.DocumentName = "Nhan thiet bi CNTT 50x25mm";
                document.DefaultPageSettings.PaperSize = new PaperSize("ITAsset 50x25mm", MmToHundredthInch(50), MmToHundredthInch(25));
                document.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
                document.OriginAtMargins = false;
                document.PrintPage += delegate(object sender, PrintPageEventArgs e)
                {
                    DrawLabel(e.Graphics, e.PageBounds, items[index]);
                    index++;
                    e.HasMorePages = index < items.Count;
                };
                document.BeginPrint += delegate { index = 0; };

                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                {
                    preview.Document = document;
                    preview.Width = 1000;
                    preview.Height = 700;
                    preview.Text = "Xem trước nhãn thiết bị 50 x 25 mm";
                    preview.ShowDialog(owner);
                }
            }
        }

        private static void DrawLabel(Graphics g, Rectangle pageBounds, NhanThietBiDTO item)
        {
            g.PageUnit = GraphicsUnit.Display;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            float padding = MmToHundredthInch(1);
            RectangleF outer = new RectangleF(pageBounds.Left + 1, pageBounds.Top + 1, pageBounds.Width - 2, pageBounds.Height - 2);
            using (Pen border = new Pen(Color.Black, 2f)) g.DrawRectangle(border, outer.X, outer.Y, outer.Width, outer.Height);

            RectangleF content = new RectangleF(outer.Left + padding, outer.Top + padding, outer.Width - 2 * padding, outer.Height - 2 * padding);
            float topHeight = content.Height * 0.55f;
            float barcodeHeight = content.Height * 0.25f;
            float dateHeight = content.Height - topHeight - barcodeHeight;
            RectangleF nameRect = new RectangleF(content.Left, content.Top, content.Width, topHeight);
            RectangleF barcodeRect = new RectangleF(content.Left, nameRect.Bottom, content.Width, barcodeHeight);
            RectangleF dateRect = new RectangleF(content.Left, barcodeRect.Bottom, content.Width, dateHeight);

            string deviceName = string.IsNullOrWhiteSpace(item.TenThietBi) ? item.MaThietBi : item.TenThietBi;
            using (Font nameFont = new Font("Arial", 7.2f, FontStyle.Bold, GraphicsUnit.Point))
            using (Font dateFont = new Font("Arial", 5.8f, FontStyle.Regular, GraphicsUnit.Point))
            using (StringFormat nameFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            using (StringFormat dateFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            {
                g.DrawString(deviceName, nameFont, Brushes.Black, nameRect, nameFormat);
                Code128Renderer.Draw(g, deviceName, new RectangleF(barcodeRect.Left, barcodeRect.Top + 1, barcodeRect.Width, Math.Max(2, barcodeRect.Height - 2)));
                string dateText = "Date in: " + (item.NgayNhapKho.HasValue ? item.NgayNhapKho.Value.ToString("dd/MM/yyyy") : "--/--/----");
                g.DrawString(dateText, dateFont, Brushes.Black, dateRect, dateFormat);
            }
        }
    }
}
