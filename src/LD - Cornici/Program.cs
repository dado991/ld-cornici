using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LDCornici
{
    static class Program
    {
        /// <summary>
        /// Punto di ingresso principale dell'applicazione.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new InserimentoCornice_Form());
        }
    }
}
