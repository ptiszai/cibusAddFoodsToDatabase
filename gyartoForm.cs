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
    public partial class gyartoForm : Form
    {
        public gyartoForm()
        {
            InitializeComponent();
            CenterToScreen();
        }

        private void gyartoNevcheckbtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(gyartoNevtextBx.Text))
            {
              /*  cGyartoServices gyartoServices = new cGyartoServices();
                if (gyartoServices.gyartosingleOrDefaultRecordExists(gyartoNevtextBx.Text))
                {
                    MessageBox.Show("Van már hasonló nevű termék, írj másikat!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    gyartoNevchecklbl.ForeColor = Color.Red;
                    gyartoNevchecklbl.Text = "Van már hasonló";
                }
                else
                {
                    gyartoNevchecklbl.ForeColor = SystemColors.ControlText;
                    gyartoNevchecklbl.Text = "----";
                }*/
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
         /*   DialogResult _result = MessageBox.Show("Akarod az új teméket az adatbázsba menteni?", "Mentés?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                if (!string.IsNullOrWhiteSpace(gyartoNevtextBx.Text))
                {
                    cgyartoServices gyartoServices = new cgyartoServices();
                    if (gyartoServices.gyartosingleOrDefaultRecordExists(gyartoNevtextBx.Text))
                    {
                        MessageBox.Show("Van már hasonló nevű termék, írj másikat!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        gyartoNevchecklbl.ForeColor = Color.Red;
                        gyartoNevchecklbl.Text = "Van már hasonló";
                        return;
                    }
                    else
                    {
                        gyartoNevchecklbl.ForeColor = SystemColors.ControlText;
                        gyartoNevchecklbl.Text = "----";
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
                string _shortName = gyartoShortnametextBx.Text;
                string _jogszabalyiNev = gyartoJogszabalyiLtextBx.Text;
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
                        cgyarto _gyarto = new cgyarto();
                        _gyarto.Neve = _nev;
                        _gyarto.NeveShort = _shortName;
                        _gyarto.JogszabalyiNeve = _jogszabalyiNev;
                        //context.cgyarto.Find
                        if (!string.IsNullOrWhiteSpace(_gyartoNev))
                        {
                            cGyarto gyarto = context.cgyarto
                                            .Single(t => t.nev == _gyartoNev);
                            if (gyarto.cgyarto == null)
                            {
                                gyarto.cgyarto = new List<cgyarto>();
                            }
                            //cGyarto gyartonew = new cGyarto();
                            //gyartonew.nev = _gyartoNev;
                            //_gyarto.cgyarto = new cGyarto();
                            gyarto.cgyarto.Add(_gyarto);
                            
                        }
                        else
                        {
                        //    _gyarto!.cgyarto!.idgyarto = 1;
                        }


                        context.BulkInsert(context.cgyarto);

 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a cgyartoek listázni.");
                    //return new List<cgyarto>();
                }


                _result = MessageBox.Show("Mentve.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                Close();
            }
            else
            {               
            }
            */
        }
        
        private void gyartoForm_Load(object sender, EventArgs e)
        {

        }
    }
}
