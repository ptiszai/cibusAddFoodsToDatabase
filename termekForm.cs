using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
//using Microsoft.EntityFrameworkCore;
using EFCore.BulkExtensions;
using EntityFramework.Exceptions.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace cibusAddFoodsToDatabase
{
    public partial class termekForm : Form
    {
        private cMainForm parent;
        public termekForm(cMainForm parent_a)
        {
            this.parent = parent_a;
            InitializeComponent();
           /* toolTip.SetToolTip(termekaddBtn, "Új termék hozzáadás");
            toolTip.SetToolTip(termekdeleteBtn, "Termék törlés");
            toolTip.SetToolTip(forgalmazoaddBtn, "Új forgalmazó hozzáadás");
            toolTip.SetToolTip(termekdeleteBtn, "Forgalmazó törlés");
            toolTip.SetToolTip(gyartoaddBtn, "Új gyártó hozzáadás");
            toolTip.SetToolTip(gyartominuszBtn, "Gyártó törlés");*/
            CenterToScreen();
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
            // Handle duplicate key violations in EntityFramework Core
            //https://stackoverflow.com/questions/44229695/handle-duplicate-key-violations-in-entityframework-core
            DialogResult _result = MessageBox.Show("Akarod az új teméket az adatbázsba menteni?", "Mentés?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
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
                string _nev = termekNevtextBx.Text;
                string _shortName = termekShortnametextBx.Text;
                string _jogszabalyiNev = termekJogszabalyiLtextBx.Text;
                string _gyartoNev = gyartoNevcbb.Text;
                string _forgalmazoNev = forgalmazoNevcbb.Text;
                string _kategoriaNev = kategoriaNevcbb.Text;
                string _egysegNev = egysegNevcbb.Text;
                string _jelolesNev = jelolesNevcbb.Text;
                byte[] _image = new byte[1];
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
                    }

                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {
                        cTermek _termek = new cTermek
                        {
                            Neve = _nev,
                            NeveShort = _shortName,
                            JogszabalyiNev = _jogszabalyiNev,
                          //  Image = _image,                           
                           // cuser = context.cusers.FirstOrDefault(x => x.uid == 4),                           
                            //cgyarto = _gyarto,
                            cgyartoid = _gyarto.id,
                            cforgalmazoid = _forgalmazo.id,
                            ckategoriaid = _kategoria.id,
                            cegysegekid = _egyseg.id,
                            //cosszetevokid = _osszetevokLista.Id,                           
                            cusers_uid = 4,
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
                Close();
            }
            else
            {               
            }
        }
        
        private void termekForm_Load(object sender, EventArgs e)
        {
            BindingSource gyartobindingSourceCB = new BindingSource();
            cGyartoServices gyartoServices = new cGyartoServices();
            List<cGyarto> gyartoList = gyartoServices.GetGyartoAllList();
            gyartobindingSourceCB.DataSource = gyartoList;
            gyartoNevcbb.DataSource = gyartobindingSourceCB.DataSource;
            gyartoNevcbb.DisplayMember = "nev";
            gyartoNevcbb.ValueMember = "nev";

            BindingSource forgalmazobindingSourceCB = new BindingSource();
            cForgalmazoServices forgalmazoServices = new cForgalmazoServices();
            List<cForgalmazo> forgalmazoList = forgalmazoServices.GetForgalmazoAllList();
            forgalmazobindingSourceCB.DataSource = forgalmazoList;
            forgalmazoNevcbb.DataSource = forgalmazobindingSourceCB.DataSource;
            forgalmazoNevcbb.DisplayMember = "nev";
            forgalmazoNevcbb.ValueMember = "nev";

            BindingSource kategoriabindingSourceCB = new BindingSource();
            cKategoriaServices kategoriaServices = new cKategoriaServices();
            List<cKategoria> kategoriaList = kategoriaServices.GetKategoriaAllList();
            kategoriabindingSourceCB.DataSource = kategoriaList;
            kategoriaNevcbb.DataSource = kategoriabindingSourceCB.DataSource;
            kategoriaNevcbb.DisplayMember = "neve";
            kategoriaNevcbb.ValueMember = "neve";

            BindingSource egysegbindingSourceCB = new BindingSource();
            cEgysegServices egysegServices = new cEgysegServices();
            List<cEgyseg> egysegList = egysegServices.GetEgysegAllList();
            egysegbindingSourceCB.DataSource = egysegList;
            egysegNevcbb.DataSource = egysegbindingSourceCB.DataSource;
            egysegNevcbb.DisplayMember = "neve";
            egysegNevcbb.ValueMember = "neve";

        }
    }
}
