using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql.models;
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
            if ((ctermek.cosszetevok == null)  || ctermek.cosszetevok!.osszNev!.Contains("nincs"))
            {
                savebtn.Enabled = true;
                modificationbtn.Enabled = false;
                osszetevoNevtextBx.Text = ctermek.Neve;
               // DialogResult _result = MessageBox.Show($"A {osszetevoNevtextBx.Text} termék új összetevőjét létrehozod, és az adatbázisba mented?", "Mentés?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
               // if (_result == DialogResult.Yes)
               // {
                    osszetevoTapertektextBx.Text = "";
                    osszetevoEnergiatextBx.Text = "";
                    osszetevokMennyiEgyseg1textBx.Text = "";
                    osszetevokMennyiEgyseg2textBx.Text = "";
                    osszetevokMennyiEgyseg3textBx.Text = "";
                    osszetevokMennyiEgyseg4textBx.Text = ""; 
                    osszetevokMennyiEgyseg5textBx.Text = "";
                    osszetevokMennyiEgyseg6textBx.Text = "";
                    osszetevokMennyiEgyseg7textBx.Text = "";
                    osszetevokMennyiEgyseg8textBx.Text = "";
                    osszetevokMennyiEgyseg9textBx.Text = "";
                    osszetevokMennyiEgyseg10textBx.Text = "";
                    osszetevokMennyiEgyseg11textBx.Text = "";
                    osszetevokMennyiEgyseg12textBx.Text = "";
                    osszetevokMennyiEgyseg13textBx.Text = "";
                    osszetevokMennyiEgyseg14textBx.Text = "";
                    osszetevokMennyiEgyseg15textBx.Text = "";
               /* }
                else
                {
                    Close();
                }*/
            }
            else
            {
              //  DialogResult _result = MessageBox.Show($"A {osszetevoNevtextBx.Text} termék összetevőjét módosítod, és frissíted az adatbázisba?", "Frissítés?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
               // if (_result == DialogResult.Yes)
               // {
                    if (ctermek.cosszetevok != null)
                    {
                        osszetevoTapertektextBx.Text = ctermek.cosszetevok.Osszetevokbazis;
                        osszetevoEnergiatextBx.Text = ctermek.cosszetevok.Energia_egyseg;
                        osszetevokMennyiEgyseg1textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg1;
                        osszetevokMennyiEgyseg2textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg2;
                        osszetevokMennyiEgyseg3textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg3;
                        osszetevokMennyiEgyseg4textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg4;
                        osszetevokMennyiEgyseg5textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg5;
                        osszetevokMennyiEgyseg6textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg6;
                        osszetevokMennyiEgyseg7textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg7;
                        osszetevokMennyiEgyseg8textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg8;
                        osszetevokMennyiEgyseg9textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg9;
                        osszetevokMennyiEgyseg10textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg10;
                        osszetevokMennyiEgyseg11textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg11;
                        osszetevokMennyiEgyseg12textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg12;
                        osszetevokMennyiEgyseg13textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg13;
                        osszetevokMennyiEgyseg14textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg14;
                        osszetevokMennyiEgyseg15textBx.Text = ctermek.cosszetevok.Mennyiseg_egyseg15;
                    }
                /*}
                else
                {
                    Close();
                }*/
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
                        _osszetevok.Osszetevokbazis = osszetevoTapertektextBx.Text;
                        _osszetevok.Energia_egyseg = osszetevoEnergiatextBx.Text;
                        _osszetevok.Mennyiseg_egyseg1 = osszetevokMennyiEgyseg1textBx.Text;
                        _osszetevok.Mennyiseg_egyseg2 = osszetevokMennyiEgyseg2textBx.Text;
                        _osszetevok.Mennyiseg_egyseg3 = osszetevokMennyiEgyseg3textBx.Text;
                        _osszetevok.Mennyiseg_egyseg4 = osszetevokMennyiEgyseg4textBx.Text;
                        _osszetevok.Mennyiseg_egyseg5 = osszetevokMennyiEgyseg5textBx.Text;
                        _osszetevok.Mennyiseg_egyseg6 = osszetevokMennyiEgyseg6textBx.Text;
                        _osszetevok.Mennyiseg_egyseg7 = osszetevokMennyiEgyseg7textBx.Text;
                        _osszetevok.Mennyiseg_egyseg8 = osszetevokMennyiEgyseg8textBx.Text;
                        _osszetevok.Mennyiseg_egyseg9 = osszetevokMennyiEgyseg9textBx.Text;
                        _osszetevok.Mennyiseg_egyseg10 = osszetevokMennyiEgyseg10textBx.Text;
                        _osszetevok.Mennyiseg_egyseg11 = osszetevokMennyiEgyseg11textBx.Text;
                        _osszetevok.Mennyiseg_egyseg12 = osszetevokMennyiEgyseg12textBx.Text;
                        _osszetevok.Mennyiseg_egyseg13 = osszetevokMennyiEgyseg13textBx.Text;
                        _osszetevok.Mennyiseg_egyseg14 = osszetevokMennyiEgyseg14textBx.Text;
                        _osszetevok.Mennyiseg_egyseg15 = osszetevokMennyiEgyseg15textBx.Text;
                        // https://www.learnentityframeworkcore.com/dbcontext/modifying-data                    
                        // Save changes in database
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
                    //var _osszetevok = context.cosszetevok.FirstOrDefault(item => item.Id == ctermek.cosszetevok.Id);
                    //var _osszetevok = context.cosszetevok.FirstOrDefault(item => item.Id == ctermek.Id);
                    // Validate entity is not null
                    //if (_osszetevok == null)
                    //{
                    var _osszetevok = new cOsszetevok();
                    //}
                    _osszetevok.osszNev = osszetevoNevtextBx.Text;
                    _osszetevok.Osszetevokbazis = osszetevoTapertektextBx.Text;
                    _osszetevok.Energia_egyseg = osszetevoEnergiatextBx.Text;
                    _osszetevok.Mennyiseg_egyseg1 = osszetevokMennyiEgyseg1textBx.Text;
                    _osszetevok.Mennyiseg_egyseg2 = osszetevokMennyiEgyseg2textBx.Text;
                    _osszetevok.Mennyiseg_egyseg3 = osszetevokMennyiEgyseg3textBx.Text;
                    _osszetevok.Mennyiseg_egyseg4 = osszetevokMennyiEgyseg4textBx.Text;
                    _osszetevok.Mennyiseg_egyseg5 = osszetevokMennyiEgyseg5textBx.Text;
                    _osszetevok.Mennyiseg_egyseg6 = osszetevokMennyiEgyseg6textBx.Text;
                    _osszetevok.Mennyiseg_egyseg7 = osszetevokMennyiEgyseg7textBx.Text;
                    _osszetevok.Mennyiseg_egyseg8 = osszetevokMennyiEgyseg8textBx.Text;
                    _osszetevok.Mennyiseg_egyseg9 = osszetevokMennyiEgyseg9textBx.Text;
                    _osszetevok.Mennyiseg_egyseg10 = osszetevokMennyiEgyseg10textBx.Text;
                    _osszetevok.Mennyiseg_egyseg11 = osszetevokMennyiEgyseg11textBx.Text;
                    _osszetevok.Mennyiseg_egyseg12 = osszetevokMennyiEgyseg12textBx.Text;
                    _osszetevok.Mennyiseg_egyseg13 = osszetevokMennyiEgyseg13textBx.Text;
                    _osszetevok.Mennyiseg_egyseg14 = osszetevokMennyiEgyseg14textBx.Text;
                    _osszetevok.Mennyiseg_egyseg15 = osszetevokMennyiEgyseg15textBx.Text;
                    _osszetevok.ctermekid = ctermek.Id;
                    // https://www.learnentityframeworkcore.com/dbcontext/modifying-data                    
                    // Save changes in database
                    ctermek.cosszetevok = _osszetevok;
                    context.cosszetevok.Add(_osszetevok);
                    context.SaveChanges();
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
                Close();
                return;
            }
        }
    }
}
