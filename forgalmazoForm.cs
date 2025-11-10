using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;

namespace cibusAddFoodsToDatabase
{
    public partial class forgalmazoForm : Form
    {
        private cMainForm parent;
        private bool addormofified = true;
        private cForgalmazo forgalmazo;
        public forgalmazoForm(cMainForm parent_a, ref cForgalmazo forgalmazo_a)
        {
            parent = parent_a;
            forgalmazo = forgalmazo_a;
            if (forgalmazo != null)
            {
                addormofified = (forgalmazo.fornev == null) ? true : false;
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
        private void forgalmazoForm_Load(object sender, EventArgs e)
        {
            WaitCursorClass _wcc = new WaitCursorClass();
            Enabled = false;
            try
            {
                if (addormofified)
                {  // save
                    modificationbtn.Enabled = false;
                    if (parent.user.ulevel > 0)
                    {
                        savebtn.Enabled = true;
                    }
                    else
                    {
                        savebtn.Enabled = false;
                    }
                    //savebtn.Enabled = true;
                    return;
                }
                else
                { // modosit
                    if (parent.user.ulevel > 0)
                    { modificationbtn.Enabled = true; }
                    else
                    { modificationbtn.Enabled = false; }
                   // modificationbtn.Enabled = true;
                    savebtn.Enabled = false;
                    forgalmazoNevtextBx.ReadOnly = true;
                    forgalmazoNevtextBx.Text = forgalmazo.fornev;
                    forgalmazoshortNametextBx.Text = forgalmazo.forshortname;
                    forgalmazoCimtextBx.Text = forgalmazo.forcim;
                    forgalmazoURLtextBx.Text = forgalmazo.forURL;
                    forgalmazoAdoszamtextBx.Text = forgalmazo.foradoszam;
                    forgalmazoNevcheckbtn.Visible = false;
                    forgalmazoNevchecklbl.Visible = false;
                    return;
                }
            }
            finally
            {
                Enabled = true;
                _wcc.Dispose();
            }
          //  Enabled = true;
        }

        private void forgalmazoNevcheckbtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(forgalmazoNevtextBx.Text))
            {
                cForgalmazoServices forgalmazoServices = new cForgalmazoServices();
                if (forgalmazoServices.ForgalmazosingleOrDefaultRecordExists(forgalmazoNevtextBx.Text))
                {
                    MessageBox.Show("Van már hasonló nevű forgalmazo, írj másikat!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    forgalmazoNevchecklbl.ForeColor = Color.Red;
                    forgalmazoNevchecklbl.Text = "Van már hasonló";
                }
                else
                {
                    forgalmazoNevchecklbl.ForeColor = SystemColors.ControlText;
                    forgalmazoNevchecklbl.Text = "----";
                }
            }
            else
            {
                DialogResult _result = MessageBox.Show("Üres a Megnevezés!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                forgalmazoNevchecklbl.ForeColor = Color.Red;
                forgalmazoNevchecklbl.Text = "Üres";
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

        /* private void imageLoadbtn_Click(object sender, EventArgs e)
         {
             DialogResult _result = MessageBox.Show("Fejlesztés alatt!", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
         }*/

        private void exitbtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Akarod az új forgalmazót az adatbázisba menteni?", "Mentés?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                //using (new WaitCursorClass())
                Enabled = false;
                //https://stackoverflow.com/questions/3247617/what-happens-if-i-return-before-the-end-of-using-statement-will-the-dispose-be
                WaitCursorClass _wcc = new WaitCursorClass();
                try
                {
                    if (!string.IsNullOrWhiteSpace(forgalmazoNevtextBx.Text))
                    {
                        cForgalmazoServices forgalmazoServices = new cForgalmazoServices();
                        //forgalmazoServices.GetForgalmazoAllList();
                        if (forgalmazoServices.ForgalmazosingleOrDefaultRecordExists(forgalmazoNevtextBx.Text))
                        {
                            MessageBox.Show("Van már hasonló nevű forgalmazó, írj másikat!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            //  forgalmazoNevchecklbl.ForeColor = Color.Red;
                            //  forgalmazoNevchecklbl.Text = "Van már hasonló";
                            return;
                            
                        }
                        else
                        { // nincs, jo

                        }
                    }
                    else
                    {
                        _result = MessageBox.Show("Üres a Megnevezés!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        //   forgalmazoNevchecklbl.ForeColor = Color.Red;
                        //   forgalmazoNevchecklbl.Text = "Üres";
                        return;
                    }
                    // mentes idejon
                    string _nev = forgalmazoNevtextBx.Text;
                    if (!parent.controlStringLength(ref _nev, forgalmazoNevlbl.Text, 128))
                    {
                        return;
                    }
                    //string _nev = forgalmazoNevtextBx.Text;
                    string _shortname = forgalmazoshortNametextBx.Text;
                    if (!parent.controlStringLength(ref _shortname, forgalmazoShortnamelbl.Text, 128))
                    {
                        return;
                    }
                    string _cim = forgalmazoCimtextBx.Text;
                    if (!parent.controlStringLength(ref _cim, forgalmazoCimlbl.Text, 128))
                    {
                        return;
                    }
                    string _URL = forgalmazoURLtextBx.Text;
                    if (!parent.controlStringLength(ref _URL, forgalmazoURLlbl.Text, 512))
                    {
                        return;
                    }
                    string _adoszam = forgalmazoAdoszamtextBx.Text;
                    if (!parent.controlStringLength(ref _adoszam, forgalmazoAdoszamlbl.Text, 32))
                    {
                        return;
                    }

                    try
                    {
                        using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                        {
                            var _forgalmazo = new cForgalmazo
                            {
                                // idforgalmazo = 6,
                                fornev = _nev,
                                forshortname = _shortname,
                                forcim = _cim,
                                forURL = _URL,
                                foradoszam = _adoszam,
                               // cusers_uid = 4,
                                cusers_uid = parent.user.uid,
                                //cuser = context.cusers.FirstOrDefault(x => x.uid == 4),
                            };
                            context.cforgalmazo.Add(_forgalmazo);
                            context.SaveChanges();
                        }
                        //parent.LoadTermekList();
                        parent.LoadTables();
                        _result = MessageBox.Show("Mentve", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                       // Close();
                    }
                    catch (Exception ex)
                    {
                        // MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a cforgalmazot hozzádni.");
                        if (ex.InnerException != null)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nAdatbázis HIBA\nNem tudja a forgalmazót menteni");
                        }
                        else
                        {
                            MessageBox.Show(ex.Message + "\n" + "\nAdatbázis HIBA\nNem tudja a forgalmazót menteni");
                        }
                    }
                   
                }
                finally
                {
                    Enabled = true;
                    _wcc.Dispose();
                }
                Close();

                //MessageBox.Show("Mentve.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                //}
                // WaitCursorClass()
            }
            else
            {
            }
        }

        private void modificationbtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Akarod a forgalmazót módosítani, és az adatbázisba menteni?", "Módosítás?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                try
                {
                    // string _nev = gyartoNevtextBx.Text;
                    string _shortname = forgalmazoshortNametextBx.Text;
                    if (!parent.controlStringLength(ref _shortname, forgalmazoShortnamelbl.Text, 128))
                    {
                        return;
                    }

                    string _cim = forgalmazoCimtextBx.Text;
                    if (!parent.controlStringLength(ref _cim, forgalmazoCimlbl.Text, 128))
                    {
                        return;
                    }

                    string _URL = forgalmazoURLtextBx.Text;
                    if (!parent.controlStringLength(ref _URL, forgalmazoURLlbl.Text, 128))
                    {
                        return;
                    }

                    string _adoszam = forgalmazoAdoszamtextBx.Text;
                    if (!parent.controlStringLength(ref _adoszam, forgalmazoAdoszamlbl.Text, 32))
                    {
                        return;
                    }
                    
                   
                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {
                        forgalmazo.forshortname = _shortname;
                        forgalmazo.forcim = _cim;
                        forgalmazo.forURL = _URL;
                        forgalmazo.foradoszam = _adoszam;                        
                        context.Update(forgalmazo);
                        context.SaveChanges();
                    }                  
                    //parent.LoadTermekList();
                    parent.LoadTables();
                    _result = MessageBox.Show("Frissítve (update).", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    Close();
                }
                catch (Exception ex)
                {
                    if (ex.InnerException != null)
                    {
                        MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nAdatbázis HIBA\nNem tudja a forgalmazót módosítani");
                    }
                    else
                    {
                        MessageBox.Show(ex.Message + "\n" + "\nAdatbázis HIBA\nNem tudja a forgalmazót módosítani");
                    }
                    return;
                }
            }
        }
    }
}
