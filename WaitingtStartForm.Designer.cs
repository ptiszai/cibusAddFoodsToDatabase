namespace cibusAddFoodsToDatabase
{
    partial class WaitStartForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WaitStartForm));
            waitnigprogressBar = new ProgressBar();
            exitBtn = new Button();
            probalbl = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // waitnigprogressBar
            // 
            waitnigprogressBar.Location = new Point(12, 43);
            waitnigprogressBar.Name = "waitnigprogressBar";
            waitnigprogressBar.Size = new Size(331, 26);
            waitnigprogressBar.TabIndex = 0;
            // 
            // exitBtn
            // 
            exitBtn.Location = new Point(268, 75);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(75, 26);
            exitBtn.TabIndex = 1;
            exitBtn.Text = "exit";
            exitBtn.UseVisualStyleBackColor = true;
            exitBtn.Visible = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // probalbl
            // 
            probalbl.AutoSize = true;
            probalbl.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            probalbl.ForeColor = Color.Red;
            probalbl.Location = new Point(110, 10);
            probalbl.Name = "probalbl";
            probalbl.Size = new Size(45, 20);
            probalbl.TabIndex = 2;
            probalbl.Text = "------";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(311, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(32, 32);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // WaitStartForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(352, 106);
            Controls.Add(pictureBox1);
            Controls.Add(probalbl);
            Controls.Add(exitBtn);
            Controls.Add(waitnigprogressBar);
            Name = "WaitStartForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Várok a Cibus szerverre.";
            FormClosed += WaitStartForm_FormClosed;
            Load += WaitStartForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar waitnigprogressBar;
        private Button exitBtn;
        private Label probalbl;
        private PictureBox pictureBox1;
    }
}