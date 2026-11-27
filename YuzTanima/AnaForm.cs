using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using YuzTanima.Modeller;
using YuzTanima.Servisler;
using YuzTanima.Yardimcilar;

namespace YuzTanima
{
    public partial class AnaForm : Form
    {
        private readonly Kamera kamera = new Kamera();
        private readonly Mat kare = new Mat();
        private readonly Stopwatch fpsSaati = new Stopwatch();
        private YuzAlgilayici algilayici;
        private Mat secilenGoruntu;
        private Mat sonGriKare;
        private List<TespitEdilenYuz> sonYuzler = new List<TespitEdilenYuz>();
        private int okunamayanKareSayisi;
        private int fpsKareSayisi;

        public AnaForm()
        {
            InitializeComponent();
            picGoruntu.Paint += PicGoruntu_Paint;
            btnKameraBaslat.Click += BtnKameraBaslat_Click;
            btnKameraDurdur.Click += BtnKameraDurdur_Click;
            btnGorselSec.Click += BtnGorselSec_Click;
            tmrKamera.Tick += TmrKamera_Tick;
            Shown += AnaForm_Shown;
            FormClosing += AnaForm_FormClosing;
        }

        private void AnaForm_Shown(object sender, EventArgs e)
        {
            ModelleriYukle();
            DugmeleriGuncelle();
        }

        private void ModelleriYukle()
        {
            string klasor = Path.Combine(Application.StartupPath, "Assets");
            string yuzModeli = Path.Combine(klasor, "haarcascade_frontalface_default.xml");

            try
            {
                algilayici = new YuzAlgilayici(yuzModeli);
                lblDurum.Text = "Yüz algılama modeli yüklendi. Kamerayı başlatabilir ya da bir görüntü seçebilirsiniz.";
            }
            catch (Exception ex)
            {
                algilayici = null;
                lblDurum.Text = "Model dosyası bulunamadı! Kamera ve görüntü seçme kapatıldı.";
                MessageBox.Show(ex.Message + "\n\nAranan dosya:\n" + yuzModeli +
                    "\n\nAssets klasöründeki .xml dosyalarının silinmediğinden emin olun.",
                    "Model Dosyası Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void DugmeleriGuncelle()
        {
            bool modelVar = algilayici != null;
            bool kameraAcik = kamera.Acik;

            btnKameraBaslat.Enabled = modelVar && !kameraAcik;
            btnKameraDurdur.Enabled = kameraAcik;
            btnGorselSec.Enabled = modelVar;
        }

        private void BtnKameraBaslat_Click(object sender, EventArgs e)
        {
            lblDurum.Text = "Kamera açılıyor, lütfen bekleyin...";
            statusStrip.Refresh();
            Cursor = Cursors.WaitCursor;
            bool acildi = kamera.Ac(0);
            Cursor = Cursors.Default;

            if (!acildi)
            {
                lblDurum.Text = "Kamera açılamadı.";
                MessageBox.Show("Kamera bulunamadı veya başka bir uygulama tarafından kullanılıyor.\n\n" +
                    "- Kameranın bağlı ve açık olduğundan emin olun.\n" +
                    "- Windows Ayarlar > Gizlilik ve güvenlik > Kamera bölümünden masaüstü uygulamalarına izin verin.\n" +
                    "- Kamerayı kullanan başka bir program (Zoom, Teams vb.) varsa kapatın.",
                    "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DugmeleriGuncelle();
                return;
            }

            if (secilenGoruntu != null)
            {
                secilenGoruntu.Dispose();
                secilenGoruntu = null;
            }

            okunamayanKareSayisi = 0;
            fpsKareSayisi = 0;
            fpsSaati.Restart();
            tmrKamera.Start();
            DugmeleriGuncelle();
            lblDurum.Text = "Kamera çalışıyor.";
        }

        private void BtnKameraDurdur_Click(object sender, EventArgs e)
        {
            KamerayiDurdur();
            lblDurum.Text = "Kamera durduruldu.";
        }

        private void KamerayiDurdur()
        {
            tmrKamera.Stop();
            kamera.Kapat();
            lblFps.Text = "FPS: -";
            DugmeleriGuncelle();
        }

        private void TmrKamera_Tick(object sender, EventArgs e)
        {
            if (!kamera.KareAl(kare))
            {
                okunamayanKareSayisi++;
                if (okunamayanKareSayisi > 100)
                {
                    KamerayiDurdur();
                    lblDurum.Text = "Kameradan görüntü alınamadı.";
                    MessageBox.Show("Kameradan görüntü alınamıyor. Kamera çıkarılmış ya da başka bir uygulama tarafından kullanılıyor olabilir.",
                        "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            okunamayanKareSayisi = 0;
            Cv2.Flip(kare, kare, FlipMode.Y);
            GoruntuyuIsle(kare);
            FpsHesapla();
        }

        private void FpsHesapla()
        {
            fpsKareSayisi++;
            if (fpsSaati.ElapsedMilliseconds >= 1000)
            {
                double fps = fpsKareSayisi * 1000.0 / fpsSaati.ElapsedMilliseconds;
                lblFps.Text = "FPS: " + fps.ToString("0");
                fpsKareSayisi = 0;
                fpsSaati.Restart();
            }
        }

        private void BtnGorselSec_Click(object sender, EventArgs e)
        {
            if (dlgGorselAc.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            if (kamera.Acik)
            {
                KamerayiDurdur();
            }

            Mat okunan;
            try
            {
                okunan = GoruntuIslemleri.DosyadanOku(dlgGorselAc.FileName, ImreadModes.Color);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya okunamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (okunan == null)
            {
                MessageBox.Show("Seçilen dosya görüntü olarak açılamadı. Lütfen JPG, PNG veya BMP bir dosya seçin.",
                    "Geçersiz Görüntü", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (secilenGoruntu != null)
            {
                secilenGoruntu.Dispose();
            }
            secilenGoruntu = GoruntuIslemleri.Kucult(okunan, 1280, 960);
            okunan.Dispose();

            GoruntuyuIsle(secilenGoruntu);
            DugmeleriGuncelle();
            lblDurum.Text = Path.GetFileName(dlgGorselAc.FileName) + " açıldı, " + sonYuzler.Count + " yüz bulundu.";
        }

        private void GoruntuyuIsle(Mat kaynak)
        {
            Mat gri = GoruntuIslemleri.GriyeCevir(kaynak);
            List<TespitEdilenYuz> yuzler = new List<TespitEdilenYuz>();

            foreach (Rect konum in algilayici.YuzleriBul(gri))
            {
                TespitEdilenYuz yuz = new TespitEdilenYuz(konum);
                yuzler.Add(yuz);
            }

            using (Mat goruntu = kaynak.Clone())
            {
                Bitmap resim = goruntu.ToBitmap();
                Cizici.Ciz(resim, yuzler);
                EkranaYansit(resim);
            }

            if (sonGriKare != null)
            {
                sonGriKare.Dispose();
            }
            sonGriKare = gri;
            sonYuzler = yuzler;
            lblYuzSayisi.Text = "Yüz: " + yuzler.Count;
        }

        private void EkranaYansit(Bitmap resim)
        {
            var eskiResim = picGoruntu.Image;
            picGoruntu.Image = resim;
            if (eskiResim != null)
            {
                eskiResim.Dispose();
            }
        }

        private void PicGoruntu_Paint(object sender, PaintEventArgs e)
        {
            if (picGoruntu.Image != null)
            {
                return;
            }

            using (Font yazi = new Font("Segoe UI", 13f))
            using (StringFormat bicim = new StringFormat())
            {
                bicim.Alignment = StringAlignment.Center;
                bicim.LineAlignment = StringAlignment.Center;
                e.Graphics.DrawString("Kamerayı başlatın ya da bir görüntü seçin", yazi, Brushes.Gainsboro, picGoruntu.ClientRectangle, bicim);
            }
        }

        private void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrKamera.Stop();
            kamera.Dispose();
            kare.Dispose();
            if (secilenGoruntu != null)
            {
                secilenGoruntu.Dispose();
            }
            if (sonGriKare != null)
            {
                sonGriKare.Dispose();
            }
            if (algilayici != null)
            {
                algilayici.Dispose();
            }
        }
    }
}
