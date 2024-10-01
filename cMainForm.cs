using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using System.Windows.Forms;
using System.Xml.Linq;
namespace cibusAddFoodsToDatabase
{
    public partial class cMainForm : Form
    {
        private BindingSource termekbindingSource = new BindingSource();
        private List<cTermek> termekList;
        private BindingSource forgalmazobindingSource = new BindingSource();
        private List<cForgalmazo> forgalmazoList;
        private BindingSource gyartobindingSource = new BindingSource();
        private List<cGyarto> gyartoList;
        private BindingSource kategoriabindingSource = new BindingSource();
        private List<cKategoria> kategoriaList;
        private List<cEgyseg> egysegList;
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
                           $"https://ptiszai.com/ \n" +
                           $"Version: 1.0.9 \n" +
                           $"2024.10.01\n";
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
            termekList = termekServices.GetTermekAllList();
            termekbindingSource.DataSource = termekList;            
            termekdataGridView.DataSource = termekbindingSource;

           // forgalmazodataGridView.AutoGenerateColumns = false;
            cForgalmazoServices forgalmazoServices = new cForgalmazoServices();
            forgalmazoList = forgalmazoServices.GetForgalmazoAllList();
            forgalmazobindingSource.DataSource = forgalmazoList;
            forgalmazodataGridView.DataSource = forgalmazobindingSource;

            // gyartodataGridView.AutoGenerateColumns = false;
            cGyartoServices gyartoServices = new cGyartoServices();
            gyartoList = gyartoServices.GetGyartoAllList();
            gyartobindingSource.DataSource = gyartoList;
            gyartodataGridView.DataSource = gyartobindingSource;

            // kategoriadataGridView.AutoGenerateColumns = false;
            cKategoriaServics kategoriaServices = new cKategoriaServics();
            kategoriaList = kategoriaServices.GetKategoriaAllList();
            kategoriabindingSource.DataSource = kategoriaList;
            kategoriadataGridView.DataSource = kategoriabindingSource;

            /*   cEgysegServicecs egysegServices = new cEgysegServicecs();            
               egysegList = egysegServices.GetcEgysegAllList();
               DataGridViewComboBoxColumn _egyseg = new DataGridViewComboBoxColumn();
               //DataGridViewComboBoxColumn _egyseg = termekdataGridView.Columns[0] as DataGridViewComboBoxColumn;
               _egyseg.DataSource = egysegList;
               _egyseg.HeaderText = "egyseg";
               _egyseg.DataPropertyName = "neve";
            //   _egyseg.ValueMember = "idegyseg";
               termekdataGridView.Columns.AddRange( _egyseg);
            */

            return;
        }

        private void termekdataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs ev)
        {
            try
            {
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoNev"))
                {                                  
                    ev.Value = termekList[ev.RowIndex].cgyarto!.nev + "\n" + termekList[ev.RowIndex].cgyarto!.URL;                   
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("image"))
                {
                    ev.Value = (termekList[ev.RowIndex].Image != null) ? "van klikk" : "nincs";                    
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("forgalmazoNev"))
                {
                    ev.Value = termekList[ev.RowIndex].cforgalmazo!.nev;
                    return;
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("kategoriaNev"))
                {
                    ev.Value = termekList[ev.RowIndex].ckategoria!.neve;
                    return;
                }
               /* else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("egysegNeve"))
                {
                    egysegNeve.DataSource = egysegList;
                    //ev.Value = termekList[ev.RowIndex].cegysegek!.Neve;

                    return;
                }*/
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("jeloles"))
                {
                    ev.Value = "klikk";
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("logisztikaAFA"))
                {
                    ev.Value = termekList[ev.RowIndex].clogisztika!.AFA;
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nERROR:termekdataGridView_CellFormatting");                
            }
            return;
        }
    }
}
