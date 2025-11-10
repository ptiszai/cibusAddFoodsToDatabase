using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using EntityFramework.Exceptions.Common;
using ImageMagick;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using System.Collections.Immutable;


namespace cibusAddFoodsToDatabase
{
    public partial class termekForm : Form
    {
        private cMainForm parent;
        private cTermek termek;
        private bool addormofified = true;
        public termekForm(cMainForm parent_a, ref cTermek termek_a)
        {
            parent = parent_a;
            termek = termek_a;
            if (termek != null)
            {
                addormofified = (termek.Neve == null) ? true : false;
            }
            else
            {
                addormofified = true;
            }
            InitializeComponent();
            /*  toolTip.SetToolTip(termekaddBtn, "Új termék hozzáadás");
              toolTip.SetToolTip(termekdeleteBtn, "Termék törlés");
              toolTip.SetToolTip(forgalmazoaddBtn, "Új forgalmazó hozzáadás");
              toolTip.SetToolTip(termekdeleteBtn, "Forgalmazó törlés");
              toolTip.SetToolTip(gyartoaddBtn, "Új gyártó hozzáadás");
              toolTip.SetToolTip(gyartominuszBtn, "Gyártó törlés");*/
            if ((parent.user.ulevel > 0) && (termek!.cusers_uid == parent.user.uid))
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

        private void termekForm_Load(object sender, EventArgs e)
        {
            WaitCursorClass _wcc = new WaitCursorClass();
            Enabled = false;
            try
            {
                BindingSource gyartobindingSourceCB = new BindingSource();
                cGyartoServices gyartoServices = new cGyartoServices();
                //List<cGyarto> gyartoList = gyartoServices.GetGyartoAllList();
                List<cGyarto> gyartoList = gyartoServices.GetGyartoOrderList();
                gyartobindingSourceCB.DataSource = gyartoList;
                gyartoNevcbb.DataSource = gyartobindingSourceCB.DataSource;
                gyartoNevcbb.DisplayMember = "nev";
                gyartoNevcbb.ValueMember = "gyarnev";

                BindingSource forgalmazobindingSourceCB = new BindingSource();
                cForgalmazoServices forgalmazoServices = new cForgalmazoServices();
                //List<cForgalmazo> forgalmazoList = forgalmazoServices.GetForgalmazoAllList();
                List<cForgalmazo> forgalmazoList = forgalmazoServices.GetForgalmazoOrderList();
                forgalmazobindingSourceCB.DataSource = forgalmazoList;
                forgalmazoNevcbb.DataSource = forgalmazobindingSourceCB.DataSource;
                forgalmazoNevcbb.DisplayMember = "nev";
                forgalmazoNevcbb.ValueMember = "fornev";

                BindingSource kategoriabindingSourceCB = new BindingSource();
                cKategoriaServices kategoriaServices = new cKategoriaServices();
               // List<cKategoria> kategoriaList = kategoriaServices.GetKategoriaAllList();
                List<cKategoria> kategoriaList = kategoriaServices.GetKategoriaOrderList();
                kategoriabindingSourceCB.DataSource = kategoriaList;
                kategoriaNevcbb.DataSource = kategoriabindingSourceCB.DataSource;
                kategoriaNevcbb.DisplayMember = "neve";
                kategoriaNevcbb.ValueMember = "katneve";
                BindingSource egysegbindingSourceCB = new BindingSource();
                cEgysegServices egysegServices = new cEgysegServices();
                //List<cEgyseg> egysegList = egysegServices.GetEgysegAllList();
                List<cEgyseg> egysegList = egysegServices.GetEgysegOrderList();
                egysegbindingSourceCB.DataSource = egysegList;
                egysegNevcbb.DataSource = egysegbindingSourceCB.DataSource;
                egysegNevcbb.DisplayMember = "neve";
                egysegNevcbb.ValueMember = "egyneve";
                //    string _forgalmazoNev = forgalmazoNevcbb.Text;
                //  string _kategoriaNev = kategoriaNevcbb.Text;
                //  string _egysegNev = egysegNevcbb.Text;
                if (addormofified)
                {   // save
                    modificationbtn.Enabled = false;
                    //if (parent.user.ulevel>0)
                    if (parent.user.ulevel > 0)
                    {
                        savebtn.Enabled = true;
                    }
                    else 
                    { 
                        savebtn.Enabled = false; 
                    }
                    egysegNevcbb.Text = "nincs";
                }
                else
                { // modosit
                    if ((parent.user.ulevel > 0) && (termek.cusers_uid == parent.user.uid))
                    { modificationbtn.Enabled = true; }
                    else 
                    { modificationbtn.Enabled = false; }
                    //modificationbtn.Enabled = true;
                    savebtn.Enabled = false;
                    termekNevtextBx.Text = termek.Neve;
                    termekShortnametextBx.Text = termek.NeveShort;
                    //  termekJogszabalyiLtextBx.Text = termek.JogszabalyiNev;
                    volumentxtBx.Text = termek.Mennyiseg;
                    termekforraslinktextBx.Text = termek.Forraslink;
                    try
                    {
                        cGyartoServices _gyartoServices = new cGyartoServices();
                        cGyarto _gyarto = _gyartoServices.GetGyartoSingle(termek.cgyartoid);
                        if (_gyarto != null)
                        {
                            gyartoNevcbb.Text = _gyarto.gyarnev;
                        }
                        else
                        {
                            throw new Exception();
                        }
                        cForgalmazoServices _forgalmazoServices = new cForgalmazoServices();
                        cForgalmazo _forgalmazo = _forgalmazoServices.GetForgalmazoSingle(termek.cforgalmazoid);
                        if (_forgalmazo != null)
                        {
                            forgalmazoNevcbb.Text = _forgalmazo.fornev;
                        }
                        else
                        {
                            throw new Exception();
                        }

                        cKategoria? _kategoria;
                        _kategoria = new cKategoria();
                        cKategoriaServices _kategoriaServices = new cKategoriaServices();
                        _kategoria = _kategoriaServices.GetKategoriaSingle(termek.ckategoriaid);
                        if (_kategoria == null)
                        {
                            throw new Exception();
                        }
                        kategoriaNevcbb.Text = _kategoria.katneve;
                        cEgyseg? _egyseg;
                        _egyseg = new cEgyseg();
                        cEgysegServices _egysegServices = new cEgysegServices();
                        _egyseg = _egysegServices.GetEgysegSingle(termek.cegysegekid);
                        if (_egyseg == null)
                        {
                            throw new Exception();
                        }
                        egysegNevcbb.Text = _egyseg.egyneve;
                        return;
                    }
                    catch (Exception ex)
                    {
                        // MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a cforgalmazot hozzádni.");
                        if (ex.InnerException != null)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nAdatbázis HIBA\nTermék beolvasás hiba");
                        }
                        else
                        {
                            MessageBox.Show(ex.Message + "\n" + "\nAdatbázis HIBA\nTermék beolvasás hiba");
                        }
                        return;
                    }
                }
            }
            finally
            {
                Enabled = true;
                _wcc.Dispose();
            }
        }

        private void termekNevcheckbtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(termekNevtextBx.Text))
            {
                cTermekServices termekServices = new cTermekServices();
                if (termekServices.TermeksingleOrDefaultRecordExists(termekNevtextBx.Text))
                {
                    MessageBox.Show("Van már hasonló nevű termék, írj másikat!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    termekNevchecklbl.ForeColor = Color.Red;
                    termekNevchecklbl.Text = "Van már hasonló";
                }
                else
                {
                    termekNevchecklbl.ForeColor = SystemColors.ControlText;
                    termekNevchecklbl.Text = "----";
                }
            }
            else
            {
                DialogResult _result = MessageBox.Show("Üres a Megnevezés!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                termekNevchecklbl.ForeColor = Color.Red;
                termekNevchecklbl.Text = "Üres";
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

        private void exitbtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            // Handle duplicate key violations in EntityFramework Core
            //https://stackoverflow.com/questions/44229695/handle-duplicate-key-violations-in-entityframework-core
            DialogResult _result = MessageBox.Show("Akarod az új teméket az adatbázsba menteni?", "Mentés?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                WaitCursorClass _wcc = new WaitCursorClass();
                Enabled = false;
                try
                {
                    if (!string.IsNullOrWhiteSpace(termekNevtextBx.Text))
                    {
                        cTermekServices termekServices = new cTermekServices();
                        if (termekServices.TermeksingleOrDefaultRecordExists(termekNevtextBx.Text))
                        {
                            MessageBox.Show("Van már hasonló nevű termék, írj másikat!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return;
                        }
                        else
                        {
                        }
                    }
                    else
                    {
                        _result = MessageBox.Show("Üres a Megnevezés!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                        return;
                    }
                // mentes idejon
               /* string _termeknev = termekNevtextBx.Text;
                if (!parent.controlStringLength(ref _termeknev, termekNevlbl.Text, 128))
                {
                    return;
                }*/
                    string _nev = termekNevtextBx.Text;
                    if (!parent.controlStringLength(ref _nev, termekNevlbl.Text, 128))
                    {
                        return;
                    }
                    string _volumen = volumentxtBx.Text;               
                    if (!parent.controlStringLength(ref _volumen, volumenlbl.Text, 64))
                    {
                        return;
                    }
                    string _forraslink = termekforraslinktextBx.Text;
                    if (!parent.controlStringLength(ref _forraslink, termekforraslinklbl.Text, 256))
                    {
                        return;
                    }
                    string _shortName = termekShortnametextBx.Text;
                    if (!parent.controlStringLength(ref _shortName, termekShortnamelbl.Text, 128))
                    {
                        return;
                    }
                    string _jogszabalyiNev = termekJogszabalyitextBx.Text;               
                    if (!parent.controlStringLength(ref _jogszabalyiNev, termekJogszabalyilbl.Text, 128))
                    {
                        return;
                    }
                    string _gyartoNev = gyartoNevcbb.Text;
                    string _forgalmazoNev = forgalmazoNevcbb.Text;
                    string _kategoriaNev = kategoriaNevcbb.Text;
                    string _egysegNev = egysegNevcbb.Text;
                    string? _osszetevokNev = "semmi";
                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {
                        var _ctermek = context!.ctermek.FirstOrDefault(x => x.Neve == _nev);
                        if (_ctermek != null)
                        {
                            _osszetevokNev = _ctermek.Neve;
                        }
                    }
                // cTermek _termek = new cTermek();
                    try
                    {
                        cGyarto _gyarto;
                        _gyarto = new cGyarto();
                        cGyartoServices _gyartoServices = new cGyartoServices();
                        if (!string.IsNullOrWhiteSpace(_gyartoNev))
                        { // gyarto                           
                            _gyarto = _gyartoServices.GetGyartoSingle(_gyartoNev);
                            if (_gyarto == null)
                            {
                                _gyarto = _gyartoServices.GetGyartoSingle("nincs");
                                if (_gyarto == null)
                                {
                                    throw new Exception();
                                }
                            }
                        }
                        cForgalmazo _forgalmazo;
                        _forgalmazo = new cForgalmazo();
                        cForgalmazoServices _forgalmazoServices = new cForgalmazoServices();
                        if (!string.IsNullOrWhiteSpace(_forgalmazoNev))
                        { // gyarto                           
                            _forgalmazo = _forgalmazoServices.GetForgalmazoSingle(_forgalmazoNev);
                            if (_forgalmazo == null)
                            {
                                _forgalmazo = _forgalmazoServices.GetForgalmazoSingle("nincs");
                                if (_forgalmazo == null)
                                {
                                    throw new Exception();
                                }
                            }
                        }
                        cKategoria? _kategoria;
                        _kategoria = new cKategoria();
                        cKategoriaServices _kategoriaServices = new cKategoriaServices();
                        if (!string.IsNullOrWhiteSpace(_kategoriaNev))
                        { // kategoria                           
                            _kategoria = _kategoriaServices.GetKategoriaSingle(_kategoriaNev);
                            if (_kategoria == null)
                            {
                                _kategoria = _kategoriaServices.GetKategoriaSingle("nincs");
                                if (_kategoria == null)
                                {
                                    throw new Exception();
                                }
                            }
                        }
                        cEgyseg _egyseg;
                        _egyseg = new cEgyseg();
                        cEgysegServices _egysegServices = new cEgysegServices();
                        if (!string.IsNullOrWhiteSpace(_egysegNev))
                        { // egyseg                           
                            _egyseg = _egysegServices.GetEgysegSingle(_egysegNev);
                            if (_egyseg == null)
                            {
                                _egyseg = _egysegServices.GetEgysegSingle("nincs");
                                if (_egyseg == null)
                                {
                                    throw new Exception();
                                }
                            }
                        }

                        /* cOsszetevok? _osszetevok;
                         _osszetevok = new cOsszetevok();
                         cOsszetevokServices _osszetevokServices = new cOsszetevokServices();
                         if (!string.IsNullOrWhiteSpace(_egysegNev))
                         { // Osszetevok                          
                             _osszetevok = _osszetevokServices.GetOsszetevokSingle(_osszetevokNev);
                             if (_osszetevok == null)
                             {
                                 _osszetevok = _osszetevokServices.GetOsszetevokSingle("nincs");
                                 if (_osszetevok == null)
                                 {
                                     throw new Exception();
                                 }
                             }
                         }*/
                        using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                        {
                            cTermek _termek = new cTermek
                            {
                                Neve = _nev,
                                Mennyiseg = _volumen,
                                NeveShort = _shortName,
                                JogszabalyiNev = _jogszabalyiNev,
                                Forraslink = _forraslink,
                                //  Image = _image,                           
                                // cuser = context.cusers.FirstOrDefault(x => x.uid == 4),                           
                                //cgyarto = _gyarto,
                                cgyartoid = _gyarto.id,
                                cforgalmazoid = _forgalmazo.id,
                                ckategoriaid = _kategoria.id,
                                cegysegekid = _egyseg.id,
                                callergiaid = 1,
                                //cosszetevokid = _osszetevokLista.Id,                           
                                cusers_uid = parent.user.uid,
                            };
                            context.ctermek.Add(_termek);
                            context.SaveChanges();
                        }
                        _result = MessageBox.Show("Mentve.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        parent.LoadTables();
                    }
                    catch (UniqueConstraintException ex)
                    {
                        Console.WriteLine($"ERROR:Termek saveing \n: {ex.InnerException.Message}");
                        //Console.WriteLine($"Unique constraint {ex.ConstraintName} violated. Duplicate value for {ex.ConstraintProperties[0]}");
                        MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a cTermekek listázni.");

                    }                   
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
            DialogResult _result = MessageBox.Show("Akarod a terméket módosítani, és az adatbázisba menteni?", "Módosítás?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                try
                {
                    string _volumen = volumentxtBx.Text;
                    string _forraskink = termekforraslinktextBx.Text;
                    string _shortName = termekShortnametextBx.Text;
                    string _jogszabalyiNev = termekJogszabalyitextBx.Text;
                    string _gyartoNev = gyartoNevcbb.Text;
                    string _forgalmazoNev = forgalmazoNevcbb.Text;
                    string _kategoriaNev = kategoriaNevcbb.Text;
                    string _egysegNev = egysegNevcbb.Text;
                    cGyarto _gyarto;
                    _gyarto = new cGyarto();
                    cGyartoServices _gyartoServices = new cGyartoServices();
                    if (!string.IsNullOrWhiteSpace(_gyartoNev))
                    { // gyarto                           
                        _gyarto = _gyartoServices.GetGyartoSingle(_gyartoNev);
                        if (_gyarto == null)
                        {
                            _gyarto = _gyartoServices.GetGyartoSingle("nincs");
                            if (_gyarto == null)
                            {
                                throw new Exception();
                            }
                        }
                    }
                    cForgalmazo _forgalmazo;
                    _forgalmazo = new cForgalmazo();
                    cForgalmazoServices _forgalmazoServices = new cForgalmazoServices();
                    if (!string.IsNullOrWhiteSpace(_forgalmazoNev))
                    { // gyarto                           
                        _forgalmazo = _forgalmazoServices.GetForgalmazoSingle(_forgalmazoNev);
                        if (_forgalmazo == null)
                        {
                            _forgalmazo = _forgalmazoServices.GetForgalmazoSingle("nincs");
                            if (_forgalmazo == null)
                            {
                                throw new Exception();
                            }
                        }
                    }
                    cKategoria? _kategoria;
                    _kategoria = new cKategoria();
                    cKategoriaServices _kategoriaServices = new cKategoriaServices();
                    if (!string.IsNullOrWhiteSpace(_kategoriaNev))
                    { // kategoria                           
                        _kategoria = _kategoriaServices.GetKategoriaSingle(_kategoriaNev);
                        if (_kategoria == null)
                        {
                            _kategoria = _kategoriaServices.GetKategoriaSingle("nincs");
                            if (_kategoria == null)
                            {
                                throw new Exception();
                            }
                        }
                    }
                    cEgyseg _egyseg;
                    _egyseg = new cEgyseg();
                    cEgysegServices _egysegServices = new cEgysegServices();
                    if (!string.IsNullOrWhiteSpace(_egysegNev))
                    { // egyseg                           
                        _egyseg = _egysegServices.GetEgysegSingle(_egysegNev);
                        if (_egyseg == null)
                        {
                            _egyseg = _egysegServices.GetEgysegSingle("nincs");
                            if (_egyseg == null)
                            {
                                throw new Exception();
                            }
                        }
                    }
                    /*    string? _osszetevokNev = "semmi";
                        cOsszetevok? _osszetevok;
                        _osszetevok = new cOsszetevok();
                        cOsszetevokServices _osszetevokServices = new cOsszetevokServices();
                        if (!string.IsNullOrWhiteSpace(_egysegNev))
                        { // Osszetevok                          
                            _osszetevok = _osszetevokServices.GetOsszetevokSingle(_osszetevokNev);
                            if (_osszetevok == null)
                            {
                                _osszetevok = _osszetevokServices.GetOsszetevokSingle("nincs");
                                if (_osszetevok == null)
                                {
                                    throw new Exception();
                                }
                            }
                        }*/
                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {
                        termek.Mennyiseg = _volumen;
                        termek.NeveShort = _shortName;
                        termek.JogszabalyiNev = _jogszabalyiNev;
                        termek.Forraslink = _forraskink;
                        termek.cgyartoid = _gyarto.id;
                        termek.cforgalmazoid = _forgalmazo.id;
                        termek.ckategoriaid = _kategoria.id;
                        termek.cegysegekid = _egyseg.id;
                        //UPDATE `cibushungaricus_db2`.`ctermek` SET `cegysegekid` = '5', `ckategoriaid` = '7' WHERE (`id` = '2');
                        /*using (var context = new BloggingContext())
                        {
                            var rowsModified = context.Database.ExecuteSql($"UPDATE [Blogs] SET [Url] = NULL");
                        }*/
                        context.Entry(termek).State = EntityState.Modified;
                        //context.Update(termek);
                        //  context.ctermek.ExecuteUpdate(s => s.SetProperty(e => e.ckategoriaid, 6));
                        context.SaveChanges();
                    }
                    parent.LoadTables();
                    _result = MessageBox.Show("Frissítve (update).", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    Close();
                }
                catch (Exception ex)
                {
                    if (ex.InnerException != null)
                    {
                        MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nAdatbázis HIBA\nNem tudja a terméket módosítani");
                    }
                    else
                    {
                        MessageBox.Show(ex.Message + "\n" + "\nAdatbázis HIBA\nNem tudja a terméket módosítani");
                    }
                    return;
                }
            }
        }

        private void kategoriaNevcbb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
