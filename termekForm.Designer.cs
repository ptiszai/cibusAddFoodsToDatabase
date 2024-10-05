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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(termekForm));
            termekgrpBx = new GroupBox();
            termekNevtextBx = new TextBox();
            termekNevlbl = new Label();
            termekShortnamelbl = new Label();
            termekShortnametextBx = new TextBox();
            termekJogszabalyilbl = new Label();
            termekJogszabalyiLtextBx = new TextBox();
            termekNevcheckbtn = new Button();
            termekNevchecklabel = new Label();
            termekgrpBx.SuspendLayout();
            SuspendLayout();
            // 
            // termekgrpBx
            // 
            termekgrpBx.Controls.Add(termekNevchecklabel);
            termekgrpBx.Controls.Add(termekNevcheckbtn);
            termekgrpBx.Controls.Add(termekJogszabalyilbl);
            termekgrpBx.Controls.Add(termekJogszabalyiLtextBx);
            termekgrpBx.Controls.Add(termekShortnamelbl);
            termekgrpBx.Controls.Add(termekShortnametextBx);
            termekgrpBx.Controls.Add(termekNevlbl);
            termekgrpBx.Controls.Add(termekNevtextBx);
            termekgrpBx.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            termekgrpBx.ForeColor = SystemColors.HotTrack;
            termekgrpBx.Location = new Point(3, 22);
            termekgrpBx.Name = "termekgrpBx";
            termekgrpBx.Size = new Size(964, 392);
            termekgrpBx.TabIndex = 0;
            termekgrpBx.TabStop = false;
            termekgrpBx.Text = "Termék";
            // 
            // termekNevtextBx
            // 
            termekNevtextBx.Location = new Point(147, 65);
            termekNevtextBx.Name = "termekNevtextBx";
            termekNevtextBx.Size = new Size(380, 27);
            termekNevtextBx.TabIndex = 0;
            // 
            // termekNevlbl
            // 
            termekNevlbl.AutoSize = true;
            termekNevlbl.ForeColor = SystemColors.ControlText;
            termekNevlbl.Location = new Point(19, 65);
            termekNevlbl.Name = "termekNevlbl";
            termekNevlbl.Size = new Size(99, 20);
            termekNevlbl.TabIndex = 1;
            termekNevlbl.Text = "Megnevezés:";
            // 
            // termekShortnamelbl
            // 
            termekShortnamelbl.AutoSize = true;
            termekShortnamelbl.ForeColor = SystemColors.ControlText;
            termekShortnamelbl.Location = new Point(19, 98);
            termekShortnamelbl.Name = "termekShortnamelbl";
            termekShortnamelbl.Size = new Size(90, 20);
            termekShortnamelbl.TabIndex = 3;
            termekShortnamelbl.Text = "Rövid neve:";
            // 
            // termekShortnametextBx
            // 
            termekShortnametextBx.Location = new Point(147, 98);
            termekShortnametextBx.Name = "termekShortnametextBx";
            termekShortnametextBx.Size = new Size(380, 27);
            termekShortnametextBx.TabIndex = 2;
            // 
            // termekJogszabalyilbl
            // 
            termekJogszabalyilbl.AutoSize = true;
            termekJogszabalyilbl.ForeColor = SystemColors.ControlText;
            termekJogszabalyilbl.Location = new Point(19, 131);
            termekJogszabalyilbl.Name = "termekJogszabalyilbl";
            termekJogszabalyilbl.Size = new Size(122, 20);
            termekJogszabalyilbl.TabIndex = 5;
            termekJogszabalyilbl.Text = "Jogszabályi név:";
            // 
            // termekJogszabalyiLtextBx
            // 
            termekJogszabalyiLtextBx.Location = new Point(147, 131);
            termekJogszabalyiLtextBx.Name = "termekJogszabalyiLtextBx";
            termekJogszabalyiLtextBx.Size = new Size(380, 27);
            termekJogszabalyiLtextBx.TabIndex = 4;
            // 
            // termekNevcheckbtn
            // 
            termekNevcheckbtn.Image = (Image)resources.GetObject("termekNevcheckbtn.Image");
            termekNevcheckbtn.Location = new Point(533, 64);
            termekNevcheckbtn.Name = "termekNevcheckbtn";
            termekNevcheckbtn.Size = new Size(32, 32);
            termekNevcheckbtn.TabIndex = 6;
            termekNevcheckbtn.UseVisualStyleBackColor = true;
            termekNevcheckbtn.Click += termekNevcheckbtn_Click;
            // 
            // termekNevchecklabel
            // 
            termekNevchecklabel.AutoSize = true;
            termekNevchecklabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            termekNevchecklabel.ForeColor = SystemColors.ControlText;
            termekNevchecklabel.Location = new Point(571, 75);
            termekNevchecklabel.Name = "termekNevchecklabel";
            termekNevchecklabel.Size = new Size(23, 17);
            termekNevchecklabel.TabIndex = 7;
            termekNevchecklabel.Text = "---";
            // 
            // termekForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1188, 711);
            Controls.Add(termekgrpBx);
            Name = "termekForm";
            Text = "termék";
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
        private TextBox termekJogszabalyiLtextBx;
        private Button termekNevcheckbtn;
        private Label termekNevchecklabel;
    }
}