using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using static System.Net.Mime.MediaTypeNames;

namespace cibusAddFoodsToDatabase
{
    public partial class gyartoForm : Form
    {
        private cMainForm parent;
        private cGyarto gyarto;
        private bool addormofified = true;
        public gyartoForm(cMainForm parent_a, ref cGyarto gyarto_a)
        {
            this.parent = parent_a;
            this.gyarto = gyarto_a;
            if (gyarto != null)
            {
                addormofified = (gyarto.gyarnev == null) ? true : false;
            }
            else
            {
                addormofified = true;
            }
            InitializeComponent();
            if (parent.user.ulevel > 0)
            {
                savebtn.Enabled = true;
                modificationbtn.Enabled = true;
            }
            else
            {
                savebtn.Enabled = false;
                modificationbtn.Enabled = false;
            }
            CenterToScreen();
        }

        private void gyartoForm_Load(object sender, EventArgs e)
        {

            WaitCursorClass _wcc = new WaitCursorClass();
            Enabled = false;
            try
            {
                if (addormofified)
                {
                    modificationbtn.Enabled = false;
                    if (parent.user.ulevel > 0)
                    {
                        savebtn.Enabled = true;
                    }
                    else
                    {
                        savebtn.Enabled = false;
                    }
                    //  savebtn.Enabled = true;
                    return;
                }
                else
                { // modosit
                    if (parent.user.ulevel > 0)
                    { modificationbtn.Enabled = true; }
                    else
                    { modificationbtn.Enabled = false; }
                  //  modificationbtn.Enabled = true;
                    savebtn.Enabled = false;
                    gyartoNevtextBx.ReadOnly = true;
                    gyartoNevtextBx.Text = gyarto.gyarnev;
                    gyartoCimtextBx.Text = gyarto.gyarcim;
                    gyartoURLtextBx.Text = gyarto.gyarURL;
                    gyartoAdoszamtextBx.Text = gyarto.gyaradoszam;
                    gyartoEngedelyszamtextBx.Text = gyarto.gyarEngedelyszam;
                    gyartoFelirtextBx.Text = gyarto.gyarFELIR;
                    gyartoNevcheckbtn.Visible = false;
                    gyartoNevchecklbl.Visible = false;
                }
            }
            finally
            {
                Enabled = true;
                _wcc.Dispose();
            }
        }

        private void gyartoNevcheckbtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(gyartoNevtextBx.Text))
            {
                cGyartoServices gyartoServices = new cGyartoServices();
                if (gyartoServices.GyartosingleOrDefaultRecordExists(gyartoNevtextBx.Text))
                {
                    MessageBox.Show("Van már hasonló nevű termék, írj másikat!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    gyartoNevchecklbl.ForeColor = Color.Red;
                    gyartoNevchecklbl.Text = "Van már hasonló";
                }
                else
                {
                    gyartoNevchecklbl.ForeColor = SystemColors.ControlText;
                    gyartoNevchecklbl.Text = "----";
                }
            }
            else
            {
                DialogResult _result = MessageBox.Show("Üres a Megnevezés!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                gyartoNevchecklbl.ForeColor = Color.Red;
                gyartoNevchecklbl.Text = "Üres";
            }
        }

        private void textBx_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                if (this.ActiveControl != null)
                {
                    this.SelectNextControl(this.ActiveControl, true, true, true, true);
                }
                e.Handled = true;
            }
        }

        private void imageLoadbtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Fejlesztés alatt!", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        }

        private void exitbtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Akarod az új gyártót az adatbázsba menteni?", "Mentés?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                WaitCursorClass _wcc = new WaitCursorClass();
                Enabled = false;
                try
                {
                    if (!string.IsNullOrWhiteSpace(gyartoNevtextBx.Text))
                    {
                        cGyartoServices gyartoServices = new cGyartoServices();
                        if (gyartoServices.GyartosingleOrDefaultRecordExists(gyartoNevtextBx.Text))
                        {
                            MessageBox.Show("Van már hasonló nevű gyártó, írj másikat!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return;
                        }
                        else
                        {
                        }
                    }
                    else
                    {
                        _result = MessageBox.Show("Üres a Megnevezés!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        gyartoNevchecklbl.ForeColor = Color.Red;
                        gyartoNevchecklbl.Text = "Üres";
                        return;
                    }
                // mentes idejon
                    string _nev = gyartoNevtextBx.Text;
                    if (!parent.controlStringLength(ref _nev, gyartoNev0lbl.Text, 128))
                    {
                        return;
                    }
                    string _cim = gyartoCimtextBx.Text;
                    if (!parent.controlStringLength(ref _cim, gyartoCimlbl.Text, 128))
                    {
                        return;
                    }
                    string _URL = gyartoURLtextBx.Text;
                    if (!parent.controlStringLength(ref _URL, gyartoURLlbl.Text, 512))
                    {
                        return;
                    }
                    string _adoszam = gyartoAdoszamtextBx.Text;
                    if (!parent.controlStringLength(ref _adoszam, gyartoAdoszamlbl.Text, 32))
                    {
                        return;
                    }
                    string _engedely = gyartoEngedelyszamtextBx.Text;
                    if (!parent.controlStringLength(ref _engedely, gyartoEngedelyszamlbl.Text, 32))
                    {
                        return;
                    }
                    string _FELIR = gyartoFelirtextBx.Text;
                    if (!parent.controlStringLength(ref _FELIR, gyartoFelirlbl.Text, 32))
                    {
                        return;
                    }                
                    try
                    {
                        using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                        {
                            var _gyarto = new cGyarto
                            {
                                gyarnev = _nev,
                                gyarcim = _cim,
                                gyarURL = _URL,
                                gyaradoszam = _adoszam,
                                gyarFELIR = _FELIR,
                                cusers_uid = parent.user.uid,
                                //cusers_uid = 4,
                            };
                            context.cgyarto.Add(_gyarto);
                            context.SaveChanges();
                        }
                      //  parent.LoadTermekList();
                        parent.LoadTables();
                        _result = MessageBox.Show("Mentve", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        Close();
                    }
                    catch (Exception ex)
                    {                    
                        if (ex.InnerException != null)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nAdatbázis HIBA\nNem tudja a gyártót menteni");
                        }
                        else
                        {
                            MessageBox.Show(ex.Message + "\n" + "\nAdatbázis HIBA\nNem tudja a gyártót menteni");
                        }
                    }
                    _result = MessageBox.Show("Mentve.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                  //  Close();
                }
                finally
                {
                    Enabled = true;
                    _wcc.Dispose();
                }
                Close();
            }
            else
            {
            }
        }

        private void modificationbtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Akarod a gyártót módosítani, és az adatbázisba menteni?", "Módosítás?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                try
                {
                    // string _nev = gyartoNevtextBx.Text;
                   /* if (!parent.controlStringLength(gyartoCimtextBx.Text, gyartoCimlbl.Text, 128))
                    {
                        return;
                    }*/
                    string _cim = gyartoCimtextBx.Text;
                    if (!parent.controlStringLength(ref _cim, gyartoCimlbl.Text, 128))
                    {
                        return;
                    }
                    string _URL = gyartoURLtextBx.Text;
                    if (!parent.controlStringLength(ref _URL, gyartoURLlbl.Text, 64))
                    {
                        return;
                    }
                    string _adoszam = gyartoAdoszamtextBx.Text;
                    if (!parent.controlStringLength(ref _adoszam, gyartoAdoszamlbl.Text, 32))
                    {
                        return;
                    }
                    string _engedely = gyartoEngedelyszamtextBx.Text;
                    if (!parent.controlStringLength(ref _engedely, gyartoEngedelyszamlbl.Text, 32))
                    {
                        return;
                    }
                    string _FELIR = gyartoFelirtextBx.Text;
                    if (!parent.controlStringLength(ref _FELIR, gyartoFelirlbl.Text, 32))
                    {
                        return;
                    }
                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {
                       
                        gyarto.gyarcim = _cim;
                        gyarto.gyarURL = _URL;
                        gyarto.gyaradoszam = _adoszam;
                        gyarto.gyarEngedelyszam = _engedely;
                        gyarto.gyarFELIR = _FELIR;
                        context.Update(gyarto);
                        context.SaveChanges();
                    }
                 //   parent.LoadTermekList();
                    parent.LoadTables();
                    _result = MessageBox.Show("Frissítve (update).", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    Close();
                }
                catch (Exception ex)
                {                   
                    if (ex.InnerException != null)
                    {
                        MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nAdatbázis HIBA\nNem tudja a gyártót módosítani");
                    }
                    else
                    {
                        MessageBox.Show(ex.Message + "\n" + "\nAdatbázis HIBA\nNem tudja a gyártót módosítani");
                    }
                    return;
                }
            }
        }
    }
}
