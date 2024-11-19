namespace cibusAddFoodsToDatabase
{
    partial class imageForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(imageForm));
            loadimagefilebtn = new Button();
            openFileDialog1 = new OpenFileDialog();
            webpoutrbtn = new RadioButton();
            formatgrpBx = new GroupBox();
            noneoutrbtn = new RadioButton();
            jpgoutrbtn = new RadioButton();
            avifoutrbtn = new RadioButton();
            label1 = new Label();
            infilelengthValue = new Label();
            inimagenameValue = new Label();
            outimagenameValue = new Label();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            outfilelengthValue = new Label();
            exitBtn = new Button();
            conversionBtn = new Button();
            label5 = new Label();
            inimageextValue = new Label();
            outmageextValue = new Label();
            label7 = new Label();
            imagesizeoutValue = new Label();
            label8 = new Label();
            imagesizeinValue = new Label();
            label9 = new Label();
            pictureBx = new PictureBox();
            textInImagetextBx = new TextBox();
            label6 = new Label();
            toolTip = new ToolTip(components);
            groupBox2 = new GroupBox();
            label10 = new Label();
            saveBtn = new Button();
            termekNevlbl = new Label();
            termekNevValue = new Label();
            groupBox1 = new GroupBox();
            clearBtn = new Button();
            formatgrpBx.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBx).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // loadimagefilebtn
            // 
            loadimagefilebtn.Enabled = false;
            loadimagefilebtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            loadimagefilebtn.ForeColor = Color.FromArgb(192, 0, 0);
            loadimagefilebtn.Location = new Point(12, 312);
            loadimagefilebtn.Name = "loadimagefilebtn";
            loadimagefilebtn.Size = new Size(130, 23);
            loadimagefilebtn.TabIndex = 0;
            loadimagefilebtn.Text = "kép betöltése fájlból";
            loadimagefilebtn.UseVisualStyleBackColor = true;
            loadimagefilebtn.Click += loadimagefilebtn_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.avif;";
            openFileDialog1.InitialDirectory = "c:\\Users\\Public\\cibusAddFoodsToDatabase\\input_images";
            // 
            // webpoutrbtn
            // 
            webpoutrbtn.AutoSize = true;
            webpoutrbtn.ForeColor = Color.Black;
            webpoutrbtn.Location = new Point(17, 98);
            webpoutrbtn.Name = "webpoutrbtn";
            webpoutrbtn.Size = new Size(58, 21);
            webpoutrbtn.TabIndex = 1;
            webpoutrbtn.Text = "webp";
            webpoutrbtn.UseVisualStyleBackColor = true;
            // 
            // formatgrpBx
            // 
            formatgrpBx.Controls.Add(noneoutrbtn);
            formatgrpBx.Controls.Add(jpgoutrbtn);
            formatgrpBx.Controls.Add(avifoutrbtn);
            formatgrpBx.Controls.Add(webpoutrbtn);
            formatgrpBx.Enabled = false;
            formatgrpBx.ForeColor = Color.Blue;
            formatgrpBx.Location = new Point(15, 84);
            formatgrpBx.Name = "formatgrpBx";
            formatgrpBx.Size = new Size(143, 169);
            formatgrpBx.TabIndex = 2;
            formatgrpBx.TabStop = false;
            formatgrpBx.Text = "kép konvertálása formátumra";
            // 
            // noneoutrbtn
            // 
            noneoutrbtn.AutoSize = true;
            noneoutrbtn.ForeColor = Color.Black;
            noneoutrbtn.Location = new Point(17, 44);
            noneoutrbtn.Name = "noneoutrbtn";
            noneoutrbtn.Size = new Size(113, 21);
            noneoutrbtn.TabIndex = 4;
            noneoutrbtn.Text = "nincs formázva";
            noneoutrbtn.UseVisualStyleBackColor = true;
            // 
            // jpgoutrbtn
            // 
            jpgoutrbtn.AutoSize = true;
            jpgoutrbtn.ForeColor = Color.Black;
            jpgoutrbtn.Location = new Point(17, 125);
            jpgoutrbtn.Name = "jpgoutrbtn";
            jpgoutrbtn.Size = new Size(45, 21);
            jpgoutrbtn.TabIndex = 3;
            jpgoutrbtn.Text = "jpg";
            jpgoutrbtn.UseVisualStyleBackColor = true;
            // 
            // avifoutrbtn
            // 
            avifoutrbtn.AutoSize = true;
            avifoutrbtn.Checked = true;
            avifoutrbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            avifoutrbtn.ForeColor = Color.Red;
            avifoutrbtn.Location = new Point(17, 71);
            avifoutrbtn.Name = "avifoutrbtn";
            avifoutrbtn.Size = new Size(49, 21);
            avifoutrbtn.TabIndex = 2;
            avifoutrbtn.TabStop = true;
            avifoutrbtn.Text = "avif";
            avifoutrbtn.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 3;
            label1.Text = "fájl neve:";
            // 
            // infilelengthValue
            // 
            infilelengthValue.AutoSize = true;
            infilelengthValue.Location = new Point(122, 49);
            infilelengthValue.Name = "infilelengthValue";
            infilelengthValue.Size = new Size(13, 15);
            infilelengthValue.TabIndex = 4;
            infilelengthValue.Text = "0";
            // 
            // inimagenameValue
            // 
            inimagenameValue.AutoSize = true;
            inimagenameValue.Location = new Point(66, 19);
            inimagenameValue.Name = "inimagenameValue";
            inimagenameValue.Size = new Size(27, 15);
            inimagenameValue.TabIndex = 5;
            inimagenameValue.Text = "----";
            // 
            // outimagenameValue
            // 
            outimagenameValue.AutoSize = true;
            outimagenameValue.Location = new Point(212, 30);
            outimagenameValue.Name = "outimagenameValue";
            outimagenameValue.Size = new Size(28, 17);
            outimagenameValue.TabIndex = 7;
            outimagenameValue.Text = "----";
            outimagenameValue.Visible = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(143, 30);
            label4.Name = "label4";
            label4.Size = new Size(63, 17);
            label4.TabIndex = 6;
            label4.Text = "kép neve:";
            label4.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 49);
            label2.Name = "label2";
            label2.Size = new Size(97, 15);
            label2.TabIndex = 8;
            label2.Text = "nagysága  (byte):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 47);
            label3.Name = "label3";
            label3.Size = new Size(104, 17);
            label3.TabIndex = 10;
            label3.Text = "nagysága (byte):";
            // 
            // outfilelengthValue
            // 
            outfilelengthValue.AutoSize = true;
            outfilelengthValue.Location = new Point(130, 47);
            outfilelengthValue.Name = "outfilelengthValue";
            outfilelengthValue.Size = new Size(15, 17);
            outfilelengthValue.TabIndex = 9;
            outfilelengthValue.Text = "0";
            // 
            // exitBtn
            // 
            exitBtn.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            exitBtn.Location = new Point(713, 527);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(75, 30);
            exitBtn.TabIndex = 11;
            exitBtn.Text = "kilép";
            exitBtn.UseVisualStyleBackColor = true;
            exitBtn.Click += exitBtn_Click;
            // 
            // conversionBtn
            // 
            conversionBtn.Enabled = false;
            conversionBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            conversionBtn.ForeColor = Color.Green;
            conversionBtn.Location = new Point(12, 283);
            conversionBtn.Name = "conversionBtn";
            conversionBtn.Size = new Size(130, 23);
            conversionBtn.TabIndex = 12;
            conversionBtn.Text = "konverzió";
            conversionBtn.UseVisualStyleBackColor = true;
            conversionBtn.Click += conversionBtn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 34);
            label5.Name = "label5";
            label5.Size = new Size(64, 15);
            label5.TabIndex = 13;
            label5.Text = "formátum:";
            // 
            // inimageextValue
            // 
            inimageextValue.AutoSize = true;
            inimageextValue.Location = new Point(79, 34);
            inimageextValue.Name = "inimageextValue";
            inimageextValue.Size = new Size(27, 15);
            inimageextValue.TabIndex = 14;
            inimageextValue.Text = "----";
            // 
            // outmageextValue
            // 
            outmageextValue.AutoSize = true;
            outmageextValue.Location = new Point(89, 30);
            outmageextValue.Name = "outmageextValue";
            outmageextValue.Size = new Size(28, 17);
            outmageextValue.TabIndex = 16;
            outmageextValue.Text = "----";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 30);
            label7.Name = "label7";
            label7.Size = new Size(68, 17);
            label7.TabIndex = 15;
            label7.Text = "formátum:";
            // 
            // imagesizeoutValue
            // 
            imagesizeoutValue.AutoSize = true;
            imagesizeoutValue.Location = new Point(130, 64);
            imagesizeoutValue.Name = "imagesizeoutValue";
            imagesizeoutValue.Size = new Size(28, 17);
            imagesizeoutValue.TabIndex = 18;
            imagesizeoutValue.Text = "----";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(8, 64);
            label8.Name = "label8";
            label8.Size = new Size(113, 15);
            label8.TabIndex = 17;
            label8.Text = "kép nagysága  pixel:";
            // 
            // imagesizeinValue
            // 
            imagesizeinValue.AutoSize = true;
            imagesizeinValue.Location = new Point(122, 64);
            imagesizeinValue.Name = "imagesizeinValue";
            imagesizeinValue.Size = new Size(27, 15);
            imagesizeinValue.TabIndex = 20;
            imagesizeinValue.Text = "----";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(15, 64);
            label9.Name = "label9";
            label9.Size = new Size(98, 17);
            label9.TabIndex = 19;
            label9.Text = "nagysága pixel:";
            // 
            // pictureBx
            // 
            pictureBx.Image = (Image)resources.GetObject("pictureBx.Image");
            pictureBx.Location = new Point(288, 21);
            pictureBx.Name = "pictureBx";
            pictureBx.Size = new Size(500, 500);
            pictureBx.TabIndex = 21;
            pictureBx.TabStop = false;
            // 
            // textInImagetextBx
            // 
            textInImagetextBx.Location = new Point(335, 542);
            textInImagetextBx.Name = "textInImagetextBx";
            textInImagetextBx.Size = new Size(216, 23);
            textInImagetextBx.TabIndex = 22;
            textInImagetextBx.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(344, 524);
            label6.Name = "label6";
            label6.Size = new Size(149, 15);
            label6.TabIndex = 23;
            label6.Text = "képen a szöveg,watermark:";
            label6.Visible = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(outimagenameValue);
            groupBox2.Controls.Add(conversionBtn);
            groupBox2.Controls.Add(loadimagefilebtn);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(formatgrpBx);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(imagesizeoutValue);
            groupBox2.Controls.Add(outfilelengthValue);
            groupBox2.Controls.Add(outmageextValue);
            groupBox2.Controls.Add(label7);
            groupBox2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            groupBox2.ForeColor = Color.Black;
            groupBox2.Location = new Point(15, 152);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(246, 351);
            groupBox2.TabIndex = 24;
            groupBox2.TabStop = false;
            groupBox2.Text = "termék kép konvertálás";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label10.ForeColor = Color.Red;
            label10.Location = new Point(6, 263);
            label10.Name = "label10";
            label10.Size = new Size(244, 17);
            label10.TabIndex = 20;
            label10.Text = "avif formátumot, ha lehet ezt válassza";
            // 
            // saveBtn
            // 
            saveBtn.Enabled = false;
            saveBtn.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            saveBtn.ForeColor = Color.Red;
            saveBtn.Location = new Point(27, 509);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(126, 30);
            saveBtn.TabIndex = 21;
            saveBtn.Text = "mentés";
            saveBtn.UseVisualStyleBackColor = true;
            saveBtn.Click += saveBtn_Click;
            // 
            // termekNevlbl
            // 
            termekNevlbl.AutoSize = true;
            termekNevlbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            termekNevlbl.Location = new Point(15, 9);
            termekNevlbl.Name = "termekNevlbl";
            termekNevlbl.Size = new Size(81, 17);
            termekNevlbl.TabIndex = 25;
            termekNevlbl.Text = "termék név:";
            // 
            // termekNevValue
            // 
            termekNevValue.AutoSize = true;
            termekNevValue.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            termekNevValue.ForeColor = Color.Blue;
            termekNevValue.Location = new Point(108, 9);
            termekNevValue.Name = "termekNevValue";
            termekNevValue.Size = new Size(28, 17);
            termekNevValue.TabIndex = 26;
            termekNevValue.Text = "----";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(inimagenameValue);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(inimageextValue);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(imagesizeinValue);
            groupBox1.Controls.Add(infilelengthValue);
            groupBox1.Controls.Add(label8);
            groupBox1.Location = new Point(15, 46);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(246, 100);
            groupBox1.TabIndex = 27;
            groupBox1.TabStop = false;
            groupBox1.Text = "termék beolvasott kép";
            // 
            // clearBtn
            // 
            clearBtn.Enabled = false;
            clearBtn.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            clearBtn.Location = new Point(159, 509);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(106, 30);
            clearBtn.TabIndex = 28;
            clearBtn.Text = "kép törlése";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += clearBtn_Click;
            // 
            // imageForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(810, 578);
            Controls.Add(clearBtn);
            Controls.Add(saveBtn);
            Controls.Add(groupBox1);
            Controls.Add(termekNevValue);
            Controls.Add(termekNevlbl);
            Controls.Add(groupBox2);
            Controls.Add(label6);
            Controls.Add(textInImagetextBx);
            Controls.Add(pictureBx);
            Controls.Add(exitBtn);
            Name = "imageForm";
            Text = "Termék nézete és betöltése, módosítása az adatbázisba.";
            FormClosing += imageForm_FormClosing;
            FormClosed += imageForm_FormClosed;
            Load += Form1_Load;
            formatgrpBx.ResumeLayout(false);
            formatgrpBx.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBx).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loadimagefilebtn;
        private OpenFileDialog openFileDialog1;
        private RadioButton webpoutrbtn;
        private GroupBox formatgrpBx;
        private RadioButton avifoutrbtn;
        private RadioButton jpgoutrbtn;
        private Label label1;
        private Label infilelengthValue;
        private Label inimagenameValue;
        private Label outimagenameValue;
        private Label label4;
        private Label label2;
        private Label label3;
        private Label outfilelengthValue;
        private Button exitBtn;
        private Button conversionBtn;
        private Label label5;
        private Label inimageextValue;
        private Label outmageextValue;
        private Label label7;
        private Label imagesizeoutValue;
        private Label label8;
        private Label imagesizeinValue;
        private Label label9;
        private RadioButton noneoutrbtn;
        private PictureBox pictureBx;
        private TextBox textInImagetextBx;
        private Label label6;
        private ToolTip toolTip;
        private GroupBox groupBox2;
        private Button saveBtn;
        private Label termekNevlbl;
        private Label termekNevValue;
        private GroupBox groupBox1;
        private Label label10;
        private Button clearBtn;
    }
}
