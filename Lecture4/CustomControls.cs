using System;
using System.Drawing;
using System.Windows.Forms;

class NumberTextBox : TextBox
{
    public NumberTextBox()
    {
        this.KeyPress += (s, e) =>
        {
            if (!char.IsNumber(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        };
    }
}

public class BLight : Button
{
    private readonly Random r = new Random();
    private readonly Timer t = new Timer();

    public string MyText
    {
        set => this.Text = value;
    }

    private bool light = true;
    public bool Light
    {
        get => light;
        set
        {
            light = value;
            t.Enabled = false;
        }
    }

    public BLight()
    {
        this.Width = 90;
        this.Height = 60;
        this.FlatStyle = FlatStyle.Flat;
        t.Interval = 200;
        t.Tick += (s, e) => this.BackColor = GetRandomColor();

        this.MouseMove += (s, e) => t.Enabled = Light;
        this.MouseLeave += (s, e) => t.Enabled = false;
    }

    private Color GetRandomColor() => Color.FromArgb(r.Next(256), r.Next(256), r.Next(256));
}
