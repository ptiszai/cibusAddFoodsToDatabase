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
    public partial class imageForm : Form
    {
        private cMainForm parent;
        cTermek ctermek;
        public imageForm(cMainForm parent_a, ref cTermek ctermek_a)
        {
            this.parent = parent_a;
            ctermek = ctermek_a;
            InitializeComponent();
            CenterToScreen();
        }

        private void imageForm_Load(object sender, EventArgs e)
        {
            if (ctermek != null)
            {
                termekNevlbl.Text = ctermek.Neve;
            }
            else 
            {
                termekNevlbl.Text = "HIBA, termék üres.";
            }
        }

        private void exitbtn_Click(object sender, EventArgs e)
        {
            Close();
        }


    }
}
