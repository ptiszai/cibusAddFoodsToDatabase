namespace cibusAddFoodsToDatabase
{
    partial class termekForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(termekForm));
            termekgrpBx = new GroupBox();
            termekforraslinklbl = new Label();
            termekforraslinktextBx = new TextBox();
            volumenlbl = new Label();
            volumentxtBx = new TextBox();
            egysegNevcbb = new ComboBox();
            egyseglbl = new Label();
            kategoriaNevcbb = new ComboBox();
            kategorialbl = new Label();
            label1 = new Label();
            info1lbl = new Label();
            forgalmazoNevcbb = new ComboBox();
            forgalmazoNevlbl = new Label();
            gyartoNevcbb = new ComboBox();
            gyartoNevlbl = new Label();
            termekNevchecklbl = new Label();
            termekNevcheckbtn = new Button();
            termekJogszabalyilbl = new Label();
            termekJogszabalyitextBx = new TextBox();
            termekShortnamelbl = new Label();
            termekShortnametextBx = new TextBox();
            termekNevlbl = new Label();
            termekNevtextBx = new TextBox();
            exitbtn = new Button();
            savebtn = new Button();
            modificationbtn = new Button();
            toolTip = new ToolTip(components);
            termekgrpBx.SuspendLayout();
            SuspendLayout();
            // 
            // termekgrpBx
            // 
            termekgrpBx.Controls.Add(termekforraslinklbl);
            termekgrpBx.Controls.Add(termekforraslinktextBx);
            termekgrpBx.Controls.Add(volumenlbl);
            termekgrpBx.Controls.Add(volumentxtBx);
            termekgrpBx.Controls.Add(egysegNevcbb);
            termekgrpBx.Controls.Add(egyseglbl);
            termekgrpBx.Controls.Add(kategoriaNevcbb);
            termekgrpBx.Controls.Add(kategorialbl);
            termekgrpBx.Controls.Add(label1);
            termekgrpBx.Controls.Add(info1lbl);
            termekgrpBx.Controls.Add(forgalmazoNevcbb);
            termekgrpBx.Controls.Add(forgalmazoNevlbl);
            termekgrpBx.Controls.Add(gyartoNevcbb);
            termekgrpBx.Controls.Add(gyartoNevlbl);
            termekgrpBx.Controls.Add(termekNevchecklbl);
            termekgrpBx.Controls.Add(termekNevcheckbtn);
            termekgrpBx.Controls.Add(termekJogszabalyilbl);
            termekgrpBx.Controls.Add(termekJogszabalyitextBx);
            termekgrpBx.Controls.Add(termekShortnamelbl);
            termekgrpBx.Controls.Add(termekShortnametextBx);
            termekgrpBx.Controls.Add(termekNevlbl);
            termekgrpBx.Controls.Add(termekNevtextBx);
            termekgrpBx.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            termekgrpBx.ForeColor = SystemColors.HotTrack;
            termekgrpBx.Location = new Point(5, 23);
            termekgrpBx.Name = "termekgrpBx";
            termekgrpBx.Size = new Size(679, 478);
            termekgrpBx.TabIndex = 0;
            termekgrpBx.TabStop = false;
            termekgrpBx.Text = "Termék hozzádása az adatbázishoz";
            // 
            // termekforraslinklbl
            // 
            termekforraslinklbl.AutoSize = true;
            termekforraslinklbl.ForeColor = SystemColors.ControlText;
            termekforraslinklbl.Location = new Point(20, 376);
            termekforraslinklbl.Name = "termekforraslinklbl";
            termekforraslinklbl.Size = new Size(90, 20);
            termekforraslinklbl.TabIndex = 25;
            termekforraslinklbl.Text = "Forrás URL:";
            // 
            // termekforraslinktextBx
            // 
            termekforraslinktextBx.Location = new Point(185, 376);
            termekforraslinktextBx.Name = "termekforraslinktextBx";
            termekforraslinktextBx.Size = new Size(380, 27);
            termekforraslinktextBx.TabIndex = 4;
            termekforraslinktextBx.KeyPress += textBx_KeyPress;
            // 
            // volumenlbl
            // 
            volumenlbl.AutoSize = true;
            volumenlbl.ForeColor = SystemColors.ControlText;
            volumenlbl.Location = new Point(20, 185);
            volumenlbl.Name = "volumenlbl";
            volumenlbl.Size = new Size(89, 20);
            volumenlbl.TabIndex = 23;
            volumenlbl.Text = "Mennyiség:";
            // 
            // volumentxtBx
            // 
            volumentxtBx.Location = new Point(185, 185);
            volumentxtBx.Name = "volumentxtBx";
            volumentxtBx.Size = new Size(380, 27);
            volumentxtBx.TabIndex = 3;
            volumentxtBx.KeyPress += textBx_KeyPress;
            // 
            // egysegNevcbb
            // 
            egysegNevcbb.DropDownStyle = ComboBoxStyle.DropDownList;
            egysegNevcbb.FlatStyle = FlatStyle.Flat;
            egysegNevcbb.FormattingEnabled = true;
            egysegNevcbb.Location = new Point(185, 222);
            egysegNevcbb.Name = "egysegNevcbb";
            egysegNevcbb.Size = new Size(395, 28);
            egysegNevcbb.TabIndex = 6;
            // 
            // egyseglbl
            // 
            egyseglbl.AutoSize = true;
            egyseglbl.ForeColor = SystemColors.ControlText;
            egyseglbl.Location = new Point(20, 222);
            egyseglbl.Name = "egyseglbl";
            egyseglbl.Size = new Size(62, 20);
            egyseglbl.TabIndex = 19;
            egyseglbl.Text = "Egység:";
            // 
            // kategoriaNevcbb
            // 
            kategoriaNevcbb.DropDownStyle = ComboBoxStyle.DropDownList;
            kategoriaNevcbb.FlatStyle = FlatStyle.Flat;
            kategoriaNevcbb.FormattingEnabled = true;
            kategoriaNevcbb.Location = new Point(185, 338);
            kategoriaNevcbb.Name = "kategoriaNevcbb";
            kategoriaNevcbb.Size = new Size(395, 28);
            kategoriaNevcbb.TabIndex = 5;
            kategoriaNevcbb.SelectedIndexChanged += kategoriaNevcbb_SelectedIndexChanged;
            // 
            // kategorialbl
            // 
            kategorialbl.AutoSize = true;
            kategorialbl.ForeColor = SystemColors.ControlText;
            kategorialbl.Location = new Point(20, 338);
            kategorialbl.Name = "kategorialbl";
            kategorialbl.Size = new Size(81, 20);
            kategorialbl.TabIndex = 17;
            kategorialbl.Text = "Kategória:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(185, 53);
            label1.Name = "label1";
            label1.Size = new Size(186, 15);
            label1.TabIndex = 16;
            label1.Text = "Kötelező megadni a termék nevét.";
            // 
            // info1lbl
            // 
            info1lbl.AutoSize = true;
            info1lbl.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
            info1lbl.ForeColor = Color.Red;
            info1lbl.Location = new Point(25, 442);
            info1lbl.Name = "info1lbl";
            info1lbl.Size = new Size(573, 15);
            info1lbl.TabIndex = 15;
            info1lbl.Text = "Új gyártó vagy a forgalmazó cég, akkor a gyártó vagy a forgalmazó tabulátornál az adatbásisba be kell rakni.";
            // 
            // forgalmazoNevcbb
            // 
            forgalmazoNevcbb.DropDownStyle = ComboBoxStyle.DropDownList;
            forgalmazoNevcbb.FlatStyle = FlatStyle.Flat;
            forgalmazoNevcbb.FormattingEnabled = true;
            forgalmazoNevcbb.Location = new Point(185, 261);
            forgalmazoNevcbb.Name = "forgalmazoNevcbb";
            forgalmazoNevcbb.Size = new Size(395, 28);
            forgalmazoNevcbb.TabIndex = 4;
            // 
            // forgalmazoNevlbl
            // 
            forgalmazoNevlbl.AutoSize = true;
            forgalmazoNevlbl.ForeColor = SystemColors.ControlText;
            forgalmazoNevlbl.Location = new Point(20, 264);
            forgalmazoNevlbl.Name = "forgalmazoNevlbl";
            forgalmazoNevlbl.Size = new Size(160, 20);
            forgalmazoNevlbl.TabIndex = 10;
            forgalmazoNevlbl.Text = "Forgalmazó cég neve:";
            // 
            // gyartoNevcbb
            // 
            gyartoNevcbb.DropDownStyle = ComboBoxStyle.DropDownList;
            gyartoNevcbb.FlatStyle = FlatStyle.Flat;
            gyartoNevcbb.FormattingEnabled = true;
            gyartoNevcbb.Location = new Point(185, 299);
            gyartoNevcbb.Name = "gyartoNevcbb";
            gyartoNevcbb.Size = new Size(395, 28);
            gyartoNevcbb.TabIndex = 3;
            // 
            // gyartoNevlbl
            // 
            gyartoNevlbl.AutoSize = true;
            gyartoNevlbl.ForeColor = SystemColors.ControlText;
            gyartoNevlbl.Location = new Point(20, 299);
            gyartoNevlbl.Name = "gyartoNevlbl";
            gyartoNevlbl.Size = new Size(126, 20);
            gyartoNevlbl.TabIndex = 8;
            gyartoNevlbl.Text = "Gyártó cég neve:";
            // 
            // termekNevchecklbl
            // 
            termekNevchecklbl.AutoSize = true;
            termekNevchecklbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            termekNevchecklbl.ForeColor = SystemColors.ControlText;
            termekNevchecklbl.Location = new Point(620, 85);
            termekNevchecklbl.Name = "termekNevchecklbl";
            termekNevchecklbl.Size = new Size(23, 17);
            termekNevchecklbl.TabIndex = 7;
            termekNevchecklbl.Text = "---";
            // 
            // termekNevcheckbtn
            // 
            termekNevcheckbtn.Image = (Image)resources.GetObject("termekNevcheckbtn.Image");
            termekNevcheckbtn.Location = new Point(580, 73);
            termekNevcheckbtn.Name = "termekNevcheckbtn";
            termekNevcheckbtn.Size = new Size(32, 36);
            termekNevcheckbtn.TabIndex = 6;
            termekNevcheckbtn.UseVisualStyleBackColor = true;
            termekNevcheckbtn.Click += termekNevcheckbtn_Click;
            // 
            // termekJogszabalyilbl
            // 
            termekJogszabalyilbl.AutoSize = true;
            termekJogszabalyilbl.ForeColor = SystemColors.ControlText;
            termekJogszabalyilbl.Location = new Point(20, 148);
            termekJogszabalyilbl.Name = "termekJogszabalyilbl";
            termekJogszabalyilbl.Size = new Size(122, 20);
            termekJogszabalyilbl.TabIndex = 5;
            termekJogszabalyilbl.Text = "Jogszabályi név:";
            termekJogszabalyilbl.Visible = false;
            // 
            // termekJogszabalyitextBx
            // 
            termekJogszabalyitextBx.Location = new Point(185, 148);
            termekJogszabalyitextBx.Name = "termekJogszabalyitextBx";
            termekJogszabalyitextBx.Size = new Size(380, 27);
            termekJogszabalyitextBx.TabIndex = 2;
            termekJogszabalyitextBx.Visible = false;
            termekJogszabalyitextBx.KeyPress += textBx_KeyPress;
            // 
            // termekShortnamelbl
            // 
            termekShortnamelbl.AutoSize = true;
            termekShortnamelbl.ForeColor = SystemColors.ControlText;
            termekShortnamelbl.Location = new Point(20, 111);
            termekShortnamelbl.Name = "termekShortnamelbl";
            termekShortnamelbl.Size = new Size(90, 20);
            termekShortnamelbl.TabIndex = 3;
            termekShortnamelbl.Text = "Rövid neve:";
            // 
            // termekShortnametextBx
            // 
            termekShortnametextBx.Location = new Point(185, 111);
            termekShortnametextBx.Name = "termekShortnametextBx";
            termekShortnametextBx.Size = new Size(380, 27);
            termekShortnametextBx.TabIndex = 1;
            termekShortnametextBx.KeyPress += textBx_KeyPress;
            // 
            // termekNevlbl
            // 
            termekNevlbl.AutoSize = true;
            termekNevlbl.ForeColor = SystemColors.ControlText;
            termekNevlbl.Location = new Point(20, 74);
            termekNevlbl.Name = "termekNevlbl";
            termekNevlbl.Size = new Size(99, 20);
            termekNevlbl.TabIndex = 1;
            termekNevlbl.Text = "Megnevezés:";
            // 
            // termekNevtextBx
            // 
            termekNevtextBx.BackColor = Color.MistyRose;
            termekNevtextBx.Location = new Point(185, 74);
            termekNevtextBx.Name = "termekNevtextBx";
            termekNevtextBx.Size = new Size(380, 27);
            termekNevtextBx.TabIndex = 0;
            termekNevtextBx.KeyPress += textBx_KeyPress;
            // 
            // exitbtn
            // 
            exitbtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            exitbtn.Location = new Point(609, 508);
            exitbtn.Name = "exitbtn";
            exitbtn.Size = new Size(75, 28);
            exitbtn.TabIndex = 1;
            exitbtn.Text = "kilép";
            exitbtn.UseVisualStyleBackColor = true;
            exitbtn.Click += exitbtn_Click;
            // 
            // savebtn
            // 
            savebtn.Enabled = false;
            savebtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            savebtn.ForeColor = Color.Red;
            savebtn.Location = new Point(528, 508);
            savebtn.Name = "savebtn";
            savebtn.Size = new Size(75, 28);
            savebtn.TabIndex = 2;
            savebtn.Text = "mentés";
            savebtn.UseVisualStyleBackColor = true;
            savebtn.Click += savebtn_Click;
            // 
            // modificationbtn
            // 
            modificationbtn.Enabled = false;
            modificationbtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            modificationbtn.ForeColor = Color.DarkRed;
            modificationbtn.Location = new Point(432, 508);
            modificationbtn.Name = "modificationbtn";
            modificationbtn.Size = new Size(90, 28);
            modificationbtn.TabIndex = 22;
            modificationbtn.Text = "módosítás";
            modificationbtn.UseVisualStyleBackColor = true;
            modificationbtn.Click += modificationbtn_Click;
            // 
            // termekForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(697, 583);
            Controls.Add(modificationbtn);
            Controls.Add(savebtn);
            Controls.Add(exitbtn);
            Controls.Add(termekgrpBx);
            Name = "termekForm";
            Text = "termék";
            Load += termekForm_Load;
            termekgrpBx.ResumeLayout(false);
            termekgrpBx.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox termekgrpBx;
        private Label termekNevlbl;
        private TextBox termekNevtextBx;
        private Label termekShortnamelbl;
        private TextBox termekShortnametextBx;
        private Label termekJogszabalyilbl;
        private TextBox termekJogszabalyitextBx;
        private Button termekNevcheckbtn;
        private Label termekNevchecklbl;
        private Label gyartoNevlbl;
        private ComboBox gyartoNevcbb;
        private ComboBox forgalmazoNevcbb;
        private Label forgalmazoNevlbl;
        private Button exitbtn;
        private Button savebtn;
        private Label info1lbl;
        private Label label1;
        private ComboBox kategoriaNevcbb;
        private Label kategorialbl;
        private ComboBox egysegNevcbb;
        private Label egyseglbl;
        private Button modificationbtn;
        private ToolTip toolTip;
        private TextBox volumentxtBx;
        private Label volumenlbl;
        private Label termekforraslinklbl;
        private TextBox termekforraslinktextBx;
    }
}