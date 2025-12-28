using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab3
{
    delegate void ButtonClickHandler();
    delegate void mydelmsg(String s);
    delegate int mydel(int n);

    public delegate TResult MyFunc<in T1, in T2, out TResult>(T1 arg1, T2 arg2);

    class Myint<T>
    {
        T value;
        public void setValue(T value) { this.value = value; }
        public T getValue() { return this.value; }
    }

    class Program : Form
    {
        Button b1, b2, b3;
        TextBox t;
        public event ButtonClickHandler OnClick;
        static mydelmsg msg = (s) => { MessageBox.Show(s.ToString()); };

        MyFunc<int, int, int> add = (x, y) => x + y;
        MyFunc<float, float, float> addd = (x, y) => x + y;
        Myint<int> myint = new Myint<int>();
        Myint<float> myfloat = new Myint<float>();

        static Func<int, int> l = (x) => x * x;
        static Func<int, int, int> sq = (x, y) => x * y;

        void SayHello() => MessageBox.Show("Hello!");
        void SayGoodbye() => MessageBox.Show("Goodbye!");

        public Program()
        {
            // Constructor logic
        }

        static void Main() {
            Application.Run(new Program());
        }
    }
}
