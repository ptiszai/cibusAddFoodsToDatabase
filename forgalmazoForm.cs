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
using System.Xml.Linq;
using static Mysqlx.Notice.Warning.Types;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace cibusAddFoodsToDatabase
{
    public partial class forgalmazoForm : Form
    {
        private cMainForm parent = null;
        public forgalmazoForm(cMainForm parent_a)
        {
            parent = parent_a;
            InitializeComponent();
            CenterToScreen();
           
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
            DialogResult _result = MessageBox.Show("Akarod az új fotgalmazót az adatbázsba menteni?", "Mentés?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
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
                string _cim = forgalmazoCimtextBx.Text;
                string _URL = forgalmazoURLtextBx.Text;
                string _adoszam = forgalmazoAdoszamtextBx.Text;

                try
                {
                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {
                        var _forgalmazo = new cForgalmazo
                        {
                            // idforgalmazo = 6,
                            nev = _nev,
                            cim = _cim,
                            URL = _URL,
                            adoszam = _adoszam,
                            cusers_uid = 4,
                            cuser = context.cusers.FirstOrDefault(x => x.uid == 4),
                        };
                        context.cforgalmazo.Add(_forgalmazo);
                        context.SaveChanges();
                    }
                    parent.LoadTables();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a cforgalmazot hozzádni.");
                    return;
                    //return new List<cforgalmazo>();
                }
                MessageBox.Show("Mentve.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                Close();
            }
            else
            {
            }
        }

        private void forgalmazoForm_Load(object sender, EventArgs e)
        {
            
        }
    }
}
