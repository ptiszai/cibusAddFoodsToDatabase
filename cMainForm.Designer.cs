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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cMainForm));
            termekdataGridView = new DataGridView();
            Neve = new DataGridViewTextBoxColumn();
            neveShort = new DataGridViewTextBoxColumn();
            gyartoNev = new DataGridViewTextBoxColumn();
            image = new DataGridViewImageColumn();
            id = new DataGridViewTextBoxColumn();
            exitBtn = new Button();
            aboutBtn = new Button();
            tabControl1 = new TabControl();
            termekekPage = new TabPage();
            termekdeleteBtn = new Button();
            termekmodifyBtn = new Button();
            termekaddBtn = new Button();
            forgalmazokPage = new TabPage();
            gyartokPage = new TabPage();
            kategoriakPage = new TabPage();
            toolTip = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)termekdataGridView).BeginInit();
            tabControl1.SuspendLayout();
            termekekPage.SuspendLayout();
            SuspendLayout();
            // 
            // termekdataGridView
            // 
            termekdataGridView.AllowUserToAddRows = false;
            termekdataGridView.AllowUserToResizeColumns = false;
            termekdataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = SystemColors.Info;
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            termekdataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            termekdataGridView.BorderStyle = BorderStyle.Fixed3D;
            termekdataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            termekdataGridView.Columns.AddRange(new DataGridViewColumn[] { Neve, neveShort, gyartoNev, image, id });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            termekdataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            termekdataGridView.Location = new Point(5, 5);
            termekdataGridView.MultiSelect = false;
            termekdataGridView.Name = "termekdataGridView";
            termekdataGridView.Size = new Size(1297, 630);
            termekdataGridView.TabIndex = 0;
            termekdataGridView.CellFormatting += termekdataGridView_CellFormatting;
            // 
            // Neve
            // 
            Neve.DataPropertyName = "Neve";
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.WindowText;
            Neve.DefaultCellStyle = dataGridViewCellStyle2;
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
            // gyartoNev
            // 
            gyartoNev.DataPropertyName = "cgyarto.neve";
            gyartoNev.HeaderText = "gyártó neve";
            gyartoNev.Name = "gyartoNev";
            gyartoNev.SortMode = DataGridViewColumnSortMode.Programmatic;
            gyartoNev.Width = 128;
            // 
            // image
            // 
            image.HeaderText = "image";
            image.Name = "image";
            image.Visible = false;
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
            forgalmazokPage.Location = new Point(4, 24);
            forgalmazokPage.Name = "forgalmazokPage";
            forgalmazokPage.Padding = new Padding(3);
            forgalmazokPage.Size = new Size(1308, 678);
            forgalmazokPage.TabIndex = 1;
            forgalmazokPage.Text = "forgalmazók";
            forgalmazokPage.UseVisualStyleBackColor = true;
            // 
            // gyartokPage
            // 
            gyartokPage.Location = new Point(4, 24);
            gyartokPage.Name = "gyartokPage";
            gyartokPage.Size = new Size(1308, 678);
            gyartokPage.TabIndex = 2;
            gyartokPage.Text = "gyártók";
            gyartokPage.UseVisualStyleBackColor = true;
            // 
            // kategoriakPage
            // 
            kategoriakPage.Location = new Point(4, 24);
            kategoriakPage.Name = "kategoriakPage";
            kategoriakPage.Size = new Size(1308, 678);
            kategoriakPage.TabIndex = 3;
            kategoriakPage.Text = "kategóriák";
            kategoriakPage.UseVisualStyleBackColor = true;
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
        private DataGridViewTextBoxColumn Neve;
        private DataGridViewTextBoxColumn neveShort;
        private DataGridViewTextBoxColumn gyartoNev;
        private DataGridViewImageColumn image;
        private DataGridViewTextBoxColumn id;
    }
}
