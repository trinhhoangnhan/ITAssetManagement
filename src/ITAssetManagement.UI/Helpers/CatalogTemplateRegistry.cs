using System;
using System.Collections.Generic;
using System.Linq;

namespace ITAssetManagement.UI.Helpers
{
    public sealed class CatalogFieldDefinition
    {
        public CatalogFieldDefinition(string name, string caption, string type, string instruction, bool required, string example)
        { Name = name; Caption = caption; DataType = type; Instruction = instruction; Required = required; Example = example; }
        public string Name { get; }
        public string Caption { get; }
        public string DataType { get; }
        public string Instruction { get; }
        public bool Required { get; }
        public string Example { get; }
    }
    public sealed class CatalogTemplateDefinition
    {
        public CatalogTemplateDefinition(string key, string title, params CatalogFieldDefinition[] fields) { Key = key; Title = title; Fields = fields.ToList(); }
        public string Key { get; }
        public string Title { get; }
        public IReadOnlyList<CatalogFieldDefinition> Fields { get; }
    }
    public static class CatalogTemplateRegistry
    {
        private static CatalogFieldDefinition F(string n, string c, string t, string i, bool r = false, string e = "") => new CatalogFieldDefinition(n, c, t, i, r, e);
        private static readonly Dictionary<string, CatalogTemplateDefinition> Items = new Dictionary<string, CatalogTemplateDefinition>(StringComparer.OrdinalIgnoreCase)
        {
            ["TOANHA"] = new CatalogTemplateDefinition("TOANHA", "Tòa nhà / tầng", F("MaToaNha", "Mã tòa nhà", "Text", "Mã duy nhất; không thay đổi sau khi liên kết dữ liệu.", true, "A-L5"), F("TenToaNha", "Tên tòa nhà / tầng", "Text", "Tên hiển thị đầy đủ.", true, "Tầng 5 - Tòa A"), F("GhiChu", "Ghi chú", "Text", "Thông tin bổ sung."), F("IsActive", "Đang sử dụng", "Boolean", "Nhập 1/0 hoặc Có/Không.", false, "1")),
            ["DONVI"] = new CatalogTemplateDefinition("DONVI", "Khoa / phòng", F("MaDonVi", "Mã đơn vị", "Text", "Mã duy nhất.", true, "KHOA_NOI"), F("TenDonVi", "Tên đơn vị", "Text", "Tên đầy đủ.", true, "Khoa Nội"), F("TenVietTat", "Tên viết tắt", "Text", "Tên viết tắt dùng trên giao diện.", false, "K.Nội"), F("MaBHYT", "Mã BHYT", "Text", "Mã đơn vị theo BHYT."), F("TenBHYT", "Tên BHYT", "Text", "Tên đơn vị theo BHYT."), F("MoTa", "Mô tả", "Text", "Mô tả bổ sung."), F("IsActive", "Đang sử dụng", "Boolean", "1/0 hoặc Có/Không.", false, "1")),
            ["PHONG"] = new CatalogTemplateDefinition("PHONG", "Phòng / vị trí", F("MaPhong", "Mã phòng", "Text", "Mã duy nhất.", true, "A5-501"), F("TenPhong", "Tên phòng", "Text", "Tên hiển thị.", true, "Phòng 501"), F("MaDonVi", "Mã đơn vị", "Text", "Phải tồn tại trong danh mục khoa/phòng.", false, "KHOA_NOI"), F("MaToaNha", "Mã tòa nhà", "Text", "Phải tồn tại trong danh mục tòa nhà/tầng.", false, "A-L5"), F("DiaDiem", "Địa điểm", "Text", "Mô tả vị trí chi tiết."), F("LoaiPhongNguon", "Loại phòng nguồn", "Text", "Mã/loại phòng từ hệ thống nguồn."), F("GhiChu", "Ghi chú", "Text", "Thông tin bổ sung."), F("IsActive", "Đang sử dụng", "Boolean", "1/0 hoặc Có/Không.", false, "1")),
            ["NHANVIEN"] = new CatalogTemplateDefinition("NHANVIEN", "Nhân viên", F("MaNhanVien", "Mã nhân viên", "Text", "Mã duy nhất.", true, "10001"), F("HoTen", "Họ tên", "Text", "Họ tên đầy đủ.", true, "Nguyễn Văn A"), F("NgaySinh", "Ngày sinh", "Date", "Định dạng dd/MM/yyyy hoặc yyyy-MM-dd.", false, "01/01/1990"), F("GioiTinh", "Giới tính", "Text", "Nam, Nữ, Khác hoặc 1,2,3.", false, "Nam"), F("Email", "Email", "Text", "Địa chỉ email."), F("SoDienThoai", "Số điện thoại", "Text", "Số điện thoại liên hệ."), F("MaChucVu", "Mã chức vụ", "Text", "Mã chức vụ từ hệ thống nguồn."), F("ChucDanh", "Chức danh", "Text", "Tên chức danh."), F("IsActive", "Đang làm việc", "Boolean", "1/0 hoặc Có/Không.", false, "1")),
            ["CHUNGLOAI"] = new CatalogTemplateDefinition("CHUNGLOAI", "Chủng loại thiết bị", F("MaChungLoai", "Mã chủng loại", "Text", "Mã duy nhất, viết không dấu.", true, "LAPTOP"), F("TenChungLoai", "Tên chủng loại", "Text", "Tên hiển thị.", true, "Máy tính xách tay"), F("TienToMaTaiSan", "Tiền tố mã", "Text", "Tiền tố sinh mã tài sản.", false, "LAP"), F("LaMayTinh", "Là máy tính", "Boolean", "1/0."), F("LaThietBiHienThi", "Là thiết bị hiển thị", "Boolean", "1/0."), F("CoKetNoiMang", "Có kết nối mạng", "Boolean", "1/0."), F("ThuTu", "Thứ tự", "Integer", "Số thứ tự hiển thị.", false, "10"), F("IsActive", "Đang sử dụng", "Boolean", "1/0.", false, "1")),
            ["HANGSANXUAT"] = new CatalogTemplateDefinition("HANGSANXUAT", "Hãng sản xuất", F("MaHang", "Mã hãng", "Text", "Mã viết tắt; nên duy nhất.", false, "DELL"), F("TenHang", "Tên hãng", "Text", "Tên hãng duy nhất.", true, "Dell"), F("IsActive", "Đang sử dụng", "Boolean", "1/0.", false, "1")),
            ["MODEL"] = new CatalogTemplateDefinition("MODEL", "Model thiết bị", F("MaChungLoai", "Mã chủng loại", "Text", "Phải tồn tại.", true, "LAPTOP"), F("MaHang", "Mã hãng", "Text", "Mã hãng đã tồn tại."), F("MaModel", "Mã model", "Text", "Mã model của hãng.", false, "Latitude-5450"), F("TenModel", "Tên model", "Text", "Tên model.", true, "Dell Latitude 5450"), F("MoTa", "Mô tả", "Text", "Mô tả model."), F("BaoHanhMacDinhThang", "Bảo hành mặc định", "Integer", "Số tháng bảo hành.", false, "36"), F("ThongSoJson", "Thông số JSON", "JSON", "JSON hợp lệ hoặc để trống."), F("IsActive", "Đang sử dụng", "Boolean", "1/0.", false, "1")),
            ["TRANGTHAI"] = new CatalogTemplateDefinition("TRANGTHAI", "Trạng thái thiết bị", F("MaTrangThai", "Mã trạng thái", "Text", "Mã duy nhất.", true, "STOCK"), F("TenTrangThai", "Tên trạng thái", "Text", "Tên hiển thị.", true, "Tồn kho"), F("IsTerminal", "Trạng thái kết thúc", "Boolean", "1 nếu trạng thái kết thúc vòng đời."), F("ThuTu", "Thứ tự", "Integer", "Thứ tự hiển thị.", false, "10"), F("IsActive", "Đang sử dụng", "Boolean", "1/0.", false, "1")),
            ["TINHTRANG"] = new CatalogTemplateDefinition("TINHTRANG", "Tình trạng thiết bị", F("MaTinhTrang", "Mã tình trạng", "Text", "Mã duy nhất.", true, "GOOD"), F("TenTinhTrang", "Tên tình trạng", "Text", "Tên hiển thị.", true, "Tốt"), F("ThuTu", "Thứ tự", "Integer", "Thứ tự hiển thị.", false, "10"), F("IsActive", "Đang sử dụng", "Boolean", "1/0.", false, "1")),
            ["HANGMUC"] = new CatalogTemplateDefinition("HANGMUC", "Hạng mục cấu hình", F("MaHangMuc", "Mã hạng mục", "Text", "Mã duy nhất.", true, "OFFICE"), F("TenHangMuc", "Tên hạng mục", "Text", "Tên hiển thị.", true, "Microsoft Office"), F("LoaiHangMuc", "Loại hạng mục", "Text", "SOFTWARE, CONFIG hoặc CHECKLIST.", true, "SOFTWARE"), F("MaChungLoai", "Mã chủng loại", "Text", "Để trống nếu áp dụng chung."), F("ThuTu", "Thứ tự", "Integer", "Thứ tự hiển thị.", false, "10"), F("IsActive", "Đang sử dụng", "Boolean", "1/0.", false, "1")),
            ["DONVI_TOANHA"] = new CatalogTemplateDefinition("DONVI_TOANHA", "Liên kết đơn vị - tòa nhà", F("MaDonVi", "Mã đơn vị", "Text", "Mã đơn vị đã tồn tại.", true, "KHOA_NOI"), F("MaToaNha", "Mã tòa nhà", "Text", "Mã tòa nhà đã tồn tại.", true, "A-L5"), F("IsPrimary", "Là vị trí chính", "Boolean", "1 nếu là tòa nhà chính.")),
            ["NHANVIEN_DONVI"] = new CatalogTemplateDefinition("NHANVIEN_DONVI", "Phân bổ nhân viên - đơn vị", F("MaNhanVien", "Mã nhân viên", "Text", "Mã nhân viên đã tồn tại.", true, "10001"), F("MaDonVi", "Mã đơn vị", "Text", "Mã đơn vị đã tồn tại.", true, "KHOA_NOI"), F("IsPrimary", "Đơn vị chính", "Boolean", "1 nếu là đơn vị chính."), F("TuNgay", "Từ ngày", "Date", "dd/MM/yyyy hoặc yyyy-MM-dd."), F("DenNgay", "Đến ngày", "Date", "Phải lớn hơn hoặc bằng Từ ngày."))
        };
        public static CatalogTemplateDefinition Get(string key) { CatalogTemplateDefinition v; if (!Items.TryGetValue(key ?? "", out v)) { throw new ArgumentException("Chưa khai báo template cho danh mục " + key + "."); } return v; }
    }
}
