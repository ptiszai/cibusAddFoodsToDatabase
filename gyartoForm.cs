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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace cibusAddFoodsToDatabase
{
    public partial class gyartoForm : Form
    {
        private cMainForm parent = null;
        public gyartoForm(cMainForm parent_a)
        {
            this.parent = parent_a;
            InitializeComponent();
            CenterToScreen();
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
                string _cim = gyartoCimtextBx.Text;
                string _URL = gyartoURLtextBx.Text;
                string _adoszam = gyartoAdoszamtextBx.Text;
                string _engedely = gyartoEngedelyszamtextBx.Text;
                string _FELIR = gyartoFelirtextBx.Text;                
                try
                {
                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {
                        var _gyarto = new cGyarto
                        {                            
                            nev = _nev,
                            cim = _cim,
                            URL = _URL,
                            adoszam = _adoszam,
                            FELIR = _FELIR,
                            cusers_uid = 4,
                        };
                        context.cgyarto.Add(_gyarto);
                        context.SaveChanges();
                    }
                    parent.LoadTables();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a gyártókat listázni.");
                    //return new List<cgyarto>();
                }


                _result = MessageBox.Show("Mentve.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                Close();
            }
            else
            {               
            }            
        }
        
        private void gyartoForm_Load(object sender, EventArgs e)
        {

        }
    }
}
