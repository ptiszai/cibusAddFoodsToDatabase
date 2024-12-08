using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using ImageMagick;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.IO;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace cibusAddFoodsToDatabase
{
    public partial class imageForm : Form
    {
        private cMainForm parent;
        private cTermek termek;
        private cKepek kepek;
        private MagickImage magicimage = new MagickImage();
        // [Params("jpeg", "jpg" "png", "webp", "avif")]
        string InputExtension { get; set; } = string.Empty;
        // [Params("jpg", "webp", "avif")]
        string OutputExtension { get; set; } = string.Empty;
        string filename_out { get; set; } = string.Empty;
        string filename = string.Empty;
        string filenamebase = string.Empty;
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
            CenterToScreen();
            DirectoryInfo di = new DirectoryInfo("c:/Users/Public/cibusAddFoodsToDatabase/temp_images");

            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }
        }

        private void loadimagefilebtn_Click(object sender, EventArgs e)
        {
            DialogResult _result = openFileDialog1.ShowDialog(this);
            if (_result == DialogResult.OK)
            {
                try
                {
                    //pictureBx.Image.
                    filename = openFileDialog1.FileName;
                    var _fi1eInfo = new FileInfo(filename);
                    long _filesize = _fi1eInfo.Length;
                    infilelengthValue.Text = _filesize.ToString();
                    filenamebase = Path.GetFileNameWithoutExtension(filename);
                    var _fileext = Path.GetExtension(filename);
                    inimagenameValue.Text = filenamebase + _fileext;
                    inimageextValue.Text = _fileext;
                    // avifoutrbtn.Enabled = false;
                    // webpoutrbtn.Enabled = false;
                    //  jpgoutrbtn.Enabled = false;
                    /* if (string.Equals(_fileext, ".jpg") || string.Equals(_fileext, ".jpeg"))
                     {
                         avifoutrbtn.Enabled = true;
                         webpoutrbtn.Enabled = true;
                     }
                     else
                     if (string.Equals(_fileext, ".png"))
                     {
                         avifoutrbtn.Enabled = true;
                         webpoutrbtn.Enabled = true;
                         jpgoutrbtn.Enabled = true;
                     }
                     else
                     if (string.Equals(_fileext, ".webp"))
                     {
                         avifoutrbtn.Enabled = true;
                         jpgoutrbtn.Enabled = true;
                     }
                     else
                     if (string.Equals(_fileext, ".avif"))
                     {
                         webpoutrbtn.Enabled = true;
                         jpgoutrbtn.Enabled = true;
                     }*/
                    conversionBtn.Enabled = true;
                    formatgrpBx.Enabled = true;
                    // return;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n1.");

                }

            }
            // DialogResult = DialogResult.OK;
        }
        private string GetOutputPath(string name)
        {
            //return $"/images/output_{name}_{InputExtension}_.{OutputExtension}";
            return $"c:/Users/Public/cibusAddFoodsToDatabase/output_images/output_{name}.{OutputExtension}";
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
        { // vips
            try
            {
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
                    if (_w > 500)
                    {
                        _nw = 500;
                        _nh = (uint)(_nw * _keepRatio);
                    }
                }
                else
                {
                    _keepRatio = (double)_w / (double)_h;
                    if (_h > 500)
                    {
                        _nh = 500;
                        _nw = (uint)(_nh * _keepRatio);
                    }
                }
                imagesizeoutValue.Text = $"{_nw} x {_nh}";
                var size = new MagickGeometry(_nw, _nw);
                size.IgnoreAspectRatio = false;
                magicimage = new MagickImage(filename);
                magicimage.Resize(size);

                /*      if (noneoutrbtn.Checked)
                      {
                          OutputExtension = inimageextValue.Text;
                         // MessageBox.Show("Nincs konverzio", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                         // return;
                      }
                      else*/
                if (avifoutrbtn.Checked)
                {
                    magicimage.Format = MagickFormat.Avif;
                    OutputExtension = "avif";
                }
                else
                if (webpoutrbtn.Checked)
                {
                    magicimage.Format = MagickFormat.WebP;
                    OutputExtension = "webp";
                }
                else
                if (jpgoutrbtn.Checked)
                {
                    magicimage.Format = MagickFormat.Jpg;
                    OutputExtension = "jpg";
                }

                filename_out = GetOutputPath(Path.GetFileNameWithoutExtension(filenamebase));
                /*if (textInImagetextBx.Text.Length > 0)
                {
                    var settings = new MagickReadSettings
                    {
                        Font = "Calibri",
                        TextGravity = Gravity.Center,
                        BackgroundColor = MagickColors.Transparent,
                        Height = 10, // height of text box
                        Width = 200 // width of text box
                    };
                    using var caption = new MagickImage($"caption:{textInImagetextBx.Text}", settings);
                    image.Composite(caption, 10, 10, CompositeOperator.Over);
                }*/
          /*      if (noneoutrbtn.Checked)
                {
                    magicimage.Write(filename_out);
                }
                else
                {*/
                    magicimage.Write(filename_out, magicimage.Format);
                //}
                var _fi1eInfo = new FileInfo(filename_out);
                long _filesize = _fi1eInfo.Length;
                outfilelengthValue.Text = _filesize.ToString();
                string _filename_temp = GetTempPath(filenamebase);
                if (!jpgoutrbtn.Checked)
                {
                    // _filename_temp = GetTempPath(filenamebase);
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
                conversionBtn.Enabled = false;
                formatgrpBx.Enabled = false;
                loadimagefilebtn.Enabled = false;
                saveBtn.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nConversio.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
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
                    cKepekServices ckepekServices = new cKepekServices();
                    kepek = ckepekServices.GetKepekSingle(termek!.Id);
                    if (kepek == null)
                    {
                        return;
                    }
                    byte[]? _image = kepek!.Image;
                    var _memStream = new MemoryStream(_image!);
                    //  MagickFormat _magickFormat = MagickFormat.Jpg;
                    MagickImage _magicimageFromStream = new MagickImage(_memStream);
                    //  imagesizeinValue.Text = $"{_magicimageFromStream.Width} x {_magicimageFromStream.Height}";
                    infilelengthValue.Text = _image!.Length.ToString();
                    inimageextValue.Text = kepek!.Format;
                    if (string.Equals(kepek!.Format, "avif"))
                    {
                        _magicimageFromStream.Format = MagickFormat.Jpeg;
                        inimageextValue.Text = "avif";
                        // _magicimageFromStream = new MagickImage(_memStream, MagickFormat.Jpg);
                    }
                    else
                    if (string.Equals(kepek!.Format, "webp"))
                    {
                        _magicimageFromStream.Format = MagickFormat.Jpeg;
                        inimageextValue.Text = "webp";
                    }
                    else
                    if (string.Equals(kepek!.Format, "jpeg"))
                    {
                        _magicimageFromStream.Format = MagickFormat.Jpeg;
                        inimageextValue.Text = "jpeg";
                        //_imageFromStream = _memStream;
                    }
                    else
                    if (string.Equals(kepek!.Format, "jpg"))
                    {
                        _magicimageFromStream.Format = MagickFormat.Jpg;
                        inimageextValue.Text = "jpg";
                        //_imageFromStream = _memStream;
                    }
                    else
                    {
                        MessageBox.Show("Nem tudja beolvasni a termék képet\nformátum üres vagy hibás!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        return;
                    }
                    //MagickImage _magicimageFromStream = new MagickImage(_memStream);
                    imagesizeinValue.Text = $"{_magicimageFromStream.Width} x {_magicimageFromStream.Height}";
                    clearBtn.Enabled = true;
                    var data = _magicimageFromStream.ToByteArray();
                    var _memJpgStream = new MemoryStream(data);
                    Image _source = Bitmap.FromStream(_memJpgStream);
                    if (_source == null)
                    {
                        MessageBox.Show("Kép formátum üres vagy hibás!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                    else
                    {
                        pictureBx.Image = _source;
                    }
                }
                else
                {
                    loadimagefilebtn.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                //   MessageBox.Show(ex.Message + ex.InnerException!.Message + "\nForm1_Load()");
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nForm1_Load()");
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "Kép formátum üres vagy hibás!" + "\nForm1_Load()", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    // MessageBox.Show(ex.Message + "\n" + "\nForm1_Load()");
                }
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
                        if (magicimage.Format == MagickFormat.Avif)
                        {
                            _format = "avif";
                        }
                        else
                        if (magicimage.Format == MagickFormat.WebP)
                        {
                            _format = "webp";
                        }
                        else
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
                        //_kepek.ctermekid = ctermek!.Id;
                        //image.write
                        var _bytedata = magicimage.ToByteArray();
                        // var _memStream = new MemoryStream(_bytedata);
                        _kepek.Image = _bytedata.ToArray();
                        //_kepek.Image =
                        using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                        {
                            //  termek.ckepek = _kepek;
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
                                //context.ckepek.Update(_kepek);
                                //context.ctermek.Update(termek);
                            }
                            //context.ctermek.Update(termek);
                            context.SaveChanges();
                           // parent.LoadTermekList();
                            parent.LoadTables();
                            MessageBox.Show("Mentve", "Információ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            Close();
                        }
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
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Kép mentésénél hiba történt.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return;
                }

            }
            Close();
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
                //loadimagefilebtn.Enabled = true;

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
        /*   public Image byteArrayToImage(byte[] byteArrayIn)
{
MemoryStream ms = new MemoryStream(byteArrayIn);
Image returnImage = Image.FromStream(ms);
return returnImage;
}

private byte[] ImageToByteArray(string ImageFile)
{
FileStream stream = new FileStream(
ImageFile, FileMode.Open, FileAccess.Read);
BinaryReader reader = new BinaryReader(stream);

// Convert image to byte array.
byte[] photo = reader.ReadBytes((int)stream.Length);

return photo;
}*/
    }
}
