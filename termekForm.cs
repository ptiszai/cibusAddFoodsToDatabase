using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
//using Microsoft.EntityFrameworkCore;
using EFCore.BulkExtensions;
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
            DialogResult _result = MessageBox.Show("Akarod az új teméket az adatbázsba menteni?", "Mentés?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                if (!string.IsNullOrWhiteSpace(termekNevtextBx.Text))
                {
                    cTermekServices termekServices = new cTermekServices();
                    if (termekServices.TermeksingleOrDefaultRecordExists(termekNevtextBx.Text))
                    {
                        MessageBox.Show("Van már hasonló nevű termék, írj másikat!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        termekNevchecklbl.ForeColor = Color.Red;
                        termekNevchecklbl.Text = "Van már hasonló";
                        return;
                    }
                    else
                    {
                        termekNevchecklbl.ForeColor = SystemColors.ControlText;
                        termekNevchecklbl.Text = "----";
                    }
                }
                else
                {
                    _result = MessageBox.Show("Üres a Megnevezés!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    termekNevchecklbl.ForeColor = Color.Red;
                    termekNevchecklbl.Text = "Üres";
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
                try
                {
                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {
                        cTermek _termek = new cTermek();
                        _termek.Neve = _nev;
                        _termek.NeveShort = _shortName;
                        _termek.JogszabalyiNeve = _jogszabalyiNev;
                        //context.cgyarto.Find
                        if (!string.IsNullOrWhiteSpace(_gyartoNev))
                        {
                            cGyarto gyarto = context.cgyarto
                                            .Single(t => t.nev == _gyartoNev);
                            if (gyarto.cTermek == null)
                            {
                                gyarto.cTermek = new List<cTermek>();
                            }
                            //cGyarto gyartonew = new cGyarto();
                            //gyartonew.nev = _gyartoNev;
                            //_termek.cgyarto = new cGyarto();
                            gyarto.cTermek.Add(_termek);
                            
                        }
                        else
                        {
                        //    _termek!.cgyarto!.idgyarto = 1;
                        }
                        /*if (!string.IsNullOrWhiteSpace(_forgalmazoNev))
                        {
                            cForgalmazo forgalmazo = context.cforgalmazo
                                            .Single(t => t.nev == _forgalmazoNev);
                            _termek!.cforgalmazo!.idforgalmazo = forgalmazo.idforgalmazo;
                        }
                        else
                        {
                            _termek!.cforgalmazo!.idforgalmazo = 1;
                        }*/

                        context.BulkInsert(context.ctermek);

                        /*  var termek = context.ctermek
                                          .Where(t => t.Neve == Neve_a)
                                          .Include(t => t.ckategoria)
                                          .Include(t => t.cusers).ToList();
                          return termek;*/
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a cTermekek listázni.");
                    //return new List<cTermek>();
                }


                _result = MessageBox.Show("Mentve.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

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
