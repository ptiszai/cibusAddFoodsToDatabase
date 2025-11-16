using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HtmlAgilityPack;

namespace cibusAddFoodsToDatabase
{
    public partial class KepLetoltesForm : Form
    {
        public KepLetoltesForm()
        {
            InitializeComponent();
        }
        public async void Start(string imageUrls)
        {
            // From Web
          
           /* var document = new HtmlWeb().Load(imageUrls);
            var urls = document.DocumentNode.Descendants("og:image")
                                            .Select(e => e.GetAttributeValue("src", null))
                                            .Where(s => !String.IsNullOrEmpty(s));
            return;*/
            /*using var client = new HttpClient();
            using var semaphore = new SemaphoreSlim(initialCount: 10);

            // Split the input string into an array of URLs
            var urls = imageUrls.Split(new[] { '\n', '\r', ',' }, StringSplitOptions.RemoveEmptyEntries);

            await Parallel.ForEachAsync(urls, async (url, token) =>
            {
                await semaphore.WaitAsync();
                try
                {
                    byte[] imageBytes = await client.GetByteArrayAsync(url);
                    // Process imageBytes
                }
                finally
                {
                    semaphore.Release();
                }
            });*/
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Start("https://real.hu/sajat-markas-termek/real-fodros-kocka-tojas-nelkuli-szarazteszta/");
        }
    }
}
/*
 * var document = new HtmlWeb().Load(url);
var urls = document.DocumentNode.Descendants("img")
                                .Select(e => e.GetAttributeValue("src", null))
                                .Where(s => !String.IsNullOrEmpty(s));
 */

/*using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Net;

class Program
{
    static void Main()
    {
        string url = "<https://example.com/image.jpg>";
        string filename = "downloaded_image.jpg";

        using (var client = new WebClient())
        {
            try
            {
                byte[] data = client.DownloadData(url);
                using (var stream = new MemoryStream(data))
                {
                    Image image = Image.FromStream(stream);
                    image.Save(filename, ImageFormat.Jpeg);
                }
                Console.WriteLine("Image downloaded successfully: " + filename);
            }
            catch (WebException ex)
            {
                Console.WriteLine("Failed to download image: " + ex.Message);
            }
        }
    }
}*/