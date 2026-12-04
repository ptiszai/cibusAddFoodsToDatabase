//2026.12.04
using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using FluentFTP;
//using Google.Protobuf.WellKnownTypes;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Reflection.Metadata;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace cibusAddFoodsToDatabase
{
    public partial class cMainForm : Form
    {
        public CultureInfo Culture;
        public cUser user;

        public static FTPClientClass Ftp;
        public static FtpClient? FtpClientConnect;
        private string version = "pt-server:1.2.6";
        private string DebugText = "";

        private BindingSource termekbindingSource = new BindingSource();
        private List<cTermek> termekList;

        private BindingSource forgalmazobindingSource = new BindingSource();
        private List<cForgalmazo> forgalmazoList;

        private BindingSource gyartobindingSource = new BindingSource();
        private List<cGyarto> gyartoList;

        private BindingSource kategoriabindingSource = new BindingSource();
        private List<cKategoria> kategoriaList;

        private BindingSource egysegbindingSource = new BindingSource();
        private List<cEgyseg> egysegList;
        //private readonly BindingSource gyartocomboBoxBindingSource = new();

        private List<cOsszetevok> osszetevok;
        private readonly BindingSource osszetevokbindingSource = new();

        private BindingSource systembindingSource = new BindingSource();
        private List<cSystem> systemList;
        private byte[] blankImage = new byte[]  {
        0x42, 0x4D, 0xC6, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x76,
        0x0, 0x0, 0x0, 0x28, 0x0, 0x0, 0x0, 0xB, 0x0, 0x0, 0x0, 0xA,
        0x0, 0x0, 0x0, 0x1, 0x0, 0x4, 0x0, 0x0, 0x0, 0x0, 0x0, 0x50,
        0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x10,
        0x0, 0x0, 0x0, 0x10, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0,
        0x0, 0x80, 0x0, 0x0, 0x80, 0x0, 0x0, 0x0, 0x80, 0x80, 0x0,
        0x80, 0x0, 0x0, 0x0, 0x80, 0x0, 0x80, 0x0, 0x80, 0x80, 0x0,
        0x0, 0xC0, 0xC0, 0xC0, 0x0, 0x80, 0x80, 0x80, 0x0, 0x0, 0x0,
        0xFF, 0x0, 0x0, 0xFF, 0x0, 0x0, 0x0, 0xFF, 0xFF, 0x0, 0xFF,
        0x0, 0x0, 0x0, 0xFF, 0x0, 0xFF, 0x0, 0xFF, 0xFF, 0x0, 0x0,
        0xFF, 0xFF, 0xFF, 0x0, 0xFF, 0xFF, 0x0, 0xF, 0xFF, 0xF0,
        0x0, 0x0, 0xFF, 0x0, 0xFF, 0xF0, 0xF, 0xF0, 0x0, 0x0, 0xF0,
        0xFF, 0xFF, 0xFF, 0xF0, 0xF0, 0x0, 0x0, 0xF0, 0xFF, 0xFF,
        0xFF, 0xF0, 0xF0, 0x0, 0x0, 0xF, 0xFF, 0xFF, 0xFF, 0xFF,
        0x0, 0x0, 0x0, 0xF, 0xFF, 0xFF, 0xFF, 0xFF, 0x0, 0x0, 0x0,
        0xF0, 0xFF, 0xFF, 0xFF, 0xF0, 0xF0, 0x0, 0x0, 0xF0, 0xFF,
        0xFF, 0xFF, 0xF0, 0xF0, 0x0, 0x0, 0xFF, 0x0, 0xFF, 0xF0,
        0xF, 0xF0, 0x0, 0x0, 0xFF, 0xFF, 0x0, 0xF, 0xFF, 0xF0, 0x0,
        0x0};

        public cMainForm()
        {
            CultureInfo huHu = new CultureInfo("hu-HU");
            Console.WriteLine(huHu.DisplayName + ":");
            Console.WriteLine("NumberGroupSeparator: " + huHu.NumberFormat.NumberGroupSeparator);
            Console.WriteLine("NumberDecimalSeparator: " + huHu.NumberFormat.NumberDecimalSeparator);
            InitializeComponent();
            Culture = CultureInfo.CreateSpecificCulture("hu-HU");

            //ControlBox = true;
            //CenterToScreen();

            toplbl.Text = "Cibus adatb zis felt lt  program. Version: " + version;
            //FormBorderStyle = FormBorderStyle.None;
            toolTip.SetToolTip(termekaddBtn, " j term k hozz ad s");
            toolTip.SetToolTip(termekdeleteBtn, "Term k t rl s");
            toolTip.SetToolTip(forgalmazoaddBtn, " j forgalmaz  hozz ad s");
            toolTip.SetToolTip(forgalmazominuszBtn, "Forgalmaz  t rl s");
            toolTip.SetToolTip(gyartoaddBtn, " j gy rt  hozz ad s");
            toolTip.SetToolTip(gyartominuszBtn, "Gy rt  t rl s");
            toolTip.SetToolTip(mysqlBackupBtn, "Adatb zis  s term k k pek let lt se");
        }

        private void cMainForm_Load(object sender, EventArgs e)
        {

            //1.But you can do this in DataGridView, if your object doesn't have a list type property.
            //2.DataGridView doesn't support databinding to child properties. For more info, check this post
            //I like the solution that uses the CellFormatting event.
            this.Visible = false;
            this.Enabled = false;
            Console.WriteLine($"Display scaling: {GetWindowsScaling()}");
            Console.WriteLine($"Display Orientation: {SystemInformation.ScreenOrientation}");//Angle0, Angle90, Angle180, Angle270
            //var orientation = SystemInformation.ScreenOrientation;
            //Console.WriteLine(orientation);
            // Stopwatch stopWatch = new Stopwatch();
            // stopWatch.Start();           
            WaitStartForm _waitingStartForm = new WaitStartForm();
            {
                if (_waitingStartForm.ShowDialog() == DialogResult.No)
                {
                    //   stopWatch.Stop();
                    Application.ExitThread();
                    return;
                }


                // _waitingStartForm.imageNumber;
                string _text = $"Cibus Server Connected\n" +
                               $"Database elapsed time:{_waitingStartForm.elapsedTime_mysql} hours:mins:secundums\n" +
                               $"Kepek FTP elapsed time:{_waitingStartForm.elapsedTime_ftp} hours:mins:secundums\n" +
                               $"Letoltott kepek szama:{_waitingStartForm.imageNumber}\n";
                DialogResult _result = MessageBox.Show(_text, "Kapcsolat", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (_result == DialogResult.Yes)
                {
                    Close();
                }

                // return;
            }
            // stopWatch.Stop();
            /*  string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                              ts.Hours, ts.Minutes, ts.Seconds,
                              ts.Milliseconds / 10);
              Console.WriteLine("RunTime " + elapsedTime);*/

            // cLogin _loginForm = new cLogin();
            user = new cUser();
            cLogin _loginForm = new cLogin(ref user);
            {
                _loginForm.ShowDialog();

            }

            this.Visible = true;
            this.Enabled = true;

            //https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.linklabel.linkclicked?view=windowsdesktop-9.0#system-windows-forms-linklabel-linkclicked
            LinkLabel.Link link = new LinkLabel.Link();
            //link.LinkData = "http://ptiszai.com/cibus";
            link.LinkData = "www.microsoft.com";
            webLabel.Links.Add(link);
            if (!LoadTables())
            {
                return;
            }
            usernameLbl.Text = user.uname;
            if (user.ulevel > 0)
            {
                termekaddBtn.Enabled = true;
                termekdeleteBtn.Enabled = true;
            }
            else
            {
                termekaddBtn.Enabled = false;
                termekdeleteBtn.Enabled = false;
            }
        }
        private float GetWindowsScaling()
        {
            const int DefaultDpi = 96; // 100 %
            float scaling = ((float)DeviceDpi / DefaultDpi) * 100; // = 1.25 with a 125%
            return scaling;                                           // 
            //return (int)(100 * Screen.PrimaryScreen.Bounds.Width / SystemParameters.PrimaryScreenWidth);
        }

        //------------------------------------------------
        public bool LoadTables()
        {
            bool _result = false;
            //using (new WaitCursorClass())
            WaitCursorClass _wcc = new WaitCursorClass();
            try
            {
                try
                {
                    //   this.UseWaitCursor = true;//from the Form/Window instance
                    //   Application.DoEvents();
                    //this.UseWaitCursor = true;//from the Form/Window instance

                    termekdataGridView.AutoGenerateColumns = false;
                    cTermekServices termekServices = new cTermekServices();
                    int sumTotal = 0;
                    if (!termekServices.GetTermekCount(out sumTotal))
                    {
                        MessageBox.Show("\nAdatb zis HIBA\nNem tudja a term kek sz m t beolvasni.");
                    }
                    else
                    {
                        termekCountValue.Text = sumTotal.ToString();
                    }
                    LoadTermekList();

                    forgalmazodataGridView.AutoGenerateColumns = false;
                    cForgalmazoServices forgalmazoServices = new cForgalmazoServices();
                    forgalmazoList = forgalmazoServices.GetForgalmazoAllList();
                    forgalmazobindingSource.DataSource = forgalmazoList;
                    forgalmazodataGridView.DataSource = forgalmazobindingSource;
                    forgalmazodataGridView.RowHeadersWidth = 60;

                    gyartodataGridView.AutoGenerateColumns = false;
                    cGyartoServices gyartoServices = new cGyartoServices();
                    gyartoList = gyartoServices.GetGyartoAllList();
                    gyartobindingSource.DataSource = gyartoList;
                    gyartodataGridView.DataSource = gyartobindingSource;
                    gyartodataGridView.RowHeadersWidth = 60;
                    gyartodataGridView.FirstDisplayedScrollingRowIndex = gyartodataGridView.RowCount - 1;

                    kategoriadataGridView.AutoGenerateColumns = false;
                    cKategoriaServices kategoriaServices = new cKategoriaServices();
                    kategoriaList = kategoriaServices.GetKategoriaAllList();
                    kategoriabindingSource.DataSource = kategoriaList;
                    kategoriadataGridView.DataSource = kategoriabindingSource;
                    kategoriadataGridView.FirstDisplayedScrollingRowIndex = kategoriadataGridView.RowCount - 1;

                    egysegdataGridView.AutoGenerateColumns = false;
                    cEgysegServices egysegServices = new cEgysegServices();
                    egysegList = egysegServices.GetEgysegAllList();
                    egysegbindingSource.DataSource = egysegList;
                    egysegdataGridView.DataSource = egysegbindingSource;
                    egysegdataGridView.FirstDisplayedScrollingRowIndex = egysegdataGridView.RowCount - 1;

                    osszetevokdataGridView.AutoGenerateColumns = false;
                    cOsszetevokServices _osszetevokServices = new cOsszetevokServices();
                    osszetevok = _osszetevokServices.GetOsszetevokAllList();
                    osszetevokbindingSource.DataSource = osszetevok;
                    osszetevokdataGridView.DataSource = osszetevokbindingSource;
                    osszetevokdataGridView.FirstDisplayedScrollingRowIndex = osszetevokdataGridView.RowCount - 1;

                    cSystemServices systemServices = new cSystemServices();
                    systemList = systemServices.GetSystemAllList();
                    //this.UseWaitCursor = false;                    
                    _result = true;
                }
                catch (Exception ex)
                {
                    // MessageBox.Show(ex.Message + "\nAdatb zis HIBA\nNem tudja a t bl kat beolvasni");
                    if (ex.InnerException != null)
                    {
                        MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "Adatb zis HIBA\nNem tudja a t bl kat beolvasni");
                    }
                    else
                    {
                        MessageBox.Show(ex.Message + "\n" + "\nAdatb zis HIBA\nNem tudja a t bl kat beolvasni");
                    }
                    this.UseWaitCursor = false;
                    //return false;
                }
            }
            finally
            {
                _wcc.Dispose();
            }
            return _result;
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Biztos ki akarsz l pni a programb l", "K rd s", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                //Close();
                Application.ExitThread();
            }
        }

        private void aboutBtn_Click(object sender, EventArgs e)
        {
            string _text = $"Cibus Hungaricus Alapitvany\n" +
                           $"cibusAddFoodsToDatabase Application.\n" +
                           $"Copyright@Tiszaii\n" +
                           $"{systemList[0].programer_name} programoz  m rn k\n" +
                           $"Hiba eset n ide kell  rni, ha tud, k pet is k ldj n: {systemList[0].programer_email}\n" +
                           $"https://ptiszai.com/ \n" +
                           $"Program version: {systemList[0].prog_version}\n" +
                           $"2025.11.20\n" +
                           $"Adatb zis version: {systemList[0].db_version}\n" +
                           $"Cibus VPS Linux server IP address: {systemList[0].db_server_ip}\n" +
                           $"Display Scale: {GetWindowsScaling()} %\n" +
                           $"Budapest {systemList[0].server} servers.\n" +
                           $"https://foodsdbcibus.eu\n" +
                           $"Web version: {systemList[0].web_version}\n";
            DialogResult _result = MessageBox.Show(_text, "Kik vagyunk?", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                Close();
            }
        }



        private void termekdataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs ev)
        {
            DebugText = "";
            try
            {
                if ((user.ulevel > 0) && (termekList[ev.RowIndex].cusers_uid == user.uid))
                {
                    termekdataGridView.Rows[ev.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                    termekdeleteBtn.Enabled = true;
                    // termekaddBtn.Enabled = true;
                }
                else
                {
                    termekdeleteBtn.Enabled = false;
                    // termekaddBtn.Enabled = false;
                }
                //  termekdataGridView.Rows[ev.RowIndex].HeaderCell.Value = "klik0";
                termekdataGridView.Rows[ev.RowIndex].HeaderCell.Style.BackColor = Color.Gray;
                termekdataGridView.Rows[ev.RowIndex].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

                termekdataGridView.Rows[ev.RowIndex].HeaderCell.Value = termekList[ev.RowIndex].Id.ToString();
                termekdataGridView.RowHeadersWidth = 65;
                if (!kepekCheckBox.Checked)
                {
                    termekdataGridView.Rows[ev.RowIndex].Height = 45;                 
                }
                else 
                {
                    termekdataGridView.Rows[ev.RowIndex].Height = 150;                    
                }
                // try
                // {
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("Neve"))
                {
                    termekdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.BackColor = Color.LightPink;
                    DebugText = "Neve";
                    ev.Value = termekList[ev.RowIndex].Neve;
                    //return;
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("volumen"))
                {
                    //termekdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.BackColor = Color.LightPink;
                    DebugText = "volumen";
                    ev.Value = termekList[ev.RowIndex].Mennyiseg;
                    //return;
                }
                else
                /*  if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("JogszabalyiNev"))
                  {
                      DebugText = "JogszabalyiNev";      //JogszabalyiNev
                      ev.Value = termekList[ev.RowIndex].JogszabalyiNev;
                  }
                  else*/
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoNev"))
                {
                    DebugText = "gyartoNev";
                    //cGyarto _gynev = (cGyarto)gyartoNev.Items[ev.RowIndex];
                    //ev.Value = _gynev.nev;
                    ev.Value = termekList[ev.RowIndex].cgyarto!.gyarnev;
                    //ev.Value = termekList[ev.RowIndex].cgyarto!.nev + "\n" + termekList[ev.RowIndex].cgyarto!.URL;
                    //return;
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("image"))
                {
                    if (!kepekCheckBox.Checked)
                    {
                        return;
                    }
                    //System.InvalidCastException: 'Unable to cast object of type 'System.DBNull' to type 'System.Byte[]'.':
                    // https://stackoverflow.com/questions/63812399/system-invalidcastexception-unable-to-cast-object-of-type-system-dbnull-to-t
                    // DebugText = "image";
                    if (termekList[ev.RowIndex].Neve!.Equals("nincs"))
                    {
                        Bitmap blank = new Bitmap(new MemoryStream(blankImage));
                        Bitmap unMarked = blank;
                        // DataGridViewImageColumn imageColumn = new DataGridViewImageColumn();

                        //Add twice the padding for the left and 
                        //right sides of the cell.
                        //imageColumn.Width = x.Width + 2 * bitmapPadding + 1;

                        // imageColumn.Image = unMarked;
                        // termekdataGridView.Columns[ev.ColumnIndex].Add(imageColumn);
                        ev.Value = blank;
                        //  ev.Value = " res";
                        //  return;
                    }
                    else
                    {
                        using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                        {
                            var kep = context.ckepek.SingleOrDefault(k => k.ctermekid == termekList[ev.RowIndex].Id);
                            //var termek = context.ctermek.SingleOrDefault(t => t.Id == termekList[ii].Id);
                            //   if ((!Convert.IsDBNull(kep)))
                            if (kep != null)
                            {
                                if (kep!.SmallImage != null)
                                {
                                    using (MemoryStream ms = new MemoryStream(kep!.SmallImage!))
                                    {
                                        Bitmap productImage = new Bitmap(ms);
                                        ev.Value = productImage;
                                    }
                                }
                            }
                            else { }
                        }
                        /*if ((!Convert.IsDBNull(termekList[ev.RowIndex].cSmallImage)))
                        {
                            byte[]? imageData = termekList[ev.RowIndex].cSmallImage;
                            using (MemoryStream ms = new MemoryStream(imageData!))
                            {
                                Bitmap productImage = new Bitmap(ms);
                                ev.Value = productImage;
                            }
                        }*/
                        /*   if ((!Convert.IsDBNull(termekList[ev.RowIndex].cSmallImage)))
                           {
                               byte[]? imageData = termekList[ev.RowIndex].cSmallImage;
                               using (MemoryStream ms = new MemoryStream(imageData!))
                               {
                                   Bitmap productImage = new Bitmap(ms);
                                   ev.Value = productImage;
                               }
                           }*/
                    }
                    /* if (termekList[ev.RowIndex].cSmallImage == null)
                     {
                         ev.Value = " res";
                         return;
                     }
                     var _value = termekList[ev.RowIndex].ckepek!.Image;
                     if (_value == null)
                     {
                         ev.Value = " res";                       
                         return;
                     }                    
                     var _value0 = termekList[ev.RowIndex].ckepek!.Nev;
                     if (_value0 == null)
                     {
                         ev.Value = "nincs n v";
                     }
                     else
                     {
                         ev.Value = _value0;
                     }*/
                    //   int _value = 0;
                    //  var _value = termekList[ev.RowIndex].cIsImage;

                    //  ev.Value = (_value == 1) ? "van" : " res";
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("forgalmazoNev"))
                {
                    DebugText = "forgalmazoNev";
                    ev.Value = termekList[ev.RowIndex].cforgalmazo!.forshortname;
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("forrasLink"))
                {
                    DebugText = "forrasLink";
                    ev.Value = "link";
                    //ev.Value = termekList[ev.RowIndex].Forraslink;
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("kategoriaNev"))
                {
                    DebugText = "kategoriaNev";
                    //cKategoria _knev = (cKategoria)kategoriaNev.Items[ev.RowIndex];
                    //ev.Value = _knev.neve;
                    ev.Value = termekList[ev.RowIndex].ckategoria!.katneve;
                    // return;
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("egysegNev"))
                {
                    DebugText = "egysegNev";
                    //cEgyseg _enev = (cEgyseg)egysegNeve.Items[ev.RowIndex];
                    //ev.Value = _enev.neve;
                    ev.Value = termekList[ev.RowIndex].cegysegek!.egyneve;
                    //  return;
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("osszetevokBazis"))
                {
                    DebugText = "osszetevokBazis";
                    //cOsszetevokLista _oszetevonev = (cOsszetevokLista)jelolesNev.Items[ev.RowIndex];
                    //ev.Value = "klikk";
                    if (termekList[ev.RowIndex].cosszetevok == null)
                    {
                        ev.Value = " res";
                        return;
                    }
                    var _value = termekList[ev.RowIndex].cosszetevok!.Osszetevokbazis;
                    if (_value != null)
                    {
                        ev.Value = _value;
                    }
                    else
                    {
                        ev.Value = " res";
                    }
                    //   ev.Value = termekList[ev.RowIndex].cosszetevokLista!.Osszetevokbazis;
                    // return;
                }
           /*     else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("id"))
                {
                   // DebugText = "egysegNev";
                    //cEgyseg _enev = (cEgyseg)egysegNeve.Items[ev.RowIndex];
                    //ev.Value = _enev.neve;
                    ev.Value = termekList[ev.RowIndex].Id;
                    //  return;
                }*/

            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DebugText}: {ex.Message}\nERROR:termekdataGridView_CellFormatting: {DebugText}");
                //MessageBox.Show(ex.Message + "\nERROR:termekdataGridView_CellFormatting");
                //   Application.ExitThread();
            }
            return;
        }

        private void termekdataGridView_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs ev)
        {
            if (ev.RowIndex < 0)
            {
                return;
            }
            cTermek? _termek = termekList[ev.RowIndex];
            termekForm _termekForm = new termekForm(this, ref _termek);
            {
                _termekForm.Show();
            }
        }


        private void egysegdataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs ev)
        {
            try
            {
                ev.CellStyle.BackColor = SystemColors.Info;
                if (egysegdataGridView.Columns[ev.ColumnIndex].Name.Contains("egysegNev1"))
                {
                    ev.Value = egysegList[ev.RowIndex].egyneve;

                }
                else
                if (egysegdataGridView.Columns[ev.ColumnIndex].Name.Contains("egysegLeiras1"))
                {
                    ev.Value = egysegList[ev.RowIndex].leiras;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nERROR:egysegdataGridView_CellFormatting");
                Application.ExitThread();

            }
        }

        private void gyartodataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs ev)
        {
            try
            {
                gyartodataGridView.Rows[ev.RowIndex].HeaderCell.Value = "klikk";
                gyartodataGridView.RowHeadersWidth = 80;
                if (gyartodataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoNev1"))
                {
                    gyartodataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.BackColor = Color.LightPink;
                    ev.Value = gyartoList[ev.RowIndex].gyarnev;
                }
                else
                if (gyartodataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoCim1"))
                {
                    ev.Value = gyartoList[ev.RowIndex].gyarcim;
                }
                else
                if (gyartodataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoUrl1"))
                {
                    ev.Value = gyartoList[ev.RowIndex].gyarURL;
                }
                else
                if (gyartodataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoAdoszam1"))
                {
                    ev.Value = gyartoList[ev.RowIndex].gyaradoszam;
                }
                else
                if (gyartodataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoEngedelyszam1"))
                {
                    ev.Value = gyartoList[ev.RowIndex].gyarEngedelyszam;
                }
                else
                if (gyartodataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoFelir1"))
                {
                    ev.Value = gyartoList[ev.RowIndex].gyarFELIR;
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message + "\nERROR:gyartodataGridView_CellFormatting");
                //Application.ExitThread();
                Console.WriteLine($"ERROR:gyartodataGridView_CellFormatting\n: {ex.Message}");
            }
        }

        private void forgalmazodataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs ev)
        {
            try
            {
                forgalmazodataGridView.Rows[ev.RowIndex].HeaderCell.Value = "klikk";
                forgalmazodataGridView.RowHeadersWidth = 80;
                if (forgalmazodataGridView.Columns[ev.ColumnIndex].Name.Contains("forgalmazoNev1"))
                {
                    forgalmazodataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.BackColor = Color.LightPink;
                    ev.Value = forgalmazoList[ev.RowIndex].fornev;
                }
                else
                if (forgalmazodataGridView.Columns[ev.ColumnIndex].Name.Contains("forgalmazoshortName1"))
                {
                    ev.Value = forgalmazoList[ev.RowIndex].forshortname;
                }
                else
                if (forgalmazodataGridView.Columns[ev.ColumnIndex].Name.Contains("forgalmazoCim1"))
                {
                    ev.Value = forgalmazoList[ev.RowIndex].forcim;
                }
                else
                if (forgalmazodataGridView.Columns[ev.ColumnIndex].Name.Contains("forgalmazoUrl1"))
                {
                    ev.Value = forgalmazoList[ev.RowIndex].forURL;
                }
                else
                if (forgalmazodataGridView.Columns[ev.ColumnIndex].Name.Contains("forgalmazoAdoszam1"))
                {
                    ev.Value = forgalmazoList[ev.RowIndex].foradoszam;
                }
            }
            catch (Exception ex)
            {

                //MessageBox.Show(ex.Message + "\nERROR:forgalmazodataGridView_CellFormatting");
                Console.WriteLine($"ERROR:forgalmazodataGridView_CellFormatting\n: {ex.Message}");
                return;
                //   Application.ExitThread();
            }
        }

        private void kategoriadataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs ev)
        {
            try
            {
                ev.CellStyle.BackColor = SystemColors.Info;
                if (kategoriadataGridView.Columns[ev.ColumnIndex].Name.Contains("kategoriaNev1"))
                {
                    ev.Value = kategoriaList[ev.RowIndex].katneve;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nERROR:kategoriadataGridView_CellFormatting");
                //Application.ExitThread();
            }
        }

        private void osszetevokdataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs ev)
        {
            try
            {
                //ev.CellStyle.BackColor = SystemColors.Info;
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("osszetevokNev"))
                {
                    osszetevokdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.BackColor = Color.LightPink;
                    ev.Value = osszetevok[ev.RowIndex].osszNev;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("bazisMennyiseg"))
                {
                    osszetevokdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.BackColor = Color.LightCyan;
                    osszetevokdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.ForeColor = Color.Red;
                    ev.Value = osszetevok[ev.RowIndex].Osszetevokbazis;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("EnergiaEgyseg1"))
                {
                    // osszetevokdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.BackColor = SystemColors.ControlLight;
                    osszetevokdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.ForeColor = Color.Red;
                    ev.Value = osszetevok[ev.RowIndex].Energia_kJ;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("EnergiaEgyseg2"))
                {
                    osszetevokdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.ForeColor = Color.Red;
                    ev.Value = osszetevok[ev.RowIndex].Energia_kcal;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("Zsir_g"))
                {
                    osszetevokdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.ForeColor = Color.Red;
                    ev.Value = osszetevok[ev.RowIndex].Zsir_g;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("TelitettZsirsav"))
                {
                    osszetevokdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.ForeColor = Color.Red;
                    ev.Value = osszetevok[ev.RowIndex].Telitett_zsirsav_g;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("EtelitetlenZsirsav"))
                {
                    ev.Value = osszetevok[ev.RowIndex].Egyszeresen_telitetlen_zsirsav_g;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("TtelitetlenZsirsav"))
                {
                    ev.Value = osszetevok[ev.RowIndex].Tobbszorosen_telitetlen_zsirsav_g;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("szenhidrat"))
                {
                    osszetevokdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.ForeColor = Color.Red;
                    ev.Value = osszetevok[ev.RowIndex].Szenhidrat_g;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("Cukrok"))
                {
                    osszetevokdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.ForeColor = Color.Red;
                    ev.Value = osszetevok[ev.RowIndex].Cukrok_g;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("Poliolok"))
                {
                    ev.Value = osszetevok[ev.RowIndex].Poliolok_g;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("Kemenyito"))
                {
                    ev.Value = osszetevok[ev.RowIndex].Kemeny to_g;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("Rost"))
                {
                    ev.Value = osszetevok[ev.RowIndex].Rost_g;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("Feherje"))
                {
                    osszetevokdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.ForeColor = Color.Red;
                    ev.Value = osszetevok[ev.RowIndex].Feherje_g;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("So"))
                {
                    osszetevokdataGridView.Columns[ev.ColumnIndex].DefaultCellStyle.ForeColor = Color.Red;
                    ev.Value = osszetevok[ev.RowIndex].So_g;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("Allergia"))
                {
                    ev.Value = osszetevok[ev.RowIndex].Allergia;
                }
                if (osszetevokdataGridView.Columns[ev.ColumnIndex].Name.Contains("Osszetevo"))
                {
                    ev.Value = "klikk";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nERROR:osszetevokdataGridView_CellFormatting");
                //Application.ExitThread();
            }
        }

        private void termekdataGridView_AllowUserToDeleteRowsChanged(object sender, EventArgs e)
        {
            return;
        }

        private void termekdataGridView_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            return;
        }

        /*private void termekdataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs ev)
        {
            if ((ev.ColumnIndex <= 0) || (ev.RowIndex < 0))
            {
                return;
            }
            if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("osszetevokBazis"))
            {
                cTermek? _termek = termekList[ev.RowIndex];
                if (_termek != null)
                {
                    if (_termek.Neve!.Contains("nincs"))
                    {
                        return;
                    }
                    osszetevokForm _osszetevokform = new osszetevokForm(this, ref _termek);
                    {
                        _osszetevokform.Show();
                    }
                }
                else
                {
                    MessageBox.Show($"Row mumber: {ev.RowIndex} cella ERROR, termek  res vagy hib s", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
            }
            else
            if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("image"))
            {
                cTermek? _termek = termekList[ev.RowIndex];
                if (_termek != null)
                {
                    if (_termek.Neve!.Contains("nincs"))
                    {
                        return;
                    }
                    imageForm _imageform = new imageForm(this, ref _termek);
                    {
                        _imageform.ShowDialog();
                    }
                }
                else
                {
                    MessageBox.Show($"Row mumber: {ev.RowIndex} cella ERROR, termek  res vagy hib s", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
            }
        }*/

        private void termekdataGridView_SelectionChanged(object sender, EventArgs ev)
        {
        }

        private void gyartoaddBtn_Click(object sender, EventArgs e)
        {
            cGyarto _gyarto = new cGyarto();
            gyartoForm _gyartoForm = new gyartoForm(this, ref _gyarto);
            {
                _gyartoForm.Show();
            }
        }

        private void gyartominuszBtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Akarod a gy rt t az adatb zisb l kit r lni?", "T rl s?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result != DialogResult.Yes)
            {
                return;
            }
            int _rindex = -1;
            try
            {
                int selectedRowCount = gyartodataGridView.Rows.GetRowCount(DataGridViewElementStates.Selected);
                if (selectedRowCount == 1)
                {
                    string _nev = "";
                    string _nev1 = "";
                    _rindex = gyartodataGridView.SelectedRows[0].Index;
                    //   DataGridViewRow row = forgalmazodataGridView.Rows[_rindex];
                    if (gyartodataGridView.Columns[0].Name.Contains("gyartoNev1"))
                    {
                        _nev = gyartodataGridView.Rows[_rindex].Cells[0].FormattedValue as string;

                        if (_nev!.Equals("nincs"))
                        {
                            MessageBox.Show("Nem t r lhet  a 'nincs' nev  c g.", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            return;
                        }
                        cTermekServices termekServices = new cTermekServices();
                        if (termekServices.GyartoSingleOrDefaultRecordExists(_nev))
                        {// nem j .
                            MessageBox.Show("Nem t rli a gy rt  c get.\nTerm k(ekhez) haszn lj k a c g nev t.\nEl sz r t r lje a term keket.", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            return;
                        }

                        //_nev1 = forgalmazodataGridView.Rows[_rindex].Cells[0].FormattedValue as string;

                        if (termekdataGridView.Rows.Count > 0)
                        {
                            for (int i = 0; i < termekdataGridView.Rows.Count; i++)
                            {
                                _nev1 = termekdataGridView.Rows[i].Cells[5].FormattedValue as string;
                                if (_nev.Equals(_nev1))
                                {
                                    MessageBox.Show("Nem t rli a gy rt  c get.\nTerm k(ekhez) haszn lj k a c g nev t (nincs mentve).\nEl sz r t r lje a term keket.", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                    return;
                                }
                            }
                        }

                        cGyartoServices gyartoServices = new cGyartoServices();
                        if (gyartoServices.DeleteGyarto(_nev))
                        {
                            MessageBox.Show("T r lte.", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        }
                        else
                        {
                            MessageBox.Show("Nem t r lte.", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return;
                        }
                    }
                    LoadTables();
                    gyartodataGridView.Update();
                    termekdataGridView.Update();
                }
                else
                {
                    MessageBox.Show("Nincs kiv lasztva gy rt  c g", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            catch
            {
                MessageBox.Show($"Row mumber: {_rindex},Column number: {0} cella ERROR.", "Cella HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
            return;
        }
        private void gyartodataGridView_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs ev)
        {
            cGyarto? _gyarto = gyartoList[ev.RowIndex];
            if (_gyarto != null)
            {
                if (_gyarto.gyarnev!.Contains("nincs"))
                {
                    return;
                }
                gyartoForm _gyartoform = new gyartoForm(this, ref _gyarto);
                {
                    _gyartoform.Show();
                }
            }
            else
            {
                MessageBox.Show($"Row mumber: {ev.RowIndex} cella ERROR, gy rt   res vagy hib s", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private void forgalmazoaddBtn_Click(object sender, EventArgs e)
        {
            /* switch (tabControl.SelectedIndex)
             {
                 case 0:
                     break;
             };*/
            cForgalmazo _forgalmazo = new cForgalmazo();
            forgalmazoForm _forgalmazoForm = new forgalmazoForm(this, ref _forgalmazo);
            {
                _forgalmazoForm.Show();
            }
        }

        private void forgalmazodataGridView_SelectionChanged(object sender, EventArgs e)
        {
            return;
        }

        private void forgalmazominuszBtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Akarod a forgalmaz t az adatb zisb l kit r lni?", "T rl s?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result != DialogResult.Yes)
            {
                return;
            }
            int _rindex = -1;
            try
            {
                int selectedRowCount = forgalmazodataGridView.Rows.GetRowCount(DataGridViewElementStates.Selected);
                if (selectedRowCount == 1)
                {
                    string _nev = "";
                    string _nev1 = "";
                    _rindex = forgalmazodataGridView.SelectedRows[0].Index;
                    //   DataGridViewRow row = forgalmazodataGridView.Rows[_rindex];
                    if (forgalmazodataGridView.Columns[0].Name.Contains("forgalmazoNev1"))
                    {
                        _nev = forgalmazodataGridView.Rows[_rindex].Cells[0].FormattedValue as string;

                        if (_nev!.Equals("nincs"))
                        {
                            MessageBox.Show("Nem t r lhet  a 'nincs' nev  c g.", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            return;
                        }
                        cTermekServices termekServices = new cTermekServices();
                        if (termekServices.ForgalmazoSingleOrDefaultRecordExists(_nev))
                        {// nem j .
                            MessageBox.Show("Nem t rli a forgalmaz  c get.\nTerm k(ekhez) haszn lj k a c g nev t.\nEl sz r t r lje a term keket.", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            return;
                        }

                        //_nev1 = forgalmazodataGridView.Rows[_rindex].Cells[0].FormattedValue as string;

                        if (termekdataGridView.Rows.Count > 0)
                        {
                            for (int i = 0; i < termekdataGridView.Rows.Count; i++)
                            {
                                _nev1 = termekdataGridView.Rows[i].Cells[4].FormattedValue as string;
                                if (_nev.Equals(_nev1))
                                {
                                    MessageBox.Show("Nem t rli a forgalmaz  c get.\nTerm k(ekhez) haszn lj k a c g nev t (nincs mentve).\nEl sz r t r lje a term keket.", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                    return;
                                }
                            }
                        }

                        cForgalmazoServices forgalmazoServices = new cForgalmazoServices();
                        if (forgalmazoServices.DeleteForgalmazo(_nev))
                        {
                            MessageBox.Show("T r lte.", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        }
                        else
                        {
                            MessageBox.Show("Nem t r lte.", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return;
                        }
                    }
                    LoadTables();
                    forgalmazodataGridView.Update();
                    termekdataGridView.Update();
                }
                else
                {
                    MessageBox.Show("Nincs kiv lasztva forgalmaz  c g", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            catch
            {
                MessageBox.Show($"Row mumber: {_rindex},Column number: {0} cella ERROR.", "Cella HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }
        private void forgalmazodataGridView_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs ev)
        {
            cForgalmazo? _forgalmazo = forgalmazoList[ev.RowIndex];
            if (_forgalmazo != null)
            {
                if (_forgalmazo.fornev!.Contains("nincs"))
                {
                    return;
                }
                forgalmazoForm _forgalmazoForm = new forgalmazoForm(this, ref _forgalmazo);
                {
                    _forgalmazoForm.Show();
                }
            }
            else
            {
                MessageBox.Show($"Row mumber: {ev.RowIndex} cella ERROR, gy rt   res vagy hib s", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private void termekdataGridView_DataError(object sender, DataGridViewDataErrorEventArgs ev)
        { //https://stackoverflow.com/questions/16313733/how-to-handle-a-data-error-from-data-grid-view
          // MessageBox.Show("Error happened " + ev.Context.ToString());
            Console.WriteLine($"ERROR:Error happened \n: {ev.Context.ToString()}");
            if (ev.Context == DataGridViewDataErrorContexts.Commit)
            {
                MessageBox.Show("Commit error");
            }
            if (ev.Context == DataGridViewDataErrorContexts.CurrentCellChange)
            {
                MessageBox.Show("Cell change");
            }
            if (ev.Context == DataGridViewDataErrorContexts.Parsing)
            {
                MessageBox.Show("parsing error");
            }
            if (ev.Context == DataGridViewDataErrorContexts.LeaveControl)
            {
                MessageBox.Show("leave control error");
            }
            if ((ev.Exception) is ConstraintException)
            {
                DataGridView view = (DataGridView)sender;
                view.Rows[ev.RowIndex].ErrorText = "an error"; view.Rows[ev.RowIndex].Cells[ev.ColumnIndex].ErrorText = "an  error";
                ev.ThrowException = false;
            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            cTermek _termek = new cTermek();
            termekForm _termekForm = new termekForm(this, ref _termek);
            {
                _termekForm.Show();
            }
        }

        private void termekdeleteBtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Akarod a term ket az adatb zisb l kit r lni?", "T rl s?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result != DialogResult.Yes)
            {
                return;
            }
            int _rindex = -1;
            try
            {
                int selectedRowCount = termekdataGridView.Rows.GetRowCount(DataGridViewElementStates.Selected);
                if (selectedRowCount == 1)
                {
                    string _nev = "";
                    //string _nev1 = "";
                    _rindex = termekdataGridView.SelectedRows[0].Index;
                    //   DataGridViewRow row = forgalmazodataGridView.Rows[_rindex];
                    if (termekdataGridView.Columns[0].Name.Contains("Neve"))
                    {
                        _nev = termekdataGridView.Rows[_rindex].Cells[0].FormattedValue as string;

                        if (_nev!.Equals("nincs"))
                        {
                            MessageBox.Show("Nem t r lhet  a 'nincs' nev  term k.", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            return;
                        }
                        /* cTermekServices termekServices = new cTermekServices();
                         if (termekServices.ForgalmazoSingleOrDefaultRecordExists(_nev))
                         {
                             MessageBox.Show("Nem t rli a forgalmaz  c get.\nTerm k(ekhez) haszn lj k a c g nev t.\nEl sz r t r lje a term keket.", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                             return;
                         }*/

                        //_nev1 = forgalmazodataGridView.Rows[_rindex].Cells[0].FormattedValue as string;

                        /* if (termekdataGridView.Rows.Count > 0)
                         {
                             for (int i = 0; i < termekdataGridView.Rows.Count; i++)
                             {
                                 _nev1 = termekdataGridView.Rows[i].Cells[4].FormattedValue as string;
                                 if (_nev.Equals(_nev1))
                                 {
                                     MessageBox.Show("Nem t rli a forgalmaz  c get.\nTerm k(ekhez) haszn lj k a c g nev t (nincs mentve).\nEl sz r t r lje a term keket.", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                     return;
                                 }
                             }
                         }*/

                        cTermekServices _termekServices = new cTermekServices();
                        using (new WaitCursorClass())
                        {
                            if (_termekServices.DeleteTermek(_nev))
                            {
                                MessageBox.Show("T r lte.", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            }
                            else
                            {
                                MessageBox.Show("Nem t r lte.", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    LoadTables();
                    forgalmazodataGridView.Update();
                    termekdataGridView.Update();
                }
                else
                {
                    MessageBox.Show("Nincs kiv lasztva a term k", "Inform ci ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            catch
            {
                MessageBox.Show($"Row mumber: {_rindex},Column number: {0} cella ERROR.", "Cella HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }
        public void LoadTermekList()
        {
            try
            {
                cTermekServices termekServices = new cTermekServices();
                if (termekSorbarendezesradioBtn.Checked)
                {
                    termekList = termekServices.GetTermekOrderList();
                    // termekList = termekServices.GetTermekOrderIdList();
                }
                else
                if (termekIdSorbarendezesradioBtn.Checked)
                {
                    //termekList = termekServices.GetTermekOrderList();
                    termekList = termekServices.GetTermekOrderIdList();
                }
                else
                if (forgalmazokSorbarendezesradioBtn.Checked)
                {
                    termekList = termekServices.GetTermekOrderForgalmazoList();
                }
                else
                if (gyartokSorbarendezesradioBtn.Checked)
                {
                    termekList = termekServices.GetTermekOrderGyartoList();
                }
                else
                if (kategoriaSorbarendezesradioBtn.Checked)
                {
                    termekList = termekServices.GetTermekOrderKategoriaList();
                }
                else
                {
                    termekList = termekServices.GetTermekAllList();
                }
                termekbindingSource.DataSource = termekList;
                termekdataGridView.DataSource = termekbindingSource;
                termekdataGridView.FirstDisplayedScrollingRowIndex = termekdataGridView.RowCount - 1;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nHIBA\nLoadTermekList()");
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "\nHIBA\nLoadTermekList()");
                }
            }
        }
        private void nincsradioBtn_CheckedChanged(object? sender, EventArgs? e)
        {
            Enabled = false;
            /*this.UseWaitCursor = true;//from the Form/Window instance
            Application.DoEvents();
            System.Threading.Thread.Sleep(2000);*/
            //bool _result = false;
            using (new WaitCursorClass())
            {
                if (nincsradioBtn.Checked)
                {
                    //  LoadTermekList();
                    cTermekServices termekServices = new cTermekServices();
                    termekList = termekServices.GetTermekAllList();
                    termekbindingSource.DataSource = termekList;
                    termekdataGridView.DataSource = termekbindingSource;
                    termekdataGridView.FirstDisplayedScrollingRowIndex = termekdataGridView.RowCount - 1;
                }
            }
            //this.UseWaitCursor = false;
            Enabled = true;
        }


        private void termekSorbarendezesradioBtn_CheckedChanged(object? sender, EventArgs? e)
        {
            Enabled = false;
            using (new WaitCursorClass())
            {
                if (termekSorbarendezesradioBtn.Checked)
                {
                    cTermekServices termekServices = new cTermekServices();
                    termekList = termekServices.GetTermekOrderList();
                    //termekList = termekServices.GetTermekOrderIdList();
                    termekbindingSource.DataSource = termekList;
                    termekdataGridView.DataSource = termekbindingSource;
                    termekdataGridView.FirstDisplayedScrollingRowIndex = termekdataGridView.RowCount - 1;
                }
            }
            Enabled = true;
        }

        private void termekIdSorbarendezesradioBtn_CheckedChanged(object sender, EventArgs e)
        {
            Enabled = false;
            using (new WaitCursorClass())
            {
                if (termekIdSorbarendezesradioBtn.Checked)
                {
                    cTermekServices termekServices = new cTermekServices();
                    //termekList = termekServices.GetTermekOrderList();
                    termekList = termekServices.GetTermekOrderIdList();
                    termekbindingSource.DataSource = termekList;
                    termekdataGridView.DataSource = termekbindingSource;
                    termekdataGridView.FirstDisplayedScrollingRowIndex = termekdataGridView.RowCount - 1;
                }
            }
            Enabled = true;
        }

        private void kategoriaSorbarendezesradioBtn_CheckedChanged(object? sender, EventArgs? e)
        {
            Enabled = false;
            using (new WaitCursorClass())
            {
                if (kategoriaSorbarendezesradioBtn.Checked)
                {
                    cTermekServices termekServices = new cTermekServices();
                    termekList = termekServices.GetTermekOrderKategoriaList();
                    termekbindingSource.DataSource = termekList;
                    termekdataGridView.DataSource = termekbindingSource;
                    termekdataGridView.FirstDisplayedScrollingRowIndex = termekdataGridView.RowCount - 1;
                }
            }
            Enabled = true;
        }

        private void forgalmazokSorbarendezesradioBtn_CheckedChanged(object sender, EventArgs e)
        {
            Enabled = false;
            using (new WaitCursorClass())
            {
                if (forgalmazokSorbarendezesradioBtn.Checked)
                {
                    cTermekServices termekServices = new cTermekServices();
                    termekList = termekServices.GetTermekOrderForgalmazoList();
                    termekbindingSource.DataSource = termekList;
                    termekdataGridView.DataSource = termekbindingSource;
                    termekdataGridView.FirstDisplayedScrollingRowIndex = termekdataGridView.RowCount - 1;
                }
            }
            Enabled = true;
        }

        private void gyartokSorbarendezesradioBtn_CheckedChanged(object? sender, EventArgs? e)
        {
            Enabled = false;
            using (new WaitCursorClass())
            {
                if (gyartokSorbarendezesradioBtn.Checked)
                {
                    cTermekServices termekServices = new cTermekServices();
                    termekList = termekServices.GetTermekOrderGyartoList();
                    termekbindingSource.DataSource = termekList;
                    termekdataGridView.DataSource = termekbindingSource;
                    termekdataGridView.FirstDisplayedScrollingRowIndex = termekdataGridView.RowCount - 1;
                }
            }
            Enabled = true;
        }

        private void gyartoSorbarendezesCbx_CheckedChanged(object? sender, EventArgs? e)
        {
            Enabled = false;
            using (new WaitCursorClass())
            {
                cGyartoServices _gyartoServices = new cGyartoServices();
                if (gyartoSorbarendezesCbx.Checked)
                {
                    gyartoList = _gyartoServices.GetGyartoOrderList();
                }
                else
                {
                    gyartoList = _gyartoServices.GetGyartoAllList();
                }
                gyartobindingSource.DataSource = gyartoList;
                gyartodataGridView.DataSource = gyartobindingSource;
                gyartodataGridView.FirstDisplayedScrollingRowIndex = gyartodataGridView.RowCount - 1;
            }
            Enabled = true;
        }

        private void forgalmazoSorbarendezesCbx_CheckedChanged(object? sender, EventArgs? e)
        {
            Enabled = false;
            using (new WaitCursorClass())
            {
                cForgalmazoServices _forgalmazoServices = new cForgalmazoServices();
                if (forgalmazoSorbarendezesCbx.Checked)
                {
                    forgalmazoList = _forgalmazoServices.GetForgalmazoOrderList();
                }
                else
                {
                    forgalmazoList = _forgalmazoServices.GetForgalmazoAllList();
                }
                forgalmazobindingSource.DataSource = forgalmazoList;
                forgalmazodataGridView.DataSource = forgalmazobindingSource;
                forgalmazodataGridView.FirstDisplayedScrollingRowIndex = forgalmazodataGridView.RowCount - 1;
            }
            Enabled = true;
        }

        private void termekdataGridView_CellClick(object? sender, DataGridViewCellEventArgs? ev)
        {
            if ((ev.ColumnIndex < 0) || (ev.RowIndex < 0))
            {
                return;
            }
            try
            {
                if (ev.ColumnIndex == 0)
                { // termek nev.
                    cTermek? _termek = termekList[ev.RowIndex];
                    termekForm _termekForm = new termekForm(this, ref _termek);
                    {
                        //_termekForm.Show();
                        _termekForm.ShowDialog();
                    }
                    return;
                }
                else
                if (ev.ColumnIndex == 1)
                { // image/k p
                    if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("image"))
                    {
                        cTermek? _termek = termekList[ev.RowIndex];
                        if (_termek != null)
                        {
                            if (_termek.Neve!.Contains("nincs"))
                            {
                                return;
                            }
                            imageForm _imageform = new imageForm(this, ref _termek);
                            {
                                _imageform.ShowDialog();
                            }
                        }
                        else
                        {
                            MessageBox.Show($"Row mumber: {ev.RowIndex} cella ERROR, termek  res vagy hib s", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                    // string _termekNev = (string)termekdataGridView.Rows[ev.RowIndex].Cells[0].Value!;
                    return;
                }
                else
                if (ev.ColumnIndex == 4)
                { // forgalmazo link.                 
                    if (!string.IsNullOrWhiteSpace(termekList[ev.RowIndex].cforgalmazo!.forURL))
                    {
                        bool _isExist = termekList[ev.RowIndex].cforgalmazo!.forURL!.Contains("https") ||
                            termekList[ev.RowIndex].cforgalmazo!.forURL!.Contains("http");
                        if (_isExist)
                        {
                            Process.Start(new ProcessStartInfo() { FileName = termekList[ev.RowIndex].cforgalmazo!.forURL, UseShellExecute = true });
                        }
                    }
                    else
                    {
                        MessageBox.Show("\nInform ci \nNincs a c gnek URL-je.");
                    }
                }
                else
                if (ev.ColumnIndex == 5)
                { // gyarto link.             
                    if (!string.IsNullOrWhiteSpace(termekList[ev.RowIndex].cgyarto!.gyarURL))
                    {
                        bool _isExist = termekList[ev.RowIndex].cgyarto!.gyarURL!.Contains("https") ||
                                                   termekList[ev.RowIndex].cgyarto!.gyarURL!.Contains("http");
                        if (_isExist)
                        {
                            Process.Start(new ProcessStartInfo() { FileName = termekList[ev.RowIndex].cgyarto!.gyarURL, UseShellExecute = true });
                        }
                    }
                    else
                    {
                        MessageBox.Show("\nInform ci \nNincs a c gnek URL-je.");
                    }
                }
                else
                if (ev.ColumnIndex == 7)
                { // osszetevok.
                    cTermek? _termek = termekList[ev.RowIndex];
                    if (_termek != null)
                    {
                        if (_termek.Neve!.Contains("nincs"))
                        {
                            return;
                        }
                        osszetevokForm _osszetevokform = new osszetevokForm(this, ref _termek);
                        {
                            _osszetevokform.ShowDialog();
                        }
                        // string _termekNev = (string)termekdataGridView.Rows[ev.RowIndex].Cells[0].Value!;
                    }
                }
                else
                if (ev.ColumnIndex == 8)
                { // termek link.             
                    if (!string.IsNullOrWhiteSpace(termekList[ev.RowIndex].Forraslink))
                    {
                        Process.Start(new ProcessStartInfo() { FileName = termekList[ev.RowIndex].Forraslink, UseShellExecute = true });
                    }
                    else
                    {
                        MessageBox.Show("\nInform ci \nNincs a term knek URL-je.");
                    }
                }

            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nHIBA\nRossz az URL neve, vagy nincs.");
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "\nHIBA\nRossz az URL neve, vagy nincs.");
                }
            }
        }

        private void termekdataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs ev)
        {
            if ((ev.ColumnIndex <= 0) || (ev.RowIndex < 0))
            {
                return;
            }
          /*  if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("osszetevokBazis"))
            {
                cTermek? _termek = termekList[ev.RowIndex];
                if (_termek != null)
                {
                    if (_termek.Neve!.Contains("nincs"))
                    {
                        return;
                    }
                    osszetevokForm _osszetevokform = new osszetevokForm(this, ref _termek);
                    {
                        _osszetevokform.Show();
                    }
                }
                else
                {
                    MessageBox.Show($"Row mumber: {ev.RowIndex} cella ERROR, termek  res vagy hib s", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
            }*/
        /*    else
            if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("image"))
            {
                cTermek? _termek = termekList[ev.RowIndex];
                if (_termek != null)
                {
                    if (_termek.Neve!.Contains("nincs"))
                    {
                        return;
                    }
                    imageForm _imageform = new imageForm(this, ref _termek);
                    {
                        _imageform.ShowDialog();
                    }
                }
                else
                {
                    MessageBox.Show($"Row mumber: {ev.RowIndex} cella ERROR, termek  res vagy hib s", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
            }*/
        }

        private void termekdataGridView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs ev)
        {
            if ((ev.ColumnIndex == -1) || termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("Neve"))
            {
                if (ev.RowIndex < 0)
                {
                    return;
                }
                cTermek? _termek = termekList[ev.RowIndex];
                termekForm _termekForm = new termekForm(this, ref _termek);
                {
                    _termekForm.Show();
                }
            }
            return;
        }

        private void tabControl_Selected(object sender, TabControlEventArgs ev)
        {
            if (ev.TabPageIndex == 1)
            { //  gyarto            
                gyartodataGridView.FirstDisplayedScrollingRowIndex = gyartodataGridView.RowCount - 1;
                if (user.ulevel > 0)
                {
                    gyartoaddBtn.Enabled = true;
                    gyartominuszBtn.Enabled = true;
                }
                else
                {
                    gyartoaddBtn.Enabled = false;
                    gyartominuszBtn.Enabled = false;
                }
            }
            else
            if (ev.TabPageIndex == 2)
            { //  forgalmazo               
                forgalmazodataGridView.FirstDisplayedScrollingRowIndex = forgalmazodataGridView.RowCount - 1;
                if (user.ulevel > 0)
                {
                    forgalmazoaddBtn.Enabled = true;
                    forgalmazominuszBtn.Enabled = true;
                }
                else
                {
                    forgalmazoaddBtn.Enabled = false;
                    forgalmazominuszBtn.Enabled = false;
                }
            }
            else
            if (ev.TabPageIndex == 3)
            { //  kategoria                
                kategoriadataGridView.FirstDisplayedScrollingRowIndex = kategoriadataGridView.RowCount - 1;
            }
            else
            if (ev.TabPageIndex == 4)
            { //  egysegek                
                egysegdataGridView.FirstDisplayedScrollingRowIndex = egysegdataGridView.RowCount - 1;
            }
            else
            if (ev.TabPageIndex == 5)
            { //  osszetevok                
                osszetevokdataGridView.FirstDisplayedScrollingRowIndex = osszetevokdataGridView.RowCount - 1;
            }
            return;
        }
        public bool controlStringLength(ref string text_a, string label_a, int maxlength_a, bool isNotNullOrEmpty_a = false, bool isFloat_a = false)
        {

            if (string.IsNullOrEmpty(text_a))
            {
                if (isNotNullOrEmpty_a)
                {
                    MessageBox.Show($"Nem lehet  res a mez : {label_a}", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                else
                {
                    return true;
                }
            }
            if ((maxlength_a > 0) && (maxlength_a > text_a.Length))
            {
                if (isFloat_a)
                {
                    if (!string.IsNullOrEmpty(text_a))
                    {
                        string _value = text_a.Replace(".", ",");
                        double _number;
                        NumberStyles style = NumberStyles.Number | NumberStyles.AllowCurrencySymbol;
                        //CultureInfo culture = CultureInfo.CreateSpecificCulture("hu-HU");
                        if (Double.TryParse(_value, style, Culture, out _number))
                        {
                            if (_number < 0)
                            {
                                MessageBox.Show($"A sz m nem lehet negativ: {label_a}", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                return false;
                            }
                            text_a = _value;
                        }
                        else
                        {
                            MessageBox.Show($"Nem sz m: {label_a}", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return false;
                        }
                    }
                    else
                    {
                        text_a = "0";
                    }
                }
                return true;
            }
            else
            {
                MessageBox.Show($"Nem lehet nagyobb az {label_a} > {maxlength_a}", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            //  return false;
        }

        private void webLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            webLabel.LinkVisited = true;
            System.Diagnostics.Process.Start(e.Link.LinkData as string);
        }

        private void osszetevokdataGridView_CellClick(object sender, DataGridViewCellEventArgs ev)
        {
            string? _osszetevo = osszetevok[ev.RowIndex].Osszetevoktext;
            osszetevokInfoForm _osszetevokInfoForm = new osszetevokInfoForm(_osszetevo!);
            {
                _osszetevokInfoForm.Show();
            }
            //return;
        }

        private void mysqlBackupBtn_Click(object sender, EventArgs e)
        {
            fill_tr_small_images();
            //mysqlBackup exe = new mysqlBackup();
            //exe.Execute();
            /* KepLetoltesForm _kepForm = new KepLetoltesForm();
             {
                 _kepForm.Start("https://www.mysql.com/products/backup/");
                 _kepForm.Show();
             }*/
        }
        private void fill_tr_small_images()
        {
            return;
            DialogResult _result = MessageBox.Show("Akarod a term k lista small k peit felt lteni ?", "T lt s?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.No)
            {
                return;
            }
            using (var context = new CibusContext(cOptions.MySQLConnectionString!))
            {
                string _rfile_small;
                string? _images_dir_from_dump = @"c:\\Users\\HP\\Documents\\dumps\\Dump20251030\\images\";    
                for (int ii = 0; ii < termekList.Count; ii++)
                {
                    _rfile_small = "tr" + termekList[ii].Id.ToString() + "_small.jpg";
                    if (File.Exists(Path.Combine(_images_dir_from_dump, _rfile_small)) == false)
                    {
                        Console.WriteLine($"Nincs meg a term k kis k p f jl: {termekList[ii].Id} - {_rfile_small}");
                        continue;
                    }
                    // using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    // {
                    var kep = context.ckepek.SingleOrDefault(k => k.ctermekid == termekList[ii].Id);
                    //var termek = context.ctermek.SingleOrDefault(t => t.Id == termekList[ii].Id);
                    if (kep != null)
                    {
                        if (kep.SmallImage == null)
                        {
                            if (File.Exists(Path.Combine(_images_dir_from_dump, _rfile_small)))
                            {
                                // 150 x 150 pixels jpg
                                byte[] blobData = File.ReadAllBytes(Path.Combine(_images_dir_from_dump, _rfile_small));
                                context.ckepek.Attach(kep); // State = Unchanged
                                kep.SmallImage = blobData;
                                //termek.cSmallImage = new Blob(blobData, blobData.Length);
                                context.SaveChanges();
                                Console.WriteLine($"Term k kis k p felt ltve: {kep.Id} - {_rfile_small}");
                            }
                        }
                    }
                    //}
                }
            }

            //byte[] blobData = File.ReadAllBytes("image.jpg");
            //termekList[id].cSmallImage = new Blob(blobData,10);
            //INSERT INTO stu_information (stu_photograph) VALUES(LOAD_FILE('/image_path/image_fileName.png'));
            // string _rfile_small = "";
            /*    if ((cMainForm.Ftp != null) && (cMainForm.FtpClientConnect != null))
        {
            _rfile_small = "tr" + id.ToString() + "_small.jpg";
            if (!cMainForm.Ftp.FileExist(_rfile_small))
            {
                MessageBox.Show("Nem tudja beolvasni a term k nagy k pet\n res vagy hib s 3.!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);              
                return;
            }
            if (!cMainForm.Ftp.DownloadFile(_lfile, _rfile_large))
            {
                MessageBox.Show("Nem tudja beolvasni a term k nagy k pet\nlet lt s hib s, vagy le ll tva 4!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                if ((parent.user.ulevel > 0) && (termek!.cusers_uid == parent.user.uid))
                    loadimagefilebtn.Enabled = true;
                // _ftp.Disconnect();
                return;
            }
        }*/
        }

        private void kepekCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (!kepekCheckBox.Checked)
            {
                termekdataGridView.Columns["Image"]!.Visible = false;
            }
            else
            {
                termekdataGridView.Columns["Image"]!.Visible = true;
            }
            return;
        }
       
    }
}
