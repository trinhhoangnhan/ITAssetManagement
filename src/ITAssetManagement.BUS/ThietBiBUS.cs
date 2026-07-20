using System;
using System.Data;
using ITAssetManagement.DAO;
using ITAssetManagement.DTO;

namespace ITAssetManagement.BUS
{
    public sealed class ThietBiBUS
    {
        private readonly ThietBiDAO _dao = new ThietBiDAO();
        public DataTable Search(string keyword, int? categoryId, short? statusId, bool includeInactive) => _dao.Search(keyword, categoryId, statusId, includeInactive);
        public DataSet GetById(long id) { if (id <= 0) { throw new ArgumentException("Mã thiết bị không hợp lệ."); } return _dao.GetById(id); }
        public ThietBiDTO Save(ThietBiDTO x)
        {
            if (x == null)
            {
                throw new ArgumentNullException(nameof(x));
            }

            x.MaThietBi = ValidationHelper.Code(x.MaThietBi, "Mã thiết bị");
            if (x.ChungLoaiID <= 0)
            {
                throw new ArgumentException("Chưa chọn chủng loại thiết bị.");
            }

            if (x.TrangThaiID <= 0)
            {
                throw new ArgumentException("Chưa chọn trạng thái thiết bị.");
            }

            if (x.NgayHetBaoHanh.HasValue && x.NgayMua.HasValue && x.NgayHetBaoHanh.Value.Date < x.NgayMua.Value.Date)
            {
                throw new ArgumentException("Ngày hết bảo hành không thể nhỏ hơn ngày mua.");
            }

            Normalize(x);
            return _dao.Save(x);
        }
        public void Delete(long id, byte[] rowVersion) { if (id <= 0) { throw new ArgumentException("Chưa chọn thiết bị."); } _dao.Delete(id, rowVersion); }
        private static void Normalize(ThietBiDTO x)
        {
            x.TenThietBi = ValidationHelper.NullIfWhiteSpace(x.TenThietBi);
            x.ServiceTag = ValidationHelper.NullIfWhiteSpace(x.ServiceTag);
            x.MoTaCauHinh = ValidationHelper.NullIfWhiteSpace(x.MoTaCauHinh);
            x.ViTriHienTaiText = ValidationHelper.NullIfWhiteSpace(x.ViTriHienTaiText);
            x.GhiChu = ValidationHelper.NullIfWhiteSpace(x.GhiChu);
        }
    }
}
