using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace EHealthCare
{
    static class Program
    {
        public static string portno = "COM3";
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
       
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Login());
        }
    }
}
