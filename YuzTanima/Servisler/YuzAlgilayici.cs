using System;
using System.Collections.Generic;
using System.IO;
using OpenCvSharp;

namespace YuzTanima.Servisler
{
    public class YuzAlgilayici : IDisposable
    {
        private const int AlgilamaGenisligi = 480;

        private readonly CascadeClassifier yuzModeli;

        public YuzAlgilayici(string modelDosyasi)
        {
            if (!File.Exists(modelDosyasi))
            {
                throw new FileNotFoundException("Yüz algılama model dosyası bulunamadı.", modelDosyasi);
            }

            yuzModeli = new CascadeClassifier(modelDosyasi);
            if (yuzModeli.Empty())
            {
                yuzModeli.Dispose();
                throw new InvalidDataException("Yüz algılama model dosyası okunamadı: " + modelDosyasi);
            }
        }

        public List<Rect> YuzleriBul(Mat griKare)
        {
            double olcek = Math.Min(1.0, (double)AlgilamaGenisligi / griKare.Width);
            List<Rect> yuzler = new List<Rect>();

            using (Mat kucukKare = new Mat())
            {
                Cv2.Resize(griKare, kucukKare, new Size(0, 0), olcek, olcek, InterpolationFlags.Area);
                Rect[] bulunanlar = yuzModeli.DetectMultiScale(kucukKare, 1.1, 6, HaarDetectionTypes.ScaleImage, new Size(36, 36));

                foreach (Rect r in bulunanlar)
                {
                    yuzler.Add(new Rect(
                        (int)(r.X / olcek),
                        (int)(r.Y / olcek),
                        (int)(r.Width / olcek),
                        (int)(r.Height / olcek)));
                }
            }

            yuzler.Sort((a, b) => a.X.CompareTo(b.X));
            return yuzler;
        }

        public void Dispose()
        {
            yuzModeli.Dispose();
        }
    }
}
