namespace cibusAddFoodsToDatabase
{
    partial class imageForm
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
            modificationbtn = new Button();
            savebtn = new Button();
            exitbtn = new Button();
            label1 = new Label();
            termekNevlbl = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // modificationbtn
            // 
            modificationbtn.Enabled = false;
            modificationbtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            modificationbtn.ForeColor = Color.DarkRed;
            modificationbtn.Location = new Point(325, 365);
            modificationbtn.Name = "modificationbtn";
            modificationbtn.Size = new Size(90, 25);
            modificationbtn.TabIndex = 19;
            modificationbtn.Text = "feltöltés";
            modificationbtn.UseVisualStyleBackColor = true;
            // 
            // savebtn
            // 
            savebtn.Enabled = false;
            savebtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            savebtn.ForeColor = Color.Red;
            savebtn.Location = new Point(420, 365);
            savebtn.Name = "savebtn";
            savebtn.Size = new Size(75, 25);
            savebtn.TabIndex = 20;
            savebtn.Text = "mentés";
            savebtn.UseVisualStyleBackColor = true;
            // 
            // exitbtn
            // 
            exitbtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            exitbtn.Location = new Point(501, 365);
            exitbtn.Name = "exitbtn";
            exitbtn.Size = new Size(75, 25);
            exitbtn.TabIndex = 21;
            exitbtn.Text = "kilép";
            exitbtn.UseVisualStyleBackColor = true;
            exitbtn.Click += exitbtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
            label1.Location = new Point(293, 33);
            label1.Name = "label1";
            label1.Size = new Size(72, 15);
            label1.TabIndex = 22;
            label1.Text = "termék neve";
            // 
            // termekNevlbl
            // 
            termekNevlbl.AutoSize = true;
            termekNevlbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            termekNevlbl.ForeColor = Color.Red;
            termekNevlbl.Location = new Point(293, 66);
            termekNevlbl.Name = "termekNevlbl";
            termekNevlbl.Size = new Size(52, 21);
            termekNevlbl.TabIndex = 23;
            termekNevlbl.Text = "-------";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label2.Location = new Point(81, 115);
            label2.Name = "label2";
            label2.Size = new Size(470, 84);
            label2.TabIndex = 24;
            label2.Text = "Képfeltöltés fejlesztés alatt van.\r\nNem mindegy  a kép nagysága, mert az adatbázis mérete nőni fog,\r\nés egy idő után belassul a kommunikáció..\r\nUtólag is feltöhető lesz a termékhez tartozó kép. ";
            // 
            // imageForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(592, 399);
            Controls.Add(label2);
            Controls.Add(termekNevlbl);
            Controls.Add(label1);
            Controls.Add(modificationbtn);
            Controls.Add(savebtn);
            Controls.Add(exitbtn);
            Name = "imageForm";
            Text = "Kép nézet és feltöltés.";
            Load += imageForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button modificationbtn;
        private Button savebtn;
        private Button exitbtn;
        private Label label1;
        private Label termekNevlbl;
        private Label label2;
    }
}