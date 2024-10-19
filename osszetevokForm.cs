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
        private string termekNev;
        public osszetevokForm(cMainForm parent_a, string termekNev_a)
        {
            this.parent = parent_a;
            termekNev = termekNev_a;
            InitializeComponent();
            CenterToScreen();
        }
    }
}
