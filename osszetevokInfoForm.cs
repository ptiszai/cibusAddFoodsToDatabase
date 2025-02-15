using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

// https://stackoverflow.com/questions/1926264/color-different-parts-of-a-richtextbox-string



namespace cibusAddFoodsToDatabase
{
    public partial class osszetevokInfoForm : Form
    {
        public osszetevokInfoForm(string info_a)
        {
            InitializeComponent();
            CenterToScreen();
            string aLine = "";
            if (info_a != null)
            {
                int _count = 0;
                Color _color = Color.Black;
                info_a = info_a.Replace("\\n", Environment.NewLine);
                StringReader strReader = new StringReader(info_a);           
                while (true)
                {
                    aLine = strReader.ReadLine();
                    if (aLine != null)
                    {
                        if (aLine.Contains(".)"))
                       // if (_count%2 == 0)
                        {
                            _color = Color.Red;
                        }
                        else
                        {
                            _color = Color.Black;
                        }                                                   
                        infotextBx.AppendText(aLine + Environment.NewLine, _color);
                        _count++;
                    }
                    else 
                    { 
                        break; 
                    }
                    if (_count > 100)
                    {
                        break;
                    }
                }
            }                   
        }

        private void okbtn_Click(object sender, EventArgs e)
        {
            Close();
        }
    }

  /*  public static class RichTextBoxExtensions
    {
        public static void AppendText(this RichTextBox box, string text, Color color)
        {
            box.SelectionStart = box.TextLength;
            box.SelectionLength = 0;

            box.SelectionColor = color;
            box.AppendText(text);
            box.SelectionColor = box.ForeColor;
        }
    }*/
}
