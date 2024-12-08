using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using System.Globalization;
using Google.Protobuf.WellKnownTypes;
using Microsoft.EntityFrameworkCore;

namespace cibusAddFoodsToDatabase
{
    public partial class osszetevokForm : Form
    {
        private cMainForm parent;
        private cTermek ctermek;
        private cVitaminasvany vitamin = null!;
        private cAllergia allergia = null!;
        private string? allergiaInformacio;
        private List<cAllergia> allergiaList;
        private BindingSource allergiabindingSourceCB = new BindingSource();
        private cAllergiaServices allergiaServices;
        private NumberStyles style = NumberStyles.Number | NumberStyles.AllowCurrencySymbol;
        private CultureInfo culture = CultureInfo.CreateSpecificCulture("hu-HU");
        public osszetevokForm(cMainForm parent_a, ref cTermek ctermek_a)
        {
            this.parent = parent_a;
            ctermek = ctermek_a;
            InitializeComponent();
            CenterToScreen();
            //BindingSource _allergiabindingSourceCB = new BindingSource();
            //cAllergiaServices _allergiaServices = new cAllergiaServices();
        }

        private void exitbtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void osszetevokForm_Load(object sender, EventArgs e)
        {
            try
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
                if (ctermek.cosszetevok == null)
                {
                    savebtn.Enabled = true;
                    modificationbtn.Enabled = false;
                    osszetevoNevtextBx.Text = ctermek.Neve;

                    // osszetevok part
                    Tapertek_textBx.Text = "";
                    Energia_kJ_textBx.Text = "0";
                    Energia_kcal_textBx.Text = "0";
                    Zsir_g_textBx.Text = "0";
                    Telitett_zsirsav_g_textBx.Text = "0";
                    Egyszeresen_telitetlen_zsirsav_g_textBx.Text = "";
                    Tobbszorosen_telitetlen_zsirsav_g_textBx.Text = "";
                    Szenhidrat_g_textBx.Text = "0";
                    Cukrok_g_textBx.Text = "0";
                    Poliolok_g_textBx.Text = "";
                    Kemenyíto_g_textBx.Text = "";
                    Rost_g_textBx.Text = "";
                    Feherje_g_textBx.Text = "0";
                    So_g_textBx.Text = "0";
                    osszetevokMennyiEgyseg13textBx.Text = "";
                    osszetevokMennyiEgyseg14textBx.Text = "";
                    osszetevokMennyiEgyseg15textBx.Text = "";
                }
                else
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
                    cVitaminokServices cvitaminokServices = new cVitaminokServices();
                    vitamin = cvitaminokServices!.GetVitaminokSingleFromTermekId(ctermek.Id)!;

                    if (vitamin != null)
                    {
                        A_vitamintextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.A_vitamin_μg);
                        D_vitamintextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.D_vitamin_μg);
                        E_vitamintextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.E_vitamin_mg);
                        K_vitamintextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.K_vitamin_μg);
                        C_vitamintextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.C_vitamin_mg);
                        TitamintextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Tiamin_mg);
                        RiboflavintextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Riboflavin_mg);
                        NiacintextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Niacin_mg);
                        B6_vitamintextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.B6_vitamin_mg);
                        FolsavtextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Folsav_μg);
                        B12_vitamintextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.B12_vitamin_μg);
                        BiotintextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Biotin_μg);
                        PantotensavtextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Pantotensav_mg);
                        KaliumtextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Kalium_mg);
                        KloridtextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Klorid_mg);
                        KalciumtextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Kalcium_mg);
                        FoszfortextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Foszfor_mg);
                        MagneziumtextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Magnezium_mg);
                        VastextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Vas_mg);
                        CinktextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Cink_mg);
                        ReztextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Rez_mg);
                        MangantextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Mangan_mg);
                        FluortextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Fluor_mg);
                        SzelentextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Szelen_μg);
                        KromtextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Krom_μg);
                        MolibdentextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Molibden_μg);
                        JodtextBx.Text = string.Format(parent.Culture, "{0:F01}", vitamin.Jod_μg);
                    }
                    else
                    {
                        A_vitamintextBx.Text = "";
                        D_vitamintextBx.Text = "";
                        E_vitamintextBx.Text = "";
                        K_vitamintextBx.Text = "";
                        C_vitamintextBx.Text = "";
                        TitamintextBx.Text = "";
                        RiboflavintextBx.Text = "";
                        NiacintextBx.Text = "";
                        B6_vitamintextBx.Text = "";
                        FolsavtextBx.Text = "";
                        B12_vitamintextBx.Text = "";
                        BiotintextBx.Text = "";
                        PantotensavtextBx.Text = "";
                        KaliumtextBx.Text = "";
                        KloridtextBx.Text = "";
                        KalciumtextBx.Text = "";
                        FoszfortextBx.Text = "";
                        MagneziumtextBx.Text = "";
                        VastextBx.Text = "";
                        CinktextBx.Text = "";
                        ReztextBx.Text = "";
                        MangantextBx.Text = "";
                        FluortextBx.Text = "";
                        SzelentextBx.Text = "";
                        KromtextBx.Text = "";
                        MolibdentextBx.Text = "";
                        JodtextBx.Text = "";
                    }
                    savebtn.Enabled = false;
                    modificationbtn.Enabled = true;
                }
                // allergia part
                allergiaServices = new cAllergiaServices();
                allergiaList = allergiaServices.GetAllergiaOrderList();
                allergiabindingSourceCB.DataSource = allergiaList;
                allergianevCbb.DataSource = allergiabindingSourceCB.DataSource;
                allergianevCbb.DisplayMember = "nev";
                allergianevCbb.ValueMember = "allergianev";
                allergia = allergiaServices.GetAllergiaSingle(ctermek.callergiaid);
                if (allergia == null)
                {
                    throw new Exception();
                }
                allergianevCbb.Text = allergia.allergianev;
                allergiaInformacio = allergia.allergialeiras;
                /* foreach (var _item in _allergiaList)
                 {
                     if (_item.id == _allergia.id)
                     {
                         allergialeiraslbl.Text = _item.allergialeiras;
                         break;
                     }
                 }*/
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nAdatbázis HIBA\nŐsszetevők beolvasás hiba");
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "\nAdatbázis HIBA\nÖsszetevők beolvasás hiba");
                }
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
                        if (!parent.controlStringLength(ref _osszetevokbazis, Tapertek1lbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: false))
                        {
                            return;
                        }
                        _osszetevok.Osszetevokbazis = _osszetevokbazis;

                        string _energia1 = Energia_kJ_textBx.Text;
                        if (!parent.controlStringLength(ref _energia1, Energia_kJlbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                        {
                            return;
                        }
                        Energia_kJ_textBx.Text = _energia1;

                        _osszetevok.Energia_kJ = Energia_kJ_textBx.Text;

                        string _energia2 = Energia_kcal_textBx.Text;
                        if (!parent.controlStringLength(ref _energia2, Energia_kcallbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                        {
                            return;
                        }
                        _osszetevok.Energia_kcal = _energia2;

                        string _zsir = Zsir_g_textBx.Text;
                        if (!parent.controlStringLength(ref _zsir, Zsir_glbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                        {
                            return;
                        }
                        _osszetevok.Zsir_g = _zsir;

                        string _telitett_zsirsav_g = Telitett_zsirsav_g_textBx.Text;
                        if (!parent.controlStringLength(ref _telitett_zsirsav_g, Telitett_zsirsavlbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                        {
                            return;
                        }
                        _osszetevok.Telitett_zsirsav_g = _telitett_zsirsav_g;

                        string _egyszeresen_telitetlen_zsirsav = Egyszeresen_telitetlen_zsirsav_g_textBx.Text;
                        if (!parent.controlStringLength(ref _egyszeresen_telitetlen_zsirsav, Egyszeresen_telitetlen_zsirsavlbl.Text, 256, isNotNullOrEmpty_a: false, isFloat_a: true))
                        {
                            return;
                        }
                        _osszetevok.Egyszeresen_telitetlen_zsirsav_g = _egyszeresen_telitetlen_zsirsav;

                        string _tobbszorosen_telitetlen_zsirsav = Tobbszorosen_telitetlen_zsirsav_g_textBx.Text;
                        if (!parent.controlStringLength(ref _tobbszorosen_telitetlen_zsirsav, Tobbszorosen_telitetlen_zsirsavlbl.Text, 256, isNotNullOrEmpty_a: false, isFloat_a: true))
                        {
                            return;
                        }
                        _osszetevok.Tobbszorosen_telitetlen_zsirsav_g = _tobbszorosen_telitetlen_zsirsav;

                        string _szenhidrat = Szenhidrat_g_textBx.Text;
                        if (!parent.controlStringLength(ref _szenhidrat, Szenhidratlbl.Text, 256, isNotNullOrEmpty_a: false, isFloat_a: true))
                        {
                            return;
                        }
                        _osszetevok.Szenhidrat_g = _szenhidrat;

                        string _cukrok = Cukrok_g_textBx.Text;
                        if (!parent.controlStringLength(ref _cukrok, Cukroklbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                        {
                            return;
                        }
                        _osszetevok.Cukrok_g = _cukrok;

                        string _poliolok = Poliolok_g_textBx.Text;
                        if (!parent.controlStringLength(ref _poliolok, Polioloklbl.Text, 256, isNotNullOrEmpty_a: false, isFloat_a: true))
                        {
                            return;
                        }
                        _osszetevok.Poliolok_g = _poliolok;

                        string _kemenyíto = Kemenyíto_g_textBx.Text;
                        if (!parent.controlStringLength(ref _kemenyíto, Kemenyítolbl.Text, 256, isNotNullOrEmpty_a: false, isFloat_a: true))
                        {
                            return;
                        }
                        _osszetevok.Kemenyíto_g = _kemenyíto;

                        string _rost = Rost_g_textBx.Text;
                        if (!parent.controlStringLength(ref _rost, Rostlbl.Text, 256, isNotNullOrEmpty_a: false, isFloat_a: true))
                        {
                            return;
                        }
                        _osszetevok.Rost_g = _rost;

                        string _feherje = Feherje_g_textBx.Text;
                        if (!parent.controlStringLength(ref _feherje, Feherjelbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                        {
                            return;
                        }
                        _osszetevok.Feherje_g = _feherje;

                        string _so = So_g_textBx.Text;
                        if (!parent.controlStringLength(ref _so, Sobl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                        {
                            return;
                        }
                        _osszetevok.So_g = _so;

                        // _osszetevok.Mennyiseg_egyseg13 = osszetevokMennyiEgyseg13textBx.Text;
                        _osszetevok.Mennyiseg_egyseg14 = osszetevokMennyiEgyseg14textBx.Text;
                        _osszetevok.Mennyiseg_egyseg15 = osszetevokMennyiEgyseg15textBx.Text;
                        _osszetevok.ctermekid = ctermek.Id;
                        // https://www.learnentityframeworkcore.com/dbcontext/modifying-data                    
                        // Save changes in database

                        if (!saveVitaminok(context))
                        {
                            throw new Exception("Vitaminok módosítás HIBA.");
                        }
                        if (!saveAllergiak(context))
                        {
                            throw new Exception("Allergiák módosítás HIBA.");
                        }
                        context.SaveChanges();

                       // parent.LoadTermekList();
                        parent.LoadTables();
                        MessageBox.Show("Mentve.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("\nAdatbázis HIBA\nNem tudja a összetevőket módosítani 1.");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                // MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a összetevőket módosítani 2.");
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nAdatbázis HIBA\nNem tudja a összetevőket módosítani 2.");
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "\nAdatbázis HIBA\nNem tudja a összetevőket módosítani 2.");
                }
                // Close();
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
                    double _value = 0;
                    var _osszetevok = new cOsszetevok();

                    _osszetevok.osszNev = osszetevoNevtextBx.Text;

                    // _osszetevok.Osszetevokbazis = Tapertek_textBx.Text;
                    string _osszetevokbazis = Tapertek_textBx.Text;
                    if (!parent.controlStringLength(ref _osszetevokbazis, Tapertek1lbl.Text, 256, isNotNullOrEmpty_a: true))
                    {
                        return;
                    }
                    _osszetevok.Osszetevokbazis = _osszetevokbazis;

                    //_osszetevok.Energia_kJ = Energia_kJ_textBx.Text;
                    string _energia1 = Energia_kJ_textBx.Text;
                    if (!parent.controlStringLength(ref _energia1, Energia_kJlbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                    {
                        return;
                    }
                    //  Energia_kJ_textBx.Text = _energia1;
                    _osszetevok.Energia_kJ = _energia1;

                    //  _osszetevok.Energia_kcal = Energia_kcal_textBx.Text;
                    string _energia2 = Energia_kcal_textBx.Text;
                    if (!parent.controlStringLength(ref _energia2, Energia_kcallbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                    {
                        return;
                    }
                    _osszetevok.Energia_kcal = _energia2;
                    /* if (Double.TryParse(D_vitamintextBx.Text, style, culture, out _value))
                     {
                         _osszetevok.Energia_kcal = (float)_value;
                     }
                     else { _osszetevok.Energia_kcal = 0; }*/

                    //_osszetevok.Zsir_g = Zsir_g_textBx.Text;
                    string _zsir = Zsir_g_textBx.Text;
                    if (!parent.controlStringLength(ref _zsir, Zsir_glbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                    {
                        return;
                    }
                    _osszetevok.Zsir_g = _zsir;

                    //  _osszetevok.Telitett_zsirsav_g = Telitett_zsirsav_g_textBx.Text;
                    string _telitett_zsirsav_g = Telitett_zsirsav_g_textBx.Text;
                    if (!parent.controlStringLength(ref _telitett_zsirsav_g, Telitett_zsirsavlbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                    {
                        return;
                    }
                    _osszetevok.Telitett_zsirsav_g = _telitett_zsirsav_g;

                    // _osszetevok.Egyszeresen_telitetlen_zsirsav_g = Egyszeresen_telitetlen_zsirsav_g_textBx.Text;
                    string _egyszeresen_telitetlen_zsirsav = Egyszeresen_telitetlen_zsirsav_g_textBx.Text;
                    if (!parent.controlStringLength(ref _egyszeresen_telitetlen_zsirsav, Egyszeresen_telitetlen_zsirsavlbl.Text, 256, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return;
                    }
                    _osszetevok.Egyszeresen_telitetlen_zsirsav_g = _egyszeresen_telitetlen_zsirsav;

                    //  _osszetevok.Tobbszorosen_telitetlen_zsirsav_g = Tobbszorosen_telitetlen_zsirsav_g_textBx.Text;
                    string _tobbszorosen_telitetlen_zsirsav = Tobbszorosen_telitetlen_zsirsav_g_textBx.Text;
                    if (!parent.controlStringLength(ref _tobbszorosen_telitetlen_zsirsav, Tobbszorosen_telitetlen_zsirsavlbl.Text, 256, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return;
                    }
                    _osszetevok.Tobbszorosen_telitetlen_zsirsav_g = _tobbszorosen_telitetlen_zsirsav;

                    //  _osszetevok.Szenhidrat_g = Szenhidrat_g_textBx.Text;
                    string _szenhidrat = Szenhidrat_g_textBx.Text;
                    if (!parent.controlStringLength(ref _szenhidrat, Szenhidratlbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                    {
                        return;
                    }
                    _osszetevok.Szenhidrat_g = _szenhidrat;

                    //_osszetevok.Cukrok_g = Cukrok_g_textBx.Text;
                    string _cukrok = Cukrok_g_textBx.Text;
                    if (!parent.controlStringLength(ref _cukrok, Cukroklbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                    {
                        return;
                    }
                    _osszetevok.Cukrok_g = _cukrok;

                    //_osszetevok.Poliolok_g = Poliolok_g_textBx.Text;
                    string _poliolok = Poliolok_g_textBx.Text;
                    if (!parent.controlStringLength(ref _poliolok, Polioloklbl.Text, 256, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return;
                    }
                    _osszetevok.Poliolok_g = _poliolok;

                    //_osszetevok.Kemenyíto_g = Kemenyíto_g_textBx.Text;
                    string _kemenyíto = Kemenyíto_g_textBx.Text;
                    if (!parent.controlStringLength(ref _kemenyíto, Kemenyítolbl.Text, 256, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return;
                    }
                    _osszetevok.Kemenyíto_g = _kemenyíto;

                    //    _osszetevok.Rost_g = Rost_g_textBx.Text;
                    string _rost = Rost_g_textBx.Text;
                    if (!parent.controlStringLength(ref _rost, Rostlbl.Text, 256, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return;
                    }
                    _osszetevok.Rost_g = _rost;

                    //_osszetevok.Feherje_g = Feherje_g_textBx.Text;
                    string _feherje = Feherje_g_textBx.Text;
                    if (!parent.controlStringLength(ref _feherje, Feherjelbl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
                    {
                        return;
                    }
                    _osszetevok.Feherje_g = _feherje;

                    //  _osszetevok.So_g = So_g_textBx.Text;
                    string _so = So_g_textBx.Text;
                    if (!parent.controlStringLength(ref _so, Sobl.Text, 256, isNotNullOrEmpty_a: true, isFloat_a: true))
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
                    if (!saveAllergiak(context))
                    {
                        throw new Exception("Allergiák módosítás HIBA.");
                    }

                    context.SaveChanges();
                   // parent.LoadTermekList();
                    parent.LoadTables();
                    MessageBox.Show("Mentve.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);                   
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
                // Close();
                return;
            }
        }

        private bool saveVitaminok(CibusContext? context_a/*, bool modifier_a = false*/)
        {
            try
            {
                bool _modifier = false;
                //  cVitaminasvany  _vitamin = null!;
                if (vitamin != null)
                { // modositas
                    _modifier = true;
                    //using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    // { 
                    // _vitaminok = context_a!.cvitaminasvany.FirstOrDefault(item => item.Id == ctermek.cvitaminasvany!.Id)!;
                    // }
                }
                else
                { // mentes
                    vitamin = new cVitaminasvany();
                }
                vitamin.vitNev = osszetevoNevtextBx.Text;
                // if (modifier)
                {
                    string _A_vitamin = A_vitamintextBx.Text;
                    if (!parent.controlStringLength(ref _A_vitamin, A_vitaminlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    A_vitamintextBx.Text = _A_vitamin;
                    string _D_vitamin = D_vitamintextBx.Text;
                    if (!parent.controlStringLength(ref _D_vitamin, D_vitaminlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    D_vitamintextBx.Text = _D_vitamin;
                    string _E_vitamin = E_vitamintextBx.Text;
                    if (!parent.controlStringLength(ref _E_vitamin, E_vitaminlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    E_vitamintextBx.Text = _E_vitamin;
                    string _K_vitamin = K_vitamintextBx.Text;
                    if (!parent.controlStringLength(ref _K_vitamin, K_vitaminlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    K_vitamintextBx.Text = _K_vitamin;
                    string _C_vitamin = C_vitamintextBx.Text;
                    if (!parent.controlStringLength(ref _C_vitamin, C_vitaminlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    C_vitamintextBx.Text = _C_vitamin;
                    string _Tiamin = TitamintextBx.Text;
                    if (!parent.controlStringLength(ref _Tiamin, Titaminlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    TitamintextBx.Text = _Tiamin;
                    string _Riboflavin = RiboflavintextBx.Text;
                    if (!parent.controlStringLength(ref _Riboflavin, Riboflavinlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    RiboflavintextBx.Text = _Riboflavin;
                    string _Niacin = NiacintextBx.Text;
                    if (!parent.controlStringLength(ref _Niacin, Niacinlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    NiacintextBx.Text = _Niacin;
                    string _B6_vitamin = B6_vitamintextBx.Text;
                    if (!parent.controlStringLength(ref _B6_vitamin, B6_vitaminlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    B6_vitamintextBx.Text = _B6_vitamin;
                    string _Folsav = FolsavtextBx.Text;
                    if (!parent.controlStringLength(ref _Folsav, Folsavlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    FolsavtextBx.Text = _Folsav;
                    string _B12_vitamin = B12_vitamintextBx.Text;
                    if (!parent.controlStringLength(ref _B12_vitamin, B12_vitaminlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    B12_vitamintextBx.Text = _B12_vitamin;
                    string _Biotin = BiotintextBx.Text;
                    if (!parent.controlStringLength(ref _Biotin, Biotinlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    BiotintextBx.Text = _Biotin;
                    string _Pantotensav = PantotensavtextBx.Text;
                    if (!parent.controlStringLength(ref _Pantotensav, Pantotensavlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    PantotensavtextBx.Text = _Pantotensav;
                    string _Kalium = KaliumtextBx.Text;
                    if (!parent.controlStringLength(ref _Kalium, Kaliumlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    KaliumtextBx.Text = _Kalium;
                    string _Klorid = KloridtextBx.Text;
                    if (!parent.controlStringLength(ref _Klorid, Kloridlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    KloridtextBx.Text = _Klorid;
                    string _Kalcium = KalciumtextBx.Text;
                    if (!parent.controlStringLength(ref _Kalcium, Kalciumlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    KalciumtextBx.Text = _Kalcium;
                    string _Foszfor = FoszfortextBx.Text;
                    if (!parent.controlStringLength(ref _Foszfor, Kalciumlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    FoszfortextBx.Text = _Foszfor;
                    string _Magnezium = MagneziumtextBx.Text;
                    if (!parent.controlStringLength(ref _Magnezium, Magneziumlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    MagneziumtextBx.Text = _Magnezium;
                    string _Vas = VastextBx.Text;
                    if (!parent.controlStringLength(ref _Vas, Vaslbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    VastextBx.Text = _Vas;
                    string _Cink = CinktextBx.Text;
                    if (!parent.controlStringLength(ref _Cink, Cinklbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    CinktextBx.Text = _Cink;
                    string _Rez = ReztextBx.Text;
                    if (!parent.controlStringLength(ref _Rez, Rezlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    ReztextBx.Text = _Rez;
                    string _Mangan = MangantextBx.Text;
                    if (!parent.controlStringLength(ref _Mangan, Manganlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    MangantextBx.Text = _Mangan;
                    string _Fluor = FluortextBx.Text;
                    if (!parent.controlStringLength(ref _Fluor, Fluorlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    FluortextBx.Text = _Fluor;
                    string _Szelen = SzelentextBx.Text;
                    if (!parent.controlStringLength(ref _Szelen, Szelenlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    SzelentextBx.Text = _Szelen;
                    string _Krom = KromtextBx.Text;
                    if (!parent.controlStringLength(ref _Krom, Kromlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    KromtextBx.Text = _Krom;
                    string _Molibden = MolibdentextBx.Text;
                    if (!parent.controlStringLength(ref _Molibden, Molibdenlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    MolibdentextBx.Text = _Molibden;
                    string _Jod = JodtextBx.Text;
                    if (!parent.controlStringLength(ref _Jod, Jodlbl.Text, 16, isNotNullOrEmpty_a: false, isFloat_a: true))
                    {
                        return false;
                    }
                    JodtextBx.Text = _Jod;
                }
                double _value = 0;
                if (Double.TryParse(A_vitamintextBx.Text, style, culture, out _value))
                {
                    vitamin.A_vitamin_μg = (float)_value;
                }
                else { vitamin.A_vitamin_μg = 0; }
                if (Double.TryParse(D_vitamintextBx.Text, style, culture, out _value))
                {
                    vitamin.D_vitamin_μg = (float)_value;
                }
                else { vitamin.D_vitamin_μg = 0; }
                if (Double.TryParse(E_vitamintextBx.Text, style, culture, out _value))
                {
                    vitamin.E_vitamin_mg = (float)_value;
                }
                else { vitamin.E_vitamin_mg = 0; }
                if (Double.TryParse(K_vitamintextBx.Text, style, culture, out _value))
                {
                    vitamin.K_vitamin_μg = (float)_value;
                }
                else { vitamin.K_vitamin_μg = 0; }
                if (Double.TryParse(C_vitamintextBx.Text, style, culture, out _value))
                {
                    vitamin.C_vitamin_mg = (float)_value;
                }
                else { vitamin.C_vitamin_mg = 0; }
                if (Double.TryParse(TitamintextBx.Text, style, culture, out _value))
                {
                    vitamin.Tiamin_mg = (float)_value;
                }
                else { vitamin.Tiamin_mg = 0; }
                if (Double.TryParse(RiboflavintextBx.Text, style, culture, out _value))
                {
                    vitamin.Riboflavin_mg = (float)_value;
                }
                else { vitamin.Riboflavin_mg = 0; }
                if (Double.TryParse(NiacintextBx.Text, style, culture, out _value))
                {
                    vitamin.Niacin_mg = (float)_value;
                }
                else { vitamin.Niacin_mg = 0; }
                if (Double.TryParse(B6_vitamintextBx.Text, style, culture, out _value))
                {
                    vitamin.B6_vitamin_mg = (float)_value;
                }
                else { vitamin.B6_vitamin_mg = 0; }
                if (Double.TryParse(FolsavtextBx.Text, style, culture, out _value))
                {
                    vitamin.Folsav_μg = (float)_value;
                }
                else { vitamin.Folsav_μg = 0; }
                if (Double.TryParse(B12_vitamintextBx.Text, style, culture, out _value))
                {
                    vitamin.B12_vitamin_μg = (float)_value;
                }
                else { vitamin.B12_vitamin_μg = 0; }
                if (Double.TryParse(BiotintextBx.Text, style, culture, out _value))
                {
                    vitamin.Biotin_μg = (float)_value;
                }
                else { vitamin.Biotin_μg = 0; }
                if (Double.TryParse(PantotensavtextBx.Text, style, culture, out _value))
                {
                    vitamin.Pantotensav_mg = (float)_value;
                }
                else { vitamin.Pantotensav_mg = 0; }
                if (Double.TryParse(KaliumtextBx.Text, style, culture, out _value))
                {
                    vitamin.Kalium_mg = (float)_value;
                }
                else { vitamin.Kalium_mg = 0; }
                if (Double.TryParse(KloridtextBx.Text, style, culture, out _value))
                {
                    vitamin.Klorid_mg = (float)_value;
                }
                else { vitamin.Klorid_mg = 0; }
                if (Double.TryParse(KalciumtextBx.Text, style, culture, out _value))
                {
                    vitamin.Kalcium_mg = (float)_value;
                }
                else { vitamin.Kalcium_mg = 0; }
                if (Double.TryParse(FoszfortextBx.Text, style, culture, out _value))
                {
                    vitamin.Foszfor_mg = (float)_value;
                }
                else { vitamin.Foszfor_mg = 0; }
                if (Double.TryParse(MagneziumtextBx.Text, style, culture, out _value))
                {
                    vitamin.Magnezium_mg = (float)_value;
                }
                else { vitamin.Magnezium_mg = 0; }
                if (Double.TryParse(VastextBx.Text, style, culture, out _value))
                {
                    vitamin.Vas_mg = (float)_value;
                }
                else { vitamin.Vas_mg = 0; }
                if (Double.TryParse(CinktextBx.Text, style, culture, out _value))
                {
                    vitamin.Cink_mg = (float)_value;
                }
                else { vitamin.Cink_mg = 0; }
                if (Double.TryParse(ReztextBx.Text, style, culture, out _value))
                {
                    vitamin.Rez_mg = (float)_value;
                }
                else { vitamin.Rez_mg = 0; }
                if (Double.TryParse(MangantextBx.Text, style, culture, out _value))
                {
                    vitamin.Mangan_mg = (float)_value;
                }
                else { vitamin.Mangan_mg = 0; }
                if (Double.TryParse(FluortextBx.Text, style, culture, out _value))
                {
                    vitamin.Fluor_mg = (float)_value;
                }
                else { vitamin.Fluor_mg = 0; }
                if (Double.TryParse(SzelentextBx.Text, style, culture, out _value))
                {
                    vitamin.Szelen_μg = (float)_value;
                }
                else { vitamin.Szelen_μg = 0; }
                if (Double.TryParse(KromtextBx.Text, style, culture, out _value))
                {
                    vitamin.Krom_μg = (float)_value;
                }
                else { vitamin.Krom_μg = 0; }
                if (Double.TryParse(MolibdentextBx.Text, style, culture, out _value))
                {
                    vitamin.Molibden_μg = (float)_value;
                }
                else { vitamin.Molibden_μg = 0; }
                if (Double.TryParse(JodtextBx.Text, style, culture, out _value))
                {
                    vitamin.Jod_μg = (float)_value;
                }
                else { vitamin.Jod_μg = 0; }

                vitamin.ctermekid = ctermek.Id;

                if (!_modifier)
                { // mentes
                  //  _vitaminok!.ctermekid = ctermek.Id;                                                
                    context_a!.cvitaminasvany.Add(vitamin);
                }
                else
                {
                    context_a!.Entry(vitamin).State = EntityState.Modified;
                }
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

        private bool saveAllergiak(CibusContext? context_a)
        {
            //bool _modifier = true;
            cAllergia? _allergia;
            try
            {
                cAllergiaServices _allergiaServices = new cAllergiaServices();
                if (!string.IsNullOrWhiteSpace(allergianevCbb.Text))
                { // egyseg                           
                    _allergia = _allergiaServices.GetAllergiaSingle(allergianevCbb.Text);
                    if (_allergia == null)
                    {
                        _allergia = _allergiaServices.GetAllergiaSingle("nincs");
                        if (_allergia == null)
                        {
                            throw new Exception("_allergia == null");
                        }
                    }
                }
                else
                {
                    throw new Exception("allergianevCbb.Text is empty");
                }
                ctermek.callergiaid = _allergia!.id;
                context_a!.Entry(ctermek).State = EntityState.Modified;
                return true;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nHIBA\nAlergiák konverziós hiba.");
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "\nHIBA\nAlergiák konverziós hiba.");
                }
                return false;
            }
        }


        private void allergianevCbb_SelectedValueChanged(object sender, EventArgs e)
        {
            if (sender != null)
            {
                ComboBox? _ccb = sender as ComboBox;
                foreach (var _item in allergiaList)
                {
                    if (_item.allergianev == _ccb!.Text)
                    {
                        allergiaInformacio = _item.allergialeiras;
                        break;
                    }
                }
            }
        }

        private void infoBtn_Click(object sender, EventArgs e)
        {
            allergiaInfoForm _allergiaInfoForm = new allergiaInfoForm(allergiaInformacio!);
            {
                _allergiaInfoForm.Show();
            }
        }
    }
}
