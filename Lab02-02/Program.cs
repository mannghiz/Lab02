using System;
using System.Windows.Forms;

namespace Lab02_02
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Khởi chạy Form chính có tên là frmQLSV
            Application.Run(new frmQLSV());
        }
    }
}