using System;
using System.Data;
using System.IO;
using System.Linq;
using ITAssetManagement.DAO;
using ITAssetManagement.DTO;

namespace ITAssetManagement.BUS
{
    public sealed class AttachmentBUS
    {
        private readonly AttachmentDAO _attachment = new AttachmentDAO();
        private readonly FtpConfigurationDAO _configuration = new FtpConfigurationDAO();
        private readonly FtpStorageDAO _storage = new FtpStorageDAO();

        public DataTable Search(string objectType, long objectId)
        {
            if (string.IsNullOrWhiteSpace(objectType) || objectId <= 0)
            {
                return new DataTable();
            }

            return _attachment.Search(objectType, objectId);
        }

        public TepDinhKemDTO Upload(string objectType, long objectId, string localFilePath, string description)
        {
            if (string.IsNullOrWhiteSpace(objectType))
            {
                throw new ArgumentException("Loại đối tượng đính kèm không hợp lệ.");
            }

            if (objectId <= 0)
            {
                throw new ArgumentException("Phải lưu dữ liệu nghiệp vụ trước khi tải file.");
            }

            if (string.IsNullOrWhiteSpace(localFilePath) || !File.Exists(localFilePath))
            {
                throw new FileNotFoundException("Không tìm thấy file cần tải lên.", localFilePath);
            }

            FtpConfigurationDTO ftp = RequireConfiguration();
            FileInfo info = new FileInfo(localFilePath);
            string safeName = SanitizeFileName(info.Name);
            string storedName = Guid.NewGuid().ToString("N") + "_" + safeName;
            string remotePath = CombineRemotePath(
                ftp.RootPath,
                objectType,
                DateTime.Now.ToString("yyyy"),
                DateTime.Now.ToString("MM"),
                objectId.ToString(),
                storedName);

            TepDinhKemDTO dto = new TepDinhKemDTO
            {
                LoaiDoiTuong = objectType,
                DoiTuongID = objectId,
                TenFileGoc = info.Name,
                TenFileLuu = storedName,
                DuongDanFtp = remotePath,
                MimeType = GetMimeType(info.Extension),
                KichThuocBytes = info.Length,
                IsImage = IsImageExtension(info.Extension),
                MoTa = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
                NgayTaiLen = DateTime.Now,
                NguoiTaiLen = Environment.UserName
            };

            _storage.Upload(ftp, localFilePath, remotePath);
            try
            {
                dto.TepDinhKemID = _attachment.Insert(dto);
                return dto;
            }
            catch
            {
                try { _storage.Delete(ftp, remotePath); } catch { }
                throw;
            }
        }

        public void Download(TepDinhKemDTO attachment, string destinationPath)
        {
            if (attachment == null)
            {
                throw new ArgumentNullException(nameof(attachment));
            }

            if (string.IsNullOrWhiteSpace(destinationPath))
            {
                throw new ArgumentException("Đường dẫn lưu file không hợp lệ.");
            }

            _storage.Download(RequireConfiguration(), attachment.DuongDanFtp, destinationPath);
        }

        public string DownloadToTemp(TepDinhKemDTO attachment)
        {
            if (attachment == null)
            {
                throw new ArgumentNullException(nameof(attachment));
            }

            string folder = Path.Combine(Path.GetTempPath(), "ITAssetManagement", "Attachments", attachment.TepDinhKemID.ToString());
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, SanitizeFileName(attachment.TenFileGoc));
            Download(attachment, path);
            return path;
        }

        public void Delete(TepDinhKemDTO attachment)
        {
            if (attachment == null)
            {
                throw new ArgumentNullException(nameof(attachment));
            }

            FtpConfigurationDTO ftp = RequireConfiguration();
            _storage.Delete(ftp, attachment.DuongDanFtp);
            _attachment.Delete(attachment.TepDinhKemID, attachment.RowVersion);
        }

        private FtpConfigurationDTO RequireConfiguration()
        {
            FtpConfigurationDTO ftp = _configuration.Load();
            if (ftp == null || !ftp.IsConfigured)
            {
                throw new InvalidOperationException("Chưa cấu hình FTP. Hãy vào Hệ thống → Cấu hình FTP trước khi sử dụng tệp đính kèm.");
            }

            return ftp;
        }

        private static string CombineRemotePath(params string[] values)
        {
            return "/" + string.Join("/", values
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim().Trim('/', '\\')));
        }

        private static string SanitizeFileName(string fileName)
        {
            string value = string.IsNullOrWhiteSpace(fileName) ? "attachment.bin" : Path.GetFileName(fileName);
            foreach (char invalid in Path.GetInvalidFileNameChars())
            {
                value = value.Replace(invalid, '_');
            }

            return value.Length <= 180 ? value : value.Substring(value.Length - 180);
        }

        private static bool IsImageExtension(string extension)
        {
            string ext = (extension ?? string.Empty).ToLowerInvariant();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".gif" || ext == ".tif" || ext == ".tiff" || ext == ".webp";
        }

        private static string GetMimeType(string extension)
        {
            switch ((extension ?? string.Empty).ToLowerInvariant())
            {
                case ".jpg": case ".jpeg": return "image/jpeg";
                case ".png": return "image/png";
                case ".bmp": return "image/bmp";
                case ".gif": return "image/gif";
                case ".tif": case ".tiff": return "image/tiff";
                case ".webp": return "image/webp";
                case ".pdf": return "application/pdf";
                case ".doc": return "application/msword";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".xls": return "application/vnd.ms-excel";
                case ".xlsx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case ".txt": return "text/plain";
                case ".zip": return "application/zip";
                default: return "application/octet-stream";
            }
        }
    }
}
