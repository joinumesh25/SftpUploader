using System;
using System.Configuration;
using System.IO;
using log4net;
using Renci.SshNet;

[assembly: log4net.Config.XmlConfigurator(Watch = true)]
namespace SftpLibrary
{
    public static class SftpHelper
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(SftpHelper));

        public static void UploadSFTPFile(string hostname, string username, string password, int port, string sourcefile, string destinationpath = null)
        {
            log.Info("Starting UploadSFTPFile...");
            if (string.IsNullOrEmpty(destinationpath))
                destinationpath = Path.GetFileName(sourcefile);

            using (var sftp = new SftpClient(hostname, port, username, password))
            {
                try
                {
                    sftp.Connect();
                    log.Info($"Connected to {hostname}:{port} as {username}");
                    using (var fileStream = new FileStream(sourcefile, FileMode.Open))
                    {
                        sftp.UploadFile(fileStream, destinationpath);
                        log.Info($"File uploaded: {sourcefile} to {destinationpath}");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("Error in UploadSFTPFile", ex);
                    throw;
                }
                finally
                {
                    if (sftp.IsConnected)
                        sftp.Disconnect();
                }
            }
        }

        public static bool VerifySftpConnection(string hostname, int port, string username, string password)
        {
            log.Info("Verifying SFTP connection...");
            using (var sftp = new SftpClient(hostname, port, username, password))
            {
                try
                {
                    sftp.Connect();
                    log.Info($"Connection successful to {hostname}:{port}");
                    return true;
                }
                catch (Exception ex)
                {
                    log.Error("Connection failed", ex);
                    return false;
                }
                finally
                {
                    if (sftp.IsConnected)
                        sftp.Disconnect();
                }
            }
        }

        public static void UploadFileByIp(string ipAddress, int port, string sourcefile, string destinationpath, string username, string password)
        {
            log.Info("Uploading file using IP address...");
            UploadSFTPFile(ipAddress, username, password, port, sourcefile, destinationpath);
        }

        public static void UploadFileByDomain(string hostname, int port, string sourcefile, string destinationpath, string username, string password)
        {
            log.Info("Uploading file using domain name...");
            UploadSFTPFile(hostname, username, password, port, sourcefile, destinationpath);
        }

        // Helper to get config values
        public static string GetConfig(string key)
        {
            return ConfigurationManager.AppSettings[key];
        }
    }
}