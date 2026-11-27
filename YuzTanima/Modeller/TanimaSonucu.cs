using System;

namespace YuzTanima.Modeller
{
    public class TanimaSonucu
    {
        public string KisiAdi { get; }
        public string EnYakinKisi { get; }
        public double Mesafe { get; }
        public bool Tanindi { get; }
        public int GuvenYuzdesi { get; }

        public TanimaSonucu(string enYakinKisi, double mesafe, double esik)
        {
            EnYakinKisi = enYakinKisi;
            Mesafe = mesafe;
            Tanindi = enYakinKisi != null && mesafe <= esik;
            KisiAdi = Tanindi ? enYakinKisi : "Bilinmeyen";

            double guven = 100 - (mesafe / esik) * 50;
            GuvenYuzdesi = (int)Math.Round(Math.Max(0, Math.Min(100, guven)));
        }

        public string EtiketYazisi => KisiAdi + "  %" + GuvenYuzdesi;
    }
}
