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
        private CascadeClassifier gulumsemeModeli;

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

        public bool GulumsemeModeliniYukle(string modelDosyasi)
        {
            if (!File.Exists(modelDosyasi))
            {
                return false;
            }

            gulumsemeModeli = new CascadeClassifier(modelDosyasi);
            if (gulumsemeModeli.Empty())
            {
                gulumsemeModeli.Dispose();
                gulumsemeModeli = null;
                return false;
            }
            return true;
        }

        public bool GulumsemeHazir => gulumsemeModeli != null;

        public bool GulumsuyorMu(Mat griKare, Rect yuz)
        {
            if (!GulumsemeHazir)
            {
                return false;
            }

            Rect agizBolgesi = new Rect(yuz.X, yuz.Y + yuz.Height / 2, yuz.Width, yuz.Height / 2);
            agizBolgesi = agizBolgesi.Intersect(new Rect(0, 0, griKare.Width, griKare.Height));
            if (agizBolgesi.Width < 40 || agizBolgesi.Height < 20)
            {
                return false;
            }

            using (Mat bolge = new Mat(griKare, agizBolgesi))
            {
                Rect[] gulumsemeler = gulumsemeModeli.DetectMultiScale(bolge, 1.7, 22, HaarDetectionTypes.ScaleImage,
                    new Size(yuz.Width / 4, yuz.Height / 10));
                return gulumsemeler.Length > 0;
            }
        }

        public void Dispose()
        {
            yuzModeli.Dispose();
            if (gulumsemeModeli != null)
            {
                gulumsemeModeli.Dispose();
            }
        }
    }
}
