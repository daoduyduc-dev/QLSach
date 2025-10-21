using OfficeOpenXml;
using System;
using System.Windows.Forms;

namespace QLSach.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            

            Application.Run(new frmSach());
        }
    }
}
