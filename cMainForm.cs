using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using System.Windows.Forms;
namespace cibusAddFoodsToDatabase
{
    public partial class cMainForm : Form
    {
        private BindingSource termekbindingSource = new BindingSource();
        List<cTermek> termeklist;
        public cMainForm()
        {
            InitializeComponent();
            CenterToScreen();
            FormBorderStyle = FormBorderStyle.None;
            toolTip.SetToolTip(termekaddBtn, "Új termék hozzáadás");
            toolTip.SetToolTip(termekdeleteBtn, "Termék törlés");// termekmodifyBtn
            toolTip.SetToolTip(termekmodifyBtn, "Termék módosítása");
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Biztos ki akarsz lépni a programból", "Kérdés", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                //Close();
                Application.ExitThread();
            }
        }

        private void aboutBtn_Click(object sender, EventArgs e)
        {
            string _text = $"Cibus Hungaricus Alapitvany\n" +
                           $"cibusAddFoodsToDatabase Application.\n" +
                           $"Copyright@Tiszaii\n" +
                           $"Tiszai István programozó mérnök.\n" +
                           $"Hiba esetén ide kell írni: tiszaii@hotmail.com\n" +
                           $"Version: 1.0.8 \n" +
                           $"2024.09.30\n";
            DialogResult _result = MessageBox.Show(_text, "Kik vagyunk?", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                Close();
            }
        }

        private void cMainForm_Load(object sender, EventArgs e)
        {
            //1.But you can do this in DataGridView, if your object doesn't have a list type property.
            //2.DataGridView doesn't support databinding to child properties. For more info, check this post
            //I like the solution that uses the CellFormatting event.
            termekdataGridView.AutoGenerateColumns = false;
            cTermekServices termekServices = new cTermekServices();
            termeklist = termekServices.GetTermekAllList();
            termekbindingSource.DataSource = termeklist;
            // termekbindingSource.DataMember = "cgyarto";
            termekdataGridView.DataSource = termekbindingSource;
           // termekdataGridView.AutoGenerateColumns = false;
            /*DataGridViewColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "NeveShort";
            column.Name = "cccccc";
            termekdataGridView.Columns.Add(column);*/
            return;
        }

        private void termekdataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs ev)
        {
            // if (e.ColumnIndex == 5)
            //{
            // termekdataGridView.Columns[3].DataPropertyName.Contains(".")
            if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoNev"))
                {
                int tt = ev.RowIndex ;               
                ev.Value = termeklist[0].cgyarto.nev;
                
                return;
                }
           // }
            return;
        }
    }
}
