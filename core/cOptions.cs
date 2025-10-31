

namespace cibusAddFoodsToDatabase.core
{
    static public class cOptions
    {
        #region public properties       
        public static readonly string Base_dir = @"c:\\Users\\Public\\cibusAddFoodsToDatabase\\";
        // public static readonly string? Images_dir_in_server = @"/home/cibus/public_html/images/";
        //public static readonly string? Images_dir_in_server = @"/home/cibus/public_html/images/";// cibus
        //public static readonly string? Images_dir_in_server = @"/public_html/images/";// ptiszai
        public static readonly string? Images_dir_in_server = @"/home/cibus/images/";// versanus
        public static readonly string? Images_dir_in_local = @"c:\\Users\\Public\\cibusAddFoodsToDatabase\\input_from_server\\";        
        public static string? Domain { get; set; }
        public static string? HTTP_images_dir_in_server { get; set; }
        public static string? Images_http_dir_server { get; set; }
        static public string? MySQLConnectionString { get; set; }
        static public string? MySQLIPAddress { get; set; }
        public static string? CultureInfo { get; set; }
        public static int CulturinfoIndex { get; set; }
        static public string? MySQLVersion { get; set; }
        static public string? FTP_address { get; set; }
        static public string? FTP_username { get; set; }
        static public string? FTP_user_pwd { get; set; }
        static public int FtpReadTimeout { get; set; }
        static public int FtpDataConnectionConnectTimeout { get; set; }
        static public int FtpDataConnectionReadTimeout { get; set; }

        static public void Init()
        {
            //Log_info_tofile = false;
            //MySQLIPAddress = "188.157.56.99"; // my PC.
            //MySQLIPAddress = "localhost";
            //MySQLIPAddress = "80.64.64.30"; // ptiszai
            //MySQLIPAddress = "185.33.55.23"; // cibushungaricus.hu
            // localhost, csak root
            MySQLConnectionString = $"server={cOptions.MySQLIPAddress};port=3306;database=cibushungaricus_db2;uid=root;persistsecurityinfo=True;allowuservariables=True;password=Alma2024#alma";
            // ptiszai
            // MySQLConnectionString = $"server={cOptions.MySQLIPAddress};port=3306;database=ptiszai_foods;uid=root;persistsecurityinfo=True;allowuservariables=True;password=Alma2024#alma";
            // cibus server 
            //kvm2.webspacecontrol.com ipv6-os
            MySQLConnectionString = $"server={cOptions.MySQLIPAddress};port=3306;database=cibushungaricus_db2;uid=cibushungaricus_dbuser;persistsecurityinfo=False;allowuservariables=False;password=\"\";ConnectionTimeout=30;Command Timeout=30;"; // 60 sec  
            //MySQLConnectionString = $"server={cOptions.MySQLIPAddress};port=3306;database=root;uid=cibushungaricus_dbuser;persistsecurityinfo=False;allowuservariables=False;password=\"\";ConnectionTimeout=30;Command Timeout=30;"; // 60 sec  
            CultureInfo = "hu-HU";
            CulturinfoIndex = 0;
            // cibus VPN dedikalt szerver
            // FTP_username = "cibus";
            // FTP_user_pwd = "Alma2024#alma";
            // ptiszai.com

            //FTP_username = "ptiszai";
            //FTP_user_pwd = "86bj8CJlfPn3qfSdot";
            FTP_username = "cibus";
            FTP_user_pwd = "cibus+!2024XYZ!&It6";
            HTTP_images_dir_in_server = $"https://{cOptions.Domain}/images/";
           /* FtpReadTimeout = 15000;
            FtpDataConnectionConnectTimeout = 10000;
            FtpDataConnectionReadTimeout = 10000;*/
            return;
        }
        #endregion
    }
}

