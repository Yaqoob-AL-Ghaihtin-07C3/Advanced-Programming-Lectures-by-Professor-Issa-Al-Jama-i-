using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lect7
{
    public partial class DragDrop : Form
    {
        public DragDrop()
        {
            InitializeComponent();
            listBox1.AllowDrop = textBox1.AllowDrop = true;
        }

        private void TextBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string str = "";
                str += textBox1.SelectedText;
                if (str != string.Empty)
                    DoDragDrop(str, DragDropEffects.Copy);
            }
        }

        private void ListBox1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(string)))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void ListBox1_DragDrop(object sender, DragEventArgs e)
        {
            string dragData = (string)e.Data.GetData(typeof(string));
            this.listBox1.Items.Add(dragData);
            Clipboard.SetText(e.Data.GetData(DataFormats.Text).ToString());
        }

        private void TextBox1_DragDrop(object sender, DragEventArgs e)
        {
            textBox1.Text = textBox1.Text + "\n" + e.Data.GetData(DataFormats.Text);
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add(Clipboard.GetText());
        }

        private void DragDrop_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                System.IO.File.WriteAllText("frmloc.txt", this.Location.X + "," + this.Location.Y);
            }
        }
    }
}
