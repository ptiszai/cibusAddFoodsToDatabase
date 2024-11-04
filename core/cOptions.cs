

namespace cibusAddFoodsToDatabase.core
{
    static public class cOptions
    {
        #region public properties       
        public static readonly string Base_dir = @"c:\\Users\\Public\\cibusAddFoodsToDatabase\\";       
        static public string? MySQLConnectionString { get; set; }
        static public string? MySQLIPAddress { get; set; }
        public static string? CultureInfo { get; set; }
        public static int CulturinfoIndex { get; set; }
        static public string? MySQLVersion { get; set; }

        static public void Init()
        {
            //Log_info_tofile = false;
            //MySQLIPAddress = "188.157.56.99"; // my PC.
            //MySQLIPAddress = "localhost";
            //MySQLIPAddress = "80.64.64.30"; // ptiszai
            //MySQLIPAddress = "185.33.55.23"; // cibushungaricus.hu
            // localhost, csak root
            // MySQLConnectionString = $"server={cOptions.MySQLIPAddress};port=3306;database=cibushungaricus_db2;uid=root;persistsecurityinfo=True;allowuservariables=True;password=Alma2024#alma";
            // ptiszai
            //MySQLConnectionString = $"server={cOptions.MySQLIPAddress};port=3306;database=ptiszai_foods;uid=root;persistsecurityinfo=True;allowuservariables=True;password=Alma2024#alma";
            // cibus server 
            MySQLConnectionString = $"server={cOptions.MySQLIPAddress};port=3306;database=cibushungaricus_DB2;uid=cibushungaricus_dbuser;persistsecurityinfo=True;allowuservariables=True;password=Alma2024#alma";
            //MySQLConnectionString = $"server={cOptions.MySQLIPAddress};port=3306;database=cibushungaricus_db2;uid=cibushungaricus_dbuser;persistsecurityinfo=True;allowuservariables=True;password=CibusPuttySsh";
            CultureInfo = "hu-HU";
            CulturinfoIndex = 0;
             
        }
        #endregion
    }
}
