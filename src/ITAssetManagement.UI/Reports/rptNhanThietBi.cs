using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using DevExpress.XtraReports.UI;
using ITAssetManagement.DTO;

namespace ITAssetManagement.UI.Reports
{
    public partial class rptNhanThietBi : XtraReport
    {
        public rptNhanThietBi()
        {
            InitializeComponent();
            this.Detail.BeforePrint += this.Detail_BeforePrint;
        }

        public void BindData(IList<NhanThietBiDTO> data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            DataSource = data;
        }

        private void Detail_BeforePrint(object sender, CancelEventArgs e)
        {
            NhanThietBiDTO item = GetCurrentRow() as NhanThietBiDTO;
            if (item == null)
            {
                e.Cancel = true;
                return;
            }

            string displayCode = string.IsNullOrWhiteSpace(item.MaThietBi)
                ? item.ServiceTag
                : item.MaThietBi;

            lblTen.Text = string.IsNullOrWhiteSpace(displayCode)
                ? "NO-CODE"
                : displayCode.Trim();

            // Code 128 chỉ nhận dữ liệu trong tập ký tự ASCII. Chuẩn hóa chuỗi
            // trước khi gán giúp tránh lỗi không tạo được mã vạch khi mã thiết bị
            // chứa ký tự Unicode hoặc ký tự điều khiển do dữ liệu import.
            barCode.Text = NormalizeCode128Value(displayCode);
            barCode.Visible = !string.IsNullOrWhiteSpace(barCode.Text);

            lblNgay.Text = item.NgayNhapKho.HasValue
                ? "Date in: " + item.NgayNhapKho.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                : "Date in: --/--/----";
        }

        private static string NormalizeCode128Value(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "NO-CODE";
            }

            string normalized = value.Trim().Normalize(NormalizationForm.FormD);
            StringBuilder builder = new StringBuilder(normalized.Length);
            foreach (char character in normalized)
            {
                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(character);
                if (category == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                // Code 128-B hỗ trợ các ký tự ASCII in được từ 32 đến 126.
                if (character >= 32 && character <= 126)
                {
                    builder.Append(character);
                }
            }

            string result = builder.ToString().Normalize(NormalizationForm.FormC).Trim();
            return string.IsNullOrWhiteSpace(result) ? "NO-CODE" : result;
        }
    }
}
