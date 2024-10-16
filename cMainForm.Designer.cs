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
            DataGridViewCellStyle dataGridViewCellStyle41 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle43 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle44 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle45 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle42 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cMainForm));
            DataGridViewCellStyle dataGridViewCellStyle48 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle49 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle46 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle47 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle50 = new DataGridViewCellStyle();
            termekdataGridView = new DataGridView();
            Neve = new DataGridViewTextBoxColumn();
            neveShort = new DataGridViewTextBoxColumn();
            JogszabalyiNeve = new DataGridViewTextBoxColumn();
            egysegNeve = new DataGridViewTextBoxColumn();
            image = new DataGridViewTextBoxColumn();
            forgalmazoNev = new DataGridViewTextBoxColumn();
            gyartoNev = new DataGridViewTextBoxColumn();
            kategoriaNev = new DataGridViewTextBoxColumn();
            jelolesNev = new DataGridViewTextBoxColumn();
            logisztikaAFA = new DataGridViewTextBoxColumn();
            jeloles = new DataGridViewTextBoxColumn();
            id = new DataGridViewTextBoxColumn();
            exitBtn = new Button();
            aboutBtn = new Button();
            tabControl = new TabControl();
            termekekPage = new TabPage();
            kategoriaSorbarendezesCbx = new CheckBox();
            termekSorbarendezesCbx = new CheckBox();
            termekdeleteBtn = new Button();
            termekaddBtn = new Button();
            gyartokPage = new TabPage();
            gyartoSorbarendezesCbx = new CheckBox();
            gyartominuszBtn = new Button();
            gyartoaddBtn = new Button();
            gyartodataGridView = new DataGridView();
            gyartoNev1 = new DataGridViewTextBoxColumn();
            gyartoCim1 = new DataGridViewTextBoxColumn();
            gyartoUrl1 = new DataGridViewTextBoxColumn();
            gyartoAdoszam1 = new DataGridViewTextBoxColumn();
            gyartoEngedelyszam1 = new DataGridViewTextBoxColumn();
            gyartoFelir1 = new DataGridViewTextBoxColumn();
            forgalmazokPage = new TabPage();
            forgalmazominuszBtn = new Button();
            forgalmazoaddBtn = new Button();
            forgalmazodataGridView = new DataGridView();
            forgalmazoNev1 = new DataGridViewTextBoxColumn();
            forgalmazoCim1 = new DataGridViewTextBoxColumn();
            forgalmazoUrl1 = new DataGridViewTextBoxColumn();
            forgalmazoAdoszam1 = new DataGridViewTextBoxColumn();
            kategoriakPage = new TabPage();
            kategoriadataGridView = new DataGridView();
            kategoriaNev1 = new DataGridViewTextBoxColumn();
            egysegekPage = new TabPage();
            egysegdataGridView = new DataGridView();
            egysegNev1 = new DataGridViewTextBoxColumn();
            egysegLeiras1 = new DataGridViewTextBoxColumn();
            jelolesPage = new TabPage();
            construkcion2Lbl = new Label();
            toolTip = new ToolTip(components);
            toplbl = new Label();
            forgalmazoSorbarendezesCbx = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)termekdataGridView).BeginInit();
            tabControl.SuspendLayout();
            termekekPage.SuspendLayout();
            gyartokPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gyartodataGridView).BeginInit();
            forgalmazokPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)forgalmazodataGridView).BeginInit();
            kategoriakPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kategoriadataGridView).BeginInit();
            egysegekPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)egysegdataGridView).BeginInit();
            jelolesPage.SuspendLayout();
            SuspendLayout();
            // 
            // termekdataGridView
            // 
            termekdataGridView.AllowUserToAddRows = false;
            termekdataGridView.AllowUserToResizeColumns = false;
            termekdataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle41.BackColor = SystemColors.Info;
            dataGridViewCellStyle41.ForeColor = Color.Black;
            dataGridViewCellStyle41.SelectionForeColor = Color.Black;
            dataGridViewCellStyle41.WrapMode = DataGridViewTriState.True;
            termekdataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle41;
            termekdataGridView.BorderStyle = BorderStyle.Fixed3D;
            termekdataGridView.ColumnHeadersHeight = 40;
            termekdataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            termekdataGridView.Columns.AddRange(new DataGridViewColumn[] { Neve, neveShort, JogszabalyiNeve, egysegNeve, image, forgalmazoNev, gyartoNev, kategoriaNev, jelolesNev, logisztikaAFA, jeloles, id });
            dataGridViewCellStyle43.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle43.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle43.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle43.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle43.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle43.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle43.WrapMode = DataGridViewTriState.True;
            termekdataGridView.DefaultCellStyle = dataGridViewCellStyle43;
            termekdataGridView.Location = new Point(5, 5);
            termekdataGridView.MultiSelect = false;
            termekdataGridView.Name = "termekdataGridView";
            dataGridViewCellStyle44.Alignment = DataGridViewContentAlignment.TopCenter;
            dataGridViewCellStyle44.BackColor = SystemColors.Control;
            dataGridViewCellStyle44.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle44.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle44.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle44.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle44.WrapMode = DataGridViewTriState.True;
            termekdataGridView.RowHeadersDefaultCellStyle = dataGridViewCellStyle44;
            termekdataGridView.RowHeadersWidth = 32;
            dataGridViewCellStyle45.WrapMode = DataGridViewTriState.True;
            termekdataGridView.RowsDefaultCellStyle = dataGridViewCellStyle45;
            termekdataGridView.RowTemplate.Height = 40;
            termekdataGridView.ScrollBars = ScrollBars.Vertical;
            termekdataGridView.Size = new Size(1297, 650);
            termekdataGridView.TabIndex = 0;
            termekdataGridView.AllowUserToDeleteRowsChanged += termekdataGridView_AllowUserToDeleteRowsChanged;
            termekdataGridView.CellContentDoubleClick += termekdataGridView_CellContentDoubleClick;
            termekdataGridView.CellDoubleClick += termekdataGridView_CellDoubleClick;
            termekdataGridView.CellFormatting += termekdataGridView_CellFormatting;
            termekdataGridView.DataError += termekdataGridView_DataError;
            termekdataGridView.RowsAdded += termekdataGridView_RowsAdded;
            termekdataGridView.RowsRemoved += termekdataGridView_RowsRemoved;
            // 
            // Neve
            // 
            Neve.DataPropertyName = "Neve";
            dataGridViewCellStyle42.SelectionBackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle42.SelectionForeColor = SystemColors.WindowText;
            Neve.DefaultCellStyle = dataGridViewCellStyle42;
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
            // JogszabalyiNeve
            // 
            JogszabalyiNeve.HeaderText = "Jogszabályi név";
            JogszabalyiNeve.Name = "JogszabalyiNeve";
            JogszabalyiNeve.Width = 128;
            // 
            // egysegNeve
            // 
            egysegNeve.HeaderText = "egység";
            egysegNeve.Name = "egysegNeve";
            egysegNeve.Resizable = DataGridViewTriState.True;
            egysegNeve.SortMode = DataGridViewColumnSortMode.Programmatic;
            egysegNeve.Width = 50;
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
            forgalmazoNev.Width = 200;
            // 
            // gyartoNev
            // 
            gyartoNev.HeaderText = "gyártó neve";
            gyartoNev.Name = "gyartoNev";
            gyartoNev.Resizable = DataGridViewTriState.True;
            gyartoNev.Width = 200;
            // 
            // kategoriaNev
            // 
            kategoriaNev.HeaderText = "kategória";
            kategoriaNev.Name = "kategoriaNev";
            kategoriaNev.Resizable = DataGridViewTriState.True;
            kategoriaNev.SortMode = DataGridViewColumnSortMode.Programmatic;
            kategoriaNev.Width = 150;
            // 
            // jelolesNev
            // 
            jelolesNev.HeaderText = "tápérték adatok";
            jelolesNev.Name = "jelolesNev";
            jelolesNev.Width = 150;
            // 
            // logisztikaAFA
            // 
            logisztikaAFA.HeaderText = "ÁFA";
            logisztikaAFA.Name = "logisztikaAFA";
            logisztikaAFA.Resizable = DataGridViewTriState.False;
            logisztikaAFA.SortMode = DataGridViewColumnSortMode.Programmatic;
            logisztikaAFA.Visible = false;
            logisztikaAFA.Width = 40;
            // 
            // jeloles
            // 
            jeloles.HeaderText = "Jelölése";
            jeloles.Name = "jeloles";
            jeloles.Visible = false;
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
            exitBtn.Location = new Point(10, 5);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(75, 23);
            exitBtn.TabIndex = 0;
            exitBtn.Text = "Kilép";
            exitBtn.UseVisualStyleBackColor = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // aboutBtn
            // 
            aboutBtn.Location = new Point(93, 5);
            aboutBtn.Name = "aboutBtn";
            aboutBtn.Size = new Size(138, 23);
            aboutBtn.TabIndex = 1;
            aboutBtn.Text = "Kik vagyunk";
            aboutBtn.UseVisualStyleBackColor = true;
            aboutBtn.Click += aboutBtn_Click;
            // 
            // tabControl
            // 
            tabControl.Controls.Add(termekekPage);
            tabControl.Controls.Add(gyartokPage);
            tabControl.Controls.Add(forgalmazokPage);
            tabControl.Controls.Add(kategoriakPage);
            tabControl.Controls.Add(egysegekPage);
            tabControl.Controls.Add(jelolesPage);
            tabControl.Location = new Point(10, 30);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1316, 750);
            tabControl.TabIndex = 1;
            // 
            // termekekPage
            // 
            termekekPage.Controls.Add(kategoriaSorbarendezesCbx);
            termekekPage.Controls.Add(termekSorbarendezesCbx);
            termekekPage.Controls.Add(termekdataGridView);
            termekekPage.Controls.Add(termekdeleteBtn);
            termekekPage.Controls.Add(termekaddBtn);
            termekekPage.ForeColor = SystemColors.ControlText;
            termekekPage.Location = new Point(4, 24);
            termekekPage.Name = "termekekPage";
            termekekPage.Padding = new Padding(3);
            termekekPage.Size = new Size(1308, 722);
            termekekPage.TabIndex = 0;
            termekekPage.Text = "termékek";
            termekekPage.ToolTipText = "termék";
            termekekPage.UseVisualStyleBackColor = true;
            // 
            // kategoriaSorbarendezesCbx
            // 
            kategoriaSorbarendezesCbx.AutoSize = true;
            kategoriaSorbarendezesCbx.Location = new Point(186, 662);
            kategoriaSorbarendezesCbx.Name = "kategoriaSorbarendezesCbx";
            kategoriaSorbarendezesCbx.Size = new Size(193, 19);
            kategoriaSorbarendezesCbx.TabIndex = 5;
            kategoriaSorbarendezesCbx.Text = "kategória szerinti sorberendezés";
            kategoriaSorbarendezesCbx.UseVisualStyleBackColor = true;
            kategoriaSorbarendezesCbx.Click += kategoriaSorbarendezesCbx_Click;
            // 
            // termekSorbarendezesCbx
            // 
            termekSorbarendezesCbx.AutoSize = true;
            termekSorbarendezesCbx.Location = new Point(20, 662);
            termekSorbarendezesCbx.Name = "termekSorbarendezesCbx";
            termekSorbarendezesCbx.Size = new Size(141, 19);
            termekSorbarendezesCbx.TabIndex = 4;
            termekSorbarendezesCbx.Text = "termék sorbarendezés";
            termekSorbarendezesCbx.UseVisualStyleBackColor = true;
            termekSorbarendezesCbx.Click += termekSorbarendezesCbx_Click;
            // 
            // termekdeleteBtn
            // 
            termekdeleteBtn.Image = Properties.Resources.minus_32x32;
            termekdeleteBtn.Location = new Point(1240, 655);
            termekdeleteBtn.Name = "termekdeleteBtn";
            termekdeleteBtn.Size = new Size(32, 32);
            termekdeleteBtn.TabIndex = 3;
            termekdeleteBtn.UseVisualStyleBackColor = true;
            termekdeleteBtn.Click += termekdeleteBtn_Click;
            // 
            // termekaddBtn
            // 
            termekaddBtn.Image = (Image)resources.GetObject("termekaddBtn.Image");
            termekaddBtn.Location = new Point(1275, 655);
            termekaddBtn.Name = "termekaddBtn";
            termekaddBtn.Size = new Size(32, 32);
            termekaddBtn.TabIndex = 1;
            termekaddBtn.UseVisualStyleBackColor = true;
            termekaddBtn.Click += addBtn_Click;
            // 
            // gyartokPage
            // 
            gyartokPage.Controls.Add(gyartoSorbarendezesCbx);
            gyartokPage.Controls.Add(gyartominuszBtn);
            gyartokPage.Controls.Add(gyartoaddBtn);
            gyartokPage.Controls.Add(gyartodataGridView);
            gyartokPage.Location = new Point(4, 24);
            gyartokPage.Name = "gyartokPage";
            gyartokPage.Size = new Size(1308, 722);
            gyartokPage.TabIndex = 2;
            gyartokPage.Text = "gyártók";
            gyartokPage.UseVisualStyleBackColor = true;
            // 
            // gyartoSorbarendezesCbx
            // 
            gyartoSorbarendezesCbx.AutoSize = true;
            gyartoSorbarendezesCbx.Location = new Point(20, 662);
            gyartoSorbarendezesCbx.Name = "gyartoSorbarendezesCbx";
            gyartoSorbarendezesCbx.Size = new Size(141, 19);
            gyartoSorbarendezesCbx.TabIndex = 3;
            gyartoSorbarendezesCbx.Text = "cégek sorbarendezése";
            gyartoSorbarendezesCbx.UseVisualStyleBackColor = true;
            gyartoSorbarendezesCbx.CheckedChanged += gyartoSorbarendezesCbx_CheckedChanged;
            // 
            // gyartominuszBtn
            // 
            gyartominuszBtn.Image = Properties.Resources.minus_32x32;
            gyartominuszBtn.Location = new Point(1240, 655);
            gyartominuszBtn.Name = "gyartominuszBtn";
            gyartominuszBtn.Size = new Size(32, 32);
            gyartominuszBtn.TabIndex = 2;
            gyartominuszBtn.UseVisualStyleBackColor = true;
            gyartominuszBtn.Click += gyartominuszBtn_Click;
            // 
            // gyartoaddBtn
            // 
            gyartoaddBtn.Image = Properties.Resources.addgreen32x32;
            gyartoaddBtn.Location = new Point(1273, 655);
            gyartoaddBtn.Name = "gyartoaddBtn";
            gyartoaddBtn.Size = new Size(32, 32);
            gyartoaddBtn.TabIndex = 1;
            gyartoaddBtn.UseVisualStyleBackColor = true;
            gyartoaddBtn.Click += gyartoaddBtn_Click;
            // 
            // gyartodataGridView
            // 
            gyartodataGridView.AllowUserToAddRows = false;
            gyartodataGridView.BorderStyle = BorderStyle.Fixed3D;
            gyartodataGridView.ColumnHeadersHeight = 25;
            gyartodataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gyartodataGridView.Columns.AddRange(new DataGridViewColumn[] { gyartoNev1, gyartoCim1, gyartoUrl1, gyartoAdoszam1, gyartoEngedelyszam1, gyartoFelir1 });
            dataGridViewCellStyle48.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle48.BackColor = SystemColors.Window;
            dataGridViewCellStyle48.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle48.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle48.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle48.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle48.WrapMode = DataGridViewTriState.True;
            gyartodataGridView.DefaultCellStyle = dataGridViewCellStyle48;
            gyartodataGridView.Location = new Point(0, 0);
            gyartodataGridView.MultiSelect = false;
            gyartodataGridView.Name = "gyartodataGridView";
            gyartodataGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle49.Alignment = DataGridViewContentAlignment.MiddleLeft;
            gyartodataGridView.RowsDefaultCellStyle = dataGridViewCellStyle49;
            gyartodataGridView.RowTemplate.Height = 40;
            gyartodataGridView.Size = new Size(1308, 650);
            gyartodataGridView.TabIndex = 0;
            gyartodataGridView.CellFormatting += gyartodataGridView_CellFormatting;
            // 
            // gyartoNev1
            // 
            gyartoNev1.HeaderText = "név";
            gyartoNev1.Name = "gyartoNev1";
            gyartoNev1.Width = 250;
            // 
            // gyartoCim1
            // 
            gyartoCim1.HeaderText = "cím";
            gyartoCim1.Name = "gyartoCim1";
            gyartoCim1.Width = 250;
            // 
            // gyartoUrl1
            // 
            gyartoUrl1.HeaderText = "url";
            gyartoUrl1.Name = "gyartoUrl1";
            gyartoUrl1.Width = 200;
            // 
            // gyartoAdoszam1
            // 
            gyartoAdoszam1.HeaderText = "adószám";
            gyartoAdoszam1.Name = "gyartoAdoszam1";
            gyartoAdoszam1.Width = 150;
            // 
            // gyartoEngedelyszam1
            // 
            gyartoEngedelyszam1.HeaderText = "engedélyszám";
            gyartoEngedelyszam1.Name = "gyartoEngedelyszam1";
            gyartoEngedelyszam1.Width = 150;
            // 
            // gyartoFelir1
            // 
            gyartoFelir1.HeaderText = "FELIR szám";
            gyartoFelir1.Name = "gyartoFelir1";
            gyartoFelir1.Width = 150;
            // 
            // forgalmazokPage
            // 
            forgalmazokPage.Controls.Add(forgalmazoSorbarendezesCbx);
            forgalmazokPage.Controls.Add(forgalmazominuszBtn);
            forgalmazokPage.Controls.Add(forgalmazoaddBtn);
            forgalmazokPage.Controls.Add(forgalmazodataGridView);
            forgalmazokPage.Location = new Point(4, 24);
            forgalmazokPage.Name = "forgalmazokPage";
            forgalmazokPage.Padding = new Padding(3);
            forgalmazokPage.Size = new Size(1308, 722);
            forgalmazokPage.TabIndex = 1;
            forgalmazokPage.Text = "forgalmazók";
            forgalmazokPage.UseVisualStyleBackColor = true;
            // 
            // forgalmazominuszBtn
            // 
            forgalmazominuszBtn.BackgroundImage = Properties.Resources.minus_32x32;
            forgalmazominuszBtn.Location = new Point(1240, 655);
            forgalmazominuszBtn.Name = "forgalmazominuszBtn";
            forgalmazominuszBtn.Size = new Size(32, 32);
            forgalmazominuszBtn.TabIndex = 2;
            forgalmazominuszBtn.UseVisualStyleBackColor = true;
            forgalmazominuszBtn.Click += forgalmazominuszBtn_Click;
            // 
            // forgalmazoaddBtn
            // 
            forgalmazoaddBtn.BackgroundImage = Properties.Resources.addgreen32x32;
            forgalmazoaddBtn.Location = new Point(1273, 655);
            forgalmazoaddBtn.Name = "forgalmazoaddBtn";
            forgalmazoaddBtn.Size = new Size(32, 32);
            forgalmazoaddBtn.TabIndex = 1;
            forgalmazoaddBtn.UseVisualStyleBackColor = true;
            forgalmazoaddBtn.Click += forgalmazoaddBtn_Click;
            // 
            // forgalmazodataGridView
            // 
            forgalmazodataGridView.AllowUserToAddRows = false;
            forgalmazodataGridView.AllowUserToResizeRows = false;
            forgalmazodataGridView.BorderStyle = BorderStyle.Fixed3D;
            forgalmazodataGridView.ColumnHeadersHeight = 25;
            forgalmazodataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            forgalmazodataGridView.Columns.AddRange(new DataGridViewColumn[] { forgalmazoNev1, forgalmazoCim1, forgalmazoUrl1, forgalmazoAdoszam1 });
            dataGridViewCellStyle46.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle46.BackColor = SystemColors.Window;
            dataGridViewCellStyle46.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle46.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle46.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle46.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle46.WrapMode = DataGridViewTriState.True;
            forgalmazodataGridView.DefaultCellStyle = dataGridViewCellStyle46;
            forgalmazodataGridView.Location = new Point(3, 3);
            forgalmazodataGridView.MultiSelect = false;
            forgalmazodataGridView.Name = "forgalmazodataGridView";
            dataGridViewCellStyle47.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle47.WrapMode = DataGridViewTriState.True;
            forgalmazodataGridView.RowsDefaultCellStyle = dataGridViewCellStyle47;
            forgalmazodataGridView.RowTemplate.Height = 40;
            forgalmazodataGridView.Size = new Size(1302, 650);
            forgalmazodataGridView.TabIndex = 0;
            forgalmazodataGridView.CellFormatting += forgalmazodataGridView_CellFormatting;
            forgalmazodataGridView.SelectionChanged += forgalmazodataGridView_SelectionChanged;
            // 
            // forgalmazoNev1
            // 
            forgalmazoNev1.HeaderText = "név";
            forgalmazoNev1.Name = "forgalmazoNev1";
            forgalmazoNev1.SortMode = DataGridViewColumnSortMode.Programmatic;
            forgalmazoNev1.Width = 250;
            // 
            // forgalmazoCim1
            // 
            forgalmazoCim1.HeaderText = "cím";
            forgalmazoCim1.Name = "forgalmazoCim1";
            forgalmazoCim1.SortMode = DataGridViewColumnSortMode.Programmatic;
            forgalmazoCim1.Width = 250;
            // 
            // forgalmazoUrl1
            // 
            forgalmazoUrl1.HeaderText = "url";
            forgalmazoUrl1.Name = "forgalmazoUrl1";
            forgalmazoUrl1.Width = 200;
            // 
            // forgalmazoAdoszam1
            // 
            forgalmazoAdoszam1.HeaderText = "adószám";
            forgalmazoAdoszam1.Name = "forgalmazoAdoszam1";
            forgalmazoAdoszam1.Width = 150;
            // 
            // kategoriakPage
            // 
            kategoriakPage.BackColor = Color.Transparent;
            kategoriakPage.Controls.Add(kategoriadataGridView);
            kategoriakPage.ForeColor = SystemColors.ControlText;
            kategoriakPage.Location = new Point(4, 24);
            kategoriakPage.Name = "kategoriakPage";
            kategoriakPage.Size = new Size(1308, 722);
            kategoriakPage.TabIndex = 3;
            kategoriakPage.Text = "kategóriák (only read)";
            // 
            // kategoriadataGridView
            // 
            kategoriadataGridView.AllowUserToAddRows = false;
            kategoriadataGridView.AllowUserToDeleteRows = false;
            kategoriadataGridView.AllowUserToResizeColumns = false;
            kategoriadataGridView.AllowUserToResizeRows = false;
            kategoriadataGridView.ColumnHeadersHeight = 25;
            kategoriadataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            kategoriadataGridView.Columns.AddRange(new DataGridViewColumn[] { kategoriaNev1 });
            kategoriadataGridView.Dock = DockStyle.Fill;
            kategoriadataGridView.Location = new Point(0, 0);
            kategoriadataGridView.MultiSelect = false;
            kategoriadataGridView.Name = "kategoriadataGridView";
            kategoriadataGridView.ReadOnly = true;
            dataGridViewCellStyle50.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle50.WrapMode = DataGridViewTriState.True;
            kategoriadataGridView.RowsDefaultCellStyle = dataGridViewCellStyle50;
            kategoriadataGridView.RowTemplate.Height = 40;
            kategoriadataGridView.Size = new Size(1308, 722);
            kategoriadataGridView.TabIndex = 0;
            kategoriadataGridView.CellFormatting += kategoriadataGridView_CellFormatting;
            // 
            // kategoriaNev1
            // 
            kategoriaNev1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            kategoriaNev1.HeaderText = "név";
            kategoriaNev1.Name = "kategoriaNev1";
            kategoriaNev1.ReadOnly = true;
            kategoriaNev1.SortMode = DataGridViewColumnSortMode.Programmatic;
            kategoriaNev1.Width = 300;
            // 
            // egysegekPage
            // 
            egysegekPage.Controls.Add(egysegdataGridView);
            egysegekPage.Location = new Point(4, 24);
            egysegekPage.Name = "egysegekPage";
            egysegekPage.Size = new Size(1308, 722);
            egysegekPage.TabIndex = 4;
            egysegekPage.Text = "egységek (only read)";
            egysegekPage.UseVisualStyleBackColor = true;
            // 
            // egysegdataGridView
            // 
            egysegdataGridView.AllowUserToAddRows = false;
            egysegdataGridView.AllowUserToDeleteRows = false;
            egysegdataGridView.AllowUserToResizeColumns = false;
            egysegdataGridView.AllowUserToResizeRows = false;
            egysegdataGridView.ColumnHeadersHeight = 25;
            egysegdataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            egysegdataGridView.Columns.AddRange(new DataGridViewColumn[] { egysegNev1, egysegLeiras1 });
            egysegdataGridView.Dock = DockStyle.Fill;
            egysegdataGridView.Location = new Point(0, 0);
            egysegdataGridView.MultiSelect = false;
            egysegdataGridView.Name = "egysegdataGridView";
            egysegdataGridView.ReadOnly = true;
            egysegdataGridView.RowTemplate.Height = 40;
            egysegdataGridView.ScrollBars = ScrollBars.Vertical;
            egysegdataGridView.Size = new Size(1308, 722);
            egysegdataGridView.TabIndex = 0;
            egysegdataGridView.CellFormatting += egysegdataGridView_CellFormatting;
            // 
            // egysegNev1
            // 
            egysegNev1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            egysegNev1.HeaderText = "név";
            egysegNev1.Name = "egysegNev1";
            egysegNev1.ReadOnly = true;
            egysegNev1.SortMode = DataGridViewColumnSortMode.Programmatic;
            egysegNev1.Width = 200;
            // 
            // egysegLeiras1
            // 
            egysegLeiras1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            egysegLeiras1.HeaderText = "leírás";
            egysegLeiras1.Name = "egysegLeiras1";
            egysegLeiras1.ReadOnly = true;
            egysegLeiras1.SortMode = DataGridViewColumnSortMode.Programmatic;
            egysegLeiras1.Width = 250;
            // 
            // jelolesPage
            // 
            jelolesPage.Controls.Add(construkcion2Lbl);
            jelolesPage.Location = new Point(4, 24);
            jelolesPage.Name = "jelolesPage";
            jelolesPage.Size = new Size(1308, 722);
            jelolesPage.TabIndex = 6;
            jelolesPage.Text = "jelölés";
            jelolesPage.UseVisualStyleBackColor = true;
            // 
            // construkcion2Lbl
            // 
            construkcion2Lbl.AutoSize = true;
            construkcion2Lbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            construkcion2Lbl.ForeColor = Color.Red;
            construkcion2Lbl.Location = new Point(500, 32);
            construkcion2Lbl.Name = "construkcion2Lbl";
            construkcion2Lbl.Size = new Size(286, 21);
            construkcion2Lbl.TabIndex = 1;
            construkcion2Lbl.Text = "Fejlesztés alatt, később valósul meg.";
            // 
            // toplbl
            // 
            toplbl.AutoSize = true;
            toplbl.FlatStyle = FlatStyle.Flat;
            toplbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            toplbl.Location = new Point(490, 10);
            toplbl.Name = "toplbl";
            toplbl.Size = new Size(56, 21);
            toplbl.TabIndex = 2;
            toplbl.Text = "toplbl";
            toplbl.TextAlign = ContentAlignment.TopCenter;
            // 
            // forgalmazoSorbarendezesCbx
            // 
            forgalmazoSorbarendezesCbx.AutoSize = true;
            forgalmazoSorbarendezesCbx.Location = new Point(20, 662);
            forgalmazoSorbarendezesCbx.Name = "forgalmazoSorbarendezesCbx";
            forgalmazoSorbarendezesCbx.Size = new Size(141, 19);
            forgalmazoSorbarendezesCbx.TabIndex = 3;
            forgalmazoSorbarendezesCbx.Tag = " ";
            forgalmazoSorbarendezesCbx.Text = "cégek sorbarendezése";
            forgalmazoSorbarendezesCbx.UseVisualStyleBackColor = true;
            forgalmazoSorbarendezesCbx.CheckedChanged += forgalmazoSorbarendezesCbx_CheckedChanged;
            // 
            // cMainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(1338, 746);
            Controls.Add(toplbl);
            Controls.Add(tabControl);
            Controls.Add(aboutBtn);
            Controls.Add(exitBtn);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "cMainForm";
            Text = "CibusForm";
            Load += cMainForm_Load;
            ((System.ComponentModel.ISupportInitialize)termekdataGridView).EndInit();
            tabControl.ResumeLayout(false);
            termekekPage.ResumeLayout(false);
            termekekPage.PerformLayout();
            gyartokPage.ResumeLayout(false);
            gyartokPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gyartodataGridView).EndInit();
            forgalmazokPage.ResumeLayout(false);
            forgalmazokPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)forgalmazodataGridView).EndInit();
            kategoriakPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kategoriadataGridView).EndInit();
            egysegekPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)egysegdataGridView).EndInit();
            jelolesPage.ResumeLayout(false);
            jelolesPage.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button exitBtn;
        private Button aboutBtn;
        private TabControl tabControl;
        private TabPage termekekPage;
        private TabPage forgalmazokPage;
        private TabPage gyartokPage;
        private TabPage kategoriakPage;
        private DataGridView termekdataGridView;
        private Button termekaddBtn;
        private Button termekdeleteBtn;
        private ToolTip toolTip;
        private TabPage egysegekPage;
        private DataGridView forgalmazodataGridView;
        private DataGridView gyartodataGridView;
        private DataGridView kategoriadataGridView;
        private TabPage jelolesPage;
        private Label construkcion2Lbl;
        private DataGridView egysegdataGridView;
        private DataGridViewTextBoxColumn gyartoNev1;
        private DataGridViewTextBoxColumn gyartoCim1;
        private DataGridViewTextBoxColumn gyartoUrl1;
        private DataGridViewTextBoxColumn gyartoAdoszam1;
        private DataGridViewTextBoxColumn gyartoEngedelyszam1;
        private DataGridViewTextBoxColumn gyartoFelir1;
        private DataGridViewTextBoxColumn forgalmazoNev1;
        private DataGridViewTextBoxColumn forgalmazoCim1;
        private DataGridViewTextBoxColumn forgalmazoUrl1;
        private DataGridViewTextBoxColumn forgalmazoAdoszam1;
        private DataGridViewTextBoxColumn kategoriaNev1;
        private Button gyartoaddBtn;
        private Button gyartominuszBtn;
        private Button forgalmazominuszBtn;
        private Button forgalmazoaddBtn;
        private Label toplbl;
        private DataGridViewTextBoxColumn egysegNev1;
        private DataGridViewTextBoxColumn egysegLeiras1;
        private DataGridViewTextBoxColumn Neve;
        private DataGridViewTextBoxColumn neveShort;
        private DataGridViewTextBoxColumn JogszabalyiNeve;
        private DataGridViewTextBoxColumn egysegNeve;
        private DataGridViewTextBoxColumn image;
        private DataGridViewTextBoxColumn forgalmazoNev;
        private DataGridViewTextBoxColumn gyartoNev;
        private DataGridViewTextBoxColumn kategoriaNev;
        private DataGridViewTextBoxColumn jelolesNev;
        private DataGridViewTextBoxColumn logisztikaAFA;
        private DataGridViewTextBoxColumn jeloles;
        private DataGridViewTextBoxColumn id;
        private CheckBox gyartoSorbarendezesCbx;
        private CheckBox termekSorbarendezesCbx;
        private CheckBox kategoriaSorbarendezesCbx;
        private CheckBox forgalmazoSorbarendezesCbx;
    }
}
