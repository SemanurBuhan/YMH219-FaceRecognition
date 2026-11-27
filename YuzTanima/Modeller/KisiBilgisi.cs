namespace YuzTanima.Modeller
{
    public class KisiBilgisi
    {
        public string Ad { get; }
        public int OrnekSayisi { get; }
        public string Klasor { get; }

        public KisiBilgisi(string ad, int ornekSayisi, string klasor)
        {
            Ad = ad;
            OrnekSayisi = ornekSayisi;
            Klasor = klasor;
        }
    }
}
