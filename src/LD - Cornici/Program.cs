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
            //le impostazioni sono salvate in una cartella per versione: al primo avvio di una nuova versione
            //si copiano quelle della versione precedente (AggiornamentoRichiesto e' True solo nel file nuovo)
            if (Properties.Settings.Default.AggiornamentoRichiesto)
            {
                Properties.Settings.Default.Upgrade();
                Properties.Settings.Default.AggiornamentoRichiesto = false;
                Properties.Settings.Default.Save();
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new InserimentoCornice_Form());
        }
    }
}
