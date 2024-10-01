namespace cibusAddFoodsToDatabase
{
    partial class cMainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cMainForm));
            termekdataGridView = new DataGridView();
            Neve = new DataGridViewTextBoxColumn();
            neveShort = new DataGridViewTextBoxColumn();
            image = new DataGridViewTextBoxColumn();
            forgalmazoNev = new DataGridViewComboBoxColumn();
            gyartoNev = new DataGridViewTextBoxColumn();
            kategoriaNev = new DataGridViewTextBoxColumn();
            logisztikaAFA = new DataGridViewTextBoxColumn();
            egysegNeve = new DataGridViewComboBoxColumn();
            jeloles = new DataGridViewTextBoxColumn();
            id = new DataGridViewTextBoxColumn();
            exitBtn = new Button();
            aboutBtn = new Button();
            tabControl1 = new TabControl();
            termekekPage = new TabPage();
            termekdeleteBtn = new Button();
            termekmodifyBtn = new Button();
            termekaddBtn = new Button();
            forgalmazokPage = new TabPage();
            forgalmazodataGridView = new DataGridView();
            gyartokPage = new TabPage();
            gyartodataGridView = new DataGridView();
            kategoriakPage = new TabPage();
            egysegekPage = new TabPage();
            toolTip = new ToolTip(components);
            kategoriadataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)termekdataGridView).BeginInit();
            tabControl1.SuspendLayout();
            termekekPage.SuspendLayout();
            forgalmazokPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)forgalmazodataGridView).BeginInit();
            gyartokPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gyartodataGridView).BeginInit();
            kategoriakPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kategoriadataGridView).BeginInit();
            SuspendLayout();
            // 
            // termekdataGridView
            // 
            termekdataGridView.AllowUserToAddRows = false;
            termekdataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.BackColor = SystemColors.Info;
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionForeColor = Color.Black;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            termekdataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            termekdataGridView.BorderStyle = BorderStyle.Fixed3D;
            termekdataGridView.ColumnHeadersHeight = 25;
            termekdataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            termekdataGridView.Columns.AddRange(new DataGridViewColumn[] { Neve, neveShort, image, forgalmazoNev, gyartoNev, kategoriaNev, logisztikaAFA, egysegNeve, jeloles, id });
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            termekdataGridView.DefaultCellStyle = dataGridViewCellStyle7;
            termekdataGridView.Location = new Point(5, 5);
            termekdataGridView.MultiSelect = false;
            termekdataGridView.Name = "termekdataGridView";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.TopCenter;
            dataGridViewCellStyle8.BackColor = SystemColors.Control;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            termekdataGridView.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            termekdataGridView.RowTemplate.Height = 30;
            termekdataGridView.ScrollBars = ScrollBars.Vertical;
            termekdataGridView.Size = new Size(1297, 630);
            termekdataGridView.TabIndex = 0;
            termekdataGridView.CellFormatting += termekdataGridView_CellFormatting;
            // 
            // Neve
            // 
            Neve.DataPropertyName = "Neve";
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.WindowText;
            Neve.DefaultCellStyle = dataGridViewCellStyle6;
            Neve.HeaderText = "név";
            Neve.Name = "Neve";
            Neve.Resizable = DataGridViewTriState.False;
            Neve.ToolTipText = "termék neve";
            Neve.Width = 128;
            // 
            // neveShort
            // 
            neveShort.DataPropertyName = "NeveShort";
            neveShort.HeaderText = "rövid név";
            neveShort.Name = "neveShort";
            // 
            // image
            // 
            image.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            image.HeaderText = "kép";
            image.Name = "image";
            image.Resizable = DataGridViewTriState.False;
            image.SortMode = DataGridViewColumnSortMode.Programmatic;
            image.Width = 60;
            // 
            // forgalmazoNev
            // 
            forgalmazoNev.HeaderText = "forgalmazó név";
            forgalmazoNev.Name = "forgalmazoNev";
            forgalmazoNev.Resizable = DataGridViewTriState.True;
            forgalmazoNev.SortMode = DataGridViewColumnSortMode.Programmatic;
            forgalmazoNev.Width = 150;
            // 
            // gyartoNev
            // 
            gyartoNev.DataPropertyName = "cgyarto.neve";
            gyartoNev.HeaderText = "gyártó neve";
            gyartoNev.Name = "gyartoNev";
            gyartoNev.SortMode = DataGridViewColumnSortMode.Programmatic;
            gyartoNev.Width = 150;
            // 
            // kategoriaNev
            // 
            kategoriaNev.HeaderText = "kategória";
            kategoriaNev.Name = "kategoriaNev";
            kategoriaNev.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // logisztikaAFA
            // 
            logisztikaAFA.HeaderText = "ÁFA";
            logisztikaAFA.Name = "logisztikaAFA";
            logisztikaAFA.Resizable = DataGridViewTriState.False;
            logisztikaAFA.SortMode = DataGridViewColumnSortMode.Programmatic;
            logisztikaAFA.Width = 40;
            // 
            // egysegNeve
            // 
            egysegNeve.HeaderText = "egység";
            egysegNeve.Name = "egysegNeve";
            egysegNeve.Resizable = DataGridViewTriState.True;
            egysegNeve.SortMode = DataGridViewColumnSortMode.Programmatic;
            egysegNeve.Width = 50;
            // 
            // jeloles
            // 
            jeloles.HeaderText = "Jelölése";
            jeloles.Name = "jeloles";
            jeloles.Width = 70;
            // 
            // id
            // 
            id.DataPropertyName = "Idtermek";
            id.HeaderText = "id";
            id.Name = "id";
            id.Visible = false;
            // 
            // exitBtn
            // 
            exitBtn.BackColor = Color.Snow;
            exitBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            exitBtn.ForeColor = SystemColors.ActiveCaptionText;
            exitBtn.Location = new Point(10, 10);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(75, 23);
            exitBtn.TabIndex = 0;
            exitBtn.Text = "Kilép";
            exitBtn.UseVisualStyleBackColor = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // aboutBtn
            // 
            aboutBtn.Location = new Point(93, 10);
            aboutBtn.Name = "aboutBtn";
            aboutBtn.Size = new Size(138, 23);
            aboutBtn.TabIndex = 1;
            aboutBtn.Text = "Kik vagyunk";
            aboutBtn.UseVisualStyleBackColor = true;
            aboutBtn.Click += aboutBtn_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(termekekPage);
            tabControl1.Controls.Add(forgalmazokPage);
            tabControl1.Controls.Add(gyartokPage);
            tabControl1.Controls.Add(kategoriakPage);
            tabControl1.Controls.Add(egysegekPage);
            tabControl1.Location = new Point(10, 39);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1316, 706);
            tabControl1.TabIndex = 2;
            // 
            // termekekPage
            // 
            termekekPage.Controls.Add(termekdeleteBtn);
            termekekPage.Controls.Add(termekmodifyBtn);
            termekekPage.Controls.Add(termekaddBtn);
            termekekPage.Controls.Add(termekdataGridView);
            termekekPage.Location = new Point(4, 24);
            termekekPage.Name = "termekekPage";
            termekekPage.Padding = new Padding(3);
            termekekPage.Size = new Size(1308, 678);
            termekekPage.TabIndex = 0;
            termekekPage.Text = "termékek";
            termekekPage.UseVisualStyleBackColor = true;
            // 
            // termekdeleteBtn
            // 
            termekdeleteBtn.Image = (Image)resources.GetObject("termekdeleteBtn.Image");
            termekdeleteBtn.Location = new Point(1273, 640);
            termekdeleteBtn.Name = "termekdeleteBtn";
            termekdeleteBtn.Size = new Size(32, 35);
            termekdeleteBtn.TabIndex = 3;
            termekdeleteBtn.UseVisualStyleBackColor = true;
            // 
            // termekmodifyBtn
            // 
            termekmodifyBtn.Image = (Image)resources.GetObject("termekmodifyBtn.Image");
            termekmodifyBtn.Location = new Point(1239, 640);
            termekmodifyBtn.Name = "termekmodifyBtn";
            termekmodifyBtn.Size = new Size(32, 35);
            termekmodifyBtn.TabIndex = 2;
            termekmodifyBtn.UseVisualStyleBackColor = true;
            // 
            // termekaddBtn
            // 
            termekaddBtn.Image = (Image)resources.GetObject("termekaddBtn.Image");
            termekaddBtn.Location = new Point(1205, 640);
            termekaddBtn.Name = "termekaddBtn";
            termekaddBtn.Size = new Size(32, 35);
            termekaddBtn.TabIndex = 1;
            termekaddBtn.UseVisualStyleBackColor = true;
            // 
            // forgalmazokPage
            // 
            forgalmazokPage.Controls.Add(forgalmazodataGridView);
            forgalmazokPage.Location = new Point(4, 24);
            forgalmazokPage.Name = "forgalmazokPage";
            forgalmazokPage.Padding = new Padding(3);
            forgalmazokPage.Size = new Size(1308, 678);
            forgalmazokPage.TabIndex = 1;
            forgalmazokPage.Text = "forgalmazók";
            forgalmazokPage.UseVisualStyleBackColor = true;
            // 
            // forgalmazodataGridView
            // 
            forgalmazodataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            forgalmazodataGridView.Dock = DockStyle.Fill;
            forgalmazodataGridView.Location = new Point(3, 3);
            forgalmazodataGridView.Name = "forgalmazodataGridView";
            forgalmazodataGridView.Size = new Size(1302, 672);
            forgalmazodataGridView.TabIndex = 0;
            // 
            // gyartokPage
            // 
            gyartokPage.Controls.Add(gyartodataGridView);
            gyartokPage.Location = new Point(4, 24);
            gyartokPage.Name = "gyartokPage";
            gyartokPage.Size = new Size(1308, 678);
            gyartokPage.TabIndex = 2;
            gyartokPage.Text = "gyártók";
            gyartokPage.UseVisualStyleBackColor = true;
            // 
            // gyartodataGridView
            // 
            gyartodataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gyartodataGridView.Dock = DockStyle.Fill;
            gyartodataGridView.Location = new Point(0, 0);
            gyartodataGridView.Name = "gyartodataGridView";
            gyartodataGridView.Size = new Size(1308, 678);
            gyartodataGridView.TabIndex = 0;
            // 
            // kategoriakPage
            // 
            kategoriakPage.Controls.Add(kategoriadataGridView);
            kategoriakPage.Location = new Point(4, 24);
            kategoriakPage.Name = "kategoriakPage";
            kategoriakPage.Size = new Size(1308, 678);
            kategoriakPage.TabIndex = 3;
            kategoriakPage.Text = "kategóriák";
            kategoriakPage.UseVisualStyleBackColor = true;
            // 
            // egysegekPage
            // 
            egysegekPage.Location = new Point(4, 24);
            egysegekPage.Name = "egysegekPage";
            egysegekPage.Size = new Size(1308, 678);
            egysegekPage.TabIndex = 4;
            egysegekPage.Text = "egységek";
            egysegekPage.UseVisualStyleBackColor = true;
            // 
            // kategoriadataGridView
            // 
            kategoriadataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            kategoriadataGridView.Dock = DockStyle.Fill;
            kategoriadataGridView.Location = new Point(0, 0);
            kategoriadataGridView.Name = "kategoriadataGridView";
            kategoriadataGridView.Size = new Size(1308, 678);
            kategoriadataGridView.TabIndex = 0;
            // 
            // cMainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(1338, 748);
            Controls.Add(tabControl1);
            Controls.Add(aboutBtn);
            Controls.Add(exitBtn);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "cMainForm";
            Text = "CibusForm";
            Load += cMainForm_Load;
            ((System.ComponentModel.ISupportInitialize)termekdataGridView).EndInit();
            tabControl1.ResumeLayout(false);
            termekekPage.ResumeLayout(false);
            forgalmazokPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)forgalmazodataGridView).EndInit();
            gyartokPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gyartodataGridView).EndInit();
            kategoriakPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kategoriadataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button exitBtn;
        private Button aboutBtn;
        private TabControl tabControl1;
        private TabPage termekekPage;
        private TabPage forgalmazokPage;
        private TabPage gyartokPage;
        private TabPage kategoriakPage;
        private DataGridView termekdataGridView;
        private Button termekaddBtn;
        private Button termekdeleteBtn;
        private Button termekmodifyBtn;
        private ToolTip toolTip;
        private TabPage egysegekPage;
        private DataGridViewTextBoxColumn Neve;
        private DataGridViewTextBoxColumn neveShort;
        private DataGridViewTextBoxColumn image;
        private DataGridViewComboBoxColumn forgalmazoNev;
        private DataGridViewTextBoxColumn gyartoNev;
        private DataGridViewTextBoxColumn kategoriaNev;
        private DataGridViewTextBoxColumn logisztikaAFA;
        private DataGridViewComboBoxColumn egysegNeve;
        private DataGridViewTextBoxColumn jeloles;
        private DataGridViewTextBoxColumn id;
        private DataGridView forgalmazodataGridView;
        private DataGridView gyartodataGridView;
        private DataGridView kategoriadataGridView;
    }
}
