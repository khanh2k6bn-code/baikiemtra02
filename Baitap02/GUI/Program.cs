using System;
using System.Windows.Forms;

namespace QLKhoHang.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmInventoryManager());
        }
    }
}
