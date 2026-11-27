using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using YuzTanima.Modeller;

namespace YuzTanima.Yardimcilar
{
    public static class Cizici
    {
        private static readonly Color AlgilananRengi = Color.FromArgb(52, 152, 219);
        private static readonly Color TaninanRengi = Color.FromArgb(46, 204, 113);
        private static readonly Color BilinmeyenRengi = Color.FromArgb(231, 76, 60);
        private static readonly Color GulumsemeRengi = Color.FromArgb(241, 196, 15);
        private static readonly Color GizliRengi = Color.FromArgb(127, 140, 141);

        public static void Ciz(Bitmap resim, List<TespitEdilenYuz> yuzler)
        {
            float yaziBoyutu = Math.Max(13f, resim.Width / 42f);
            float cizgiKalinligi = Math.Max(2f, resim.Width / 260f);

            using (Graphics g = Graphics.FromImage(resim))
            using (Font yazi = new Font("Segoe UI", yaziBoyutu, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                for (int i = 0; i < yuzler.Count; i++)
                {
                    TespitEdilenYuz yuz = yuzler[i];
                    Rectangle kutu = new Rectangle(yuz.Konum.X, yuz.Konum.Y, yuz.Konum.Width, yuz.Konum.Height);
                    Color renk = AlgilananRengi;
                    string etiket = "Yüz " + (i + 1);

                    if (yuz.Sonuc != null)
                    {
                        renk = yuz.Sonuc.Tanindi ? TaninanRengi : BilinmeyenRengi;
                        etiket = yuz.Sonuc.EtiketYazisi;
                    }

                    if (yuz.Gizlendi)
                    {
                        renk = GizliRengi;
                        etiket = "Gizlendi";
                    }

                    using (Pen kalem = new Pen(renk, cizgiKalinligi))
                    {
                        g.DrawRectangle(kalem, kutu);
                    }
                    EtiketCiz(g, yazi, etiket, renk, Color.White, kutu.Left, kutu.Top, true);

                    if (yuz.Gulumsuyor)
                    {
                        EtiketCiz(g, yazi, "Gülümsüyor :)", GulumsemeRengi, Color.FromArgb(40, 40, 40), kutu.Left, kutu.Bottom, false);
                    }
                }
            }
        }

        private static void EtiketCiz(Graphics g, Font yazi, string metin, Color arkaPlan, Color yaziRengi, int x, int y, bool ustte)
        {
            SizeF olcu = g.MeasureString(metin, yazi);
            int genislik = (int)olcu.Width + 8;
            int yukseklik = (int)olcu.Height + 2;
            int etiketY = ustte ? y - yukseklik : y;
            if (etiketY < 0)
            {
                etiketY = y;
            }
            if (etiketY + yukseklik > g.VisibleClipBounds.Height)
            {
                etiketY = y - yukseklik;
            }

            using (SolidBrush arka = new SolidBrush(arkaPlan))
            using (SolidBrush yaziFircasi = new SolidBrush(yaziRengi))
            {
                g.FillRectangle(arka, x, etiketY, genislik, yukseklik);
                g.DrawString(metin, yazi, yaziFircasi, x + 4, etiketY + 1);
            }
        }
    }
}
