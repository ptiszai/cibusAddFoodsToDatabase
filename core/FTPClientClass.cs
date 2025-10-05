using FluentFTP;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Org.BouncyCastle.Math.EC.ECCurve;

// https://github.com/robinrodricks/FluentFTP/tree/master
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
                config.ReadTimeout = cOptions.FtpReadTimeout;
                config.DataConnectionConnectTimeout = cOptions.FtpDataConnectionConnectTimeout;
                config.DataConnectionReadTimeout = cOptions.FtpDataConnectionReadTimeout;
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
                client = new(cOptions.FTP_address, cOptions.FTP_username, cOptions.FTP_user_pwd, 0, config);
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
            bool result = client!.DirectoryExists(path: cOptions.Images_dir_in_server); ;
            return result;
        }

        public bool FileExist(string rfilename_a)
        {
            try
            {
                if (!client!.FileExists(cOptions.Images_dir_in_server + rfilename_a))
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nFTP File Exist error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "FTP is exist error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                return false;
            }
        }
        public long GetFileSize(string rfilename_a)
        {
            try
            {
                long _size = client!.GetFileSize(cOptions.Images_dir_in_server + rfilename_a);                  
                return _size;                                
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nFTP get file size error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "FTP is get file size error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                return 0;
            }
        }

      /*  public bool GetChecksum(string lfilename_a, string rfilename_a)
        { // NEM MUKODIK AZ ALGORITMUS.
            try
            {
                FtpHash hash = client!.GetChecksum(cOptions.Images_dir_in_server + rfilename_a);
                if (hash.IsValid)
                {
                    if (hash.Verify(cOptions.Images_dir_in_local + lfilename_a))
                    {
                        Console.WriteLine("The checksum's match!");
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nFTP file check sum error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "FTP  file check sum error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                return false;
            }
        }*/

     /*   public bool CompareFile(string lfilename_a, string rfilename_a)
        { // NEM MUKODIK, CheckSummaNotSupport
            try
            {
                FtpCompareResult _compResult = client!.CompareFile(cOptions.Images_dir_in_local + lfilename_a, cOptions.Images_dir_in_server + rfilename_a);
                if (_compResult ==  FtpCompareResult.Equal)
                {                    
                    return true;                    
                }
                return false;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nFTP is compare file error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "FTP is compare file error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                return false;
            }
        }*/


        public bool DownloadFile(string lfilename_a, string rfilename_a)
        {
            try
            {                
                FtpStatus _status = client!.DownloadFile(cOptions.Images_dir_in_local + lfilename_a, cOptions.Images_dir_in_server + rfilename_a);
                if (_status == FtpStatus.Failed)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nFTP File download error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "FTP is download error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                return false;
            }
        }

        public bool UploadFile(string lfilename_a, string rfilename_a, string dir_local_a = @"c:\\Users\\Public\\cibusAddFoodsToDatabase\\output_images\\")
        {
            try
            {
                FtpStatus _status = client!.UploadFile(dir_local_a + lfilename_a, cOptions.Images_dir_in_server + rfilename_a);
                if (_status == FtpStatus.Failed)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nFTP File uploded error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "FTP is uploada error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                return false;
            }
        }

        public bool PrintFiles(ref int imageNumber_a)
        {
            try
            {
                imageNumber_a = 0;
                foreach (FtpListItem item in client!.GetListing(cOptions.Images_dir_in_server))
                {
                    // if this is a file
                    if (item.Type == FtpObjectType.File)
                    {
                        // get the file size
                        long size = client!.GetFileSize(item.FullName);
                        //Console.WriteLine($"FullName, size : {item.FullName}, {size}");
                        if (size <= 0)
                        {
                            return false;
                        }
                        imageNumber_a++;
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
