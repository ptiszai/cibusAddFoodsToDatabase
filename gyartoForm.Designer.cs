namespace cibusAddFoodsToDatabase
{
    partial class gyartoForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(gyartoForm));
            gyartogrpBx = new GroupBox();
            gyartoFelirtextBx = new TextBox();
            gyartoEngedelyszamtextBx = new TextBox();
            gyartoAdoszamtextBx = new TextBox();
            gyartoNev0lbl = new Label();
            gyartoFelirlbl = new Label();
            label1 = new Label();
            gyartoEngedelyszamlbl = new Label();
            gyartoNevchecklbl = new Label();
            gyartoNevcheckbtn = new Button();
            gyartoURLlbl = new Label();
            gyartoURLtextBx = new TextBox();
            gyartoCimlbl = new Label();
            gyartoCimtextBx = new TextBox();
            gyartoAdoszamlbl = new Label();
            gyartoNevtextBx = new TextBox();
            gyartoNevlbl = new Label();
            exitbtn = new Button();
            savebtn = new Button();
            modificationbtn = new Button();
            gyartogrpBx.SuspendLayout();
            SuspendLayout();
            // 
            // gyartogrpBx
            // 
            gyartogrpBx.Controls.Add(gyartoFelirtextBx);
            gyartogrpBx.Controls.Add(gyartoEngedelyszamtextBx);
            gyartogrpBx.Controls.Add(gyartoAdoszamtextBx);
            gyartogrpBx.Controls.Add(gyartoNev0lbl);
            gyartogrpBx.Controls.Add(gyartoFelirlbl);
            gyartogrpBx.Controls.Add(label1);
            gyartogrpBx.Controls.Add(gyartoEngedelyszamlbl);
            gyartogrpBx.Controls.Add(gyartoNevchecklbl);
            gyartogrpBx.Controls.Add(gyartoNevcheckbtn);
            gyartogrpBx.Controls.Add(gyartoURLlbl);
            gyartogrpBx.Controls.Add(gyartoURLtextBx);
            gyartogrpBx.Controls.Add(gyartoCimlbl);
            gyartogrpBx.Controls.Add(gyartoCimtextBx);
            gyartogrpBx.Controls.Add(gyartoAdoszamlbl);
            gyartogrpBx.Controls.Add(gyartoNevtextBx);
            gyartogrpBx.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            gyartogrpBx.ForeColor = SystemColors.HotTrack;
            gyartogrpBx.Location = new Point(5, 20);
            gyartogrpBx.Name = "gyartogrpBx";
            gyartogrpBx.Size = new Size(682, 290);
            gyartogrpBx.TabIndex = 0;
            gyartogrpBx.TabStop = false;
            gyartogrpBx.Text = "Gyártó cég hozzáadása az adatbázishoz";
            // 
            // gyartoFelirtextBx
            // 
            gyartoFelirtextBx.BorderStyle = BorderStyle.FixedSingle;
            gyartoFelirtextBx.Location = new Point(185, 233);
            gyartoFelirtextBx.Name = "gyartoFelirtextBx";
            gyartoFelirtextBx.Size = new Size(380, 27);
            gyartoFelirtextBx.TabIndex = 6;
            gyartoFelirtextBx.KeyPress += textBx_KeyPress;
            // 
            // gyartoEngedelyszamtextBx
            // 
            gyartoEngedelyszamtextBx.BorderStyle = BorderStyle.FixedSingle;
            gyartoEngedelyszamtextBx.Location = new Point(185, 197);
            gyartoEngedelyszamtextBx.Name = "gyartoEngedelyszamtextBx";
            gyartoEngedelyszamtextBx.Size = new Size(380, 27);
            gyartoEngedelyszamtextBx.TabIndex = 5;
            gyartoEngedelyszamtextBx.KeyPress += textBx_KeyPress;
            // 
            // gyartoAdoszamtextBx
            // 
            gyartoAdoszamtextBx.BorderStyle = BorderStyle.FixedSingle;
            gyartoAdoszamtextBx.Location = new Point(185, 164);
            gyartoAdoszamtextBx.Name = "gyartoAdoszamtextBx";
            gyartoAdoszamtextBx.Size = new Size(380, 27);
            gyartoAdoszamtextBx.TabIndex = 4;
            gyartoAdoszamtextBx.KeyPress += textBx_KeyPress;
            // 
            // gyartoNev0lbl
            // 
            gyartoNev0lbl.AutoSize = true;
            gyartoNev0lbl.ForeColor = SystemColors.ControlText;
            gyartoNev0lbl.Location = new Point(20, 70);
            gyartoNev0lbl.Name = "gyartoNev0lbl";
            gyartoNev0lbl.Size = new Size(49, 20);
            gyartoNev0lbl.TabIndex = 23;
            gyartoNev0lbl.Text = "Neve:";
            // 
            // gyartoFelirlbl
            // 
            gyartoFelirlbl.AutoSize = true;
            gyartoFelirlbl.ForeColor = SystemColors.ControlText;
            gyartoFelirlbl.Location = new Point(20, 233);
            gyartoFelirlbl.Name = "gyartoFelirlbl";
            gyartoFelirlbl.Size = new Size(52, 20);
            gyartoFelirlbl.TabIndex = 17;
            gyartoFelirlbl.Text = "FELIR:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(185, 47);
            label1.Name = "label1";
            label1.Size = new Size(205, 15);
            label1.TabIndex = 16;
            label1.Text = "Kötelező megadni a gyártó cég nevét.";
            // 
            // gyartoEngedelyszamlbl
            // 
            gyartoEngedelyszamlbl.AutoSize = true;
            gyartoEngedelyszamlbl.ForeColor = SystemColors.ControlText;
            gyartoEngedelyszamlbl.Location = new Point(20, 199);
            gyartoEngedelyszamlbl.Name = "gyartoEngedelyszamlbl";
            gyartoEngedelyszamlbl.Size = new Size(112, 20);
            gyartoEngedelyszamlbl.TabIndex = 10;
            gyartoEngedelyszamlbl.Text = "Engedélyszám:";
            // 
            // gyartoNevchecklbl
            // 
            gyartoNevchecklbl.AutoSize = true;
            gyartoNevchecklbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            gyartoNevchecklbl.ForeColor = SystemColors.ControlText;
            gyartoNevchecklbl.Location = new Point(620, 75);
            gyartoNevchecklbl.Name = "gyartoNevchecklbl";
            gyartoNevchecklbl.Size = new Size(23, 17);
            gyartoNevchecklbl.TabIndex = 10;
            gyartoNevchecklbl.Text = "---";
            // 
            // gyartoNevcheckbtn
            // 
            gyartoNevcheckbtn.Image = (Image)resources.GetObject("gyartoNevcheckbtn.Image");
            gyartoNevcheckbtn.Location = new Point(580, 64);
            gyartoNevcheckbtn.Name = "gyartoNevcheckbtn";
            gyartoNevcheckbtn.Size = new Size(32, 32);
            gyartoNevcheckbtn.TabIndex = 9;
            gyartoNevcheckbtn.UseVisualStyleBackColor = true;
            gyartoNevcheckbtn.Click += gyartoNevcheckbtn_Click;
            // 
            // gyartoURLlbl
            // 
            gyartoURLlbl.AutoSize = true;
            gyartoURLlbl.ForeColor = SystemColors.ControlText;
            gyartoURLlbl.Location = new Point(20, 134);
            gyartoURLlbl.Name = "gyartoURLlbl";
            gyartoURLlbl.Size = new Size(42, 20);
            gyartoURLlbl.TabIndex = 5;
            gyartoURLlbl.Text = "URL:";
            // 
            // gyartoURLtextBx
            // 
            gyartoURLtextBx.BorderStyle = BorderStyle.FixedSingle;
            gyartoURLtextBx.Location = new Point(185, 131);
            gyartoURLtextBx.Name = "gyartoURLtextBx";
            gyartoURLtextBx.Size = new Size(380, 27);
            gyartoURLtextBx.TabIndex = 3;
            gyartoURLtextBx.KeyPress += textBx_KeyPress;
            // 
            // gyartoCimlbl
            // 
            gyartoCimlbl.AutoSize = true;
            gyartoCimlbl.ForeColor = SystemColors.ControlText;
            gyartoCimlbl.Location = new Point(20, 98);
            gyartoCimlbl.Name = "gyartoCimlbl";
            gyartoCimlbl.Size = new Size(40, 20);
            gyartoCimlbl.TabIndex = 3;
            gyartoCimlbl.Text = "Cím:";
            // 
            // gyartoCimtextBx
            // 
            gyartoCimtextBx.BorderStyle = BorderStyle.FixedSingle;
            gyartoCimtextBx.Location = new Point(185, 98);
            gyartoCimtextBx.Name = "gyartoCimtextBx";
            gyartoCimtextBx.Size = new Size(380, 27);
            gyartoCimtextBx.TabIndex = 2;
            gyartoCimtextBx.KeyPress += textBx_KeyPress;
            // 
            // gyartoAdoszamlbl
            // 
            gyartoAdoszamlbl.AutoSize = true;
            gyartoAdoszamlbl.ForeColor = SystemColors.ControlText;
            gyartoAdoszamlbl.Location = new Point(20, 170);
            gyartoAdoszamlbl.Name = "gyartoAdoszamlbl";
            gyartoAdoszamlbl.Size = new Size(75, 20);
            gyartoAdoszamlbl.TabIndex = 8;
            gyartoAdoszamlbl.Text = "adószám:";
            // 
            // gyartoNevtextBx
            // 
            gyartoNevtextBx.BackColor = Color.MistyRose;
            gyartoNevtextBx.BorderStyle = BorderStyle.FixedSingle;
            gyartoNevtextBx.Location = new Point(185, 65);
            gyartoNevtextBx.Name = "gyartoNevtextBx";
            gyartoNevtextBx.Size = new Size(380, 27);
            gyartoNevtextBx.TabIndex = 1;
            gyartoNevtextBx.KeyPress += textBx_KeyPress;
            // 
            // gyartoNevlbl
            // 
            gyartoNevlbl.AutoSize = true;
            gyartoNevlbl.ForeColor = SystemColors.ControlText;
            gyartoNevlbl.Location = new Point(20, 65);
            gyartoNevlbl.Name = "gyartoNevlbl";
            gyartoNevlbl.Size = new Size(99, 20);
            gyartoNevlbl.TabIndex = 1;
            gyartoNevlbl.Text = "Megnevezés:";
            // 
            // exitbtn
            // 
            exitbtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            exitbtn.Location = new Point(612, 329);
            exitbtn.Name = "exitbtn";
            exitbtn.Size = new Size(75, 25);
            exitbtn.TabIndex = 8;
            exitbtn.Text = "kilép";
            exitbtn.UseVisualStyleBackColor = true;
            exitbtn.Click += exitbtn_Click;
            // 
            // savebtn
            // 
            savebtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            savebtn.ForeColor = Color.Red;
            savebtn.Location = new Point(531, 329);
            savebtn.Name = "savebtn";
            savebtn.Size = new Size(75, 25);
            savebtn.TabIndex = 7;
            savebtn.Text = "mentés";
            savebtn.UseVisualStyleBackColor = true;
            savebtn.Click += savebtn_Click;
            // 
            // modificationbtn
            // 
            modificationbtn.Enabled = false;
            modificationbtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            modificationbtn.ForeColor = Color.DarkRed;
            modificationbtn.Location = new Point(435, 329);
            modificationbtn.Name = "modificationbtn";
            modificationbtn.Size = new Size(90, 25);
            modificationbtn.TabIndex = 17;
            modificationbtn.Text = "módosítás";
            modificationbtn.UseVisualStyleBackColor = true;
            modificationbtn.Click += modificationbtn_Click;
            // 
            // gyartoForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(693, 376);
            Controls.Add(modificationbtn);
            Controls.Add(savebtn);
            Controls.Add(exitbtn);
            Controls.Add(gyartogrpBx);
            Name = "gyartoForm";
            Text = "gyártó";
            Load += gyartoForm_Load;
            gyartogrpBx.ResumeLayout(false);
            gyartogrpBx.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gyartogrpBx;
        private Label gyartoNevlbl;
        private TextBox gyartoNevtextBx;
        private Label gyartoCimlbl;
        private TextBox gyartoCimtextBx;
        private Label gyartoURLlbl;
        private TextBox gyartoURLtextBx;
        private Button gyartoNevcheckbtn;
        private Label gyartoNevchecklbl;
        private Label gyartoAdoszamlbl;
        private Label gyartoEngedelyszamlbl;
        private Button exitbtn;
        private Button savebtn;
        private Label label1;
        private Label gyartoFelirlbl;
        private Label gyartoNev0lbl;
        private TextBox gyartoAdoszamtextBx;
        private TextBox gyartoEngedelyszamtextBx;
        private TextBox gyartoFelirtextBx;
        private Button modificationbtn;
    }
}