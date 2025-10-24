using System;
using System.Windows.Forms;

namespace QuickKeys
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Start QuickKeys in system tray
            Application.Run(new QuickKeysContext());
        }
    }
}
