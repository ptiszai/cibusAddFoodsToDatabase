namespace cibusAddFoodsToDatabase
{
    partial class cLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cLogin));
            pw_groupBox = new GroupBox();
            label1 = new Label();
            LUsername_textBox = new TextBox();
            username_lbl = new Label();
            pictureBox1 = new PictureBox();
            LPWD_visible_checkBox = new CheckBox();
            LExit_btn = new Button();
            Llogin_btn = new Button();
            LPassword_textBox = new TextBox();
            pw_groupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pw_groupBox
            // 
            pw_groupBox.Controls.Add(label1);
            pw_groupBox.Controls.Add(LUsername_textBox);
            pw_groupBox.Controls.Add(username_lbl);
            pw_groupBox.Controls.Add(pictureBox1);
            pw_groupBox.Controls.Add(LPWD_visible_checkBox);
            pw_groupBox.Controls.Add(LExit_btn);
            pw_groupBox.Controls.Add(Llogin_btn);
            pw_groupBox.Controls.Add(LPassword_textBox);
            pw_groupBox.Font = new Font("Microsoft Sans Serif", 9.75F);
            pw_groupBox.Location = new Point(13, 13);
            pw_groupBox.Margin = new Padding(4);
            pw_groupBox.Name = "pw_groupBox";
            pw_groupBox.Padding = new Padding(4);
            pw_groupBox.Size = new Size(368, 154);
            pw_groupBox.TabIndex = 1;
            pw_groupBox.TabStop = false;
            pw_groupBox.Text = "Login";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ImeMode = ImeMode.NoControl;
            label1.Location = new Point(153, 78);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(49, 16);
            label1.TabIndex = 28;
            label1.Text = "Jelszó:";
            // 
            // LUsername_textBox
            // 
            LUsername_textBox.Font = new Font("Microsoft Sans Serif", 9.75F);
            LUsername_textBox.Location = new Point(210, 33);
            LUsername_textBox.Margin = new Padding(4);
            LUsername_textBox.MaxLength = 12;
            LUsername_textBox.Name = "LUsername_textBox";
            LUsername_textBox.Size = new Size(150, 22);
            LUsername_textBox.TabIndex = 1;
            // 
            // username_lbl
            // 
            username_lbl.AutoSize = true;
            username_lbl.ImeMode = ImeMode.NoControl;
            username_lbl.Location = new Point(90, 41);
            username_lbl.Margin = new Padding(4, 0, 4, 0);
            username_lbl.Name = "username_lbl";
            username_lbl.Size = new Size(116, 16);
            username_lbl.TabIndex = 27;
            username_lbl.Text = "Felhasználó neve:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.ImeMode = ImeMode.NoControl;
            pictureBox1.Location = new Point(7, 31);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(75, 90);
            pictureBox1.TabIndex = 26;
            pictureBox1.TabStop = false;
            // 
            // LPWD_visible_checkBox
            // 
            LPWD_visible_checkBox.AutoSize = true;
            LPWD_visible_checkBox.ImeMode = ImeMode.NoControl;
            LPWD_visible_checkBox.Location = new Point(90, 78);
            LPWD_visible_checkBox.Margin = new Padding(4);
            LPWD_visible_checkBox.Name = "LPWD_visible_checkBox";
            LPWD_visible_checkBox.Size = new Size(66, 20);
            LPWD_visible_checkBox.TabIndex = 25;
            LPWD_visible_checkBox.Text = "látható";
            LPWD_visible_checkBox.UseVisualStyleBackColor = true;
            LPWD_visible_checkBox.CheckedChanged += LPWD_visible_checkBox_CheckedChanged;
            // 
            // LExit_btn
            // 
            LExit_btn.Font = new Font("Microsoft Sans Serif", 9.75F);
            LExit_btn.ImeMode = ImeMode.NoControl;
            LExit_btn.Location = new Point(257, 109);
            LExit_btn.Margin = new Padding(4);
            LExit_btn.Name = "LExit_btn";
            LExit_btn.Size = new Size(82, 30);
            LExit_btn.TabIndex = 17;
            LExit_btn.Text = "Semmi";
            LExit_btn.UseVisualStyleBackColor = true;
            LExit_btn.Click += LExit_btn_Click_1;
            // 
            // Llogin_btn
            // 
            Llogin_btn.Font = new Font("Microsoft Sans Serif", 9.75F);
            Llogin_btn.ImeMode = ImeMode.NoControl;
            Llogin_btn.Location = new Point(168, 109);
            Llogin_btn.Margin = new Padding(4);
            Llogin_btn.Name = "Llogin_btn";
            Llogin_btn.Size = new Size(82, 30);
            Llogin_btn.TabIndex = 3;
            Llogin_btn.Text = "Belépés";
            Llogin_btn.UseVisualStyleBackColor = true;
            Llogin_btn.Click += Llogin_btn_Click;
            // 
            // LPassword_textBox
            // 
            LPassword_textBox.Font = new Font("Microsoft Sans Serif", 9.75F);
            LPassword_textBox.Location = new Point(210, 72);
            LPassword_textBox.Margin = new Padding(4);
            LPassword_textBox.Name = "LPassword_textBox";
            LPassword_textBox.Size = new Size(151, 22);
            LPassword_textBox.TabIndex = 2;
            // 
            // cLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(388, 175);
            Controls.Add(pw_groupBox);
            Name = "cLogin";
            Text = "Felhasználó belépés (Login)";
            pw_groupBox.ResumeLayout(false);
            pw_groupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox pw_groupBox;
        private TextBox LUsername_textBox;
        private Label username_lbl;
        private PictureBox pictureBox1;
        private CheckBox LPWD_visible_checkBox;
        private Button LExit_btn;
        private Button Llogin_btn;
        private TextBox LPassword_textBox;
        private Label label1;
    }
}