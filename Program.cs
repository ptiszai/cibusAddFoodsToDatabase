using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql;


// MariaDB connctore = MySQL connector:
// https://mariadb.com/kb/en/other-net-connectors/
// https://dev.mysql.com/downloads/connector/net/
//using User = cibusAddFoodsToDatabase.core.db_mysql.models.User;
//using var userContext = new UserContext(Environment.GetEnvironmentVariable("Connection"));
// https://github.com/karenpayneoregon/efcore-dapper-dataprovider
// https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql
// https://stackoverflow.com/questions/1568557/how-can-i-make-the-cursor-turn-to-the-wait-cursor      
/*
 * <string>.Name.Contains("Neve")
 * bool string.Equals(string str1, string str2)
 */
namespace cibusAddFoodsToDatabase
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool _result = Directory.Exists("c:/Users/Public/cibusAddFoodsToDatabase/temp_images");
            DirectoryInfo di = new DirectoryInfo("c:/Users/Public/cibusAddFoodsToDatabase/temp_images");

            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }
            foreach (DirectoryInfo dir in di.GetDirectories())
            {
                dir.Delete(true);
            }

            di = new DirectoryInfo("c:/Users/Public/cibusAddFoodsToDatabase/input_from_server");
            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }
            di = new DirectoryInfo("c:/Users/Public/cibusAddFoodsToDatabase/output_images");
            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }

            if (!Directory.Exists(cOptions.Base_dir))
            {
                string _message = $"Not founded the {cOptions.Base_dir} directory!" + Environment.NewLine + "Exit the program!";
                MessageBox.Show(_message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cCreateLogFiles.ErrorLog(_message);
                Application.Exit();
                return;
            }
            Console.WriteLine($"Options.Base_dir : {cOptions.Base_dir}");

            cCreateLogFiles.Init(cOptions.Base_dir + "cibus.log", 1);
           

            if (!File.Exists(cOptions.Base_dir + @"cibusAddFoodsToDatabase.ini"))
            {
                string _message = "Not founded the  'cibusAddFoodsToDatabase.ini' file!" + Environment.NewLine + "Exit the program!";
                MessageBox.Show(_message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cCreateLogFiles.ErrorLog(_message);
                Application.Exit();
                return;
            }
            //cOptions.Init();
            cGetSetDataFromIni _ini = new cGetSetDataFromIni();
            {
                if (!_ini.LoadFormIni())
                {
                    string _message = "Bad is the 'cibusAddFoodsToDatabase.ini' file!" + Environment.NewLine + "Exit the program!";
                    MessageBox.Show(_message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cCreateLogFiles.ErrorLog(_message);
                    Application.Exit();
                    return;
                }
            }
            cOptions.Init();
           
            //MessageBox.Show("Please wait...", "Loading", MessageBoxButtons.OK, MessageBoxIcon.Information);
            /*string? conn_info = cOptions.MySQLConnectionString;
            if (!checkDB_Conn(conn_info!))
            {
                MessageBox.Show("HIBA1:Nem fut a MySQL adatbázis!");
                return;
            }*/
            //string conn_info = $"server={cOptions.MySQLIPAddress};port=3306;database=cibushungaricus_db2;uid=root;persistsecurityinfo=True;allowuservariables=True;password=Alma2024#alma";
            //string? conn_info = cOptions.MySQLConnectionString;
            /*using (var context = new CibusContext(conn_info!))
            {
                // Creates the database if not exists
                context.Database.EnsureCreated();
            }*/
            bool result;
            //------------------------
            // cuser table
            //------------------------
            /*  cUserService userService = new cUserService();
              // bool result = userService.CreateUser("User3", "User3 Pista", 2, "barmi");
              // bool result = userService.DeleteUser(1);
              // bool result = userService.UpdateUser("User2", "User2 Józsi", 2, "nahát");
              int sumTotal, countRow;
              bool result = userService.CountUser(out sumTotal, out countRow);
              Console.WriteLine($"sumTotal: {sumTotal}, countRow: {countRow}");             
              userService.GetcUserAllList().ForEach(c => Console.WriteLine(c.Uname));              
              userService.GetUserList("ptiszai").ForEach(c => Console.WriteLine(c.Uname));                                     
            */
            //------------------------
            // egyseg table
            //------------------------
            //cEgysegServicecs egysegServices = new cEgysegServicecs();
            //egysegServices.PrintEgysegData(conn_info);
            //egysegServices.GetcEgysegAllList().ForEach(e => Console.WriteLine($"{e.Neve!},{e.Leiras},{e.cuser!.uname}"));
            //egysegServices.GetEgysegList("ml").ForEach(e => Console.WriteLine($"{e.Neve!},{e.Leiras},{e.cuser!.uname}"));
            //cEgyseg _e = egysegServices.GetEgysegSingle("ml");
            //Console.WriteLine($"{_e.Neve!},{_e.Leiras},{_e.cuser!.uname}");
            //------------------------
            // kategoria table
            //------------------------
            //cKategoriaServics kategoriaServics = new cKategoriaServics();
            //kategoriaServics.PrintKategoriaData(conn_info);
            //kategoriaServics.GetKategoriaList(conn_info);
            //kategoriaServics.GetKategoriaList("fûszerek (gyógynövények, egyéb)").ForEach(k => Console.WriteLine($"{k.Idkategoria},{k.Neve}"));
            //cKategoria _k = kategoriaServics.GetKategoriaSingle("uszonyos hal és kagyló");
            //Console.WriteLine($"{_k.Idkategoria},{_k.Neve!}");
            //------------------------
            // gyarto table
            //------------------------            
            //cGyartoServices gyartoServices = new cGyartoServices();
            // gyartoServices.CreateGyarto("Teszt Gyártó Kft", "1001.Budapest, Teszt utca 5", "Teszt.hu", "13345678-1-12", "12345679", "XY1234568", 4);
            //result = gyartoServices.UpdateGyarto("Teszt Gyártó Kft", "1024. Budapest, Teszt utca 20", "Teszt.hu", "13345678-1-12", "12345679", "XY1234568", 4);

            //gyartoServices.GetGyartoList("Teszt Gyártó Kft").ForEach(gy => Console.WriteLine($"{gy.nev!},{gy.cim},{gy.URL},{gy.cuser!.uname}"));
            //int sumTotal, countRow;
            //result = gyartoServices.CountGyarto(out sumTotal, out countRow);
            //Console.WriteLine($"gyarto sumTotal: {sumTotal}, countRow: {countRow}");
            //gyartoServices.DeleteGyarto("Teszt Gyártó Kft");
            //gyartoServices.GetGyartoList("Teszt Gyártó Kft").ForEach(gy => Console.WriteLine($"{gy.nev!},{gy.cim},{gy.URL},{gy.cuser!.uname}"));            
            //gyartoServices.PrintGyartoData(conn_info);
            //gyartoServices.GetGyartoAllList().ForEach(gy => Console.WriteLine($"{gy.nev!},{gy.cim},{gy.URL},{gy.cuser!.uname}"));
            //gyartoServices.GetGyartoList("Próba Gyártó Kft").ForEach(gy => Console.WriteLine($"{gy.nev!},{gy.cim},{gy.URL},{gy.cuser!.uname}"));
            //cGyarto _gy = gyartoServices.GetGyartoSingle("Próba Gyártó Kft");
            //Console.WriteLine($"{_gy.nev!},{_gy.cim},{_gy.URL},{_gy.cuser!.uname}");
            //------------------------
            // forgalmazo table
            //------------------------
            //cForgalmazoServices forgalmazoServices = new cForgalmazoServices();
            //forgalmazoServices.PrintForgalmazoData(conn_info);            
            //forgalmazoServices.CreateForgalmazo("Csoki Kft","Pitypang utca 11","csoki.hu", "13345679-1-14", 4);
            //forgalmazoServices.UpdateForgalmazo("Csoki Kft", "Pitypang utca 101", "csoki.hu", "13345679-1-14");
            //forgalmazoServices.DeleteForgalmazo("Csoki Kft");
            //int sumTotal;
            //forgalmazoServices.CountForgalmazo(out sumTotal);
            //Console.WriteLine($"forgalmazo sumTotal: {sumTotal}");
            //forgalmazoServices.GetForgalmazoAllList().ForEach(gy => Console.WriteLine($"{gy.nev!},{gy.cim},{gy.URL},{gy.cuser!.uname}"));
            //forgalmazoServices.GetForgalmazoList("Kifli Kft").ForEach(gy => Console.WriteLine($"{gy.nev!},{gy.cim},{gy.URL},{gy.cuser!.uname}"));
            //cForgalmazo _f = forgalmazoServices.GetForgalmazoSingle("Kifli Kft");
            //Console.WriteLine($"{_f.nev!},{_f.cim},{_f.URL},{_f.cuser!.uname}");
            //forgalmazoServices.PrintForgalmazoData(conn_info);
            //------------------------
            // OsszetevokLista table
            //------------------------
            //cOsszetevokListaServices osszetevokListaServices = new cOsszetevokListaServices();
            //osszetevokListaServices.PrintOsszetevokListaData(conn_info);
            //------------------------
            // ctermek table
            //------------------------
            // int sumTotal;
            //cTermekServices termekServices = new cTermekServices();
            //termekServices.CountTermek(out sumTotal);
            // Console.WriteLine($"gyarto sumTotal: {sumTotal}");
            //termekServices.GetTermekAllList().ForEach(t => Console.WriteLine($"{t.Neve!},{t.NeveShort},{t.JogszabalyiNeve},{t.cgyarto!.nev},{t.cforgalmazo!.nev},{t.ckategoria!.neve},{t.cegysegek!.Neve},"));
            // termekServices.GetTermekList("nincs").ForEach(t => Console.WriteLine($"{t.Neve!},{t.NeveShort},{t.JogszabalyiNeve},"));            
            //termekServices.PrintTermekData(conn_info);
            //------------------------
            // cKepek table
            //------------------------
            //cKepekServices ckepekServices = new cKepekServices();
            //ckepekServices.PrintKepekData(cOptions.MySQLConnectionString);                        
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            CultureInfo ci = new CultureInfo("hu-HU", true);
            ci.NumberFormat.NumberDecimalSeparator = ".";
            Thread.CurrentThread.CurrentCulture = ci; 
            ApplicationConfiguration.Initialize();
            Application.Run(new cMainForm());          
        }

        //------------------------------------------------
        public static bool checkDB_Conn(string conn_info_a)
        {
           // return true;
            // network SSH/SSL DB
            //var conn_info = $"server=192.168.1.4;port=3306;database=titan;uid=schmetzkemence;persistsecurityinfo=True;allowuservariables=True;AllowBatch=True;password=Kalapos59Harkaly41@";
            // var conn_info = $"Data Source=.;server={Options.MySQLIPAddress};port=3306;database=titan;uid=schmetzkemence;persistsecurityinfo=True;database=titan;allowuservariables=True;password=Kalapos59Harkaly41@";
            // local DB
            //var conn_info = $"server={cOptions.MySQLIPAddress};port=3306;database=ptiszai_foods;uid=root;persistsecurityinfo=True;allowuservariables=True;password=Alma2024#alma";

            bool isConn = false;
            Console.WriteLine("WAITING : Connection cibus to the server!");
            MySqlConnection conn = new MySqlConnection(conn_info_a);
            try
            {
                //conn = new MySqlConnection(conn_info);
                conn.Open();
                isConn = true;
                Console.WriteLine("SUCCESS : checkDB_Conn()");
            }
            catch (ArgumentException a_ex)
            {
                /* Console.WriteLine("Check the Connection String.");
                 Console.WriteLine(a_ex.Message);
                 Console.WriteLine(a_ex.ToString());*/
                cCreateLogFiles.ErrorLog($"checkDB_Conn(): {a_ex.Message}");
            }
            catch (MySqlException ex)
            {
                string sqlErrorMessage = "Message: " + ex.Message + "\n" +
                "Source: " + ex.Source + "\n" +
                "Number: " + ex.Number;
                Console.WriteLine(sqlErrorMessage);

                isConn = false;
                switch (ex.Number)
                {
                    //http://dev.mysql.com/doc/refman/5.0/en/error-messages-server.html
                    case 1042: // Unable to connect to any of the specified MySQL hosts (Check Server,Port)
                        break;
                    case 0: // Access denied (Check DB name,username,password)
                        break;
                    default:
                        break;
                }
                cCreateLogFiles.ErrorLog($"checkDB_Conn(): {sqlErrorMessage}");
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            return isConn;
        }        
    }
}