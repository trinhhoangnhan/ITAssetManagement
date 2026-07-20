using System;
using System.IO;
using System.Net;
using ITAssetManagement.DTO;

namespace ITAssetManagement.DAO
{
    public sealed class FtpStorageDAO
    {
        public void TestConnection(FtpConfigurationDTO config)
        {
            EnsureRootDirectory(config);
            FtpWebRequest request = CreateRequest(config, config.RootPath, WebRequestMethods.Ftp.ListDirectory);
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse()) { }
        }

        public void Upload(FtpConfigurationDTO config, string localFilePath, string remotePath)
        {
            if (!File.Exists(localFilePath))
            {
                throw new FileNotFoundException("Không tìm thấy file cần tải lên.", localFilePath);
            }

            EnsureDirectory(config, GetDirectory(remotePath));
            FtpWebRequest request = CreateRequest(config, remotePath, WebRequestMethods.Ftp.UploadFile);
            request.ContentLength = new FileInfo(localFilePath).Length;
            using (Stream requestStream = request.GetRequestStream())
            using (FileStream input = File.OpenRead(localFilePath))
            {
                input.CopyTo(requestStream);
            }

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse()) { }
        }

        public void Download(FtpConfigurationDTO config, string remotePath, string localFilePath)
        {
            string directory = Path.GetDirectoryName(localFilePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            FtpWebRequest request = CreateRequest(config, remotePath, WebRequestMethods.Ftp.DownloadFile);
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            using (Stream source = response.GetResponseStream())
            using (FileStream target = File.Create(localFilePath))
            {
                source.CopyTo(target);
            }
        }

        public void Delete(FtpConfigurationDTO config, string remotePath)
        {
            FtpWebRequest request = CreateRequest(config, remotePath, WebRequestMethods.Ftp.DeleteFile);
            try
            {
                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse()) { }
            }
            catch (WebException ex)
            {
                FtpWebResponse response = ex.Response as FtpWebResponse;
                if (response != null && response.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                {
                    return;
                }

                throw;
            }
        }

        private void EnsureRootDirectory(FtpConfigurationDTO config)
        {
            EnsureDirectory(config, config.RootPath);
        }

        private void EnsureDirectory(FtpConfigurationDTO config, string path)
        {
            if (string.IsNullOrWhiteSpace(path) || path == "/")
            {
                return;
            }

            string normalized = NormalizeRemotePath(path);
            string current = string.Empty;
            foreach (string segment in normalized.Trim('/').Split('/'))
            {
                if (string.IsNullOrWhiteSpace(segment))
                {
                    continue;
                }

                current += "/" + segment;
                FtpWebRequest request = CreateRequest(config, current, WebRequestMethods.Ftp.MakeDirectory);
                try
                {
                    using (FtpWebResponse response = (FtpWebResponse)request.GetResponse()) { }
                }
                catch (WebException ex)
                {
                    FtpWebResponse response = ex.Response as FtpWebResponse;
                    if (response != null &&
                        (response.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable ||
                         response.StatusCode == FtpStatusCode.ActionNotTakenFilenameNotAllowed))
                    {
                        continue;
                    }

                    throw;
                }
            }
        }

        private static string GetDirectory(string remotePath)
        {
            string value = NormalizeRemotePath(remotePath);
            int index = value.LastIndexOf('/');
            return index <= 0 ? "/" : value.Substring(0, index);
        }

        private static FtpWebRequest CreateRequest(FtpConfigurationDTO config, string remotePath, string method)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            string host = (config.Host ?? string.Empty).Trim();
            if (host.StartsWith("ftp://", StringComparison.OrdinalIgnoreCase))
            {
                host = host.Substring(6);
            }

            host = host.TrimEnd('/');
            string path = NormalizeRemotePath(remotePath);
            Uri uri = new Uri(string.Format("ftp://{0}:{1}{2}", host, config.Port, EscapePath(path)));
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uri);
            request.Method = method;
            request.Credentials = new NetworkCredential(config.UserName, config.Password);
            request.UseBinary = true;
            request.UsePassive = config.UsePassive;
            request.EnableSsl = config.EnableSsl;
            request.KeepAlive = false;
            request.Timeout = Math.Max(5, config.TimeoutSeconds) * 1000;
            request.ReadWriteTimeout = Math.Max(5, config.TimeoutSeconds) * 1000;
            return request;
        }

        private static string NormalizeRemotePath(string path)
        {
            string value = string.IsNullOrWhiteSpace(path) ? "/" : path.Trim().Replace('\\', '/');
            if (!value.StartsWith("/", StringComparison.Ordinal))
            {
                value = "/" + value;
            }

            while (value.Contains("//"))
            {
                value = value.Replace("//", "/");
            }

            return value;
        }

        private static string EscapePath(string path)
        {
            string[] parts = NormalizeRemotePath(path).Split('/');
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = Uri.EscapeDataString(parts[i]);
            }

            return string.Join("/", parts);
        }
    }
}
