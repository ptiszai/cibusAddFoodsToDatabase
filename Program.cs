using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase;
using Microsoft.VisualBasic.ApplicationServices;
using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
//using User = cibusAddFoodsToDatabase.core.db_mysql.models.User;
//using var userContext = new UserContext(Environment.GetEnvironmentVariable("Connection"));
/*
 *   UserName = "sadmin";
 *   Password = "sadmin";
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
            cOptions.Init();
            var conn_info = $"server={cOptions.MySQLIPAddress};port=3306;database=ptiszai_foods;uid=root;persistsecurityinfo=True;allowuservariables=True;password=Alma2024#alma";
            //string? conn_info = cOptions.MySQLConnectionString;
            using (var context = new CibusContext(conn_info!))
            {
                // Creates the database if not exists
                context.Database.EnsureCreated();
            }
            //------------------------
            // cuser table
            //------------------------
            cUserService userService = new cUserService();
            // bool result = userService.CreateUser("User3", "User3 Pista", 2, "barmi");
            // bool result = userService.DeleteUser(1);
            // bool result = userService.UpdateUser("User2", "User2 Józsi", 2, "nahát");
            int sumTotal, countRow;
            bool result = userService.CountUser(out sumTotal, out countRow);
            Console.WriteLine($"sumTotal: {sumTotal}, countRow: {countRow}");             
            userService.GetcUserAllList().ForEach(c => Console.WriteLine(c.Uname));              
            userService.GetUserList("ptiszai").ForEach(c => Console.WriteLine(c.Uname));                                     



            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            CultureInfo ci = new CultureInfo("hu-HU", true);
            ci.NumberFormat.NumberDecimalSeparator = ".";
            Thread.CurrentThread.CurrentCulture = ci;
            //cOptions.Init();
            cCreateLogFiles.Init(cOptions.Base_dir + "cibus.log", 1);
            if (!File.Exists(cOptions.Base_dir + @"cibus.ini"))
            {
                string _message = "Not founded the  'cibus.ini' file!" + Environment.NewLine + "Exit the program!";
                MessageBox.Show(_message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cCreateLogFiles.ErrorLog(_message);
                Application.Exit();
                return;
            }
            cGetSetDataFromIni _ini = new cGetSetDataFromIni();
            {
                if (!_ini.LoadFormIni())
                {
                    string _message = "Bad is the 'cibus.ini' file!" + Environment.NewLine + "Exit the program!";
                    MessageBox.Show(_message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cCreateLogFiles.ErrorLog(_message);
                    Application.Exit();
                    return;
                }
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
            if (!checkDB_Conn())
            {
                MessageBox.Show("HIBA1:Nem fut a MySQL adatbázis!");
                return;
            }

         /*   using (var context = new titanEntities(Options.MySQLIPAddress))
            {
                if (!context.Database.Exists())
                {
                    MessageBox.Show("HIBA2:Nem fut a MySQL adatbázis!");
                    return;
                }
                Console.WriteLine("SUCCESS : Exit titanEntities");
                context.Database.Initialize(true);
            }*/

            ApplicationConfiguration.Initialize();
            Application.Run(new cMainForm());
        }
        //------------------------------------------------
        public static bool checkDB_Conn()
        {
           // return true;
            // network SSH/SSL DB
            //var conn_info = $"server=192.168.1.4;port=3306;database=titan;uid=schmetzkemence;persistsecurityinfo=True;allowuservariables=True;AllowBatch=True;password=Kalapos59Harkaly41@";
            // var conn_info = $"Data Source=.;server={Options.MySQLIPAddress};port=3306;database=titan;uid=schmetzkemence;persistsecurityinfo=True;database=titan;allowuservariables=True;password=Kalapos59Harkaly41@";
            // local DB
            var conn_info = $"server={cOptions.MySQLIPAddress};port=3306;database=ptiszai_foods;uid=root;persistsecurityinfo=True;allowuservariables=True;password=Alma2024#alma";

            bool isConn = false;
            MySqlConnection conn = new MySqlConnection(conn_info);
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