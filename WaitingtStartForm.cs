using cibusAddFoodsToDatabase.core;
using MySql.Data.MySqlClient;
using FluentFTP;
using System.Diagnostics;
using cibusAddFoodsToDatabase.core.db_mysql;
using System.Diagnostics.Eventing.Reader;

namespace cibusAddFoodsToDatabase
{
    public partial class WaitStartForm : Form
    {
        private Thread _thread;
        private bool result = false;
        public int imageNumber = 0;
        public string elapsedTime_mysql;
        public string elapsedTime_ftp;
        Stopwatch stopWatch = new Stopwatch();
        
        public Action<bool, WaitStartForm> resultAction = (arg1, arg2) =>
        {
            //Console.WriteLine("Ready.");
            // arg2.Close();
            //if (!arg1)
            //{
            // MessageBox.Show("HIBA1:Nem fut a MySQL adatbázis!");
            arg2.close(arg1);
            if (arg1 == false)
            {
                Application.Exit();
            }
            //    Application.ExitThread();
            // }
           // Console.WriteLine("Hi, I am doing work.");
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
                stopWatch.Start();                
                probaMySQL(_count);
                Thread.Sleep(100);
                while ((result == false) && (_count < 5))
                {
                    result = checkDB_Conn(cOptions.MySQLConnectionString!);
                    if (result == true)
                    {
                        break;
                    }
                    Thread.Sleep(500);
                    _count++;
                    probaMySQL(_count);
                }
                if (_count >= 5)
                {
                  //  MessageBox.Show("HIBA:Nem fut az adatbázis!","Bezáródik a program", MessageBoxButtons.OK);
                    //    Application.Exit();
                    Application.ExitThread();
                    //return;
                }
                stopWatch.Stop();
                TimeSpan ts = stopWatch.Elapsed;
                elapsedTime_mysql = String.Format("{0:00}:{1:00}:{2:00}",
                            ts.Hours, ts.Minutes, ts.Seconds,
                            ts.Milliseconds / 10);
                if (result == true)
                 { // FTP
                     _count = 1;
                     result = false;
                     stopWatch.Reset();
                     stopWatch.Start();                    
                     Thread.Sleep(1000);
                     //result = true;// !!!!!!!!!!!!!!!!!!!
                     probaFTP(_count);
                     while ((result == false) && (_count < 5))
                     //while ((result == true))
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
                         stopWatch.Stop();
                         MessageBox.Show("HIBA:Nem fut a FTP szerver!");                        
                     }
                     else
                     {
                         stopWatch.Stop();
                         TimeSpan ts0 = stopWatch.Elapsed;
                         elapsedTime_ftp = String.Format("{0:00}:{1:00}:{2:00}",
                                     ts.Hours, ts0.Minutes, ts0.Seconds,
                                     ts0.Milliseconds / 10);
                     }
                 }
                 else
                 {
                    MessageBox.Show("HIBA:Nem fut az adatbázis!");
                    result = false;
                 }
                 
                  //  result = true;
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
            probalbl.Text = $"Kapcsolódás Adatbázis:{count_a}";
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
            //https://stackoverflow.com/questions/40783150/mysql-connection-timeout-on-c-sharp
            //https://dev.to/shiviyer/mysqlexception-0x80004005-the-command-timeout-expired-before-the-operation-completed-2jag
            bool isConn = false;
            Console.WriteLine("WAITING : Connection cibus to the server!");

            MySqlConnection conn = new MySqlConnection(conn_info_a);
            int time = conn.ConnectionTimeout;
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
                    case 1045: // Unable to connect to any of the specified MySQL hosts (Check Server,Port)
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
            _config.ReadTimeout = cOptions.FtpReadTimeout;//15000
            _config.DataConnectionConnectTimeout = cOptions.FtpDataConnectionConnectTimeout; //6000;
            _config.DataConnectionReadTimeout = cOptions.FtpDataConnectionReadTimeout; //6000;
            cMainForm.Ftp = new FTPClientClass(_config);
            if (cMainForm.Ftp != null)
              //  if (_ftp != null)
            {
                //FtpClient? _client = _ftp.Connect();
                cMainForm.FtpClientConnect = cMainForm.Ftp.Connect();
                //int _imageNumber = 0;
                int sumTotal = 0;
                if (cMainForm.FtpClientConnect != null)
                {
                    if (cMainForm.Ftp.DirExist())
                    {
                        cTermekServices termekServices = new cTermekServices();                        
                        if (!termekServices.GetTermekCount(out sumTotal))
                        {
                            MessageBox.Show("\nAdatbázis HIBA\nNem tudja a termék képeinek a számát beolvasni.");
                        }
                        //isConn = _ftp.PrintFiles(ref imageNumber);
                        isConn = true;
                    }
                    //sumTotal = 2;
                    imageNumber = 2 * sumTotal;
                }
                Console.WriteLine($"image number : {imageNumber}");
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
