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
    public partial class forgalmazoForm : Form
    {
        public forgalmazoForm()
        {
            InitializeComponent();
            CenterToScreen();
        }

        private void forgalmazoNevcheckbtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(forgalmazoNevtextBx.Text))
            {
              /*  cforgalmazoServices forgalmazoServices = new cforgalmazoServices();
                if (forgalmazoServices.forgalmazosingleOrDefaultRecordExists(forgalmazoNevtextBx.Text))
                {
                    MessageBox.Show("Van már hasonló nevű termék, írj másikat!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    forgalmazoNevchecklbl.ForeColor = Color.Red;
                    forgalmazoNevchecklbl.Text = "Van már hasonló";
                }
                else
                {
                    forgalmazoNevchecklbl.ForeColor = SystemColors.ControlText;
                    forgalmazoNevchecklbl.Text = "----";
                }*/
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
         /*   DialogResult _result = MessageBox.Show("Akarod az új teméket az adatbázsba menteni?", "Mentés?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                if (!string.IsNullOrWhiteSpace(forgalmazoNevtextBx.Text))
                {
                    cforgalmazoServices forgalmazoServices = new cforgalmazoServices();
                    if (forgalmazoServices.forgalmazosingleOrDefaultRecordExists(forgalmazoNevtextBx.Text))
                    {
                        MessageBox.Show("Van már hasonló nevű termék, írj másikat!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        forgalmazoNevchecklbl.ForeColor = Color.Red;
                        forgalmazoNevchecklbl.Text = "Van már hasonló";
                        return;
                    }
                    else
                    {
                        forgalmazoNevchecklbl.ForeColor = SystemColors.ControlText;
                        forgalmazoNevchecklbl.Text = "----";
                    }
                }
                else
                {
                    _result = MessageBox.Show("Üres a Megnevezés!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    forgalmazoNevchecklbl.ForeColor = Color.Red;
                    forgalmazoNevchecklbl.Text = "Üres";
                    return;
                }
                // mentes idejon
                string _nev = forgalmazoNevtextBx.Text;
                string _shortName = forgalmazoShortnametextBx.Text;
                string _jogszabalyiNev = forgalmazoJogszabalyiLtextBx.Text;
                string _forgalmazoNev = forgalmazoNevcbb.Text;
                string _forgalmazoNev = forgalmazoNevcbb.Text;
                string _kategoriaNev = kategoriaNevcbb.Text;
                string _egysegNev = egysegNevcbb.Text;
                string _jelolesNev = jelolesNevcbb.Text;
                byte[] _image = new byte[1];
                try
                {
                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {
                        cforgalmazo _forgalmazo = new cforgalmazo();
                        _forgalmazo.Neve = _nev;
                        _forgalmazo.NeveShort = _shortName;
                        _forgalmazo.JogszabalyiNeve = _jogszabalyiNev;
                        //context.cforgalmazo.Find
                        if (!string.IsNullOrWhiteSpace(_forgalmazoNev))
                        {
                            cforgalmazo forgalmazo = context.cforgalmazo
                                            .Single(t => t.nev == _forgalmazoNev);
                            if (forgalmazo.cforgalmazo == null)
                            {
                                forgalmazo.cforgalmazo = new List<cforgalmazo>();
                            }
                            //cforgalmazo forgalmazonew = new cforgalmazo();
                            //forgalmazonew.nev = _forgalmazoNev;
                            //_forgalmazo.cforgalmazo = new cforgalmazo();
                            forgalmazo.cforgalmazo.Add(_forgalmazo);
                            
                        }
                        else
                        {
                        //    _forgalmazo!.cforgalmazo!.idforgalmazo = 1;
                        }


                        context.BulkInsert(context.cforgalmazo);

 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a cforgalmazoek listázni.");
                    //return new List<cforgalmazo>();
                }


                _result = MessageBox.Show("Mentve.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                Close();
            }
            else
            {               
            }
            */
        }
        
        private void forgalmazoForm_Load(object sender, EventArgs e)
        {

        }
    }
}
