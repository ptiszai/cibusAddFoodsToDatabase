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
            waitnigprogressBar = new ProgressBar();
            exitBtn = new Button();
            probalbl = new Label();
            SuspendLayout();
            // 
            // waitnigprogressBar
            // 
            waitnigprogressBar.Location = new Point(12, 23);
            waitnigprogressBar.Name = "waitnigprogressBar";
            waitnigprogressBar.Size = new Size(331, 23);
            waitnigprogressBar.TabIndex = 0;
            // 
            // exitBtn
            // 
            exitBtn.Location = new Point(268, 52);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(75, 23);
            exitBtn.TabIndex = 1;
            exitBtn.Text = "exit";
            exitBtn.UseVisualStyleBackColor = true;
            exitBtn.Visible = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // probalbl
            // 
            probalbl.AutoSize = true;
            probalbl.Location = new Point(153, 1);
            probalbl.Name = "probalbl";
            probalbl.Size = new Size(37, 15);
            probalbl.TabIndex = 2;
            probalbl.Text = "------";
            // 
            // WaitStartForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(361, 74);
            Controls.Add(probalbl);
            Controls.Add(exitBtn);
            Controls.Add(waitnigprogressBar);
            Name = "WaitStartForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Várok a Cibus szerverre.";
            FormClosed += WaitStartForm_FormClosed;
            Load += WaitStartForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar waitnigprogressBar;
        private Button exitBtn;
        private Label probalbl;
    }
}