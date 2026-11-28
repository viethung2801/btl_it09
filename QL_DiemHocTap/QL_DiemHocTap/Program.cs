using System;
using System.Windows.Forms;
using QL_DiemHocTap.GUI;

namespace QL_DiemHocTap
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMain());
        }
    }
}
