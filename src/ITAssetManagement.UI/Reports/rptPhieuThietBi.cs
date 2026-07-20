using System;
using System.Data;
using DevExpress.XtraReports.UI;
using ITAssetManagement.DTO;

namespace ITAssetManagement.UI.Reports
{
    public partial class rptPhieuThietBi : XtraReport
    {
        public rptPhieuThietBi()
        {
            InitializeComponent();
        }

        public rptPhieuThietBi(DataSet data) : this()
        {
            BindData(data);
        }

        public void BindData(DataSet data)
        {
            if (data == null || data.Tables.Count < 2 || data.Tables[0].Rows.Count == 0)
            {
                throw new InvalidOperationException("Không có dữ liệu để in phiếu.");
            }

            DataRow header = data.Tables[0].Rows[0];
            bool allocation = string.Equals(Convert.ToString(header["LoaiPhieu"]), LoaiPhieuThietBi.CapPhat, StringComparison.OrdinalIgnoreCase);
            bool confirmed = string.Equals(Convert.ToString(header["TrangThaiPhieu"]), TrangThaiPhieuThietBi.DaXacNhan, StringComparison.OrdinalIgnoreCase);

            lblTieuDe.Text = allocation
                ? "PHIẾU CẤP PHÁT THIẾT BỊ CÔNG NGHỆ THÔNG TIN"
                : "PHIẾU THU HỒI THIẾT BỊ CÔNG NGHỆ THÔNG TIN";
            lblSoPhieu.Text = "Số phiếu: " + Text(header, "SoPhieu");
            lblTrangThai.Text = "Trạng thái: " + (confirmed ? "ĐÃ XÁC NHẬN" : "PHIẾU NHÁP");
            lblNgayPhieu.Text = "Ngày lập: " + DateText(header, "NgayPhieu");
            lblNguoiSuDung.Text = (allocation ? "Người nhận: " : "Người đang sử dụng: ") + Text(header, "NguoiSuDung") + " - Mã NV: " + Text(header, "MaNhanVien");
            lblDonVi.Text = "Khoa/phòng: " + Text(header, "TenDonVi");
            lblViTri.Text = "Vị trí: " + Text(header, "TenPhong") + " - " + Text(header, "TenToaNha");
            lblNhanVienThucHien.Text = (allocation ? "Nhân viên giao: " : "Nhân viên thu hồi: ") + Text(header, "NhanVienThucHien");
            lblLyDo.Text = "Lý do/mục đích: " + Text(header, "LyDo");
            lblGhiChu.Text = "Ghi chú: " + Text(header, "GhiChu");
            lblChuKyNhanVien.Text = allocation ? "NHÂN VIÊN GIAO" : "NHÂN VIÊN THU HỒI";
            lblChuKyNguoiDung.Text = allocation ? "NGƯỜI NHẬN" : "NGƯỜI BÀN GIAO";
            lblTenNhanVien.Text = Text(header, "NhanVienThucHien");
            lblTenNguoiDung.Text = Text(header, "NguoiSuDung");

            DataTable details = data.Tables[1].Copy();
            if (!details.Columns.Contains("TinhTrangHienThi"))
            {
                details.Columns.Add("TinhTrangHienThi", typeof(string));
            }

            foreach (DataRow row in details.Rows)
            {
                string after = Text(row, "TinhTrangSau");
                row["TinhTrangHienThi"] = string.IsNullOrWhiteSpace(after) ? Text(row, "TinhTrangTruoc") : after;
            }

            DataSource = details;
            DataMember = string.Empty;
            RequestParameters = false;
        }

        private static string Text(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToString(row[column])
                : string.Empty;
        }

        private static string DateText(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
            {
                return string.Empty;
            }

            return Convert.ToDateTime(row[column]).ToString("dd/MM/yyyy HH:mm");
        }
    }
}
