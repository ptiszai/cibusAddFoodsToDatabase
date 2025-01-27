namespace cibusAddFoodsToDatabase
{
    partial class allergiaInfoForm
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
            okbtn = new Button();
            infotextBx = new RichTextBox();
            SuspendLayout();
            // 
            // okbtn
            // 
            okbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            okbtn.Location = new Point(350, 533);
            okbtn.Name = "okbtn";
            okbtn.Size = new Size(75, 23);
            okbtn.TabIndex = 0;
            okbtn.Text = "Kész";
            okbtn.UseVisualStyleBackColor = true;
            okbtn.Click += okbtn_Click;
            // 
            // infotextBx
            // 
            infotextBx.Location = new Point(5, 5);
            infotextBx.Name = "infotextBx";
            infotextBx.ReadOnly = true;
            infotextBx.Size = new Size(760, 522);
            infotextBx.TabIndex = 2;
            infotextBx.Text = "";
            // 
            // allergiaInfoForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(772, 559);
            Controls.Add(infotextBx);
            Controls.Add(okbtn);
            Name = "allergiaInfoForm";
            Text = "ALLERGIÁT VAGY INTOLERANCIÁT OKOZÓ ANYAGOK ÉS TERMÉKEK AZ EU-BAN";
            ResumeLayout(false);
        }

        #endregion

        private Button okbtn;
        private RichTextBox infotextBx;
    }
}