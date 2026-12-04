using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;

namespace LDCornici
{
    /// <summary>
    /// Una foto pronta per l'uso: l'originale e, per le foto grandi, la copia ridotta dell'anteprima.
    /// </summary>
    internal sealed class LoadedPhoto : IDisposable
    {
        public Bitmap Original;
        public Bitmap Preview;

        public void Dispose()
        {
            if (Original != null)
                Original.Dispose();
            if (Preview != null)
                Preview.Dispose();
            Original = null;
            Preview = null;
        }
    }

    internal static class PhotoLoader
    {
        /// <summary>Legge la foto (con orientamento EXIF) e prepara la copia ridotta per l'anteprima.</summary>
        public static LoadedPhoto Load(string path, float dpiX, float dpiY)
        {
            Bitmap original = ImageFiles.Load(path, true);
            try
            {
                original.SetResolution(dpiX, dpiY);
                Bitmap preview = ImageFiles.CreatePreview(original);
                return new LoadedPhoto { Original = original, Preview = preview };
            }
            catch
            {
                original.Dispose();
                throw;
            }
        }
    }

    /// <summary>
    /// Prepara in background la foto successiva mentre l'utente lavora su quella corrente,
    /// cosi' "Salva e avanti" la mostra subito. Una sola foto alla volta e' in preparazione.
    /// Tutti i metodi vanno chiamati dal thread della finestra.
    /// </summary>
    internal sealed class PhotoPrefetcher : IDisposable
    {
        private string path;
        private Task<LoadedPhoto> task;

        /// <summary>Avvia la preparazione di una foto (se non e' gia' quella in corso).</summary>
        public void Start(string photoPath, float dpiX, float dpiY)
        {
            if (task != null && string.Equals(path, photoPath, StringComparison.OrdinalIgnoreCase))
                return;

            Discard();

            TaskCompletionSource<LoadedPhoto> source = new TaskCompletionSource<LoadedPhoto>(TaskCreationOptions.RunContinuationsAsynchronously);
            Thread worker = new Thread(() =>
            {
                try
                {
                    source.SetResult(PhotoLoader.Load(photoPath, dpiX, dpiY));
                }
                catch (Exception ex)
                {
                    source.SetException(ex);
                }
            });
            //priorita' bassa: l'anteprima della foto corrente deve restare fluida
            worker.Priority = ThreadPriority.BelowNormal;
            worker.IsBackground = true;
            worker.Name = "Precaricamento foto";

            path = photoPath;
            task = source.Task;
            worker.Start();
        }

        /// <summary>
        /// Restituisce la foto preparata per questo percorso, aspettando se non e' ancora pronta.
        /// Restituisce null se non c'e' o se la preparazione e' fallita: in quel caso chi chiama
        /// carica la foto da se' e vede l'errore normale.
        /// </summary>
        public LoadedPhoto Take(string photoPath)
        {
            if (task == null || !string.Equals(path, photoPath, StringComparison.OrdinalIgnoreCase))
                return null;

            Task<LoadedPhoto> current = task;
            task = null;
            path = null;

            try
            {
                return current.GetAwaiter().GetResult();
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>Annulla la foto in preparazione e libera la memoria quando e' pronta.</summary>
        public void Discard()
        {
            Task<LoadedPhoto> current = task;
            task = null;
            path = null;

            if (current == null)
                return;

            current.ContinueWith(t =>
            {
                if (t.Status == TaskStatus.RanToCompletion)
                    t.Result.Dispose();
                else
                    GC.KeepAlive(t.Exception);   //l'errore viene osservato e ignorato
            }, TaskScheduler.Default);
        }

        public void Dispose()
        {
            Discard();
        }
    }
}
