using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
namespace cibusAddFoodsToDatabase
{
    public partial class cMainForm : Form
    {
        private string version = "1.0.14";
        private string DebugText = "";
        private BindingSource termekbindingSource = new BindingSource();
        private List<cTermek> termekList;

        private BindingSource forgalmazobindingSource = new BindingSource();
        private BindingSource forgalmazobindingSourceCB = new BindingSource();
        private List<cForgalmazo> forgalmazoList;

        private BindingSource gyartobindingSource = new BindingSource();
        private BindingSource gyartobindingSourceCB = new BindingSource();
        private List<cGyarto> gyartoList;

        private BindingSource kategoriabindingSource = new BindingSource();
        private BindingSource kategoriabindingSourceCB = new BindingSource();
        private List<cKategoria> kategoriaList;

        private BindingSource egysegbindingSource = new BindingSource();
        private BindingSource egysegbindingSourceCB = new BindingSource();
        private List<cEgyseg> egysegList;
        private readonly BindingSource gyartocomboBoxBindingSource = new();
        public cMainForm()
        {
            InitializeComponent();
            CenterToScreen();
            toplbl.Text = "Cibus adatbázis feltöltõ program. Version: " + version;
            FormBorderStyle = FormBorderStyle.None;
            toolTip.SetToolTip(termekaddBtn, "Új termék hozzáadás");
            toolTip.SetToolTip(termekdeleteBtn, "Termék törlés");// termekmodifyBtn
        }

        public bool LoadTables()
        {
            try
            {
                cTermekServices termekServices = new cTermekServices();
                termekList = termekServices.GetTermekAllList();

                forgalmazodataGridView.AutoGenerateColumns = false;
                cForgalmazoServices forgalmazoServices = new cForgalmazoServices();
                forgalmazoList = forgalmazoServices.GetForgalmazoAllList();
                forgalmazobindingSourceCB.DataSource = forgalmazoList;
                forgalmazobindingSource.DataSource = forgalmazoList;
                forgalmazodataGridView.DataSource = forgalmazobindingSource;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Forgalmazokat listázni 1.");
                return false;
            }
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
                           $"Version: {version}\n" +
                           $"2024.10.10\n";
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


            if (!LoadTables())
            {
                return;
            }

            termekdataGridView.AutoGenerateColumns = false;
            // cTermekServices termekServices = new cTermekServices();
            //  termekList = termekServices.GetTermekAllList();
            termekbindingSource.DataSource = termekList;
            termekdataGridView.DataSource = termekbindingSource;


            cGyartoServices gyartoServices = new cGyartoServices();
            gyartoList = gyartoServices.GetGyartoAllList();
            gyartobindingSourceCB.DataSource = gyartoList;
            gyartoNev.DataSource = gyartobindingSourceCB;
            gyartoNev.DisplayMember = "nev";
            gyartoNev.DropDownWidth = 300;
            gyartoNev.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;

            //cForgalmazoServices forgalmazoServices = new cForgalmazoServices();
            //forgalmazoList = forgalmazoServices.GetForgalmazoAllList();
            forgalmazobindingSourceCB.DataSource = forgalmazoList;
            forgalmazoNev.DataSource = forgalmazobindingSourceCB;
            forgalmazoNev.DisplayMember = "nev";
            forgalmazoNev.DropDownWidth = 300;
            forgalmazoNev.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;

            cKategoriaServices kategoriaServices = new cKategoriaServices();
            kategoriaList = kategoriaServices.GetKategoriaAllList();
            kategoriabindingSourceCB.DataSource = kategoriaList;
            kategoriaNev.DataSource = kategoriabindingSourceCB;
            kategoriaNev.DisplayMember = "neve";
            kategoriaNev.DropDownWidth = 300;
            kategoriaNev.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;

            egysegdataGridView.AutoGenerateColumns = false;
            cEgysegServices egysegServices = new cEgysegServices();
            egysegList = egysegServices.GetEgysegAllList();
            egysegbindingSourceCB.DataSource = egysegList;
            egysegNeve.DataSource = egysegbindingSourceCB;
            egysegNeve.DisplayMember = "neve";
            egysegNeve.DropDownWidth = 300;
            egysegNeve.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;


            forgalmazodataGridView.AutoGenerateColumns = false;
            // forgalmazoList = forgalmazoServices.GetForgalmazoAllList();
            //forgalmazobindingSource.DataSource = forgalmazoList;
            //forgalmazodataGridView.DataSource = forgalmazobindingSource;

            gyartodataGridView.AutoGenerateColumns = false;
            gyartobindingSource.DataSource = gyartoList;
            gyartodataGridView.DataSource = gyartobindingSource;
            //gyartocomboBoxBindingSource.DataSource = gyartoList;

            kategoriadataGridView.AutoGenerateColumns = false;
            kategoriabindingSource.DataSource = kategoriaList;
            kategoriadataGridView.DataSource = kategoriabindingSource;


            //egysegList = egysegServices.GetEgysegAllList();
            egysegdataGridView.AutoGenerateColumns = false;
            egysegbindingSource.DataSource = egysegList;
            egysegdataGridView.DataSource = egysegbindingSource;

            return;
        }

        private void termekdataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs ev)
        {
            DebugText = "";
            try
            {
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoNev"))
                {
                    DebugText = "gyartoNev";
                    cGyarto _gynev = (cGyarto)gyartoNev.Items[ev.RowIndex];
                    ev.Value = _gynev.nev;// = termekList[ev.RowIndex].cgyarto!.nev;
                    //ev.Value = termekList[ev.RowIndex].cgyarto!.nev + "\n" + termekList[ev.RowIndex].cgyarto!.URL;
                    return;
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("image"))
                {
                    DebugText = "image";
                    ev.Value = (termekList[ev.RowIndex].Image != null) ? "van klikk" : "nincs";
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("forgalmazoNev"))
                {
                    DebugText = "forgalmazoNev";
                    cForgalmazo _fnev = (cForgalmazo)forgalmazoNev.Items[ev.RowIndex];
                    ev.Value = _fnev.nev;
                    //ev.Value = termekList[ev.RowIndex].cforgalmazo!.nev;
                    return;
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("kategoriaNev"))
                {
                    DebugText = "kategoriaNev";
                    cKategoria _knev = (cKategoria)kategoriaNev.Items[ev.RowIndex];
                    ev.Value = _knev.neve;
                    //ev.Value = termekList[ev.RowIndex].ckategoria!.neve;
                    return;
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("egysegNev"))
                {
                    DebugText = "egysegNev";
                    cEgyseg _enev = (cEgyseg)egysegNeve.Items[ev.RowIndex];
                    ev.Value = _enev.neve;
                    //ev.Value = termekList[ev.RowIndex].ckategoria!.neve;
                    return;
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("jelolesNev"))
                {
                    DebugText = "jelolesNev";
                    //cOsszetevokLista _oszetevonev = (cOsszetevokLista)jelolesNev.Items[ev.RowIndex];
                    //ev.Value = "klikk";
                    ev.Value = termekList[ev.RowIndex].cosszetevokLista!.Osszetevokbazis;
                }
                else
                if (termekdataGridView.Columns[ev.ColumnIndex].Name.Contains("logisztikaAFA"))
                {
                    DebugText = "logisztikaAFA";
                 //   ev.Value = termekList[ev.RowIndex].clogisztika!.AFA;
                    return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"sumTotal: {ex.Message}\nERROR:gyartodataGridView_CellFormatting: {DebugText}");
                //MessageBox.Show(ex.Message + "\nERROR:termekdataGridView_CellFormatting");
                //Application.ExitThread();
            }
            return;
        }

        private void egysegdataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs ev)
        {
            try
            {
                ev.CellStyle.BackColor = SystemColors.Info;
                if (egysegdataGridView.Columns[ev.ColumnIndex].Name.Contains("egysegNev1"))
                {
                    ev.Value = egysegList[ev.RowIndex].neve;

                }
                else
                if (egysegdataGridView.Columns[ev.ColumnIndex].Name.Contains("egysegLeiras1"))
                {
                    ev.Value = egysegList[ev.RowIndex].leiras;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nERROR:egysegdataGridView_CellFormatting");
                Application.ExitThread();

            }
        }

        private void gyartodataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs ev)
        {
            try
            {
                if (gyartodataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoNev1"))
                {
                    ev.Value = gyartoList[ev.RowIndex].nev;
                }
                else
                if (gyartodataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoCim1"))
                {
                    ev.Value = gyartoList[ev.RowIndex].cim;
                }
                else
                if (gyartodataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoUrl1"))
                {
                    ev.Value = gyartoList[ev.RowIndex].URL;
                }
                else
                if (gyartodataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoAdoszam1"))
                {
                    ev.Value = gyartoList[ev.RowIndex].adoszam;
                }
                else
                if (gyartodataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoEngedelyszam1"))
                {
                    ev.Value = gyartoList[ev.RowIndex].Engedelyszam;
                }
                else
                if (gyartodataGridView.Columns[ev.ColumnIndex].Name.Contains("gyartoFelir1"))
                {
                    ev.Value = gyartoList[ev.RowIndex].FELIR;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nERROR:gyartodataGridView_CellFormatting");
                Application.ExitThread();
            }
        }

        private void forgalmazodataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs ev)
        {
            try
            {
                if (forgalmazodataGridView.Columns[ev.ColumnIndex].Name.Contains("forgalmazoNev1"))
                {
                    ev.Value = forgalmazoList[ev.RowIndex].nev;
                }
                else
                if (forgalmazodataGridView.Columns[ev.ColumnIndex].Name.Contains("forgalmazoCim1"))
                {
                    ev.Value = forgalmazoList[ev.RowIndex].cim;
                }
                else
                if (forgalmazodataGridView.Columns[ev.ColumnIndex].Name.Contains("forgalmazoUrl1"))
                {
                    ev.Value = forgalmazoList[ev.RowIndex].URL;
                }
                else
                if (forgalmazodataGridView.Columns[ev.ColumnIndex].Name.Contains("forgalmazoAdoszam1"))
                {
                    ev.Value = forgalmazoList[ev.RowIndex].adoszam;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nERROR:forgalmazodataGridView_CellFormatting");
                Application.ExitThread();
            }
        }

        private void kategoriadataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs ev)
        {
            try
            {
                ev.CellStyle.BackColor = SystemColors.Info;
                if (kategoriadataGridView.Columns[ev.ColumnIndex].Name.Contains("kategoriaNev1"))
                {
                    ev.Value = kategoriaList[ev.RowIndex].neve;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nERROR:kategoriadataGridView_CellFormatting");
                Application.ExitThread();
            }
        }

        private void termekdataGridView_AllowUserToDeleteRowsChanged(object sender, EventArgs e)
        {
            return;
        }

        private void termekdataGridView_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            return;
        }

        private void termekdataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            return;
        }

        private void termekdataGridView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            return;
        }

        private void termekdataGridView_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            return;
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            termekForm _termek = new termekForm();
            {
                _termek.Show();
            }
        }

        private void gyartoaddBtn_Click(object sender, EventArgs e)
        {
            gyartoForm _gyarto = new gyartoForm();
            {
                _gyarto.Show();
            }
        }

        private void gyartominuszBtn_Click(object sender, EventArgs e)
        {
            //
        }

        private void forgalmazoaddBtn_Click(object sender, EventArgs e)
        {
            forgalmazoForm _forgalmazo = new forgalmazoForm(this);
            {
                _forgalmazo.Show();
            }
        }

        private void forgalmazodataGridView_SelectionChanged(object sender, EventArgs e)
        {
            return;
        }

        private void forgalmazominuszBtn_Click(object sender, EventArgs e)
        {
            int _rindex = -1;
            try
            {
                int selectedRowCount = forgalmazodataGridView.Rows.GetRowCount(DataGridViewElementStates.Selected);               
                if (selectedRowCount == 1)
                {
                    string _nev = "";
                    _rindex = forgalmazodataGridView.SelectedRows[0].Index;
                    DataGridViewRow row = forgalmazodataGridView.Rows[_rindex];
                    if (forgalmazodataGridView.Columns[0].Name.Contains("forgalmazoNev1"))
                    {
                        _nev = forgalmazodataGridView.Rows[_rindex].Cells[0].FormattedValue as string;

                        if (_nev!.Equals("nincs"))
                        {
                            MessageBox.Show("Nem törölhetõ a 'nincs' nevû cég.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            return ;
                        }
                        cTermekServices termekServices = new cTermekServices();
                        if (termekServices.ForgalmazoSingleOrDefaultRecordExists(_nev))
                        {// nem jó.
                            MessageBox.Show("Nem törli a forgalmazó céget.\nTermék(ekhez) használják a cég nevét.\nElõször törölje a termékeket.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            return;
                        }

                        cForgalmazoServices forgalmazoServices = new cForgalmazoServices();
                      /*  if (forgalmazoServices.DeleteForgalmazo(_nev))
                        {
                            MessageBox.Show("Törölte.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);                            
                        }
                        else
                        {
                            MessageBox.Show("Nem törölte.", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return;
                        } */                      
                    }
                    LoadTables();
                }
            }
            catch 
            {
                MessageBox.Show( $"Row mumber: {_rindex},Column number: {0} cella ERROR.", "Cella HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);                               
            }
        }
    }
}
