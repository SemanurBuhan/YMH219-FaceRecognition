using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using OpenCvSharp;
using OpenCvSharp.Face;
using YuzTanima.Modeller;

namespace YuzTanima.Servisler
{
    public class YuzTanici : IDisposable
    {
        public const int YuzBoyutu = 100;
        public const string ModelDosyaAdi = "model.yml";
        public const string KisiDosyaAdi = "kisiler.txt";

        private LBPHFaceRecognizer model;
        private readonly List<string> kisiler = new List<string>();

        public double Esik { get; set; } = 90;
        public bool Egitildi => model != null && kisiler.Count > 0;
        public int KisiSayisi => kisiler.Count;
        public int OrnekSayisi { get; private set; }

        public void Egit(Dictionary<string, List<Mat>> ornekler)
        {
            List<Mat> resimler = new List<Mat>();
            List<int> etiketler = new List<int>();
            List<string> yeniKisiler = new List<string>();

            foreach (KeyValuePair<string, List<Mat>> kisi in ornekler)
            {
                if (kisi.Value.Count == 0)
                {
                    continue;
                }

                int etiketNo = yeniKisiler.Count;
                yeniKisiler.Add(kisi.Key);
                foreach (Mat resim in kisi.Value)
                {
                    resimler.Add(resim);
                    etiketler.Add(etiketNo);
                }
            }

            if (yeniKisiler.Count < 2)
            {
                throw new InvalidOperationException("Eğitim için en az 2 farklı kişi (etiket) gerekli.");
            }

            LBPHFaceRecognizer yeniModel = LBPHFaceRecognizer.Create();
            yeniModel.Train(resimler, etiketler);

            Sifirla();
            model = yeniModel;
            kisiler.AddRange(yeniKisiler);
            OrnekSayisi = resimler.Count;
        }

        public TanimaSonucu Tani(Mat hazirYuz)
        {
            int etiketNo;
            double mesafe;
            model.Predict(hazirYuz, out etiketNo, out mesafe);

            string enYakinKisi = null;
            if (etiketNo >= 0 && etiketNo < kisiler.Count)
            {
                enYakinKisi = kisiler[etiketNo];
            }
            return new TanimaSonucu(enYakinKisi, mesafe, Esik);
        }

        public void Kaydet(string klasor)
        {
            Directory.CreateDirectory(klasor);
            model.Write(Path.Combine(klasor, ModelDosyaAdi));
            File.WriteAllLines(Path.Combine(klasor, KisiDosyaAdi), kisiler, Encoding.UTF8);
        }

        public bool Yukle(string klasor)
        {
            string modelYolu = Path.Combine(klasor, ModelDosyaAdi);
            string kisiYolu = Path.Combine(klasor, KisiDosyaAdi);

            if (!File.Exists(modelYolu))
            {
                return false;
            }
            if (!File.Exists(kisiYolu))
            {
                throw new FileNotFoundException("Model dosyası var ama kişi listesi (" + KisiDosyaAdi + ") bulunamadı.", kisiYolu);
            }

            List<string> okunanKisiler = new List<string>();
            foreach (string satir in File.ReadAllLines(kisiYolu, Encoding.UTF8))
            {
                if (satir.Trim().Length > 0)
                {
                    okunanKisiler.Add(satir.Trim());
                }
            }

            LBPHFaceRecognizer yuklenen = LBPHFaceRecognizer.Create();
            try
            {
                yuklenen.Read(modelYolu);
            }
            catch
            {
                yuklenen.Dispose();
                throw;
            }

            Sifirla();
            model = yuklenen;
            kisiler.AddRange(okunanKisiler);
            OrnekSayisi = 0;
            return true;
        }

        public void Sifirla()
        {
            if (model != null)
            {
                model.Dispose();
                model = null;
            }
            kisiler.Clear();
            OrnekSayisi = 0;
        }

        public void Dispose()
        {
            Sifirla();
        }
    }
}
