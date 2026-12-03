using SistemaPapelaria.View;
using System;
using System.Windows.Forms;

namespace SistemaPapelaria
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmLogin());
        }
    }
}