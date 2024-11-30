using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql.models;

namespace cibusAddFoodsToDatabase
{
    public partial class osszetevokForm : Form
    {
        private cMainForm parent;        
        cTermek ctermek;
        public osszetevokForm(cMainForm parent_a, ref cTermek ctermek_a)
        {
            this.parent = parent_a;
            ctermek = ctermek_a;            
            InitializeComponent();
            CenterToScreen();
        }

        private void exitbtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void osszetevokForm_Load(object sender, EventArgs e)
        {          
            if (ctermek.cosszetevok != null)
            {
                if (!ctermek.Neve!.Equals(ctermek.cosszetevok!.osszNev))
                {
                    MessageBox.Show($"termek neve {ctermek.Neve!} !=,Összetevő nevével: {ctermek.cosszetevok!.osszNev}.", "Cella HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
                osszetevoNevtextBx.Text = ctermek.Neve;
            }
            if ((ctermek.cosszetevok == null) && (ctermek.cvitaminasvany == null))
            //|| ctermek.cosszetevok!.osszNev!.Contains("nincs"))
            {
                if (ctermek.cosszetevok!.osszNev!.Contains("nincs"))
                {
                    savebtn.Enabled = true;
                    modificationbtn.Enabled = false;
                    osszetevoNevtextBx.Text = ctermek.Neve;

                    // osszetevok part
                    Tapertek_textBx.Text = "";
                    Energia_kJ_textBx.Text = "";
                    Energia_kcal_textBx.Text = "";
                    Zsir_g_textBx.Text = "";
                    Telitett_zsirsav_g_textBx.Text = "";
                    Egyszeresen_telitetlen_zsirsav_g_textBx.Text = "";
                    Tobbszorosen_telitetlen_zsirsav_g_textBx.Text = "";
                    Szenhidrat_g_textBx.Text = "";
                    Cukrok_g_textBx.Text = "";
                    Poliolok_g_textBx.Text = "";
                    Kemenyíto_g_textBx.Text = "";
                    Rost_g_textBx.Text = "";
                    Feherje_g_textBx.Text = "";
                    So_g_textBx.Text = "";
                    osszetevokMennyiEgyseg13textBx.Text = "";
                    osszetevokMennyiEgyseg14textBx.Text = "";
                    osszetevokMennyiEgyseg15textBx.Text = "";

                    // vitaminok part
                    A_vitamintextBx.Text = "";
                    D_vitamintextBx.Text = "";

                    // allergia part
                }
            }
            else
            {
                if ((ctermek.cosszetevok != null) && (ctermek.cvitaminasvany != null))
                {
                    Tapertek_textBx.Text = ctermek.cosszetevok.Osszetevokbazis;
                    Energia_kJ_textBx.Text = ctermek.cosszetevok.Energia_kJ;
                    Energia_kcal_textBx.Text = ctermek.cosszetevok.Energia_kcal;
                    Zsir_g_textBx.Text = ctermek.cosszetevok.Zsir_g;
                    Telitett_zsirsav_g_textBx.Text = ctermek.cosszetevok.Telitett_zsirsav_g;
                    Egyszeresen_telitetlen_zsirsav_g_textBx.Text = ctermek.cosszetevok.Egyszeresen_telitetlen_zsirsav_g;
                    Tobbszorosen_telitetlen_zsirsav_g_textBx.Text = ctermek.cosszetevok.Tobbszorosen_telitetlen_zsirsav_g;
                    Szenhidrat_g_textBx.Text = ctermek.cosszetevok.Szenhidrat_g;
                    Cukrok_g_textBx.Text = ctermek.cosszetevok.Cukrok_g;
                    Poliolok_g_textBx.Text = ctermek.cosszetevok.Poliolok_g;
                    Kemenyíto_g_textBx.Text = ctermek.cosszetevok.Kemenyíto_g;
                    Rost_g_textBx.Text = ctermek.cosszetevok.Rost_g;
                    Feherje_g_textBx.Text = ctermek.cosszetevok.Feherje_g;
                    So_g_textBx.Text = ctermek.cosszetevok.So_g;                        
                    osszetevokMennyiEgyseg14textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg14;
                    osszetevokMennyiEgyseg15textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg15;
                    // vitaminok part
                    A_vitamintextBx.Text = ctermek.cvitaminasvany!.A_vitamin_μg.ToString();
                    D_vitamintextBx.Text = ctermek.cvitaminasvany!.A_vitamin_μg.ToString();

                    // allergia part

                }

                savebtn.Enabled = false;
                modificationbtn.Enabled = true;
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

        private void modificationbtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Akarod módosítani az összetevőket az adatbázisba?", "Módosítás?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.No)
            {
                return;
            }
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var _osszetevok = context.cosszetevok.FirstOrDefault(item => item.Id == ctermek.cosszetevok.Id);
                    // Validate entity is not null
                    if (_osszetevok != null)
                    {
                        _osszetevok.osszNev = osszetevoNevtextBx.Text;
                        string _osszetevokbazis = Tapertek_textBx.Text;
                        if (!parent.controlStringLength(ref _osszetevokbazis, Tapertek1lbl.Text, 256))
                        {
                            return;
                        }
                        _osszetevok.Osszetevokbazis = _osszetevokbazis;

                        string _energia1 = Energia_kJ_textBx.Text;
                        if (!parent.controlStringLength(ref _energia1, Energia_kJlbl.Text, 256, true))
                        {
                            return;
                        }
                        Energia_kJ_textBx.Text = _energia1;

                        _osszetevok.Energia_kJ = Energia_kJ_textBx.Text;

                        string _energia2 = Energia_kcal_textBx.Text;
                        if (!parent.controlStringLength(ref _energia2, Energia_kcallbl.Text, 256, true))
                        {
                            return;
                        }
                        _osszetevok.Energia_kcal = _energia2;

                        string _zsir = Zsir_g_textBx.Text;
                        if (!parent.controlStringLength(ref _zsir, Zsir_glbl.Text, 256, true))
                        {
                            return;
                        }
                        _osszetevok.Zsir_g = _zsir;

                        string _telitett_zsirsav_g = Telitett_zsirsav_g_textBx.Text;
                        if (!parent.controlStringLength(ref _telitett_zsirsav_g, Telitett_zsirsavlbl.Text, 256, true))
                        {
                            return;
                        }
                        _osszetevok.Telitett_zsirsav_g = _telitett_zsirsav_g;

                        string _egyszeresen_telitetlen_zsirsav = Egyszeresen_telitetlen_zsirsav_g_textBx.Text;
                        if (!parent.controlStringLength(ref _egyszeresen_telitetlen_zsirsav, Egyszeresen_telitetlen_zsirsavlbl.Text, 256, true))
                        {
                            return;
                        }
                        _osszetevok.Egyszeresen_telitetlen_zsirsav_g = _egyszeresen_telitetlen_zsirsav;

                        string _tobbszorosen_telitetlen_zsirsav = Tobbszorosen_telitetlen_zsirsav_g_textBx.Text;
                        if (!parent.controlStringLength(ref _tobbszorosen_telitetlen_zsirsav, Tobbszorosen_telitetlen_zsirsavlbl.Text, 256, true))
                        {
                            return;
                        }
                        _osszetevok.Tobbszorosen_telitetlen_zsirsav_g = _tobbszorosen_telitetlen_zsirsav;

                        string _szenhidrat = Szenhidrat_g_textBx.Text;
                        if (!parent.controlStringLength(ref _szenhidrat, Szenhidratlbl.Text, 256, true))
                        {
                            return;
                        }
                        _osszetevok.Szenhidrat_g = _szenhidrat;

                        string _cukrok = Cukrok_g_textBx.Text;
                        if (!parent.controlStringLength(ref _cukrok, Cukroklbl.Text, 256, true))
                        {
                            return;
                        }
                        _osszetevok.Cukrok_g = _cukrok;

                        string _poliolok = Poliolok_g_textBx.Text;
                        if (!parent.controlStringLength(ref _poliolok, Polioloklbl.Text, 256, true))
                        {
                            return;
                        }
                        _osszetevok.Poliolok_g = _poliolok;

                        string _kemenyíto = Kemenyíto_g_textBx.Text;
                        if (!parent.controlStringLength(ref _kemenyíto, Kemenyítolbl.Text, 256, true))
                        {
                            return;
                        }                      
                        _osszetevok.Kemenyíto_g = _kemenyíto;

                        string _rost = Rost_g_textBx.Text;
                        if (!parent.controlStringLength(ref _rost, Rostlbl.Text, 256, true))
                        {
                            return;
                        }
                        _osszetevok.Rost_g = _rost;

                        string _feherje = Feherje_g_textBx.Text;
                        if (!parent.controlStringLength(ref _feherje, Feherjelbl.Text, 256, true))
                        {
                            return;
                        }
                        _osszetevok.Feherje_g = _feherje;

                        string _so = So_g_textBx.Text;
                        if (!parent.controlStringLength(ref _so, Sobl.Text, 256, true))
                        {
                            return;
                        }
                        _osszetevok.So_g = _so;

                       // _osszetevok.Mennyiseg_egyseg13 = osszetevokMennyiEgyseg13textBx.Text;
                        _osszetevok.Mennyiseg_egyseg14 = osszetevokMennyiEgyseg14textBx.Text;
                        _osszetevok.Mennyiseg_egyseg15 = osszetevokMennyiEgyseg15textBx.Text;
                        // https://www.learnentityframeworkcore.com/dbcontext/modifying-data                    
                        // Save changes in database
                      
                        if (!saveVitaminok(context, true))
                        {
                            throw new Exception("Vitaminok módosítás HIBA.");
                        }
                        context.SaveChanges();

                        parent.LoadTables();
                        MessageBox.Show("Mentve.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        Close();
                    }
                    else
                    {
                        MessageBox.Show( "\nAdatbázis HIBA\nNem tudja a összetevőket módosítani 1.");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a összetevőket módosítani 2.");
                return;
            }
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Akarod menteni az új az összetevőket az adatbázisba?", "Módosítás?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.No)
            {
                return;
            }
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    // Validate entity is not null
              
                    var _osszetevok = new cOsszetevok();

                    _osszetevok.osszNev = osszetevoNevtextBx.Text;

                   // _osszetevok.Osszetevokbazis = Tapertek_textBx.Text;
                    string _osszetevokbazis = Tapertek_textBx.Text;
                    if (!parent.controlStringLength(ref _osszetevokbazis, Tapertek1lbl.Text, 256))
                    {
                        return;
                    }
                    _osszetevok.Osszetevokbazis = _osszetevokbazis;

                    //_osszetevok.Energia_kJ = Energia_kJ_textBx.Text;
                    string _energia1 = Energia_kJ_textBx.Text;
                    if (!parent.controlStringLength(ref _energia1, Energia_kJlbl.Text, 256, true))
                    {
                        return;
                    }
                    Energia_kJ_textBx.Text = _energia1;

                  //  _osszetevok.Energia_kcal = Energia_kcal_textBx.Text;
                    string _energia2 = Energia_kcal_textBx.Text;
                    if (!parent.controlStringLength(ref _energia2, Energia_kcallbl.Text, 256, true))
                    {
                        return;
                    }
                    _osszetevok.Energia_kcal = _energia2;

                    //_osszetevok.Zsir_g = Zsir_g_textBx.Text;
                    string _zsir = Zsir_g_textBx.Text;
                    if (!parent.controlStringLength(ref _zsir, Zsir_glbl.Text, 256, true))
                    {
                        return;
                    }
                    _osszetevok.Zsir_g = _zsir;

                    //  _osszetevok.Telitett_zsirsav_g = Telitett_zsirsav_g_textBx.Text;
                    string _telitett_zsirsav_g = Telitett_zsirsav_g_textBx.Text;
                    if (!parent.controlStringLength(ref _telitett_zsirsav_g, Telitett_zsirsavlbl.Text, 256, true))
                    {
                        return;
                    }
                    _osszetevok.Telitett_zsirsav_g = _telitett_zsirsav_g;

                    // _osszetevok.Egyszeresen_telitetlen_zsirsav_g = Egyszeresen_telitetlen_zsirsav_g_textBx.Text;
                    string _egyszeresen_telitetlen_zsirsav = Egyszeresen_telitetlen_zsirsav_g_textBx.Text;
                    if (!parent.controlStringLength(ref _egyszeresen_telitetlen_zsirsav, Egyszeresen_telitetlen_zsirsavlbl.Text, 256, true))
                    {
                        return;
                    }
                    _osszetevok.Egyszeresen_telitetlen_zsirsav_g = _egyszeresen_telitetlen_zsirsav;

                    //  _osszetevok.Tobbszorosen_telitetlen_zsirsav_g = Tobbszorosen_telitetlen_zsirsav_g_textBx.Text;
                    string _tobbszorosen_telitetlen_zsirsav = Tobbszorosen_telitetlen_zsirsav_g_textBx.Text;
                    if (!parent.controlStringLength(ref _tobbszorosen_telitetlen_zsirsav, Tobbszorosen_telitetlen_zsirsavlbl.Text, 256, true))
                    {
                        return;
                    }
                    _osszetevok.Tobbszorosen_telitetlen_zsirsav_g = _tobbszorosen_telitetlen_zsirsav;

                    //  _osszetevok.Szenhidrat_g = Szenhidrat_g_textBx.Text;
                    string _szenhidrat = Szenhidrat_g_textBx.Text;
                    if (!parent.controlStringLength(ref _szenhidrat, Szenhidratlbl.Text, 256, true))
                    {
                        return;
                    }
                    _osszetevok.Szenhidrat_g = _szenhidrat;

                    //_osszetevok.Cukrok_g = Cukrok_g_textBx.Text;
                    string _cukrok = Cukrok_g_textBx.Text;
                    if (!parent.controlStringLength(ref _cukrok, Cukroklbl.Text, 256, true))
                    {
                        return;
                    }
                    _osszetevok.Cukrok_g = _cukrok;

                    //_osszetevok.Poliolok_g = Poliolok_g_textBx.Text;
                    string _poliolok = Poliolok_g_textBx.Text;
                    if (!parent.controlStringLength(ref _poliolok, Polioloklbl.Text, 256, true))
                    {
                        return;
                    }
                    _osszetevok.Poliolok_g = _poliolok;

                    //_osszetevok.Kemenyíto_g = Kemenyíto_g_textBx.Text;
                    string _kemenyíto = Kemenyíto_g_textBx.Text;
                    if (!parent.controlStringLength(ref _kemenyíto, Kemenyítolbl.Text, 256, true))
                    {
                        return;
                    }
                    _osszetevok.Kemenyíto_g = _kemenyíto;

                    //    _osszetevok.Rost_g = Rost_g_textBx.Text;
                    string _rost = Rost_g_textBx.Text;
                    if (!parent.controlStringLength(ref _rost, Rostlbl.Text, 256, true))
                    {
                        return;
                    }
                    _osszetevok.Rost_g = _rost;

                    //_osszetevok.Feherje_g = Feherje_g_textBx.Text;
                    string _feherje = Feherje_g_textBx.Text;
                    if (!parent.controlStringLength(ref _feherje, Feherjelbl.Text, 256, true))
                    {
                        return;
                    }
                    _osszetevok.Feherje_g = _feherje;

                    //  _osszetevok.So_g = So_g_textBx.Text;
                    string _so = So_g_textBx.Text;
                    if (!parent.controlStringLength(ref _so, Sobl.Text, 256, true))
                    {
                        return;
                    }
                    _osszetevok.So_g = _so;

                    _osszetevok.ctermekid = ctermek.Id;
                    // https://www.learnentityframeworkcore.com/dbcontext/modifying-data                    
                    // Save changes in database
                    ctermek.cosszetevok = _osszetevok;
                    context.cosszetevok.Add(_osszetevok);
                    if (!saveVitaminok(context))
                    {
                        throw new Exception("Vitaminok módosítás HIBA.");
                    }
                    context.SaveChanges();                   
                    MessageBox.Show("Mentve.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    parent.LoadTables();
                    Close();
                    
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a összetevőket menteni.");               
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nAdatbázis HIBA\nNem tudja a összetevőket menteni.");
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "\nAdatbázis HIBA\nNem tudja a összetevőket menteni.");
                }
                Close();
                return;
            }
        }

        private bool saveVitaminok(CibusContext? context_a, bool modifier_a = false)
        {
            try
            {
                cVitaminasvany  _vitaminok = null;
                if (modifier_a)
                { // modositas
                    //using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                   // { 
                        _vitaminok = context_a!.cvitaminasvany.FirstOrDefault(item => item.Id == ctermek.cvitaminasvany!.Id)!;
                   // }
                }
                else
                { // mentes
                    _vitaminok = new cVitaminasvany();
                }
                if (_vitaminok != null)
                {
                    string _A_vitamin = A_vitamintextBx.Text;
                    if (!parent.controlStringLength(ref _A_vitamin, A_vitaminlbl.Text, 16, true))
                    {
                        return false;
                    }
                    A_vitamintextBx.Text = _A_vitamin;
                    string _D_vitamin = D_vitamintextBx.Text;
                    if (!parent.controlStringLength(ref _D_vitamin, D_vitaminlbl.Text, 16, true))
                    {
                        return false;
                    }
                    D_vitamintextBx.Text = _D_vitamin;
                }

               // using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                //{
                    if (modifier_a)
                    { // modositas
                      //  context.SaveChanges();
                    }
                    else
                    { // mentes
                        _vitaminok!.ctermekid = ctermek.Id;                        
                        ctermek.cvitaminasvany = _vitaminok!;
                        context_a!.cvitaminasvany.Add(_vitaminok);
                      //  context.SaveChanges();
                    }
               //     context.SaveChanges();
              //  }
                return true;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nHIBA\nVitaminok konverziós hiba.");
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "\nHIBA\nVitaminok konverziós hiba.");
                }
                return false;
            }
        }
    }
}
