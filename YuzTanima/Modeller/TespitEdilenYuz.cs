using OpenCvSharp;

namespace YuzTanima.Modeller
{
    public class TespitEdilenYuz
    {
        public Rect Konum { get; }
        public TanimaSonucu Sonuc { get; set; }
        public bool Gulumsuyor { get; set; }
        public bool Gizlendi { get; set; }

        public TespitEdilenYuz(Rect konum)
        {
            Konum = konum;
        }

        public int Alan => Konum.Width * Konum.Height;
    }
}
