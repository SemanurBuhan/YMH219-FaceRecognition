using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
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

        private const int EnAzOrnekSayisi = 5;
        private static readonly Color HazirRengi = Color.FromArgb(39, 174, 96);
        private static readonly Color UyariRengi = Color.FromArgb(211, 84, 0);
        private static readonly Color NotrRengi = Color.FromArgb(100, 100, 100);

        private readonly YuzTanici tanici = new YuzTanici();
        private readonly OrnekDeposu depo = new OrnekDeposu();
        private readonly Dictionary<string, DateTime> sonGorulmeler = new Dictionary<string, DateTime>();
        private string otomatikOrnekKisi;
        private int otomatikOrnekSayaci;
        private DateTime sonYuzKaydi = DateTime.MinValue;
        private int kaydedilenYuzSayisi;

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
            btnOrnekEkle.Click += BtnOrnekEkle_Click;
            btnOtomatikOrnek.Click += BtnOtomatikOrnek_Click;
            tmrOrnek.Tick += TmrOrnek_Tick;
            btnKisiSil.Click += BtnKisiSil_Click;
            btnKlasorAc.Click += BtnKlasorAc_Click;
            btnModeliEgit.Click += BtnModeliEgit_Click;
            lvKisiler.SelectedIndexChanged += LvKisiler_SelectedIndexChanged;
            txtKisiAdi.KeyDown += TxtKisiAdi_KeyDown;
            trkEsik.ValueChanged += TrkEsik_ValueChanged;
            chkGulumseme.CheckedChanged += AyarKutusu_CheckedChanged;
            chkGizlilik.CheckedChanged += AyarKutusu_CheckedChanged;
            chkYuzKaydet.CheckedChanged += ChkYuzKaydet_CheckedChanged;
            btnFotoKaydet.Click += BtnFotoKaydet_Click;
        }

        private void AnaForm_Shown(object sender, EventArgs e)
        {
            ModelleriYukle();
            KisileriYenile();
            KayitliModeliYukle();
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

            string gulumsemeModeli = Path.Combine(klasor, "haarcascade_smile.xml");
            if (!algilayici.GulumsemeModeliniYukle(gulumsemeModeli))
            {
                chkGulumseme.Checked = false;
                chkGulumseme.Enabled = false;
                chkGulumseme.Text = "Gülümseme algılama (model dosyası yok)";
            }
        }

        private void DugmeleriGuncelle()
        {
            bool modelVar = algilayici != null;
            bool kameraAcik = kamera.Acik;

            btnKameraBaslat.Enabled = modelVar && !kameraAcik;
            btnKameraDurdur.Enabled = kameraAcik;
            btnGorselSec.Enabled = modelVar;
            btnOrnekEkle.Enabled = modelVar && !tmrOrnek.Enabled;
            btnOtomatikOrnek.Enabled = kameraAcik && !tmrOrnek.Enabled;
            btnKisiSil.Enabled = !tmrOrnek.Enabled;
            btnModeliEgit.Enabled = !tmrOrnek.Enabled;
            btnFotoKaydet.Enabled = picGoruntu.Image != null;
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
            OtomatikOrnegiBitir(false);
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
            sonGorulmeler.Clear();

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
                if (tanici.Egitildi)
                {
                    using (Mat hazirYuz = GoruntuIslemleri.YuzuHazirla(gri, konum))
                    {
                        yuz.Sonuc = tanici.Tani(hazirYuz);
                    }
                }
                if (chkGulumseme.Checked)
                {
                    yuz.Gulumsuyor = algilayici.GulumsuyorMu(gri, konum);
                }
                yuz.Gizlendi = chkGizlilik.Checked && (yuz.Sonuc == null || !yuz.Sonuc.Tanindi);
                yuzler.Add(yuz);
            }

            using (Mat goruntu = kaynak.Clone())
            {
                if (chkYuzKaydet.Checked)
                {
                    AlgilananYuzleriKaydet(kaynak, yuzler);
                }
                foreach (TespitEdilenYuz yuz in yuzler)
                {
                    if (yuz.Gizlendi)
                    {
                        GoruntuIslemleri.Bulaniklastir(goruntu, yuz.Konum);
                    }
                }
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
            SonuclariYaz(yuzler);
        }

        private void EkranaYansit(Bitmap resim)
        {
            var eskiResim = picGoruntu.Image;
            picGoruntu.Image = resim;
            if (eskiResim != null)
            {
                eskiResim.Dispose();
            }
            btnFotoKaydet.Enabled = true;
        }

        private void KisileriYenile()
        {
            lvKisiler.BeginUpdate();
            lvKisiler.Items.Clear();
            foreach (KisiBilgisi kisi in depo.KisileriListele())
            {
                ListViewItem satir = new ListViewItem(kisi.Ad);
                satir.SubItems.Add(kisi.OrnekSayisi.ToString());
                lvKisiler.Items.Add(satir);
            }
            lvKisiler.EndUpdate();
        }

        private void KayitliModeliYukle()
        {
            try
            {
                if (tanici.Yukle(depo.AnaKlasor))
                {
                    ModelDurumunuYaz("Kayıtlı model yüklendi: " + tanici.KisiSayisi + " kişi", HazirRengi);
                }
                else
                {
                    ModelDurumunuYaz("Model: henüz eğitilmedi", NotrRengi);
                }
            }
            catch (Exception ex)
            {
                tanici.Sifirla();
                ModelDurumunuYaz("Model dosyası okunamadı, yeniden eğitin", UyariRengi);
                MessageBox.Show("Kayıtlı tanıma modeli açılamadı:\n" + ex.Message +
                    "\n\nYüz örnekleriniz duruyor, \"Modeli Eğit\" butonuyla modeli yeniden oluşturabilirsiniz.",
                    "Model Dosyası Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ModelDurumunuYaz(string metin, Color renk)
        {
            lblModelDurum.Text = metin;
            lblModelDurum.ForeColor = renk;
        }

        private void ModelDegisti()
        {
            if (tanici.Egitildi)
            {
                ModelDurumunuYaz("Örnekler değişti, modeli yeniden eğitin", UyariRengi);
            }
            else
            {
                ModelDurumunuYaz("Örnek ekleyin, sonra modeli eğitin", NotrRengi);
            }
        }

        private string KisiAdiniAl()
        {
            string kisiAdi = OrnekDeposu.AdiTemizle(txtKisiAdi.Text);
            if (kisiAdi.Length == 0)
            {
                MessageBox.Show("Önce örnek eklenecek kişinin adını yazın.", "Kişi Adı Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtKisiAdi.Focus();
                return null;
            }
            return kisiAdi;
        }

        private TespitEdilenYuz EnBuyukYuz()
        {
            TespitEdilenYuz enBuyuk = null;
            foreach (TespitEdilenYuz yuz in sonYuzler)
            {
                if (enBuyuk == null || yuz.Alan > enBuyuk.Alan)
                {
                    enBuyuk = yuz;
                }
            }
            return enBuyuk;
        }

        private int OrnekKaydet(string kisiAdi, TespitEdilenYuz yuz)
        {
            using (Mat hazirYuz = GoruntuIslemleri.YuzuHazirla(sonGriKare, yuz.Konum))
            {
                return depo.OrnekKaydet(kisiAdi, hazirYuz);
            }
        }

        private void TxtKisiAdi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnOrnekEkle_Click(sender, e);
            }
        }

        private void BtnOrnekEkle_Click(object sender, EventArgs e)
        {
            string kisiAdi = KisiAdiniAl();
            if (kisiAdi == null)
            {
                return;
            }

            TespitEdilenYuz yuz = EnBuyukYuz();
            if (sonGriKare == null || yuz == null)
            {
                MessageBox.Show("Görüntüde yüz bulunamadı. Kamerayı başlatın ya da içinde yüz olan bir görüntü seçin.",
                    "Yüz Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int toplam = OrnekKaydet(kisiAdi, yuz);
                KisileriYenile();
                ModelDegisti();
                lblDurum.Text = kisiAdi + " için örnek eklendi (toplam " + toplam + " örnek).";
                if (sonYuzler.Count > 1)
                {
                    lblDurum.Text += " Görüntüde birden fazla yüz olduğu için en büyük yüz kullanıldı.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Örnek kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnOtomatikOrnek_Click(object sender, EventArgs e)
        {
            string kisiAdi = KisiAdiniAl();
            if (kisiAdi == null)
            {
                return;
            }
            if (!kamera.Acik)
            {
                MessageBox.Show("Otomatik örnek çekmek için önce kamerayı başlatın.", "Kamera Kapalı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            otomatikOrnekKisi = kisiAdi;
            otomatikOrnekSayaci = 0;
            prgOrnek.Value = 0;
            tmrOrnek.Start();
            DugmeleriGuncelle();
            lblDurum.Text = kisiAdi + " için örnek çekiliyor... Başınızı yavaşça biraz sağa sola çevirin.";
        }

        private void TmrOrnek_Tick(object sender, EventArgs e)
        {
            if (sonGriKare == null || sonYuzler.Count != 1)
            {
                lblDurum.Text = "Örnek için görüntüde sadece bir yüz olmalı (" + otomatikOrnekSayaci + "/" + prgOrnek.Maximum + ")";
                return;
            }

            try
            {
                OrnekKaydet(otomatikOrnekKisi, sonYuzler[0]);
            }
            catch (Exception ex)
            {
                OtomatikOrnegiBitir(false);
                MessageBox.Show("Örnek kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            otomatikOrnekSayaci++;
            prgOrnek.Value = otomatikOrnekSayaci;
            lblDurum.Text = otomatikOrnekKisi + " için örnek çekiliyor... (" + otomatikOrnekSayaci + "/" + prgOrnek.Maximum + ")";

            if (otomatikOrnekSayaci >= prgOrnek.Maximum)
            {
                OtomatikOrnegiBitir(true);
            }
        }

        private void OtomatikOrnegiBitir(bool tamamlandi)
        {
            if (!tmrOrnek.Enabled)
            {
                return;
            }

            tmrOrnek.Stop();
            if (otomatikOrnekSayaci > 0)
            {
                KisileriYenile();
                ModelDegisti();
            }
            DugmeleriGuncelle();

            if (tamamlandi)
            {
                lblDurum.Text = otomatikOrnekKisi + " için " + otomatikOrnekSayaci + " örnek eklendi. Şimdi \"Modeli Eğit\" butonuna basabilirsiniz.";
            }
        }

        private void LvKisiler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvKisiler.SelectedItems.Count > 0)
            {
                txtKisiAdi.Text = lvKisiler.SelectedItems[0].Text;
            }
        }

        private void BtnKisiSil_Click(object sender, EventArgs e)
        {
            if (lvKisiler.SelectedItems.Count == 0)
            {
                MessageBox.Show("Silmek için listeden bir kişi seçin.", "Kişi Seçilmedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string kisiAdi = lvKisiler.SelectedItems[0].Text;
            DialogResult cevap = MessageBox.Show("\"" + kisiAdi + "\" ve bütün yüz örnekleri silinsin mi?", "Kişiyi Sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                depo.KisiSil(kisiAdi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kişi silinemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            KisileriYenile();
            ModelDegisti();
            txtKisiAdi.Clear();
            lblDurum.Text = kisiAdi + " ve örnekleri silindi.";
        }

        private void BtnKlasorAc_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = depo.KisilerKlasoru, UseShellExecute = true });
        }

        private void BtnModeliEgit_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            lblDurum.Text = "Örnekler yükleniyor ve model eğitiliyor...";
            statusStrip.Refresh();

            Dictionary<string, List<Mat>> tumOrnekler = depo.OrnekleriYukle();
            Dictionary<string, List<Mat>> egitimOrnekleri = new Dictionary<string, List<Mat>>();
            List<string> atlananlar = new List<string>();

            foreach (KeyValuePair<string, List<Mat>> kisi in tumOrnekler)
            {
                if (kisi.Value.Count >= EnAzOrnekSayisi)
                {
                    egitimOrnekleri.Add(kisi.Key, kisi.Value);
                }
                else
                {
                    atlananlar.Add(kisi.Key + " (" + kisi.Value.Count + ")");
                }
            }

            try
            {
                if (egitimOrnekleri.Count < 2)
                {
                    Cursor = Cursors.Default;
                    lblDurum.Text = "Model eğitilemedi: yeterli örnek yok.";
                    MessageBox.Show("Modeli eğitmek için en az 2 farklı kişi (etiket) ve her kişi için en az " + EnAzOrnekSayisi + " örnek gerekli.\n\n" +
                        "İpucu: Sadece kendi yüzünüzle deneyecekseniz \"Semanur\" ve \"Semanur Gozluklu\" gibi iki ayrı etiket açıp " +
                        "farklı görünümlerle örnek ekleyebilirsiniz.",
                        "Yetersiz Örnek", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                tanici.Egit(egitimOrnekleri);
                tanici.Kaydet(depo.AnaKlasor);

                ModelDurumunuYaz("Model hazır: " + tanici.KisiSayisi + " kişi, " + tanici.OrnekSayisi + " örnek", HazirRengi);
                lblDurum.Text = "Model eğitildi ve kaydedildi.";
                if (atlananlar.Count > 0)
                {
                    lblDurum.Text += " Örneği az olduğu için atlananlar: " + string.Join(", ", atlananlar);
                }
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Model eğitilemedi.";
                MessageBox.Show("Model eğitilirken hata oluştu:\n" + ex.Message, "Eğitim Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                foreach (List<Mat> resimler in tumOrnekler.Values)
                {
                    foreach (Mat resim in resimler)
                    {
                        resim.Dispose();
                    }
                }
                Cursor = Cursors.Default;
            }

            sonGorulmeler.Clear();
            AyarDegisti();
        }

        private void TrkEsik_ValueChanged(object sender, EventArgs e)
        {
            tanici.Esik = trkEsik.Value;
            lblEsik.Text = "Eşik değeri: " + trkEsik.Value;
            AyarDegisti();
        }

        private void AyarDegisti()
        {
            if (!kamera.Acik && secilenGoruntu != null && algilayici != null)
            {
                GoruntuyuIsle(secilenGoruntu);
            }
        }

        private void SonuclariYaz(List<TespitEdilenYuz> yuzler)
        {
            foreach (TespitEdilenYuz yuz in yuzler)
            {
                if (yuz.Sonuc == null)
                {
                    continue;
                }

                string ad = yuz.Sonuc.KisiAdi;
                DateTime sonGorulme;
                if (sonGorulmeler.TryGetValue(ad, out sonGorulme) && (DateTime.Now - sonGorulme).TotalSeconds < 5)
                {
                    continue;
                }
                sonGorulmeler[ad] = DateTime.Now;

                string satir = DateTime.Now.ToString("HH:mm:ss") + "  " + ad.PadRight(12) + " %" +
                    yuz.Sonuc.GuvenYuzdesi.ToString().PadRight(4) + "mesafe: " + yuz.Sonuc.Mesafe.ToString("0.0");
                lstSonuclar.Items.Insert(0, satir);
                if (lstSonuclar.Items.Count > 100)
                {
                    lstSonuclar.Items.RemoveAt(lstSonuclar.Items.Count - 1);
                }
            }
        }

        private void AyarKutusu_CheckedChanged(object sender, EventArgs e)
        {
            AyarDegisti();
        }

        private void ChkYuzKaydet_CheckedChanged(object sender, EventArgs e)
        {
            if (chkYuzKaydet.Checked)
            {
                lblDurum.Text = "Algılanan yüzler şu klasöre kaydedilecek: " + depo.AlgilananlarKlasoru;
                AyarDegisti();
            }
        }

        private void AlgilananYuzleriKaydet(Mat kaynak, List<TespitEdilenYuz> yuzler)
        {
            if ((DateTime.Now - sonYuzKaydi).TotalSeconds < 2)
            {
                return;
            }

            int kaydedilen = 0;
            try
            {
                foreach (TespitEdilenYuz yuz in yuzler)
                {
                    if (yuz.Gizlendi)
                    {
                        continue;
                    }
                    using (Mat kesilenYuz = GoruntuIslemleri.YuzuKes(kaynak, yuz.Konum))
                    {
                        depo.AlgilananYuzuKaydet(kesilenYuz);
                    }
                    kaydedilen++;
                }
            }
            catch (Exception ex)
            {
                chkYuzKaydet.Checked = false;
                MessageBox.Show("Yüz kaydedilemedi, kaydetme kapatıldı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (kaydedilen > 0)
            {
                sonYuzKaydi = DateTime.Now;
                kaydedilenYuzSayisi += kaydedilen;
                lblDurum.Text = "Algılanan yüzler kaydediliyor... (bu oturumda " + kaydedilenYuzSayisi + " yüz)";
            }
        }

        private void BtnFotoKaydet_Click(object sender, EventArgs e)
        {
            if (picGoruntu.Image == null)
            {
                return;
            }

            using (Bitmap kopya = new Bitmap(picGoruntu.Image))
            {
                dlgFotoKaydet.FileName = "yuz_tanima_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
                if (dlgFotoKaydet.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    kopya.Save(dlgFotoKaydet.FileName, ImageFormat.Png);
                    lblDurum.Text = "Fotoğraf kaydedildi: " + Path.GetFileName(dlgFotoKaydet.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fotoğraf kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
            tmrOrnek.Stop();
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
            tanici.Dispose();
        }
    }
}
