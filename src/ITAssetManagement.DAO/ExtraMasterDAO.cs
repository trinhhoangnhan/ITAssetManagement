using System;
using System.Data;
using System.Data.SqlClient;
using ITAssetManagement.DTO;

namespace ITAssetManagement.DAO
{
    public sealed class ExtraMasterDAO
    {
        private readonly DbProvider _db = new DbProvider();

        public DataTable GetTrangThai(bool includeInactive) => _db.ExecuteDataTable("itam.usp_TrangThai_GetAllFull", DbProvider.Param("@IncludeInactive", includeInactive, SqlDbType.Bit));
        public short SaveTrangThai(TrangThaiThietBiDTO x) => Convert.ToInt16(_db.ExecuteScalar("itam.usp_TrangThai_Save",
            DbProvider.Param("@TrangThaiID", x.TrangThaiID, SqlDbType.SmallInt), DbProvider.Param("@MaTrangThai", x.MaTrangThai, SqlDbType.VarChar),
            DbProvider.Param("@TenTrangThai", x.TenTrangThai, SqlDbType.NVarChar), DbProvider.Param("@IsTerminal", x.IsTerminal, SqlDbType.Bit),
            DbProvider.Param("@ThuTu", x.ThuTu, SqlDbType.Int), DbProvider.Param("@IsActive", x.IsActive, SqlDbType.Bit)));
        public void DeleteTrangThai(short id) => _db.ExecuteNonQuery("itam.usp_TrangThai_Delete", DbProvider.Param("@TrangThaiID", id, SqlDbType.SmallInt));

        public DataTable GetTinhTrang(bool includeInactive) => _db.ExecuteDataTable("itam.usp_TinhTrang_GetAllFull", DbProvider.Param("@IncludeInactive", includeInactive, SqlDbType.Bit));
        public short SaveTinhTrang(TinhTrangThietBiDTO x) => Convert.ToInt16(_db.ExecuteScalar("itam.usp_TinhTrang_Save",
            DbProvider.Param("@TinhTrangID", x.TinhTrangID, SqlDbType.SmallInt), DbProvider.Param("@MaTinhTrang", x.MaTinhTrang, SqlDbType.VarChar),
            DbProvider.Param("@TenTinhTrang", x.TenTinhTrang, SqlDbType.NVarChar), DbProvider.Param("@ThuTu", x.ThuTu, SqlDbType.Int),
            DbProvider.Param("@IsActive", x.IsActive, SqlDbType.Bit)));
        public void DeleteTinhTrang(short id) => _db.ExecuteNonQuery("itam.usp_TinhTrang_Delete", DbProvider.Param("@TinhTrangID", id, SqlDbType.SmallInt));

        public DataTable GetHangMuc(bool includeInactive) => _db.ExecuteDataTable("itam.usp_HangMucCauHinh_GetAllFull", DbProvider.Param("@IncludeInactive", includeInactive, SqlDbType.Bit));
        public int SaveHangMuc(HangMucCauHinhDTO x) => Convert.ToInt32(_db.ExecuteScalar("itam.usp_HangMucCauHinh_Save",
            DbProvider.Param("@HangMucID", x.HangMucID, SqlDbType.Int), DbProvider.Param("@MaHangMuc", x.MaHangMuc, SqlDbType.VarChar),
            DbProvider.Param("@TenHangMuc", x.TenHangMuc, SqlDbType.NVarChar), DbProvider.Param("@LoaiHangMuc", x.LoaiHangMuc, SqlDbType.VarChar),
            DbProvider.Param("@ChungLoaiID", x.ChungLoaiID, SqlDbType.Int), DbProvider.Param("@IsActive", x.IsActive, SqlDbType.Bit), DbProvider.Param("@ThuTu", x.ThuTu, SqlDbType.Int)));
        public void DeleteHangMuc(int id) => _db.ExecuteNonQuery("itam.usp_HangMucCauHinh_Delete", DbProvider.Param("@HangMucID", id, SqlDbType.Int));

        public DataTable GetDonViToaNha() => _db.ExecuteDataTable("itam.usp_DonViToaNha_GetAll");
        public void SaveDonViToaNha(DonViToaNhaDTO x) => _db.ExecuteNonQuery("itam.usp_DonViToaNha_Save",
            DbProvider.Param("@DonViID", x.DonViID, SqlDbType.Int), DbProvider.Param("@ToaNhaID", x.ToaNhaID, SqlDbType.Int), DbProvider.Param("@IsPrimary", x.IsPrimary, SqlDbType.Bit));
        public void DeleteDonViToaNha(int donViId, int toaNhaId) => _db.ExecuteNonQuery("itam.usp_DonViToaNha_Delete",
            DbProvider.Param("@DonViID", donViId, SqlDbType.Int), DbProvider.Param("@ToaNhaID", toaNhaId, SqlDbType.Int));

        public DataTable GetNhanVienDonVi() => _db.ExecuteDataTable("itam.usp_NhanVienDonVi_GetAll");
        public void SaveNhanVienDonVi(NhanVienDonViDTO x) => _db.ExecuteNonQuery("itam.usp_NhanVienDonVi_Save",
            DbProvider.Param("@NhanVienID", x.NhanVienID, SqlDbType.BigInt), DbProvider.Param("@DonViID", x.DonViID, SqlDbType.Int),
            DbProvider.Param("@IsPrimary", x.IsPrimary, SqlDbType.Bit), DbProvider.Param("@TuNgay", x.TuNgay, SqlDbType.Date), DbProvider.Param("@DenNgay", x.DenNgay, SqlDbType.Date));
        public void DeleteNhanVienDonVi(long nhanVienId, int donViId) => _db.ExecuteNonQuery("itam.usp_NhanVienDonVi_Delete",
            DbProvider.Param("@NhanVienID", nhanVienId, SqlDbType.BigInt), DbProvider.Param("@DonViID", donViId, SqlDbType.Int));
    }
}
