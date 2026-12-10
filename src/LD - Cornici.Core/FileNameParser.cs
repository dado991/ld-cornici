using System;
using System.IO;

namespace LDCornici
{
    /// <summary>
    /// Estrae nome, squadra, data di nascita, peso e altezza dal nome del file della foto.
    /// Formato: Nome_Squadra_DataNascita_Peso_Altezza.estensione
    /// Si usa solo il nome del file, mai il percorso della cartella.
    /// Gli spazi all'inizio e alla fine di ogni campo si tolgono: di solito sono un errore di battitura.
    /// </summary>
    public static class FileNameParser
    {
        /// <summary>Testo restituito quando il nome del file non rispetta il formato.</summary>
        public const string FormatError = "filename format ERROR";

        private const int IndiceSquadra = 1;
        private const int IndiceDataNascita = 2;
        private const int IndicePeso = 3;
        private const int IndiceAltezza = 4;

        public static string Nome(string path)
        {
            string name = NameWithoutExtension(path);
            int i = name.IndexOf('_');
            //senza underscore il nome del file e' il nome del giocatore (le statistiche restano in errore)
            if (name.Length == 0)
                return FormatError;
            return i < 0 ? name.Trim() : name.Substring(0, i).Trim();
        }

        public static string Squadra(string path)
        {
            return Part(path, IndiceSquadra);
        }

        public static string DataNascita(string path)
        {
            return Part(path, IndiceDataNascita);
        }

        public static string Peso(string path)
        {
            return Part(path, IndicePeso);
        }

        public static string Altezza(string path)
        {
            return Part(path, IndiceAltezza);
        }

        private static string Part(string path, int index)
        {
            string[] parts = NameWithoutExtension(path).Split('_');
            return index < parts.Length ? parts[index].Trim() : FormatError;
        }

        // Il nome del file si ricava a mano: la barra rovesciata e la barra normale
        // sono entrambe separatori, qualunque sia il sistema operativo.
        private static string NameWithoutExtension(string path)
        {
            if (string.IsNullOrEmpty(path))
                return string.Empty;
            int sep = path.LastIndexOfAny(new[] { '\\', '/' });
            string fileName = sep >= 0 ? path.Substring(sep + 1) : path;
            return Path.GetFileNameWithoutExtension(fileName);
        }
    }
}
