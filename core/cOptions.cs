


namespace cibusAddFoodsToDatabase.core
{
    static public class cOptions
    {
        #region public properties       
        public static readonly string Base_dir = @"c:\\Users\\Public\\cibus\\";
        //public static readonly string Assets_dir = @"c:\\Users\\Public\\socialSwipe2\\Assets\\";    
        public static bool Log_info_tofile { get; set; }
        static public string? MySQLConnectionString { get; set; }
        static public string? MySQLIPAddress { get; set; }
        public static string? CultureInfo { get; set; }
        public static int CulturinfoIndex { get; set; }

        /*   public static int Timer_elapsedTime_ms { get; set; }
           public static int TimerDecs_max_ini_Count { get; set; }
           public static int TimerDecs_max_fullDispay_Count { get; set; }
           public static int TimerDecs_max_selectedGrid { get; set; }       
           public static int TimerDecs_asking { get; set; }        
       */

        static public void Init()
        {
            Log_info_tofile = false;
            //MySQLIPAddress = "188.157.56.99"; // my PC.
            MySQLIPAddress = "localhost";
            //MySQLIPAddress = "80.64.64.30"; // ptiszai
            //MySQLIPAddress = "185.33.55.23"; // cibushungaricus.hu
            // localhost
            MySQLConnectionString = $"server={cOptions.MySQLIPAddress};port=3306;database=cibushungaricus_db2;uid=root;persistsecurityinfo=True;allowuservariables=True;password=Alma2024#alma";
            // ptiszai
            //MySQLConnectionString = $"server={cOptions.MySQLIPAddress};port=3306;database=ptiszai_foods;uid=root;persistsecurityinfo=True;allowuservariables=True;password=Alma2024#alma";
            // cibushungaricus.hu 
            //MySQLConnectionString = $"server={cOptions.MySQLIPAddress};port=3306;database=cibushungaricus_db2;uid=cibushungaricus_dbuser;persistsecurityinfo=True;allowuservariables=True;password=SzuHfHjjGpik";
            //MySQLConnectionString = $"server={cOptions.MySQLIPAddress};port=3306;database=cibushungaricus_db2;uid=cibushungaricus_dbuser;persistsecurityinfo=True;allowuservariables=True;password=CibusPuttySsh";
            CultureInfo = "hu-HU";
            CulturinfoIndex = 0;
             
        }
        #endregion
    }
}
