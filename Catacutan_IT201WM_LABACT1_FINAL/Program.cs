using System;
using System.Windows.Forms;

namespace Catacutan_IT201WM_LABACT1_FINAL
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
