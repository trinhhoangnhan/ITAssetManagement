using System;
using System.Data;
using System.Linq;
using ITAssetManagement.DAO;
using ITAssetManagement.DTO;

namespace ITAssetManagement.BUS
{
    public sealed class OperationalBUS
    {
        private readonly OperationalDAO _dao = new OperationalDAO();

        public DataTable SearchDevice(string keyword)
        {
            return _dao.SearchDevice(keyword);
        }

        public DataTable FindDeviceForLocation(string keyword)
        {
            keyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim();
            if (keyword == null)
            {
                return new DataTable();
            }

            return _dao.FindDeviceForLocation(keyword);
        }

        public DataTable CheckLocation(int phongId)
        {
            return _dao.CheckLocation(phongId);
        }

        public DataTable SearchLocationRecords(string keyword)
        {
            return _dao.SearchLocationRecords(keyword);
        }

        public DataSet GetLocationRecord(long id)
        {
            return _dao.GetLocationRecord(id);
        }

        public long SaveLocation(GhiNhanViTriDTO dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (dto.NgayGhiNhan == default(DateTime))
            {
                throw new ArgumentException("Chưa nhập ngày ghi nhận.");
            }

            if (dto.DonViID <= 0)
            {
                throw new ArgumentException("Chưa chọn khoa/phòng.");
            }

            if (dto.ToaNhaID <= 0)
            {
                throw new ArgumentException("Chưa chọn tòa nhà.");
            }

            if (dto.PhongID <= 0)
            {
                throw new ArgumentException("Chưa chọn phòng.");
            }

            if (string.IsNullOrWhiteSpace(dto.ViTriLapMay))
            {
                throw new ArgumentException("Chưa nhập vị trí lắp máy.");
            }

            if (!dto.NguoiSuDungID.HasValue || dto.NguoiSuDungID.Value <= 0)
            {
                throw new ArgumentException("Chưa chọn người sử dụng.");
            }

            if (dto.NhanVienGhiNhanID <= 0)
            {
                throw new ArgumentException("Chưa chọn nhân viên ghi nhận.");
            }

            if (dto.ThietBiIDs == null || dto.ThietBiIDs.Count == 0)
            {
                throw new ArgumentException("Phiếu chưa có thiết bị.");
            }

            string deviceIds = string.Join(",", dto.ThietBiIDs.Distinct());
            return _dao.SaveLocation(dto, deviceIds);
        }

        public byte[] ConfirmLocation(long id, byte[] rowVersion)
        {
            return _dao.ConfirmLocation(id, rowVersion);
        }

        public long ImportAllocation(long id, byte[] rowVersion)
        {
            return _dao.ImportAllocation(id, rowVersion);
        }

        public DataTable SearchMaintenance(string keyword)
        {
            return _dao.SearchMaintenance(keyword);
        }

        public long SaveMaintenance(BaoTriThietBiDTO dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (dto.ThietBiID <= 0)
            {
                throw new ArgumentException("Chưa chọn thiết bị.");
            }

            if (dto.NhanVienBaoTriID <= 0)
            {
                throw new ArgumentException("Chưa chọn nhân viên bảo trì.");
            }

            if (dto.NgayBaoTri == default(DateTime))
            {
                throw new ArgumentException("Chưa nhập ngày bảo trì.");
            }

            if (string.IsNullOrWhiteSpace(dto.NoiDungBaoTri))
            {
                throw new ArgumentException("Chưa nhập nội dung bảo trì.");
            }

            if (!dto.TinhTrangSauID.HasValue || dto.TinhTrangSauID.Value <= 0)
            {
                throw new ArgumentException("Chưa chọn tình trạng sau bảo trì.");
            }

            return _dao.SaveMaintenance(dto);
        }

        public byte[] ConfirmMaintenance(long id, byte[] rowVersion)
        {
            return _dao.ConfirmMaintenance(id, rowVersion);
        }

        public DataSet GetMaintenancePrint(long id)
        {
            return _dao.GetMaintenancePrint(id);
        }

        public DataTable SearchIncident(string keyword)
        {
            return _dao.SearchIncident(keyword);
        }

        public long SaveIncident(SuCoThietBiDTO dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (dto.ThietBiID <= 0)
            {
                throw new ArgumentException("Chưa chọn thiết bị.");
            }

            if (dto.NguoiBaoID <= 0)
            {
                throw new ArgumentException("Chưa chọn người báo sự cố.");
            }

            if (dto.NhanVienTiepNhanID <= 0)
            {
                throw new ArgumentException("Chưa chọn nhân viên tiếp nhận.");
            }

            if (string.IsNullOrWhiteSpace(dto.MoTaSuCo))
            {
                throw new ArgumentException("Chưa nhập mô tả sự cố.");
            }

            if (dto.HuongXuTriTrangThaiID <= 0)
            {
                throw new ArgumentException("Chưa chọn hướng xử trí.");
            }

            return _dao.SaveIncident(dto);
        }

        public byte[] ConfirmIncident(long id, byte[] rowVersion)
        {
            return _dao.ConfirmIncident(id, rowVersion);
        }

        public DataSet GetIncidentPrint(long id)
        {
            return _dao.GetIncidentPrint(id);
        }

        public DataTable SearchLiquidation(string keyword)
        {
            return _dao.SearchLiquidation(keyword);
        }

        public long SaveLiquidation(ThanhLyThietBiDTO dto)
        {
            if (dto.ThietBiID <= 0 || string.IsNullOrWhiteSpace(dto.LyDoThanhLy))
            {
                throw new ArgumentException("Chưa chọn thiết bị hoặc nhập lý do thanh lý.");
            }

            return _dao.SaveLiquidation(dto);
        }

        public byte[] ConfirmLiquidation(long id, byte[] rowVersion)
        {
            return _dao.ConfirmLiquidation(id, rowVersion);
        }

        public DataTable SearchMaintenanceReminder()
        {
            return _dao.SearchMaintenanceReminder();
        }

        public long SaveMaintenanceConfig(CauHinhBaoTriDTO dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (dto.ThietBiID <= 0)
            {
                throw new ArgumentException("Chưa chọn thiết bị.");
            }

            if (dto.ChuKyThang <= 0)
            {
                throw new ArgumentException("Chu kỳ bảo trì phải lớn hơn 0.");
            }

            if (dto.NgayBaoTriKeTiep == default(DateTime))
            {
                throw new ArgumentException("Chưa nhập ngày bảo trì tiếp theo.");
            }

            if (dto.NhacTruocNgay < 0)
            {
                throw new ArgumentException("Số ngày nhắc trước không được âm.");
            }

            if (dto.NgayBaoTriGanNhat.HasValue && dto.NgayBaoTriKeTiep.Date < dto.NgayBaoTriGanNhat.Value.Date)
            {
                throw new ArgumentException("Ngày bảo trì tiếp theo không thể nhỏ hơn ngày bảo trì gần nhất.");
            }

            return _dao.SaveMaintenanceConfig(dto);
        }
    }
}
