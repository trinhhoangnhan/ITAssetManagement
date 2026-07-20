using System;
using System.Data;
using System.Data.SqlClient;
using ITAssetManagement.DTO;

namespace ITAssetManagement.DAO
{
    public sealed class MasterDataDAO
    {
        private readonly DbProvider _db = new DbProvider();

        public DataTable GetToaNha(bool includeInactive) => _db.ExecuteDataTable("itam.usp_ToaNha_GetAll", DbProvider.Param("@IncludeInactive", includeInactive, SqlDbType.Bit));
        public int SaveToaNha(ToaNhaDTO x) => Convert.ToInt32(_db.ExecuteScalar("itam.usp_ToaNha_Save",
            DbProvider.Param("@ToaNhaID", x.ToaNhaID, SqlDbType.Int), DbProvider.Param("@MaToaNha", x.MaToaNha, SqlDbType.NVarChar),
            DbProvider.Param("@TenToaNha", x.TenToaNha, SqlDbType.NVarChar), DbProvider.Param("@GhiChu", x.GhiChu, SqlDbType.NVarChar),
            DbProvider.Param("@IsActive", x.IsActive, SqlDbType.Bit), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar)));
        public void DeleteToaNha(int id) => _db.ExecuteNonQuery("itam.usp_ToaNha_Delete", DbProvider.Param("@ToaNhaID", id, SqlDbType.Int), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar));

        public DataTable GetDonVi(bool includeInactive) => _db.ExecuteDataTable("itam.usp_DonVi_GetAll", DbProvider.Param("@IncludeInactive", includeInactive, SqlDbType.Bit));
        public int SaveDonVi(DonViDTO x) => Convert.ToInt32(_db.ExecuteScalar("itam.usp_DonVi_Save",
            DbProvider.Param("@DonViID", x.DonViID, SqlDbType.Int), DbProvider.Param("@MaDonVi", x.MaDonVi, SqlDbType.NVarChar),
            DbProvider.Param("@TenDonVi", x.TenDonVi, SqlDbType.NVarChar), DbProvider.Param("@TenVietTat", x.TenVietTat, SqlDbType.NVarChar),
            DbProvider.Param("@MaBHYT", x.MaBHYT, SqlDbType.NVarChar), DbProvider.Param("@TenBHYT", x.TenBHYT, SqlDbType.NVarChar),
            DbProvider.Param("@MoTa", x.MoTa, SqlDbType.NVarChar), DbProvider.Param("@IsActive", x.IsActive, SqlDbType.Bit),
            DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar)));
        public void DeleteDonVi(int id) => _db.ExecuteNonQuery("itam.usp_DonVi_Delete", DbProvider.Param("@DonViID", id, SqlDbType.Int), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar));

        public DataTable GetPhong(bool includeInactive) => _db.ExecuteDataTable("itam.usp_Phong_GetAll", DbProvider.Param("@IncludeInactive", includeInactive, SqlDbType.Bit));
        public int SavePhong(PhongDTO x) => Convert.ToInt32(_db.ExecuteScalar("itam.usp_Phong_Save",
            DbProvider.Param("@PhongID", x.PhongID, SqlDbType.Int), DbProvider.Param("@MaPhong", x.MaPhong, SqlDbType.NVarChar),
            DbProvider.Param("@TenPhong", x.TenPhong, SqlDbType.NVarChar), DbProvider.Param("@DonViID", x.DonViID, SqlDbType.Int),
            DbProvider.Param("@ToaNhaID", x.ToaNhaID, SqlDbType.Int), DbProvider.Param("@DiaDiem", x.DiaDiem, SqlDbType.NVarChar),
            DbProvider.Param("@LoaiPhongNguon", x.LoaiPhongNguon, SqlDbType.NVarChar), DbProvider.Param("@GhiChu", x.GhiChu, SqlDbType.NVarChar),
            DbProvider.Param("@IsActive", x.IsActive, SqlDbType.Bit), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar)));
        public void DeletePhong(int id) => _db.ExecuteNonQuery("itam.usp_Phong_Delete", DbProvider.Param("@PhongID", id, SqlDbType.Int), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar));

        public DataTable GetNhanVien(bool includeInactive) => _db.ExecuteDataTable("itam.usp_NhanVien_GetAll", DbProvider.Param("@IncludeInactive", includeInactive, SqlDbType.Bit));
        public long SaveNhanVien(NhanVienDTO x) => Convert.ToInt64(_db.ExecuteScalar("itam.usp_NhanVien_Save",
            DbProvider.Param("@NhanVienID", x.NhanVienID, SqlDbType.BigInt), DbProvider.Param("@MaNhanVien", x.MaNhanVien, SqlDbType.NVarChar),
            DbProvider.Param("@HoTen", x.HoTen, SqlDbType.NVarChar), DbProvider.Param("@NgaySinh", x.NgaySinh, SqlDbType.Date),
            DbProvider.Param("@GioiTinh", x.GioiTinh, SqlDbType.TinyInt), DbProvider.Param("@Email", x.Email, SqlDbType.NVarChar),
            DbProvider.Param("@SoDienThoai", x.SoDienThoai, SqlDbType.NVarChar), DbProvider.Param("@MaChucVu", x.MaChucVu, SqlDbType.NVarChar),
            DbProvider.Param("@ChucDanh", x.ChucDanh, SqlDbType.NVarChar), DbProvider.Param("@IsActive", x.IsActive, SqlDbType.Bit),
            DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar)));
        public void DeleteNhanVien(long id) => _db.ExecuteNonQuery("itam.usp_NhanVien_Delete", DbProvider.Param("@NhanVienID", id, SqlDbType.BigInt), DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar));

        public DataTable GetChungLoai(bool includeInactive) => _db.ExecuteDataTable("itam.usp_ChungLoai_GetAll", DbProvider.Param("@IncludeInactive", includeInactive, SqlDbType.Bit));
        public int SaveChungLoai(ChungLoaiThietBiDTO x) => Convert.ToInt32(_db.ExecuteScalar("itam.usp_ChungLoai_Save",
            DbProvider.Param("@ChungLoaiID", x.ChungLoaiID, SqlDbType.Int), DbProvider.Param("@MaChungLoai", x.MaChungLoai, SqlDbType.VarChar),
            DbProvider.Param("@TenChungLoai", x.TenChungLoai, SqlDbType.NVarChar), DbProvider.Param("@TienToMaTaiSan", x.TienToMaTaiSan, SqlDbType.VarChar),
            DbProvider.Param("@LaMayTinh", x.LaMayTinh, SqlDbType.Bit), DbProvider.Param("@LaThietBiHienThi", x.LaThietBiHienThi, SqlDbType.Bit),
            DbProvider.Param("@CoKetNoiMang", x.CoKetNoiMang, SqlDbType.Bit), DbProvider.Param("@IsActive", x.IsActive, SqlDbType.Bit),
            DbProvider.Param("@ThuTu", x.ThuTu, SqlDbType.Int)));
        public void DeleteChungLoai(int id) => _db.ExecuteNonQuery("itam.usp_ChungLoai_Delete", DbProvider.Param("@ChungLoaiID", id, SqlDbType.Int));

        public DataTable GetHangSanXuat(bool includeInactive) => _db.ExecuteDataTable("itam.usp_HangSanXuat_GetAll", DbProvider.Param("@IncludeInactive", includeInactive, SqlDbType.Bit));
        public int SaveHangSanXuat(HangSanXuatDTO x) => Convert.ToInt32(_db.ExecuteScalar("itam.usp_HangSanXuat_Save",
            DbProvider.Param("@HangSanXuatID", x.HangSanXuatID, SqlDbType.Int), DbProvider.Param("@MaHang", x.MaHang, SqlDbType.VarChar),
            DbProvider.Param("@TenHang", x.TenHang, SqlDbType.NVarChar), DbProvider.Param("@IsActive", x.IsActive, SqlDbType.Bit)));
        public void DeleteHangSanXuat(int id) => _db.ExecuteNonQuery("itam.usp_HangSanXuat_Delete", DbProvider.Param("@HangSanXuatID", id, SqlDbType.Int));

        public DataTable GetModel(bool includeInactive) => _db.ExecuteDataTable("itam.usp_Model_GetAll", DbProvider.Param("@IncludeInactive", includeInactive, SqlDbType.Bit));
        public long SaveModel(ModelThietBiDTO x) => Convert.ToInt64(_db.ExecuteScalar("itam.usp_Model_Save",
            DbProvider.Param("@ModelID", x.ModelID, SqlDbType.BigInt), DbProvider.Param("@ChungLoaiID", x.ChungLoaiID, SqlDbType.Int),
            DbProvider.Param("@HangSanXuatID", x.HangSanXuatID, SqlDbType.Int), DbProvider.Param("@MaModel", x.MaModel, SqlDbType.NVarChar),
            DbProvider.Param("@TenModel", x.TenModel, SqlDbType.NVarChar), DbProvider.Param("@MoTa", x.MoTa, SqlDbType.NVarChar),
            DbProvider.Param("@BaoHanhMacDinhThang", x.BaoHanhMacDinhThang, SqlDbType.SmallInt), DbProvider.Param("@ThongSoJson", x.ThongSoJson, SqlDbType.NVarChar),
            DbProvider.Param("@IsActive", x.IsActive, SqlDbType.Bit)));
        public void DeleteModel(long id) => _db.ExecuteNonQuery("itam.usp_Model_Delete", DbProvider.Param("@ModelID", id, SqlDbType.BigInt));

        public DataTable GetTrangThai() => _db.ExecuteDataTable("itam.usp_TrangThai_GetAll");
        public DataTable GetTinhTrang() => _db.ExecuteDataTable("itam.usp_TinhTrang_GetAll");
        public DataTable GetHangMucCauHinh(int? chungLoaiId) => _db.ExecuteDataTable("itam.usp_HangMucCauHinh_GetAll", DbProvider.Param("@ChungLoaiID", chungLoaiId, SqlDbType.Int));
    }
}
