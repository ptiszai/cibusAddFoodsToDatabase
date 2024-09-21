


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
            MySQLIPAddress = "localhost";
            MySQLConnectionString = $"server={cOptions.MySQLIPAddress};port=3306;database=ptiszai_foods;uid=root;persistsecurityinfo=True;allowuservariables=True;password=Alma2024#alma";
            CultureInfo = "hu-HU";
            CulturinfoIndex = 0;
           
          /*  Timer_elapsedTime_ms = 500;          
            TimerDecs_max_ini_Count = 10;
            TimerDecs_max_fullDispay_Count = 4;
            TimerDecs_max_selectedGrid = 1;
            TimerDecs_asking = 120; // 60 sec 
          */
        }
        #endregion
    }
}
