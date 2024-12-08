using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace cibusAddFoodsToDatabase
{
    public partial class allergiaInfoForm : Form
    {
        public allergiaInfoForm(string info_a)
        {
            InitializeComponent();
            CenterToScreen();
            if (info_a != null)
            {
                info_a = info_a.Replace("\\n", Environment.NewLine);
            }

            infotextBx.Text = info_a;
        }

        private void okbtn_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
