using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using ITAssetManagement.DAO;
using ITAssetManagement.DTO;

namespace ITAssetManagement.BUS
{
    public sealed class CatalogTransferBUS
    {
        private readonly CatalogTransferDAO _dao = new CatalogTransferDAO();
        private readonly MasterDataBUS _master = new MasterDataBUS();
        private readonly ExtraMasterBUS _extra = new ExtraMasterBUS();

        public DataTable GetExportData(string catalogKey, bool includeInactive)
            => _dao.GetExportData(NormalizeKey(catalogKey), includeInactive);

        public CatalogImportResult Import(string catalogKey, DataTable data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            string key = NormalizeKey(catalogKey);
            CatalogImportResult result = new CatalogImportResult();
            for (int i = 0; i < data.Rows.Count; i++)
            {
                DataRow row = data.Rows[i];
                if (IsEmpty(row))
                {
                    continue;
                }

                try
                {
                    bool existed = ImportRow(key, row);
                    if (existed)
                    {
                        result.Updated++;
                    }
                    else
                    {
                        result.Inserted++;
                    }
                }
                catch (Exception ex)
                {
                    result.Failed++;
                    result.Errors.Add("Dòng " + (i + 2) + ": " + ex.Message);
                }
            }
            return result;
        }

        private bool ImportRow(string key, DataRow r)
        {
            switch (key)
            {
                case "TOANHA": return ImportToaNha(r);
                case "DONVI": return ImportDonVi(r);
                case "PHONG": return ImportPhong(r);
                case "NHANVIEN": return ImportNhanVien(r);
                case "CHUNGLOAI": return ImportChungLoai(r);
                case "HANGSANXUAT": return ImportHang(r);
                case "MODEL": return ImportModel(r);
                case "TRANGTHAI": return ImportTrangThai(r);
                case "TINHTRANG": return ImportTinhTrang(r);
                case "HANGMUC": return ImportHangMuc(r);
                case "DONVI_TOANHA": return ImportDonViToaNha(r);
                case "NHANVIEN_DONVI": return ImportNhanVienDonVi(r);
                default: throw new ArgumentException("Danh mục import không được hỗ trợ: " + key);
            }
        }

        private bool ImportToaNha(DataRow r)
        {
            string code = Required(r, "MaToaNha"); DataRow old = Find(_master.GetToaNha(true), "MaToaNha", code);
            _master.Save(new ToaNhaDTO { ToaNhaID = ExistingInt(old, "ToaNhaID"), MaToaNha = code, TenToaNha = Required(r, "TenToaNha"), GhiChu = Text(r, "GhiChu"), IsActive = Bool(r, "IsActive", true) }); return old != null;
        }
        private bool ImportDonVi(DataRow r)
        {
            string code = Required(r, "MaDonVi"); DataRow old = Find(_master.GetDonVi(true), "MaDonVi", code);
            _master.Save(new DonViDTO { DonViID = ExistingInt(old, "DonViID"), MaDonVi = code, TenDonVi = Required(r, "TenDonVi"), TenVietTat = Text(r, "TenVietTat"), MaBHYT = Text(r, "MaBHYT"), TenBHYT = Text(r, "TenBHYT"), MoTa = Text(r, "MoTa"), IsActive = Bool(r, "IsActive", true) }); return old != null;
        }
        private bool ImportPhong(DataRow r)
        {
            string code = Required(r, "MaPhong"); DataRow old = Find(_master.GetPhong(true), "MaPhong", code);
            int? donVi = LookupInt(_master.GetDonVi(true), "MaDonVi", Text(r, "MaDonVi"), "DonViID"); int? toa = LookupInt(_master.GetToaNha(true), "MaToaNha", Text(r, "MaToaNha"), "ToaNhaID");
            _master.Save(new PhongDTO { PhongID = ExistingInt(old, "PhongID"), MaPhong = code, TenPhong = Required(r, "TenPhong"), DonViID = donVi, ToaNhaID = toa, DiaDiem = Text(r, "DiaDiem"), LoaiPhongNguon = Text(r, "LoaiPhongNguon"), GhiChu = Text(r, "GhiChu"), IsActive = Bool(r, "IsActive", true) }); return old != null;
        }
        private bool ImportNhanVien(DataRow r)
        {
            string code = Required(r, "MaNhanVien"); DataRow old = Find(_master.GetNhanVien(true), "MaNhanVien", code);
            _master.Save(new NhanVienDTO { NhanVienID = ExistingLong(old, "NhanVienID"), MaNhanVien = code, HoTen = Required(r, "HoTen"), NgaySinh = Date(r, "NgaySinh"), GioiTinh = Gender(r, "GioiTinh"), Email = Text(r, "Email"), SoDienThoai = Text(r, "SoDienThoai"), MaChucVu = Text(r, "MaChucVu"), ChucDanh = Text(r, "ChucDanh"), IsActive = Bool(r, "IsActive", true) }); return old != null;
        }
        private bool ImportChungLoai(DataRow r)
        {
            string code = Required(r, "MaChungLoai"); DataRow old = Find(_master.GetChungLoai(true), "MaChungLoai", code);
            _master.Save(new ChungLoaiThietBiDTO { ChungLoaiID = ExistingInt(old, "ChungLoaiID"), MaChungLoai = code, TenChungLoai = Required(r, "TenChungLoai"), TienToMaTaiSan = Text(r, "TienToMaTaiSan"), LaMayTinh = Bool(r, "LaMayTinh"), LaThietBiHienThi = Bool(r, "LaThietBiHienThi"), CoKetNoiMang = Bool(r, "CoKetNoiMang"), ThuTu = Int(r, "ThuTu"), IsActive = Bool(r, "IsActive", true) }); return old != null;
        }
        private bool ImportHang(DataRow r)
        {
            string name = Required(r, "TenHang"), code = Text(r, "MaHang"); DataTable all = _master.GetHangSanXuat(true); DataRow old = !string.IsNullOrWhiteSpace(code) ? Find(all, "MaHang", code) : Find(all, "TenHang", name);
            _master.Save(new HangSanXuatDTO { HangSanXuatID = ExistingInt(old, "HangSanXuatID"), MaHang = code, TenHang = name, IsActive = Bool(r, "IsActive", true) }); return old != null;
        }
        private bool ImportModel(DataRow r)
        {
            string name = Required(r, "TenModel"), code = Text(r, "MaModel"); DataTable all = _master.GetModel(true); DataRow old = !string.IsNullOrWhiteSpace(code) ? Find(all, "MaModel", code) : Find(all, "TenModel", name);
            int cat = LookupRequiredInt(_master.GetChungLoai(true), "MaChungLoai", Required(r, "MaChungLoai"), "ChungLoaiID"); int? hang = LookupInt(_master.GetHangSanXuat(true), "MaHang", Text(r, "MaHang"), "HangSanXuatID");
            _master.Save(new ModelThietBiDTO { ModelID = ExistingLong(old, "ModelID"), ChungLoaiID = cat, HangSanXuatID = hang, MaModel = code, TenModel = name, MoTa = Text(r, "MoTa"), BaoHanhMacDinhThang = ShortNullable(r, "BaoHanhMacDinhThang"), ThongSoJson = Text(r, "ThongSoJson"), IsActive = Bool(r, "IsActive", true) }); return old != null;
        }
        private bool ImportTrangThai(DataRow r)
        {
            string code = Required(r, "MaTrangThai"); DataRow old = Find(_extra.GetTrangThai(true), "MaTrangThai", code);
            _extra.Save(new TrangThaiThietBiDTO { TrangThaiID = ExistingShort(old, "TrangThaiID"), MaTrangThai = code, TenTrangThai = Required(r, "TenTrangThai"), IsTerminal = Bool(r, "IsTerminal"), ThuTu = Int(r, "ThuTu"), IsActive = Bool(r, "IsActive", true) }); return old != null;
        }
        private bool ImportTinhTrang(DataRow r)
        {
            string code = Required(r, "MaTinhTrang"); DataRow old = Find(_extra.GetTinhTrang(true), "MaTinhTrang", code);
            _extra.Save(new TinhTrangThietBiDTO { TinhTrangID = ExistingShort(old, "TinhTrangID"), MaTinhTrang = code, TenTinhTrang = Required(r, "TenTinhTrang"), ThuTu = Int(r, "ThuTu"), IsActive = Bool(r, "IsActive", true) }); return old != null;
        }
        private bool ImportHangMuc(DataRow r)
        {
            string code = Required(r, "MaHangMuc"); DataRow old = Find(_extra.GetHangMuc(true), "MaHangMuc", code); int? cat = LookupInt(_master.GetChungLoai(true), "MaChungLoai", Text(r, "MaChungLoai"), "ChungLoaiID");
            _extra.Save(new HangMucCauHinhDTO { HangMucID = ExistingInt(old, "HangMucID"), MaHangMuc = code, TenHangMuc = Required(r, "TenHangMuc"), LoaiHangMuc = Required(r, "LoaiHangMuc"), ChungLoaiID = cat, ThuTu = Int(r, "ThuTu"), IsActive = Bool(r, "IsActive", true) }); return old != null;
        }
        private bool ImportDonViToaNha(DataRow r)
        {
            int donVi = LookupRequiredInt(_master.GetDonVi(true), "MaDonVi", Required(r, "MaDonVi"), "DonViID"); int toa = LookupRequiredInt(_master.GetToaNha(true), "MaToaNha", Required(r, "MaToaNha"), "ToaNhaID"); DataTable all = _extra.GetDonViToaNha(); bool existed = all.AsEnumerable().Any(x => Convert.ToInt32(x["DonViID"]) == donVi && Convert.ToInt32(x["ToaNhaID"]) == toa);
            _extra.Save(new DonViToaNhaDTO { DonViID = donVi, ToaNhaID = toa, IsPrimary = Bool(r, "IsPrimary") }); return existed;
        }
        private bool ImportNhanVienDonVi(DataRow r)
        {
            long nv = LookupRequiredLong(_master.GetNhanVien(true), "MaNhanVien", Required(r, "MaNhanVien"), "NhanVienID"); int dv = LookupRequiredInt(_master.GetDonVi(true), "MaDonVi", Required(r, "MaDonVi"), "DonViID"); DataTable all = _extra.GetNhanVienDonVi(); bool existed = all.AsEnumerable().Any(x => Convert.ToInt64(x["NhanVienID"]) == nv && Convert.ToInt32(x["DonViID"]) == dv);
            _extra.Save(new NhanVienDonViDTO { NhanVienID = nv, DonViID = dv, IsPrimary = Bool(r, "IsPrimary"), TuNgay = Date(r, "TuNgay"), DenNgay = Date(r, "DenNgay") }); return existed;
        }

        private static string NormalizeKey(string value) => ValidationHelper.Required(value, "Mã danh mục").Trim().ToUpperInvariant();
        private static bool IsEmpty(DataRow r) => r.ItemArray.All(x => x == null || x == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(x, CultureInfo.InvariantCulture)));
        private static string Text(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToString(r[c], CultureInfo.CurrentCulture).Trim() : null;
        private static string Required(DataRow r, string c) { string v = Text(r, c); if (string.IsNullOrWhiteSpace(v)) { throw new ArgumentException("Thiếu trường " + c + "."); } return v; }
        private static bool Bool(DataRow r, string c, bool d = false) { string v = Text(r, c); if (string.IsNullOrWhiteSpace(v)) { return d; } return v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase) || v.Equals("x", StringComparison.OrdinalIgnoreCase) || v.Equals("có", StringComparison.OrdinalIgnoreCase) || v.Equals("yes", StringComparison.OrdinalIgnoreCase); }
        private static int Int(DataRow r, string c) { int v; return int.TryParse(Text(r, c), out v) ? v : 0; }
        private static int ExistingInt(DataRow r, string c) { return r == null ? 0 : Convert.ToInt32(r[c]); }
        private static long ExistingLong(DataRow r, string c) => r == null ? 0L : Convert.ToInt64(r[c]);
        private static short ExistingShort(DataRow r, string c) => r == null ? (short)0 : Convert.ToInt16(r[c]);
        private static short? ShortNullable(DataRow r, string c) { short v; return short.TryParse(Text(r, c), out v) ? v : (short?)null; }
        private static DateTime? Date(DataRow r, string c) { string text = Text(r, c); if (string.IsNullOrWhiteSpace(text)) { return null; } DateTime v; if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out v) || DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out v)) { return v; } double oa; if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out oa) && oa > 0) { return DateTime.FromOADate(oa); } throw new ArgumentException("Giá trị ngày không hợp lệ tại cột " + c + ": " + text); }
        private static byte? Gender(DataRow r, string c) { string v = Text(r, c); if (string.IsNullOrWhiteSpace(v)) { return null; } if (v == "1" || v.Equals("Nam", StringComparison.OrdinalIgnoreCase)) { return 1; } if (v == "2" || v.Equals("Nữ", StringComparison.OrdinalIgnoreCase) || v.Equals("Nu", StringComparison.OrdinalIgnoreCase)) { return 2; } if (v == "3" || v.Equals("Khác", StringComparison.OrdinalIgnoreCase) || v.Equals("Khac", StringComparison.OrdinalIgnoreCase)) { return 3; } throw new ArgumentException("Giới tính phải là Nam, Nữ, Khác hoặc 1,2,3."); }
        private static DataRow Find(DataTable t, string c, string value) { if (t == null || string.IsNullOrWhiteSpace(value) || !t.Columns.Contains(c)) { return null; } return t.AsEnumerable().FirstOrDefault(x => string.Equals(Convert.ToString(x[c]).Trim(), value.Trim(), StringComparison.OrdinalIgnoreCase)); }
        private static int? LookupInt(DataTable t, string codeCol, string code, string idCol) { if (string.IsNullOrWhiteSpace(code)) { return null; } DataRow r = Find(t, codeCol, code); if (r == null) { throw new ArgumentException("Không tìm thấy " + codeCol + " = " + code + "."); } return Convert.ToInt32(r[idCol]); }
        private static int LookupRequiredInt(DataTable t, string codeCol, string code, string idCol) => LookupInt(t, codeCol, code, idCol).Value;
        private static long LookupRequiredLong(DataTable t, string codeCol, string code, string idCol) { DataRow r = Find(t, codeCol, code); if (r == null) { throw new ArgumentException("Không tìm thấy " + codeCol + " = " + code + "."); } return Convert.ToInt64(r[idCol]); }
    }
}
