using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Xml;
using ITAssetManagement.DTO;

namespace ITAssetManagement.DAO
{
    public sealed class ThietBiDAO
    {
        private readonly DbProvider _db = new DbProvider();

        public DataTable Search(string keyword, int? chungLoaiId, short? trangThaiId, bool includeInactive)
        {
            return _db.ExecuteDataTable("itam.usp_ThietBi_Search",
                DbProvider.Param("@Keyword", keyword, SqlDbType.NVarChar),
                DbProvider.Param("@ChungLoaiID", chungLoaiId, SqlDbType.Int),
                DbProvider.Param("@TrangThaiID", trangThaiId, SqlDbType.SmallInt),
                DbProvider.Param("@IncludeInactive", includeInactive, SqlDbType.Bit));
        }

        public DataSet GetById(long id)
        {
            return _db.ExecuteDataSet("itam.usp_ThietBi_GetById", DbProvider.Param("@ThietBiID", id, SqlDbType.BigInt));
        }

        public ThietBiDTO Save(ThietBiDTO x)
        {
            return _db.ExecuteTransaction((cn, tx) =>
            {
                long id;
                byte[] rowVersion;
                SqlParameter[] p =
                {
                    DbProvider.Param("@ThietBiID", x.ThietBiID, SqlDbType.BigInt),
                    DbProvider.Param("@MaThietBi", x.MaThietBi, SqlDbType.NVarChar),
                    DbProvider.Param("@TenThietBi", x.TenThietBi, SqlDbType.NVarChar),
                    DbProvider.Param("@ChungLoaiID", x.ChungLoaiID, SqlDbType.Int),
                    DbProvider.Param("@HangSanXuatID", x.HangSanXuatID, SqlDbType.Int),
                    DbProvider.Param("@ModelID", x.ModelID, SqlDbType.BigInt),
                    DbProvider.Param("@ServiceTag", x.ServiceTag, SqlDbType.NVarChar),
                    DbProvider.Param("@MoTaCauHinh", x.MoTaCauHinh, SqlDbType.NVarChar),
                    DbProvider.Param("@NgayNhapKho", x.NgayNhapKho, SqlDbType.Date),
                    DbProvider.Param("@NgayMua", x.NgayMua, SqlDbType.Date),
                    DbProvider.Param("@BaoHanhThang", x.BaoHanhThang, SqlDbType.SmallInt),
                    DbProvider.Param("@NgayHetBaoHanh", x.NgayHetBaoHanh, SqlDbType.Date),
                    DbProvider.Param("@TrangThaiID", x.TrangThaiID, SqlDbType.SmallInt),
                    DbProvider.Param("@TinhTrangID", x.TinhTrangID, SqlDbType.SmallInt),
                    DbProvider.Param("@NhanVienHienTaiID", x.NhanVienHienTaiID, SqlDbType.BigInt),
                    DbProvider.Param("@DonViHienTaiID", x.DonViHienTaiID, SqlDbType.Int),
                    DbProvider.Param("@PhongHienTaiID", x.PhongHienTaiID, SqlDbType.Int),
                    DbProvider.Param("@ViTriHienTaiText", x.ViTriHienTaiText, SqlDbType.NVarChar),
                    DbProvider.Param("@NgayBanGiaoHienTai", x.NgayBanGiaoHienTai, SqlDbType.Date),
                    DbProvider.Param("@GhiChu", x.GhiChu, SqlDbType.NVarChar),
                    DbProvider.Param("@IsActive", x.IsActive, SqlDbType.Bit),
                    DbProvider.Param("@RowVersion", x.RowVersion, SqlDbType.Binary),
                    DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar)
                };
                using (SqlCommand cmd = DbProvider.CreateCommand(cn, "itam.usp_ThietBi_Save", p, tx))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException("Stored procedure không trả về mã thiết bị.");
                    }

                    id = Convert.ToInt64(reader["ThietBiID"]);
                    rowVersion = (byte[])reader["RowVersion"];
                }

                SaveComputer(cn, tx, id, x.ChiTietMayTinh);
                SaveDisplay(cn, tx, id, x.ChiTietManHinh);
                SaveCards(cn, tx, id, x.CardMang);
                SaveChecklist(cn, tx, id, x.HangMucCauHinh);
                SaveAttributes(cn, tx, id, x.ThuocTinhMoRong);

                x.ThietBiID = id;
                x.RowVersion = rowVersion;
                return x;
            });
        }

        public void Delete(long id, byte[] rowVersion)
        {
            _db.ExecuteNonQuery("itam.usp_ThietBi_Delete",
                DbProvider.Param("@ThietBiID", id, SqlDbType.BigInt),
                DbProvider.Param("@RowVersion", rowVersion, SqlDbType.Binary),
                DbProvider.Param("@UserName", Environment.UserName, SqlDbType.NVarChar));
        }

        private static void SaveComputer(SqlConnection cn, SqlTransaction tx, long id, ChiTietMayTinhDTO x)
        {
            if (x == null)
            {
                x = new ChiTietMayTinhDTO();
            }

            SqlParameter[] p =
            {
                DbProvider.Param("@ThietBiID", id, SqlDbType.BigInt), DbProvider.Param("@TenMayTinh", x.TenMayTinh, SqlDbType.NVarChar),
                DbProvider.Param("@CPUText", x.CPUText, SqlDbType.NVarChar), DbProvider.Param("@RAM_GB", x.RAM_GB, SqlDbType.Decimal),
                DbProvider.Param("@RAMText", x.RAMText, SqlDbType.NVarChar), DbProvider.Param("@Storage_GB", x.Storage_GB, SqlDbType.Decimal),
                DbProvider.Param("@StorageText", x.StorageText, SqlDbType.NVarChar), DbProvider.Param("@OSName", x.OSName, SqlDbType.NVarChar),
                DbProvider.Param("@OSVersion", x.OSVersion, SqlDbType.NVarChar), DbProvider.Param("@DomainName", x.DomainName, SqlDbType.NVarChar),
                DbProvider.Param("@IsDomainJoined", x.IsDomainJoined, SqlDbType.Bit), DbProvider.Param("@CheDoCapIP", x.CheDoCapIP, SqlDbType.VarChar), DbProvider.Param("@GhiChu", x.GhiChu, SqlDbType.NVarChar)
            };
            using (SqlCommand cmd = DbProvider.CreateCommand(cn, "itam.usp_ChiTietMayTinh_Save", p, tx))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private static void SaveDisplay(SqlConnection cn, SqlTransaction tx, long id, ChiTietManHinhDTO x)
        {
            if (x == null)
            {
                x = new ChiTietManHinhDTO();
            }

            SqlParameter[] p =
            {
                DbProvider.Param("@ThietBiID", id, SqlDbType.BigInt), DbProvider.Param("@KichThuocInch", x.KichThuocInch, SqlDbType.Decimal),
                DbProvider.Param("@DoPhanGiai", x.DoPhanGiai, SqlDbType.NVarChar), DbProvider.Param("@CongKetNoi", x.CongKetNoi, SqlDbType.NVarChar),
                DbProvider.Param("@GhiChu", x.GhiChu, SqlDbType.NVarChar)
            };
            using (SqlCommand cmd = DbProvider.CreateCommand(cn, "itam.usp_ChiTietManHinh_Save", p, tx))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private static void SaveCards(SqlConnection cn, SqlTransaction tx, long id, System.Collections.Generic.IEnumerable<CardMangDTO> items)
        {
            string xml = BuildCardsXml(items);
            SqlParameter[] p = { DbProvider.Param("@ThietBiID", id, SqlDbType.BigInt), DbProvider.Param("@CardsXml", xml, SqlDbType.Xml) };
            using (SqlCommand cmd = DbProvider.CreateCommand(cn, "itam.usp_CardMang_SaveBatch", p, tx))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private static void SaveChecklist(SqlConnection cn, SqlTransaction tx, long id, System.Collections.Generic.IEnumerable<ThietBiHangMucDTO> items)
        {
            string xml = BuildChecklistXml(items);
            SqlParameter[] p = { DbProvider.Param("@ThietBiID", id, SqlDbType.BigInt), DbProvider.Param("@ItemsXml", xml, SqlDbType.Xml) };
            using (SqlCommand cmd = DbProvider.CreateCommand(cn, "itam.usp_ThietBiHangMuc_SaveBatch", p, tx))
            {
                cmd.ExecuteNonQuery();
            }
        }


        private static void SaveAttributes(SqlConnection cn, SqlTransaction tx, long id, System.Collections.Generic.IEnumerable<ThuocTinhThietBiDTO> items)
        {
            string xml = BuildAttributesXml(items);
            SqlParameter[] p = { DbProvider.Param("@ThietBiID", id, SqlDbType.BigInt), DbProvider.Param("@ItemsXml", xml, SqlDbType.Xml) };
            using (SqlCommand cmd = DbProvider.CreateCommand(cn, "itam.usp_ThuocTinhThietBi_SaveBatch", p, tx))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private static string BuildCardsXml(System.Collections.Generic.IEnumerable<CardMangDTO> items)
        {
            StringBuilder sb = new StringBuilder();
            using (XmlWriter xw = XmlWriter.Create(sb, new XmlWriterSettings { OmitXmlDeclaration = true }))
            {
                xw.WriteStartElement("Cards");
                if (items != null)
                {
                    foreach (CardMangDTO x in items)
                    {
                        xw.WriteStartElement("Card");
                        WriteAttr(xw, "LoaiCard", x.LoaiCard); WriteAttr(xw, "MacAddress", x.MacAddress); WriteAttr(xw, "IPAddress", x.IPAddress);
                        WriteAttr(xw, "IsDHCP", x.IsDHCP.HasValue ? (x.IsDHCP.Value ? "1" : "0") : null);
                        WriteAttr(xw, "IsPrimary", x.IsPrimary ? "1" : "0"); WriteAttr(xw, "GhiChu", x.GhiChu);
                        xw.WriteEndElement();
                    }
                }

                xw.WriteEndElement();
            }
            return sb.ToString();
        }

        private static string BuildChecklistXml(System.Collections.Generic.IEnumerable<ThietBiHangMucDTO> items)
        {
            StringBuilder sb = new StringBuilder();
            using (XmlWriter xw = XmlWriter.Create(sb, new XmlWriterSettings { OmitXmlDeclaration = true }))
            {
                xw.WriteStartElement("Items");
                if (items != null)
                {
                    foreach (ThietBiHangMucDTO x in items)
                    {
                        xw.WriteStartElement("Item");
                        WriteAttr(xw, "HangMucID", x.HangMucID.ToString(CultureInfo.InvariantCulture)); WriteAttr(xw, "TrangThai", x.TrangThai);
                        WriteAttr(xw, "PhienBan", x.PhienBan); WriteAttr(xw, "NgayHoanThanh", x.NgayHoanThanh?.ToString("yyyy-MM-dd"));
                        WriteAttr(xw, "NguoiThucHienID", x.NguoiThucHienID?.ToString(CultureInfo.InvariantCulture)); WriteAttr(xw, "GhiChu", x.GhiChu);
                        xw.WriteEndElement();
                    }
                }

                xw.WriteEndElement();
            }
            return sb.ToString();
        }


        private static string BuildAttributesXml(System.Collections.Generic.IEnumerable<ThuocTinhThietBiDTO> items)
        {
            StringBuilder sb = new StringBuilder();
            using (XmlWriter xw = XmlWriter.Create(sb, new XmlWriterSettings { OmitXmlDeclaration = true }))
            {
                xw.WriteStartElement("Items");
                if (items != null)
                {
                    foreach (ThuocTinhThietBiDTO x in items)
                    {
                        xw.WriteStartElement("Item");
                        WriteAttr(xw, "MaThuocTinh", x.MaThuocTinh); WriteAttr(xw, "TenThuocTinh", x.TenThuocTinh);
                        WriteAttr(xw, "GiaTriChuoi", x.GiaTriChuoi); WriteAttr(xw, "GiaTriSo", x.GiaTriSo?.ToString(CultureInfo.InvariantCulture));
                        WriteAttr(xw, "GiaTriNgay", x.GiaTriNgay?.ToString("yyyy-MM-dd")); WriteAttr(xw, "GiaTriBit", x.GiaTriBit.HasValue ? (x.GiaTriBit.Value ? "1" : "0") : null);
                        WriteAttr(xw, "DonViTinh", x.DonViTinh); WriteAttr(xw, "ThuTu", x.ThuTu.ToString(CultureInfo.InvariantCulture));
                        xw.WriteEndElement();
                    }
                }

                xw.WriteEndElement();
            }
            return sb.ToString();
        }

        private static void WriteAttr(XmlWriter writer, string name, string value)
        {
            if (value == null)
            {
                return;
            }

            writer.WriteAttributeString(name, value);
        }
    }
}
