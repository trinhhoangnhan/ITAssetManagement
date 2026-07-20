using System;
using System.Data;
using ITAssetManagement.DAO;
using ITAssetManagement.DTO;

namespace ITAssetManagement.BUS
{
    public sealed class MasterDataBUS
    {
        private readonly MasterDataDAO _dao = new MasterDataDAO();
        public DataTable GetToaNha(bool all = false) => _dao.GetToaNha(all);
        public int Save(ToaNhaDTO x) { x.MaToaNha = ValidationHelper.Code(x.MaToaNha, "Mã tòa nhà"); x.TenToaNha = ValidationHelper.Required(x.TenToaNha, "Tên tòa nhà"); x.GhiChu = ValidationHelper.NullIfWhiteSpace(x.GhiChu); return _dao.SaveToaNha(x); }
        public void DeleteToaNha(int id) { if (id <= 0) { throw new ArgumentException("Chưa chọn tòa nhà."); } _dao.DeleteToaNha(id); }

        public DataTable GetDonVi(bool all = false) => _dao.GetDonVi(all);
        public int Save(DonViDTO x) { x.MaDonVi = ValidationHelper.Code(x.MaDonVi, "Mã đơn vị"); x.TenDonVi = ValidationHelper.Required(x.TenDonVi, "Tên đơn vị"); return _dao.SaveDonVi(x); }
        public void DeleteDonVi(int id) { if (id <= 0) { throw new ArgumentException("Chưa chọn đơn vị."); } _dao.DeleteDonVi(id); }

        public DataTable GetPhong(bool all = false) => _dao.GetPhong(all);
        public int Save(PhongDTO x) { x.MaPhong = ValidationHelper.Code(x.MaPhong, "Mã phòng"); x.TenPhong = ValidationHelper.Required(x.TenPhong, "Tên phòng"); return _dao.SavePhong(x); }
        public void DeletePhong(int id) { if (id <= 0) { throw new ArgumentException("Chưa chọn phòng."); } _dao.DeletePhong(id); }

        public DataTable GetNhanVien(bool all = false) => _dao.GetNhanVien(all);
        public long Save(NhanVienDTO x) { x.MaNhanVien = ValidationHelper.Code(x.MaNhanVien, "Mã nhân viên"); x.HoTen = ValidationHelper.Required(x.HoTen, "Họ tên"); return _dao.SaveNhanVien(x); }
        public void DeleteNhanVien(long id) { if (id <= 0) { throw new ArgumentException("Chưa chọn nhân viên."); } _dao.DeleteNhanVien(id); }

        public DataTable GetChungLoai(bool all = false) => _dao.GetChungLoai(all);
        public int Save(ChungLoaiThietBiDTO x) { x.MaChungLoai = ValidationHelper.Code(x.MaChungLoai, "Mã chủng loại"); x.TenChungLoai = ValidationHelper.Required(x.TenChungLoai, "Tên chủng loại"); return _dao.SaveChungLoai(x); }
        public void DeleteChungLoai(int id) { if (id <= 0) { throw new ArgumentException("Chưa chọn chủng loại."); } _dao.DeleteChungLoai(id); }

        public DataTable GetHangSanXuat(bool all = false) => _dao.GetHangSanXuat(all);
        public int Save(HangSanXuatDTO x) { x.TenHang = ValidationHelper.Required(x.TenHang, "Tên hãng"); x.MaHang = ValidationHelper.NullIfWhiteSpace(x.MaHang)?.ToUpperInvariant(); return _dao.SaveHangSanXuat(x); }
        public void DeleteHangSanXuat(int id) { if (id <= 0) { throw new ArgumentException("Chưa chọn hãng."); } _dao.DeleteHangSanXuat(id); }

        public DataTable GetModel(bool all = false) => _dao.GetModel(all);
        public long Save(ModelThietBiDTO x) { if (x.ChungLoaiID <= 0) { throw new ArgumentException("Chưa chọn chủng loại."); } x.TenModel = ValidationHelper.Required(x.TenModel, "Tên model"); return _dao.SaveModel(x); }
        public void DeleteModel(long id) { if (id <= 0) { throw new ArgumentException("Chưa chọn model."); } _dao.DeleteModel(id); }

        public DataTable GetTrangThai() => _dao.GetTrangThai();
        public DataTable GetTinhTrang() => _dao.GetTinhTrang();
        public DataTable GetHangMucCauHinh(int? chungLoaiId = null) => _dao.GetHangMucCauHinh(chungLoaiId);
    }
}
