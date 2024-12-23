using FluentFTP;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace cibusAddFoodsToDatabase.core
{
    public class FTPClientClass : IDisposable
    {
        private FtpConfig? config;
        private FtpProfile? ftpProfile;
        private FtpClient? client;
        public FTPClientClass(FtpConfig? config_a = null)
        {
            if (config_a != null)
            {
                config = config_a;
            }
            else
            {
                config = new FtpConfig();
                config.ReadTimeout = 10000;
                config.DataConnectionConnectTimeout = 10000;
                config.DataConnectionReadTimeout = 10000;
            }
        }

        public void Dispose()
        {
            Disconnect();
        }

        public FtpClient? Connect()
        {
            try
            {
                client = new(cOptions.FTP_images_host, cOptions.FTP_username, cOptions.FTP_user_pwd, 0, config);
                if (client != null)
                {
                    ftpProfile = client.AutoConnect();
                    if (ftpProfile == null)
                    {
                        client.Disconnect();
                        client = null;
                    }
                }
                return client;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nFTP not connected", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "FTP konnektálás!" + "\nFTP not connected", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                return null;
            }
        }
        public void Disconnect()
        {
            if (client != null)
            {
                client.Disconnect();
            }
            client = null;
        }

        public bool DirExist()
        {
            return client!.DirectoryExists(path: cOptions.Images_dir_in_server);
        }

        public bool PrintFiles()
        {
            try
            {
                foreach (FtpListItem item in client!.GetListing(cOptions.Images_dir_in_server))
                {
                    // if this is a file
                    if (item.Type == FtpObjectType.File)
                    {
                        // get the file size
                        long size = client!.GetFileSize(item.FullName);
                        Console.WriteLine($"FullName, size : {item.FullName}, {size}");
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nFTP not print files", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "FTP print files" + "\nFTP not print files", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                return false;
            }
        }
    }
}
