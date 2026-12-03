using System;
using System.Windows.Forms;

namespace QLThietBiDienTu.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmDeviceManager());
        }
    }
}
