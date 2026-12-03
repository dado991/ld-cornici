using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace LDCornici
{
    /// <summary>
    /// Lettura e scrittura dei file immagine.
    /// </summary>
    internal static class ImageFiles
    {
        private const int ExifOrientationId = 0x0112;

        // Qualita' JPEG usata per l'esportazione (il valore predefinito di GDI+ e' piu' basso).
        private const long QualitaJpeg = 95L;

        /// <summary>
        /// Carica un'immagine in una copia in memoria e chiude subito il file,
        /// cosi' il file non resta bloccato. Se richiesto applica l'orientamento EXIF.
        /// </summary>
        public static Bitmap Load(string path, bool applyExifOrientation)
        {
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (Image source = Image.FromStream(fs, false, false))
            {
                RotateFlipType rotation = applyExifOrientation ? ReadExifRotation(source) : RotateFlipType.RotateNoneFlipNone;
                Bitmap copy = new Bitmap(source);
                if (rotation != RotateFlipType.RotateNoneFlipNone)
                    copy.RotateFlip(rotation);
                return copy;
            }
        }

        /// <summary>
        /// Salva l'immagine nel formato richiesto. I JPEG usano una qualita' alta.
        /// </summary>
        public static void Save(Bitmap bmp, string path, ImageFormat format)
        {
            if (format.Guid == ImageFormat.Jpeg.Guid)
            {
                ImageCodecInfo codec = ImageCodecInfo.GetImageEncoders().FirstOrDefault(c => c.FormatID == ImageFormat.Jpeg.Guid);
                if (codec != null)
                {
                    using (EncoderParameters parameters = new EncoderParameters(1))
                    using (EncoderParameter quality = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, QualitaJpeg))
                    {
                        parameters.Param[0] = quality;
                        bmp.Save(path, codec, parameters);
                        return;
                    }
                }
            }
            bmp.Save(path, format);
        }

        private static RotateFlipType ReadExifRotation(Image image)
        {
            try
            {
                if (!image.PropertyIdList.Contains(ExifOrientationId))
                    return RotateFlipType.RotateNoneFlipNone;

                PropertyItem item = image.GetPropertyItem(ExifOrientationId);
                if (item == null || item.Value == null || item.Value.Length < 2)
                    return RotateFlipType.RotateNoneFlipNone;

                switch (BitConverter.ToUInt16(item.Value, 0))
                {
                    case 2: return RotateFlipType.RotateNoneFlipX;
                    case 3: return RotateFlipType.Rotate180FlipNone;
                    case 4: return RotateFlipType.Rotate180FlipX;
                    case 5: return RotateFlipType.Rotate90FlipX;
                    case 6: return RotateFlipType.Rotate90FlipNone;
                    case 7: return RotateFlipType.Rotate270FlipX;
                    case 8: return RotateFlipType.Rotate270FlipNone;
                    default: return RotateFlipType.RotateNoneFlipNone;
                }
            }
            catch (Exception)
            {
                // Se l'orientamento non si legge, la foto resta com'e'.
                return RotateFlipType.RotateNoneFlipNone;
            }
        }
    }
}
