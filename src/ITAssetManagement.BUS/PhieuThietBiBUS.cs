using System;
using System.Data;
using ITAssetManagement.DAO;
using ITAssetManagement.DTO;

namespace ITAssetManagement.BUS
{
    public sealed class PhieuThietBiBUS
    {
        private readonly PhieuThietBiDAO _dao = new PhieuThietBiDAO();

        public DataTable Search(string loaiPhieu, string keyword, DateTime? tuNgay, DateTime? denNgay, string trangThai)
        {
            ValidateType(loaiPhieu);
            if (denNgay.HasValue && tuNgay.HasValue && denNgay.Value.Date < tuNgay.Value.Date)
            {
                throw new ArgumentException("Đến ngày không thể nhỏ hơn từ ngày.");
            }

            return _dao.Search(loaiPhieu, keyword, tuNgay, denNgay, trangThai);
        }

        public DataSet GetById(long id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Chưa chọn phiếu.");
            }

            return _dao.GetById(id);
        }

        public DataTable SearchAvailableDevices(string loaiPhieu, long? nguoiSuDungId, string keyword)
        {
            ValidateType(loaiPhieu);
            if (loaiPhieu == LoaiPhieuThietBi.ThuHoi && (!nguoiSuDungId.HasValue || nguoiSuDungId.Value <= 0))
            {
                return new DataTable();
            }

            return _dao.SearchAvailableDevices(loaiPhieu, nguoiSuDungId, keyword);
        }

        public DataTable SearchLabels(string keyword) => _dao.SearchLabels(keyword);

        public PhieuThietBiDTO Save(PhieuThietBiDTO x)
        {
            if (x == null)
            {
                throw new ArgumentNullException(nameof(x));
            }

            ValidateType(x.LoaiPhieu);
            if (x.NguoiSuDungID <= 0)
            {
                throw new ArgumentException(x.LoaiPhieu == LoaiPhieuThietBi.CapPhat ? "Chưa chọn người nhận." : "Chưa chọn người đang sử dụng thiết bị.");
            }

            if (x.DonViID <= 0)
            {
                throw new ArgumentException("Chưa chọn khoa/phòng.");
            }

            if (x.ToaNhaID <= 0)
            {
                throw new ArgumentException("Chưa chọn tòa nhà.");
            }

            if (x.PhongID <= 0)
            {
                throw new ArgumentException("Chưa chọn phòng lắp máy.");
            }

            if (x.NhanVienThucHienID <= 0)
            {
                throw new ArgumentException(x.LoaiPhieu == LoaiPhieuThietBi.CapPhat ? "Chưa chọn nhân viên giao." : "Chưa chọn nhân viên thu hồi.");
            }

            if (x.ChiTiet == null || x.ChiTiet.Count == 0)
            {
                throw new ArgumentException("Phiếu chưa có thiết bị.");
            }

            return _dao.Save(x);
        }

        public byte[] Confirm(long id, byte[] rowVersion)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Phiếu chưa được lưu.");
            }

            if (rowVersion == null || rowVersion.Length != 8)
            {
                throw new ArgumentException("Thiếu RowVersion của phiếu.");
            }

            return _dao.Confirm(id, rowVersion);
        }

        public void Delete(long id, byte[] rowVersion)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Chưa chọn phiếu.");
            }

            if (rowVersion == null || rowVersion.Length != 8)
            {
                throw new ArgumentException("Thiếu RowVersion của phiếu.");
            }

            _dao.Delete(id, rowVersion);
        }

        public DataSet GetPrintData(long id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Phiếu chưa được lưu.");
            }

            return _dao.GetPrintData(id);
        }

        private static void ValidateType(string loaiPhieu)
        {
            if (loaiPhieu != LoaiPhieuThietBi.CapPhat && loaiPhieu != LoaiPhieuThietBi.ThuHoi)
            {
                throw new ArgumentException("Loại phiếu thiết bị không hợp lệ.");
            }
        }
    }
}
