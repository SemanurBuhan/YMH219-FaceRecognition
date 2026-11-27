using System;
using System.IO;
using OpenCvSharp;
using YuzTanima.Servisler;

namespace YuzTanima.Yardimcilar
{
    public static class GoruntuIslemleri
    {
        public static Mat DosyadanOku(string dosyaYolu, ImreadModes mod)
        {
            byte[] veri = File.ReadAllBytes(dosyaYolu);
            Mat resim = Cv2.ImDecode(veri, mod);
            if (resim.Empty())
            {
                resim.Dispose();
                return null;
            }
            return resim;
        }

        public static void DosyayaYaz(Mat resim, string dosyaYolu)
        {
            byte[] veri;
            if (!Cv2.ImEncode(".png", resim, out veri))
            {
                throw new IOException("Görüntü PNG olarak kaydedilemedi.");
            }
            File.WriteAllBytes(dosyaYolu, veri);
        }

        public static Mat Kucult(Mat resim, int enFazlaGenislik, int enFazlaYukseklik)
        {
            double olcek = Math.Min((double)enFazlaGenislik / resim.Width, (double)enFazlaYukseklik / resim.Height);
            if (olcek >= 1.0)
            {
                return resim.Clone();
            }

            Mat kucuk = new Mat();
            Cv2.Resize(resim, kucuk, new Size(0, 0), olcek, olcek, InterpolationFlags.Area);
            return kucuk;
        }

        public static Mat GriyeCevir(Mat renkli)
        {
            Mat gri = new Mat();
            Cv2.CvtColor(renkli, gri, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gri, gri);
            return gri;
        }

        public static Mat YuzuHazirla(Mat griKare, Rect yuz)
        {
            Rect alan = yuz.Intersect(new Rect(0, 0, griKare.Width, griKare.Height));
            using (Mat bolge = new Mat(griKare, alan))
            {
                Mat hazir = new Mat();
                Cv2.Resize(bolge, hazir, new Size(YuzTanici.YuzBoyutu, YuzTanici.YuzBoyutu), 0, 0, InterpolationFlags.Area);
                Cv2.EqualizeHist(hazir, hazir);
                return hazir;
            }
        }

        public static Mat YuzuKes(Mat kare, Rect yuz)
        {
            int pay = yuz.Width / 6;
            Rect alan = new Rect(yuz.X - pay, yuz.Y - pay, yuz.Width + pay * 2, yuz.Height + pay * 2);
            alan = alan.Intersect(new Rect(0, 0, kare.Width, kare.Height));
            using (Mat bolge = new Mat(kare, alan))
            {
                return bolge.Clone();
            }
        }

        public static void Bulaniklastir(Mat kare, Rect yuz)
        {
            Rect alan = yuz.Intersect(new Rect(0, 0, kare.Width, kare.Height));
            if (alan.Width < 2 || alan.Height < 2)
            {
                return;
            }

            using (Mat bolge = new Mat(kare, alan))
            using (Mat kucuk = new Mat())
            {
                Cv2.Resize(bolge, kucuk, new Size(12, 12), 0, 0, InterpolationFlags.Area);
                Cv2.Resize(kucuk, bolge, bolge.Size(), 0, 0, InterpolationFlags.Nearest);
            }
        }
    }
}
