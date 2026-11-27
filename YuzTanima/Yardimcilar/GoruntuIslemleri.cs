using System;
using System.IO;
using OpenCvSharp;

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
    }
}
