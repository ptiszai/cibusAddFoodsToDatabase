namespace cibusAddFoodsToDatabase
{
    public partial class cMainForm : Form
    {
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
                           $"Version: 1.0.7 \n" +
                           $"2024.10.05\n";
            DialogResult _result = MessageBox.Show(_text, "Kik vagyunk?", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                Close();
            }
        }

        private void cMainForm_Load(object sender, EventArgs e)
        {
            //
        }
    }
}
