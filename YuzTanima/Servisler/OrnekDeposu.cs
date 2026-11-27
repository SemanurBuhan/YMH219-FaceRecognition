using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using OpenCvSharp;
using YuzTanima.Modeller;
using YuzTanima.Yardimcilar;

namespace YuzTanima.Servisler
{
    public class OrnekDeposu
    {
        public string AnaKlasor { get; }
        public string KisilerKlasoru { get; }
        public string AlgilananlarKlasoru { get; }

        public OrnekDeposu()
        {
            AnaKlasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YuzTanima");
            KisilerKlasoru = Path.Combine(AnaKlasor, "Kisiler");
            AlgilananlarKlasoru = Path.Combine(AnaKlasor, "Algilananlar");
            Directory.CreateDirectory(KisilerKlasoru);
        }

        public List<KisiBilgisi> KisileriListele()
        {
            List<KisiBilgisi> kisiler = new List<KisiBilgisi>();
            foreach (string klasor in Directory.GetDirectories(KisilerKlasoru).OrderBy(k => k))
            {
                int ornekSayisi = Directory.GetFiles(klasor, "*.png").Length;
                kisiler.Add(new KisiBilgisi(Path.GetFileName(klasor), ornekSayisi, klasor));
            }
            return kisiler;
        }

        public int OrnekKaydet(string kisiAdi, Mat hazirYuz)
        {
            string klasor = Path.Combine(KisilerKlasoru, kisiAdi);
            Directory.CreateDirectory(klasor);

            string dosyaAdi = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
            GoruntuIslemleri.DosyayaYaz(hazirYuz, Path.Combine(klasor, dosyaAdi));
            return Directory.GetFiles(klasor, "*.png").Length;
        }

        public void KisiSil(string kisiAdi)
        {
            string klasor = Path.Combine(KisilerKlasoru, kisiAdi);
            if (!Directory.Exists(klasor))
            {
                return;
            }

            for (int deneme = 1; deneme <= 5; deneme++)
            {
                try
                {
                    foreach (string dosya in Directory.GetFiles(klasor))
                    {
                        File.SetAttributes(dosya, FileAttributes.Normal);
                        File.Delete(dosya);
                    }
                    File.SetAttributes(klasor, FileAttributes.Normal);
                    Directory.Delete(klasor, true);
                    return;
                }
                catch (IOException) when (deneme < 5)
                {
                    Thread.Sleep(300);
                }
                catch (UnauthorizedAccessException) when (deneme < 5)
                {
                    Thread.Sleep(300);
                }
            }
        }

        public Dictionary<string, List<Mat>> OrnekleriYukle()
        {
            Dictionary<string, List<Mat>> ornekler = new Dictionary<string, List<Mat>>();
            foreach (KisiBilgisi kisi in KisileriListele())
            {
                List<Mat> resimler = new List<Mat>();
                foreach (string dosya in Directory.GetFiles(kisi.Klasor, "*.png"))
                {
                    Mat resim = GoruntuIslemleri.DosyadanOku(dosya, ImreadModes.Grayscale);
                    if (resim == null)
                    {
                        continue;
                    }
                    if (resim.Width != YuzTanici.YuzBoyutu || resim.Height != YuzTanici.YuzBoyutu)
                    {
                        Cv2.Resize(resim, resim, new Size(YuzTanici.YuzBoyutu, YuzTanici.YuzBoyutu));
                    }
                    resimler.Add(resim);
                }

                if (resimler.Count > 0)
                {
                    ornekler.Add(kisi.Ad, resimler);
                }
            }
            return ornekler;
        }

        public string AlgilananYuzuKaydet(Mat yuz)
        {
            Directory.CreateDirectory(AlgilananlarKlasoru);
            string dosya = Path.Combine(AlgilananlarKlasoru, "yuz_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png");
            GoruntuIslemleri.DosyayaYaz(yuz, dosya);
            return dosya;
        }

        public static string AdiTemizle(string ad)
        {
            string temiz = ad.Trim();
            foreach (char harf in Path.GetInvalidFileNameChars())
            {
                temiz = temiz.Replace(harf.ToString(), "");
            }
            return temiz.Trim('.', ' ');
        }
    }
}
