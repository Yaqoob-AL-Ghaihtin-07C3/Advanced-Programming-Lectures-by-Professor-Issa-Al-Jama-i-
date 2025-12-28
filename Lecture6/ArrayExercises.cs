using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ArrayTextBox
{
    class lect5 : Form
    {
        int count = 0;
        int height = 0;
        int width = 0;
        TextBox txt;
        TextBox[] t = new TextBox[100];

        public lect5()
        {
            Button[] arrbtn = new Button[6];
            RadioButton radio_h = new RadioButton() { Text = "عمودي", Location = new Point(10, this.Height - 100) };
            RadioButton radio_v = new RadioButton() { Text = "افقي", Location = new Point(10, this.Height - 100 - radio_h.Height) };
            
            txt = new TextBox() { Location = new Point(10 + radio_h.Width, radio_h.Top) };
            Label label = new Label() { Text = "count", Location = new Point(10 + radio_h.Width, radio_v.Top) };
            
            height = 70;
            width = 30;
            this.Size = new Size(500, 300);
            
            List<string> L = new List<string> { "Create", "Color", "count", "zeros", "Clear", "Next" };
            
            for (int i = 0; i < arrbtn.Length; i++)
            {
                arrbtn[i] = new Button();
                arrbtn[i].Text = L[i].ToLower();
                arrbtn[i].Location = new Point(arrbtn[i].Width * i + width, this.Height - height);
                arrbtn[i].Click += delegate (object btn, EventArgs args)
                {
                    switch (((Button)btn).Text)
                    {
                        case "create":
                            if (txt.Text != "")
                            {
                                count = Convert.ToInt32(txt.Text);
                                int h = 25;
                                int w = 30;
                                Random r = new Random();
                                // Clear previous
                                for (int j = 0; j < t.Length; j++)
                                    if (t[j] != null) this.Controls.Remove(t[j]);

                                for (int j = 0; j < count; j++)
                                {
                                    t[j] = new TextBox();
                                    t[j].Text = r.Next(0, 100).ToString();
                                    if (radio_h.Checked)
                                        t[j].Location = new Point(w, h * j + 10);
                                    else
                                        t[j].Location = new Point(w * j + 10, h);
                                    this.Controls.Add(t[j]);
                                }
                            }
                            break;
                    }
                };
                this.Controls.Add(arrbtn[i]);
            }
            this.Controls.Add(radio_h);
            this.Controls.Add(radio_v);
            this.Controls.Add(txt);
            this.Controls.Add(label);
        }

        static void Main() {
            Application.Run(new lect5());
        }
    }
}
