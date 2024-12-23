using cibusAddFoodsToDatabase.core.db_mysql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using cibusAddFoodsToDatabase.core;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MySqlX.XDevAPI.Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;
using System.Diagnostics.Metrics;
using FluentFTP;
using MySqlX.XDevAPI;
using static Org.BouncyCastle.Math.EC.ECCurve;



namespace cibusAddFoodsToDatabase
{
    public partial class WaitStartForm : Form
    {
        private Thread _thread;
        private bool result = false;
        public Action<bool, WaitStartForm> resultAction = (arg1, arg2) =>
        {
            Console.WriteLine("Hi, I am doing work.");
            // arg2.Close();
            //if (!arg1)
            //{
            // MessageBox.Show("HIBA1:Nem fut a MySQL adatbázis!");
            arg2.close(arg1);
            //    Application.ExitThread();
            // }
            Console.WriteLine("Hi, I am doing work.");
        };

        public WaitStartForm()
        {
            InitializeComponent();
            CenterToScreen();
            waitnigprogressBar.Style = ProgressBarStyle.Marquee;
            _thread = new Thread(new ThreadStart(() =>
            {
                //bool _result = false;
                int _count = 1;
                probaMySQL(_count);
                Thread.Sleep(500);
                while ((result == false) && (_count < 6))
                {
                    result = checkDB_Conn(cOptions.MySQLConnectionString!);
                    Thread.Sleep(1000);
                    if (result == true)
                        break;
                    _count++;
                    probaMySQL(_count);
                }
                if (result == true)
                {
                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {
                        // Creates the database if not exists
                        context.Database.EnsureCreated();
                    }
                    _count = 1;
                    result = false;
                    probaFTP(_count);
                    while ((result == false) && (_count < 6))
                    {
                        result = checkFTP_Conn();
                        Thread.Sleep(500);
                        if (result == true)
                            break;
                        _count++;
                        probaFTP(_count);
                    }
                    if (!result)
                    {
                        MessageBox.Show("HIBA:Nem fut a FTP szerver!");
                    }
                }
                else
                {
                    MessageBox.Show("HIBA:Nem fut a MySQL adatbázis!");

                }
                resultAction(result, this);
            }));
        }
        public void close(bool result) => Invoke(() =>
        {
            try
            {
                if (result)
                {
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    this.DialogResult = DialogResult.No;
                }

                Close();

            }
            catch (Exception ex)
            {
                //  CreateLogFiles.ErrorLog($"Main1Page:close() {ex.Message}");
            }
        });

        public void probaMySQL(int count_a) => Invoke(() =>
        {
            probalbl.Text = $"Kapcsolódás MySQL:{count_a}";
        });
        public void probaFTP(int count_a) => Invoke(() =>
        {
            probalbl.Text = $"Kapcsolódás FTP:{count_a}";
        });

        private void WaitStartForm_Load(object sender, EventArgs e)
        {
            _thread.Start();
        }

        public void DoWork()
        {
            if (!result)
            {
                // MessageBox.Show("HIBA1:Nem fut a MySQL adatbázis!");
                Close();
                Application.ExitThread();
            }
            Console.WriteLine("Hi, I am doing work.");
        }
        public bool checkDB_Conn(string conn_info_a)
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

        public bool checkFTP_Conn()
        {
            bool isConn = false;
            FtpConfig _config = new FtpConfig();
            _config.ReadTimeout = 10000;
            _config.DataConnectionConnectTimeout = 5000;
            _config.DataConnectionReadTimeout = 5000;
            FTPClientClass _ftp = new FTPClientClass(_config);
            if (_ftp != null)
            {
                FtpClient? _client = _ftp.Connect();
                if (_client != null)
                {
                    if (_ftp.DirExist())
                    {
                        isConn = _ftp.PrintFiles();
                    }
                }
            }
            return isConn;
        }
   
         private void WaitStartForm_FormClosed(object sender, FormClosedEventArgs e)
         {

         }

         private void exitBtn_Click(object sender, EventArgs e)
         {
             Close();
         }
    }
}
