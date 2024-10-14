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

namespace cibusAddFoodsToDatabase
{
    public partial class termekForm : Form
    {
        public termekForm()
        {
            InitializeComponent();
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
              /*  if (!string.IsNullOrWhiteSpace(termekNevtextBx.Text))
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
                }*/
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
               // cTermek _termek = new cTermek();
                try
                {                   
                    cGyarto _gyarto;
                    _gyarto = new cGyarto();

                    cGyartoServices gyartoServices = new cGyartoServices();
                    if (!string.IsNullOrWhiteSpace(_gyartoNev))
                    { // gyarto                           
                        _gyarto = gyartoServices.GetGyartoSingle(_gyartoNev);
                        if (_gyarto == null)
                        {
                            _gyarto = gyartoServices.GetGyartoSingle("nincs");
                            if (_gyarto == null)
                            {
                                throw new Exception();
                            }
                        }
                        
                    }

                    // users
                    // cUserService userService = new cUserService();
                    // cUser  _user = userService.UsersingleOrDefaultRecord("user1");
                    //if (_user == null) 
                    //{
                    //   throw new Exception("cuser == null");
                    //}

                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {
                        cTermek _termek = new cTermek
                        {
                            Neve = _nev,
                            NeveShort = _shortName,
                            JogszabalyiNeve = _jogszabalyiNev,
                          //  Image = _image,                           
                            cuser = context.cusers.FirstOrDefault(x => x.uid == 4),                           
                            cgyarto = _gyarto,
                            cgyartoid = _gyarto.id,
                            //cforgalmazo_idforgalmazo = 2,
                           /* ckategoria_idkategoria = 3,
                            cegysegek_idegyseg = 2,
                            cosszetevoklista_idosszetevok = 1,*/
                            //  cforgalmazo = new cForgalmazo(),
                            //  ckategoria = new cKategoria(),
                            //  cegysegek = new cEgyseg(),
                            // cosszetevokLista = new cOsszetevokLista(),
                            cusers_uid = 4,
                        };
                        

                        context.ctermek.Add(_termek);
                        context.SaveChanges();                        
                    }
                    _result = MessageBox.Show("Mentve.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                catch (UniqueConstraintException ex)
                {
                    Console.WriteLine($"ERROR:Termek saveing \n: {ex.InnerException.Message}");
                    Console.WriteLine($"Unique constraint {ex.ConstraintName} violated. Duplicate value for {ex.ConstraintProperties[0]}");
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
