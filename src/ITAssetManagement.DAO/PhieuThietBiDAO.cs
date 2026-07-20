using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security;
using System.Text;
using ITAssetManagement.DTO;

namespace ITAssetManagement.DAO
{
    public sealed class PhieuThietBiDAO
    {
        private readonly DbProvider _db = new DbProvider();

        public DataTable Search(string loaiPhieu, string keyword, DateTime? tuNgay, DateTime? denNgay, string trangThai)
        {
            return _db.ExecuteDataTable("itam.usp_PhieuThietBi_Search",
                DbProvider.Param("@LoaiPhieu", loaiPhieu, SqlDbType.VarChar),
                DbProvider.Param("@Keyword", keyword, SqlDbType.NVarChar),
                DbProvider.Param("@TuNgay", tuNgay, SqlDbType.Date),
                DbProvider.Param("@DenNgay", denNgay, SqlDbType.Date),
                DbProvider.Param("@TrangThaiPhieu", trangThai, SqlDbType.VarChar));
        }

        public DataSet GetById(long phieuId)
        {
            return _db.ExecuteDataSet("itam.usp_PhieuThietBi_GetById",
                DbProvider.Param("@PhieuID", phieuId, SqlDbType.BigInt));
        }

        public DataTable SearchAvailableDevices(string loaiPhieu, long? nguoiSuDungId, string keyword)
        {
            return _db.ExecuteDataTable("itam.usp_ThietBi_SearchForMovement",
                DbProvider.Param("@LoaiPhieu", loaiPhieu, SqlDbType.VarChar),
                DbProvider.Param("@NguoiSuDungID", nguoiSuDungId, SqlDbType.BigInt),
                DbProvider.Param("@Keyword", keyword, SqlDbType.NVarChar));
        }

        public DataTable SearchLabels(string keyword)
        {
            return _db.ExecuteDataTable("itam.usp_ThietBi_SearchForLabel",
                DbProvider.Param("@Keyword", keyword, SqlDbType.NVarChar));
        }

        public PhieuThietBiDTO Save(PhieuThietBiDTO x)
        {
            string itemsXml = BuildItemsXml(x.ChiTiet);
            SqlParameter[] p =
            {
                DbProvider.Param("@PhieuID", x.PhieuID, SqlDbType.BigInt),
                DbProvider.Param("@SoPhieu", x.SoPhieu, SqlDbType.NVarChar),
                DbProvider.Param("@LoaiPhieu", x.LoaiPhieu, SqlDbType.VarChar),
                DbProvider.Param("@NgayPhieu", x.NgayPhieu, SqlDbType.DateTime2),
                DbProvider.Param("@NguoiSuDungID", x.NguoiSuDungID, SqlDbType.BigInt),
                DbProvider.Param("@DonViID", x.DonViID, SqlDbType.Int),
                DbProvider.Param("@ToaNhaID", x.ToaNhaID, SqlDbType.Int),
                DbProvider.Param("@PhongID", x.PhongID, SqlDbType.Int),
                DbProvider.Param("@NhanVienThucHienID", x.NhanVienThucHienID, SqlDbType.BigInt),
                DbProvider.Param("@LyDo", x.LyDo, SqlDbType.NVarChar),
                DbProvider.Param("@GhiChu", x.GhiChu, SqlDbType.NVarChar),
                DbProvider.Param("@ItemsXml", itemsXml, SqlDbType.Xml),
                DbProvider.Param("@PhieuGhiNhanNguonID", x.PhieuGhiNhanNguonID, SqlDbType.BigInt),
                DbProvider.Param("@NguonTaoPhieu", x.NguonTaoPhieu, SqlDbType.VarChar),
                DbProvider.Param("@RowVersion", x.RowVersion, SqlDbType.Binary),
                DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar)
            };
            using (DataTable table = _db.ExecuteDataTable("itam.usp_PhieuThietBi_Save", p))
            {
                if (table.Rows.Count == 0)
                {
                    throw new InvalidOperationException("Stored procedure không trả dữ liệu phiếu.");
                }

                DataRow row = table.Rows[0];
                x.PhieuID = Convert.ToInt64(row["PhieuID"]);
                x.SoPhieu = Convert.ToString(row["SoPhieu"]);
                x.TrangThaiPhieu = Convert.ToString(row["TrangThaiPhieu"]);
                x.RowVersion = (byte[])row["RowVersion"];
                return x;
            }
        }

        public byte[] Confirm(long phieuId, byte[] rowVersion)
        {
            object result = _db.ExecuteScalar("itam.usp_PhieuThietBi_Confirm",
                DbProvider.Param("@PhieuID", phieuId, SqlDbType.BigInt),
                DbProvider.Param("@RowVersion", rowVersion, SqlDbType.Binary),
                DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar));
            return result == null || result == DBNull.Value ? null : (byte[])result;
        }

        public void Delete(long phieuId, byte[] rowVersion)
        {
            _db.ExecuteNonQuery("itam.usp_PhieuThietBi_Delete",
                DbProvider.Param("@PhieuID", phieuId, SqlDbType.BigInt),
                DbProvider.Param("@RowVersion", rowVersion, SqlDbType.Binary));
        }

        public DataSet GetPrintData(long phieuId)
        {
            return _db.ExecuteDataSet("itam.usp_PhieuThietBi_GetPrintData",
                DbProvider.Param("@PhieuID", phieuId, SqlDbType.BigInt));
        }

        private static string BuildItemsXml(IEnumerable<PhieuThietBiChiTietDTO> items)
        {
            StringBuilder sb = new StringBuilder("<Items>");
            if (items != null)
            {
                foreach (PhieuThietBiChiTietDTO item in items)
                {
                    if (item == null || item.ThietBiID <= 0)
                    {
                        continue;
                    }

                    sb.Append("<Item ThietBiID=\"").Append(item.ThietBiID.ToString(CultureInfo.InvariantCulture)).Append("\"");
                    if (item.TinhTrangSauID.HasValue)
                    {
                        sb.Append(" TinhTrangSauID=\"").Append(item.TinhTrangSauID.Value.ToString(CultureInfo.InvariantCulture)).Append("\"");
                    }

                    if (item.HuongXuTriTrangThaiID.HasValue)
                    {
                        sb.Append(" HuongXuTriTrangThaiID=\"").Append(item.HuongXuTriTrangThaiID.Value.ToString(CultureInfo.InvariantCulture)).Append("\"");
                    }

                    if (!string.IsNullOrWhiteSpace(item.GhiChu))
                    {
                        sb.Append(" GhiChu=\"").Append(Escape(item.GhiChu)).Append("\"");
                    }

                    sb.Append(" />");
                }
            }
            return sb.Append("</Items>").ToString();
        }

        private static string Escape(string value)
        {
            return SecurityElement.Escape(value) ?? string.Empty;
        }
    }
}
