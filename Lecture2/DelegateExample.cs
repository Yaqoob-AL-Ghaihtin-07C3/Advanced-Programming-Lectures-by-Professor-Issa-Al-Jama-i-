using System;
using System.Windows.Forms;

delegate void MyDelegate(string message);

class Program {
    static void ShowMessage(string message) {
        MessageBox.Show(message);
    }

    static void Main() {
        MyDelegate del = ShowMessage;
        del("Hello, World!");
    }
}
