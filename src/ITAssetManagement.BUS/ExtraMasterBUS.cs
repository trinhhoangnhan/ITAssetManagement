using System;
using System.Data;
using ITAssetManagement.DAO;
using ITAssetManagement.DTO;

namespace ITAssetManagement.BUS
{
    public sealed class ExtraMasterBUS
    {
        private readonly ExtraMasterDAO _dao = new ExtraMasterDAO();
        public DataTable GetTrangThai(bool all = false) => _dao.GetTrangThai(all);
        public short Save(TrangThaiThietBiDTO x) { x.MaTrangThai = ValidationHelper.Code(x.MaTrangThai, "Mã trạng thái"); x.TenTrangThai = ValidationHelper.Required(x.TenTrangThai, "Tên trạng thái"); return _dao.SaveTrangThai(x); }
        public void DeleteTrangThai(short id) { if (id <= 0) { throw new ArgumentException("Chưa chọn trạng thái."); } _dao.DeleteTrangThai(id); }
        public DataTable GetTinhTrang(bool all = false) => _dao.GetTinhTrang(all);
        public short Save(TinhTrangThietBiDTO x) { x.MaTinhTrang = ValidationHelper.Code(x.MaTinhTrang, "Mã tình trạng"); x.TenTinhTrang = ValidationHelper.Required(x.TenTinhTrang, "Tên tình trạng"); return _dao.SaveTinhTrang(x); }
        public void DeleteTinhTrang(short id) { if (id <= 0) { throw new ArgumentException("Chưa chọn tình trạng."); } _dao.DeleteTinhTrang(id); }
        public DataTable GetHangMuc(bool all = false) => _dao.GetHangMuc(all);
        public int Save(HangMucCauHinhDTO x) { x.MaHangMuc = ValidationHelper.Code(x.MaHangMuc, "Mã hạng mục"); x.TenHangMuc = ValidationHelper.Required(x.TenHangMuc, "Tên hạng mục"); x.LoaiHangMuc = ValidationHelper.Required(x.LoaiHangMuc, "Loại hạng mục").ToUpperInvariant(); return _dao.SaveHangMuc(x); }
        public void DeleteHangMuc(int id) { if (id <= 0) { throw new ArgumentException("Chưa chọn hạng mục."); } _dao.DeleteHangMuc(id); }
        public DataTable GetDonViToaNha() => _dao.GetDonViToaNha();
        public void Save(DonViToaNhaDTO x) { if (x.DonViID <= 0 || x.ToaNhaID <= 0) { throw new ArgumentException("Chưa chọn đơn vị hoặc tòa nhà."); } _dao.SaveDonViToaNha(x); }
        public void DeleteDonViToaNha(int donViId, int toaNhaId) => _dao.DeleteDonViToaNha(donViId, toaNhaId);
        public DataTable GetNhanVienDonVi() => _dao.GetNhanVienDonVi();
        public void Save(NhanVienDonViDTO x) { if (x.NhanVienID <= 0 || x.DonViID <= 0) { throw new ArgumentException("Chưa chọn nhân viên hoặc đơn vị."); } if (x.DenNgay.HasValue && x.TuNgay.HasValue && x.DenNgay.Value < x.TuNgay.Value) { throw new ArgumentException("Đến ngày không thể nhỏ hơn từ ngày."); } _dao.SaveNhanVienDonVi(x); }
        public void DeleteNhanVienDonVi(long nhanVienId, int donViId) => _dao.DeleteNhanVienDonVi(nhanVienId, donViId);
    }
}
