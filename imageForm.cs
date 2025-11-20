using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using FluentFTP;
using ImageMagick;
using Microsoft.EntityFrameworkCore;


namespace cibusAddFoodsToDatabase
{
    public partial class imageForm : Form
    {
        private cMainForm parent;
        private cTermek termek;
        private cKepek kepek;
        private MagickImage magicimage = new MagickImage();
        // [Params("jpeg", "jpg" "png", "webp", "avif")]
        //string InputExtension { get; set; } = string.Empty;
        // [Params("jpg", "webp", "avif")]
        string OutputExtension { get; set; } = string.Empty;
        string filename_out { get; set; } = string.Empty;
        string filename = string.Empty;
        string filenamebase = string.Empty;
        string lfile_from_server = string.Empty;
        Image imagesource;
        const int MAX_SIZE_PIXELS = 500;

        //https://github.com/dlemstra/Magick.NET/blob/main/samples/Magick.NET.Samples/ReadImages.cs

        public imageForm(cMainForm parent_a, ref cTermek ctermek_a)
        {
            this.parent = parent_a;
            termek = ctermek_a;
            InitializeComponent();
            toolTip.SetToolTip(pictureBx, "Kép méret maximum nagysága 500x500 pixel, arányosítva.");
            toolTip.SetToolTip(inimagenameValue, "Betöltendõ képek helye:'c:/<felhasznaloi nev>/Public/cibusAddFoodsToDatabase/input_images/*' ");
            toolTip.SetToolTip(outimagenameValue, "Kimentendõ képek helye:'c:/<felhasznaloi nev>/Public/cibusAddFoodsToDatabase/output_images/*' ");
            toolTip.SetToolTip(loadimagefilebtn, "Betöltendõ képek helye:'c:/<felhasznaloi nev>/Public/cibusAddFoodsToDatabase/input_images/*' ");
            toolTip.SetToolTip(formatgrpBx, "Kép tömörítõ formátum fájl kiterjesztése, legjobb az adatbázinak az *.avif tömörítés, mert legkisebb a kép");
            toolTip.SetToolTip(conversionBtn, "Végrehajtja a kép konverzóját, pl.*.jpg -> *.avif");
            toolTip.SetToolTip(saveBtn, "Menti a kép adatait az adatbázisba.");
            if ((parent.user.ulevel > 0) && (termek!.cusers_uid == parent.user.uid))
            {
                saveBtn.Enabled = true;
                clearBtn.Enabled = true;
                conversionBtn.Enabled = true;
                loadimagefilebtn.Enabled = true;              
            }
            else
            {
                saveBtn.Enabled = false;
                clearBtn.Enabled = false;
                conversionBtn.Enabled = false;
                loadimagefilebtn.Enabled = false;
            }
            CenterToScreen();
            DirectoryInfo di = new DirectoryInfo("c:/Users/Public/cibusAddFoodsToDatabase/temp_images");

            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }
        }

        private void loadimagefilebtn_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = $"c:\\Users\\{Environment.UserName}\\Downloads\\";
            DialogResult _result = openFileDialog1.ShowDialog(this);
            if (_result == DialogResult.OK)
            {
                try
                {                    
                    filename = openFileDialog1.FileName;
                    var _fi1eInfo = new FileInfo(filename);
                    long _filesize = _fi1eInfo.Length;
                    infilelengthValue.Text = _filesize.ToString();
                    filenamebase = Path.GetFileNameWithoutExtension(filename);
                    var _fileext = Path.GetExtension(filename);
                    inimagenameValue.Text = filenamebase + _fileext;
                    inimageextValue.Text = _fileext;                    
                    //conversionBtn.Enabled = true;
                    formatgrpBx.Enabled = true;
                    conversion(filename);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n1.");
                }
            }            
        }
        private string GetOutputPath(string name)
        {
            //return $"/images/output_{name}_{InputExtension}_.{OutputExtension}";
            return $"c:/Users/Public/cibusAddFoodsToDatabase/output_images/{name}.{OutputExtension}";
        }
        private string GetTempPath(string name)
        {
            //return $"/images/output_{name}_{InputExtension}_.{OutputExtension}";
            return $"c:/Users/Public/cibusAddFoodsToDatabase/temp_images/output_{name}.jpg";
        }
        private MemoryStream LoadMemoryStreamImage()
       => new MemoryStream(LoadImageBytes());

        private byte[] LoadImageBytes()
            => File.ReadAllBytes(filename);
        private void exitBtn_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void conversionBtn_Click(object sender, EventArgs e)
        {
        }

        private bool conversion(string filename)
        { 
            try
            {
                // large
                var _info = new MagickImageInfo(filename);
                uint _w = _info.Width;
                uint _h = _info.Height;//MAX_SIZE_PIXELS
                uint _nw = _info.Width;
                uint _nh = _info.Height;
                imagesizeinValue.Text = $"{_w} x {_h}";
                double _keepRatio = 0;
                if (_w > _h)
                {
                    _keepRatio = (double)_h / (double)_w;
                    if (_w > 400)
                    {
                        _nw = 400;
                        _nh = (uint)(_nw * _keepRatio);
                    }
                }
                else
                {
                    _keepRatio = (double)_w / (double)_h;
                    if (_h > 400)
                    {
                        _nh = 400;
                        _nw = (uint)(_nh * _keepRatio);
                    }
                }
                imagesizeoutValue.Text = $"{_nw} x {_nh}";
                var size = new MagickGeometry(_nw, _nw);
                size.IgnoreAspectRatio = false;
                magicimage = new MagickImage(filename);
                magicimage.Resize(size);
                if (jpgoutrbtn.Checked)
                {
                    magicimage.Format = MagickFormat.Jpg;
                    OutputExtension = "jpg";
                }
                filename_out = GetOutputPath(Path.GetFileNameWithoutExtension($"tr{termek.Id}_large.jpg"));
                magicimage.Write(filename_out, magicimage.Format);
                outimagenameValue.Text = $"tr{termek.Id}_large.jpg";

                var _fi1eInfo = new FileInfo(filename_out);
                long _filesize = _fi1eInfo.Length;
                outfilelengthValue.Text = _filesize.ToString();
                string _filename_temp = GetTempPath(filenamebase);
                if (!jpgoutrbtn.Checked)
                {                    
                    using var _imageDraw = new MagickImage(filename_out);
                    _imageDraw.Format = MagickFormat.Jpeg;
                    _imageDraw.Write(_filename_temp);
                }
                else
                {
                    if (!File.Exists(_filename_temp))
                    {
                        File.Copy(filename_out, _filename_temp);
                    }
                }
                imagesource = Bitmap.FromFile(_filename_temp);
                pictureBx.Image = imagesource;

                // small
                //-------------------------------------
                _info = new MagickImageInfo(filename);
                _w = _info.Width;
                _h = _info.Height;//MAX_SIZE_PIXELS
                _nw = _info.Width;
                _nh = _info.Height;
                
                if (_w > _h)
                {
                    _keepRatio = (double)_h / (double)_w;
                    if (_w > 200)
                    {
                        _nw = 200;
                        _nh = (uint)(_nw * _keepRatio);
                    }
                }
                else
                {
                    _keepRatio = (double)_w / (double)_h;
                    if (_h > 150)
                    {
                        _nh = 150;
                        _nw = (uint)(_nh * _keepRatio);
                    }
                }
                size = new MagickGeometry(_nw, _nw);
                size.IgnoreAspectRatio = false;
                magicimage = new MagickImage(filename);
                magicimage.Resize(size);
                if (jpgoutrbtn.Checked)
                {
                    magicimage.Format = MagickFormat.Jpg;
                    OutputExtension = "jpg";
                }
                //filename_out = GetOutputPath(Path.GetFileNameWithoutExtension(filenamebase));
                filename_out = GetOutputPath(Path.GetFileNameWithoutExtension($"tr{termek.Id}_small.jpg"));
                magicimage.Write(filename_out, magicimage.Format);
                //-------------------------------------
                conversionBtn.Enabled = false;
                formatgrpBx.Enabled = false;
                loadimagefilebtn.Enabled = false;
               // loadimagefilebtn.Enabled = true;
                saveBtn.Enabled = true;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nConversio.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
            return false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            long _rsize_large = 0;
            WaitCursorClass _wcc = new WaitCursorClass();
            Enabled = false;
            try
            {
                try
                {
                    if (termek != null)
                    {
                        termekNevValue.Text = termek.Neve;
                    }
                    else
                    {
                        termekNevValue.Text = "HIBA, termék üres.";
                    }
                    if (termek!.cIsImage == 1)
                    {
                        cKepekServices? ckepekServices = new cKepekServices();
                        kepek = ckepekServices!.GetKepekSingle(termek!.Id)!;
                        if (kepek == null)
                        {
                            return;
                        }
                        if ((kepek.Image_large == "nincs") || (kepek.Image_large == ""))
                        {
                            MessageBox.Show("Nem tudja beolvasni a termék nagy képet\nüres vagy hibás 1!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            if ((parent.user.ulevel > 0) && (termek!.cusers_uid == parent.user.uid))
                                loadimagefilebtn.Enabled = true;
                            return;
                        }
                        if ((kepek.Image_small == "nincs") || (kepek.Image_small == ""))
                        {
                            MessageBox.Show("Nem tudja beolvasni a termék kicsi képet\nüres vagy hibás 2!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            if ((parent.user.ulevel > 0) && (termek!.cusers_uid == parent.user.uid))
                                loadimagefilebtn.Enabled = true;
                            return;
                        }

                        string _rfile_large;
                        // https://github.com/robinrodricks/FluentFTP/wiki/Quick-Start-Example
                   /*     FtpConfig _config = new FtpConfig();
                        _config.ReadTimeout = 10000;
                        _config.DataConnectionConnectTimeout = 5000;
                        _config.DataConnectionReadTimeout = 5000;
                        FTPClientClass _ftp = new FTPClientClass(_config);
                        if (_ftp != null)*/
                        {
                            //FtpClient? _client = _ftp.Connect();
                           // if (cMainForm.FtpClientConnect != null)
                            if ((cMainForm.Ftp != null) && (cMainForm.FtpClientConnect != null))
                            {
                                _rfile_large =  "tr" + kepek.ctermekid.ToString() + "_large.jpg";
                                //string _rfile_small = "tr" + kepek.ctermekid.ToString() + "_small.jpg";
                                if (!cMainForm.Ftp.FileExist(_rfile_large))                            
                                {
                                    MessageBox.Show("Nem tudja beolvasni a termék nagy képet\nüres vagy hibás 3.!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    if ((parent.user.ulevel > 0) && (termek!.cusers_uid == parent.user.uid))
                                        loadimagefilebtn.Enabled = true;
                                   // _ftp.Disconnect();
                                    return;
                                }
                                _rsize_large = cMainForm.Ftp.GetFileSize(_rfile_large);
                                Console.WriteLine($"file: {_rfile_large} size: {_rsize_large}");
                                string _lfile = _rfile_large;

                                // download the file again
                                // FtpStatus _state = _client.DownloadFile(cOptions.Images_dir_in_local + Path.GetFileName(kepek.Image_large!), _rfile);                            
                                if (!cMainForm.Ftp.DownloadFile(_lfile, _rfile_large))
                                {
                                    MessageBox.Show("Nem tudja beolvasni a termék nagy képet\nletöltés hibás, vagy leállítva 4!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    if ((parent.user.ulevel > 0) && (termek!.cusers_uid == parent.user.uid))
                                        loadimagefilebtn.Enabled = true;
                                   // _ftp.Disconnect();
                                    return;
                                }
                                //string _lfile = _rfile;
                                /* NEM MUKODIK ay algortimus
                                if (!_ftp.GetChecksum(_lfile, _rfile))
                                {
                                    MessageBox.Show("Nem tudja beolvasni a termék nagy képet\nüres vagy hibás 2.!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    return;
                                }
                                */
                                /*
                                // compare the downloaded file with the server
                                // NEM MUKODIK, CheckSummaNotSupport
                                if (!_ftp.CompareFile(_lfile, _rfile))
                                {
                                    MessageBox.Show("Nem tudja beolvasni a termék nagy képet\nletöltés hibás, vagy leállítva 3!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    return;
                                }*/
                                lfile_from_server = _lfile;
                                string _rfile_small = "tr" + kepek.ctermekid.ToString() + "_small.jpg";
                                if (!cMainForm.Ftp.FileExist(_rfile_small))
                                {
                                    MessageBox.Show("Nem tudja beolvasni a termék kicsi képet\nüres vagy hibás 1.!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    if ((parent.user.ulevel > 0) && (termek!.cusers_uid == parent.user.uid))
                                        loadimagefilebtn.Enabled = true;
                                  //  _ftp.Disconnect();
                                    return;
                                }
                                long _rsize_small = cMainForm.Ftp.GetFileSize(_rfile_small);
                                Console.WriteLine($"file: {_rfile_small} size: {_rsize_small}");
                               // _ftp.Disconnect();
                            }
                        }

                        //kepek.Image_large
                        /*byte[]? _image = kepek!.Image;
                        var _memStream = new MemoryStream(_image!);
                   
                        MagickImage _magicimageFromStream = new MagickImage(_memStream);  
                        */
                        MagickImage _magicimageFromFile = new MagickImage(cOptions.Images_dir_in_local + lfile_from_server);
                        if (_magicimageFromFile == null)
                        {
                            MessageBox.Show("Nem tudja beolvasni a termék nagy képet\n! new MagickImage", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            if ((parent.user.ulevel > 0) && (termek!.cusers_uid == parent.user.uid))
                                loadimagefilebtn.Enabled = true;
                            return;
                        }
                        filenamebase = Path.GetFileNameWithoutExtension(kepek!.Image_large!);                    
                        inimagenameValue.Text = filenamebase;
                        infilelengthValue.Text = _rsize_large.ToString();
                        inimageextValue.Text = kepek!.Format;

                        if (string.Equals(kepek!.Format, "jpeg"))
                        {
                            _magicimageFromFile.Format = MagickFormat.Jpeg;
                            inimageextValue.Text = "jpeg";
                       
                        }
                        else
                        if (string.Equals(kepek!.Format, "jpg"))
                        {
                            _magicimageFromFile.Format = MagickFormat.Jpg;
                            inimageextValue.Text = "jpg";                        
                        }
                        else
                        {
                            MessageBox.Show("Nem tudja beolvasni a termék képet\nformátum üres vagy hibás!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            if ((parent.user.ulevel > 0) && (termek!.cusers_uid == parent.user.uid))
                                loadimagefilebtn.Enabled = true;
                            return;
                        }
                    
                        imagesizeinValue.Text = $"{_magicimageFromFile.Width} x {_magicimageFromFile.Height}";
                        if ((parent.user.ulevel > 0) && (termek!.cusers_uid == parent.user.uid))
                        {
                            clearBtn.Enabled = true;
                        }
                        var data = _magicimageFromFile.ToByteArray();
                        var _memJpgStream = new MemoryStream(data);
                        Image _source = Bitmap.FromStream(_memJpgStream);
                        if (_source == null)
                        {
                            MessageBox.Show("Kép formátum üres vagy hibás!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            if ((parent.user.ulevel > 0) && (termek!.cusers_uid == parent.user.uid))
                                loadimagefilebtn.Enabled = true;
                        }
                        else
                        {
                            pictureBx.Image = _source;
                        }
                    }
                    else
                    {
                        if ((parent.user.ulevel > 0) && (termek!.cusers_uid == parent.user.uid))
                            loadimagefilebtn.Enabled = true;
                    }
                }
                catch (Exception ex)
                {               
                    if (ex.InnerException != null)
                    {
                        MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nForm1_Load()");
                    }
                    else
                    {
                        MessageBox.Show(ex.Message + "\n" + "Kép formátum üres vagy hibás!" + "\nForm1_Load()", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);                    
                    }
                }
            }
            finally
            {
                Enabled = true;
                _wcc.Dispose();
            }
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Akarod az új temék képet az adatbázsba menteni?", "Mentés?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                bool _new = false;
                //  ctermek!.cIsImage = 1;
                if (magicimage != null)
                {
                    WaitCursorClass _wcc = new WaitCursorClass();
                    Enabled = false;
                    try
                    {
                        try
                        {
                            cKepekServices ckepekServices = new cKepekServices();
                            var _kepek = ckepekServices.GetKepekSingle(termek!.Id);
                            if (_kepek == null)
                            {
                                _kepek = new cKepek();
                                //_kepek.ctermekid = ctermek!.Id;
                                _new = true;                                

                            }
                            string _format = string.Empty;
                            if (magicimage.Format == MagickFormat.Jpeg)
                            {
                                _format = "jpeg";
                            }
                            else
                            if (magicimage.Format == MagickFormat.Jpg)
                            {
                                _format = "jpg";
                            }
                            else
                            {
                                MessageBox.Show("Kép formátum üres vagy hibás!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                return;
                            }
                            _kepek.Format = _format;
                            _kepek.kepNev = termek!.Neve;
                            //var _bytedata = magicimage.ToByteArray();
                            //_kepek.Image = _bytedata.ToArray();
                            exitBtn.Enabled = false;
                            using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                            {                            
                                termek!.cIsImage = 1;
                                if (_new)
                                {
                                    _kepek.ctermekid = termek!.Id;
                                    //ctermek!.cIsImage = 1;                               
                                    context.ckepek.Add(_kepek);
                                    context.Entry(termek).State = EntityState.Modified;
                                }
                                else
                                {
                                    context.Entry(termek).State = EntityState.Modified;
                                    context.Entry(_kepek).State = EntityState.Modified;                                
                                }
                                //  filenamebase = Path.GetFileNameWithoutExtension(kepek!.Image_large!);
                                string _rfile_large = $"{cOptions.HTTP_images_dir_in_server}" + "tr" + _kepek.ctermekid.ToString() + "_large.jpg";
                                _kepek.Image_large = _rfile_large;
                                string _rfile_small = $"{cOptions.HTTP_images_dir_in_server}" + "tr" + _kepek.ctermekid.ToString() + "_small.jpg";
                                _kepek.Image_small = _rfile_small;
                                if (File.Exists(filename_out))
                                {
                                    _kepek.SmallImage = File.ReadAllBytes(filename_out);
                                    //_kepek.SmallImage = File.ReadAllBytes(Path.Combine(_images_dir_from_dump, _rfile_small));
                                }
                                else 
                                {
                                    MessageBox.Show("filename_out empty!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                }
                                context.SaveChanges();
                                // Ftp part begin
                               /* FtpConfig _config = new FtpConfig();
                                _config.ReadTimeout = 10000;
                                _config.DataConnectionConnectTimeout = 5000;
                                _config.DataConnectionReadTimeout = 5000;
                                FTPClientClass _ftp = new FTPClientClass(_config);
                                if (_ftp != null)*/
                                {
                                   // FtpClient? _client = _ftp.Connect();
                                    if ((cMainForm.Ftp != null) && (cMainForm.FtpClientConnect != null))
                                    {
                                        if (!cMainForm.Ftp.UploadFile("tr" + _kepek.ctermekid.ToString() + "_large.jpg", "tr" + _kepek.ctermekid.ToString() + "_large.jpg"))
                                        {
                                            MessageBox.Show("Nem tudja szerver kimenteni a termék nagy képet\nfeltöltés hibás, vagy leállítva!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                          //  cMainForm.Ftp.Disconnect();
                                            exitBtn.Enabled = true;
                                            return;
                                        }
                                        if (!cMainForm.Ftp.UploadFile("tr" + _kepek.ctermekid.ToString() + "_small.jpg", "tr" + _kepek.ctermekid.ToString() + "_small.jpg"))
                                        {
                                            MessageBox.Show("Nem tudja szerver kimenteni a termék kicsi képet\nfeltöltés hibás, vagy leállítva!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                          //  cMainForm.Ftp.Disconnect();
                                            exitBtn.Enabled = true;
                                            return;
                                        }
                                       // cMainForm.Ftp.Disconnect();
                                    }
                                }
                                // Ftp part end

                              //  parent.LoadTables();
                                MessageBox.Show("Mentve", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                parent.LoadTables();
                                
                            }
                            exitBtn.Enabled = true;
                            return;
                        }
                        catch (Exception ex)
                        {
                            if (ex.InnerException != null)
                            {
                                MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nAdatbázis HIBA\nNem tudja a termék képet elmenteni");
                            }
                            else
                            {
                                MessageBox.Show(ex.Message + "\n" + "\nAdatbázis HIBA\nNem tudja a termék képet elmenteni");
                            }
                            exitBtn.Enabled = true;
                            return;
                        }
                    }
                    finally
                    {
                        Enabled = true;
                        _wcc.Dispose();
                        Close();
                    }
                }
                else
                {
                    MessageBox.Show("Kép mentésénél hiba történt.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    exitBtn.Enabled = true;
                    return;
                }

            }
            Close();
            exitBtn.Enabled = true;
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = MessageBox.Show("Akarod az új temék képet az adatbázsból törölni?", "Törlés?", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (_result == DialogResult.Yes)
            {
                cKepekServices ckepekServices = new cKepekServices();
                if (ckepekServices.DeleteKepek(ref termek, kepek))
                {
                    MessageBox.Show("Törölve a kép.", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    parent.LoadTables();
                }
                else
                {
                    MessageBox.Show("Kép törlésénél hiba történt.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                Close();                
            }
        }

        private void imageForm_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void imageForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (imagesource != null)            
            { 
                imagesource.Dispose();
            }
            if (magicimage != null)
            {
              //  magicimage.c
                magicimage.Dispose();
            }
        }        
    }
}
