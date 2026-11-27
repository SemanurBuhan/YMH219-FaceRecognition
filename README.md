# Yüz Tanıma Uygulaması 🙂

Nesne Tabanlı Programlama dersi için yaptığım, **OpenCV** kullanan bir yüz algılama ve yüz tanıma uygulaması. Kameradan ya da seçilen bir fotoğraftan yüzleri buluyor, etrafına kutu çiziyor ve daha önce örneği eklenmiş kişileri adıyla tanıyor. Föydeki isteklere ek olarak gülümseme algılama ve tanınmayan yüzleri bulanıklaştıran bir gizlilik modu da ekledim.

## Ekran Görüntüleri

**Tanıma ve gülümseme algılama:** Örnekleri eklenip model eğitildikten sonra yüz "kişi3" olarak tanındı ve gülümsediği algılandı.

<img src="screenshots/01-tanima-ve-gulumseme.png" width="700">

**Gizlilik modu:** Aynı yüz, model onu henüz tanımıyorken. Tanınmayan yüz pikselleştirilip "Gizlendi" olarak gösteriliyor.

<img src="screenshots/02-gizlilik-modu.png" width="700">

> Ekran görüntülerinde gerçek bir kişi yerine yapay zekâ ile üretilmiş bir yüz görseli (Pixabay) kullandım.

## Kullanılan Teknolojiler

- C# ve .NET 10
- Windows Forms
- Visual Studio 2026
- NuGet paketleri:
  - **OpenCvSharp4** (4.13.0.20260627): OpenCV'yi C# ile kullanmak için
  - **OpenCvSharp4.runtime.win**: OpenCV'nin Windows'ta çalışması için gereken dosyalar
  - **OpenCvSharp4.Extensions**: OpenCV görüntüsünü ekranda göstermek için (Bitmap'e çevirme)
- Yüz ve gülümseme bulmak için OpenCV'nin hazır **Haar Cascade** modelleri (`Assets` klasöründeki .xml dosyaları)
- Yüz tanıma için **LBPH** (Local Binary Patterns Histograms) yöntemi

## Nasıl Çalıştırılır?

1. Projeyi klonlayın:
   ```
   git clone https://github.com/SemanurBuhan/YMH219-FaceRecognition.git
   ```
2. `YuzTanima.sln` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın. İlk derlemede NuGet paketleri otomatik iner, bu yüzden internet bağlantısı gerekir.
4. Kamera kullanılacaksa Windows Ayarlar > Gizlilik ve güvenlik > Kamera kısmından masaüstü uygulamalarına izin verilmiş olmalı.

**Kullanım sırası:**
1. **Kamera Başlat** ile kamerayı açın ya da **Görüntü Seç** ile bir fotoğraf seçin.
2. Kişi adını yazıp **Örnek Ekle** (tek örnek) veya **10 Örnek Çek** (kameradan otomatik 10 örnek) ile yüz örneği toplayın.
3. En az 2 farklı kişi için örnek ekledikten sonra **Modeli Eğit**'e basın.
4. Artık tanınan yüzlerin üstünde ad ve benzerlik yüzdesi görünür.

## Özellikler

- **Kamera ve fotoğraf:** Kamera başlatılıp durdurulabiliyor. Kamera görüntüsü ayna gibi gösteriliyor. İstenirse bilgisayardan JPG, PNG veya BMP bir fotoğraf açılabiliyor.
- **Yüz algılama:** Bulunan her yüzün etrafına kutu çiziliyor. Aynı karede birden fazla yüz algılanabiliyor.
- **Örnek toplama:** Yüz örnekleri kişi adına göre ayrı klasörlere kaydediliyor. "10 Örnek Çek" kameradan kısa aralıklarla 10 örnek alıyor. Listede her kişinin kaç örneği olduğu görünüyor. Kişi silinebiliyor.
- **Model eğitimi:** Toplanan örneklerle LBPH modeli eğitiliyor. En az 2 kişi ve kişi başına en az 5 örnek gerekiyor. Eğitilen model kaydediliyor ve program tekrar açıldığında kendiliğinden yükleniyor.
- **Tanıma:** Tanınan yüz yeşil kutuyla, adı ve benzerlik yüzdesiyle gösteriliyor (örneğin "kişi3 %100"). Tanınmayan yüz kırmızı kutuyla "Bilinmeyen" olarak gösteriliyor.
- **Eşik ayarı:** Kaydırıcıyla tanımanın ne kadar seçici olacağı ayarlanabiliyor. OpenCV her tanımada bir "mesafe" değeri veriyor. Mesafe eşikten küçükse kişi tanınmış sayılıyor. Mesafe ne kadar küçükse yüz o kadar benziyor.
- **Tanıma sonuçları:** Tanınan kişiler saatiyle, yüzdesiyle ve mesafe değeriyle listeye yazılıyor.
- **Gülümseme algılama:** Yüzün alt kısmında gülümseme aranıyor, bulunursa "Gülümsüyor :)" etiketi çıkıyor.
- **Gizlilik modu:** Tanınmayan yüzler pikselleştiriliyor. Bu moddayken gizlenen yüzler klasöre de kaydedilmiyor.
- **Algılanan yüzleri kaydetme:** İşaretlenirse algılanan yüzler 2 saniyede bir klasöre kaydediliyor.
- **Fotoğrafı kaydet:** Ekrandaki görüntü kutular ve etiketlerle birlikte PNG olarak kaydedilebiliyor.
- **Alt bilgi çubuğu:** Yüz sayısı ve FPS (saniyede işlenen kare sayısı) gösteriliyor.
- **Hata kontrolleri:** Kamera bulunamazsa ya da başka bir program tarafından kullanılıyorsa uyarı veriliyor. Yüz algılama model dosyası (Assets klasöründeki .xml) yoksa hata mesajı çıkıyor ve kamera ile fotoğraf seçme kapatılıyor. Kayıtlı model dosyası bozulmuşsa program kapanmıyor, modelin yeniden eğitilmesini söylüyor.

## Gizlilik ve Güvenlik

- Yüz örnekleri, eğitilen model ve kaydedilen yüzler sadece bilgisayarda tutuluyor: `C:\Users\<kullanıcı>\AppData\Local\YuzTanima`
- Bu klasör proje klasörünün dışında olduğu için GitHub'a yüklenmiyor. OneDrive gibi bulut klasörlerinde de değil.
- Uygulamayı sadece kendi yüzümle ve izin alınan kişilerin örnekleriyle denedim. Repoya hiçbir yüz örneği eklemedim.

## Kodun Yapısı

- **Servisler/Kamera:** Kamerayı açıp kapatıyor ve kameradan kare alıyor.
- **Servisler/YuzAlgilayici:** Haar Cascade ile yüzleri ve gülümsemeyi buluyor.
- **Servisler/YuzTanici:** LBPH modelini eğitiyor, kaydediyor, yüklüyor ve yüzün kime ait olduğunu tahmin ediyor.
- **Servisler/OrnekDeposu:** Yüz örneklerini kişi klasörlerine kaydediyor, listeliyor ve siliyor.
- **Modeller/TespitEdilenYuz:** Bulunan bir yüzün yeri, tanıma sonucu, gülümseyip gülümsemediği ve gizlenip gizlenmediği.
- **Modeller/TanimaSonucu:** Tahmin edilen kişi, mesafe değeri ve yüzde.
- **Modeller/KisiBilgisi:** Kişi adı ve örnek sayısı.
- **Yardimcilar/GoruntuIslemleri:** Görüntüyü griye çevirme, küçültme, yüzü kesme ve pikselleştirme gibi işlemler.
- **Yardimcilar/Cizici:** Kutuları ve etiketleri çiziyor. OpenCV'nin yazı fonksiyonu Türkçe karakterleri (ş, ğ, ı) gösteremediği için yazıları C#'ın kendi çizim araçlarıyla yazdım.
- **AnaForm:** Arayüz ve butonların yaptığı işler.

Derste gördüğümüz sınıflar, kapsülleme, listeler ve sözlükler (`Dictionary`), dosya işlemleri, `IDisposable` ile kaynakları serbest bırakma ve hata yakalama (try-catch) konularını bu projede kullandım.

## Bilinen Sınırlamalar

- Haar Cascade en iyi düz bakan yüzlerde çalışıyor. Yüz çok yana dönükse, ışık azsa ya da yüz kameraya çok uzaksa algılanmayabiliyor.
- LBPH basit bir yöntem. Işık ve açı değişince tanıma yüzdesi düşebiliyor. Kişi başına farklı açılardan çekilmiş daha çok örnek eklemek sonucu iyileştiriyor.
- Örnekler ve tanınan görüntü aynı fotoğraftan alınırsa sonuç %100 ve mesafe 0 çıkıyor, çünkü model birebir aynı yüzü görüyor. Kamerada gerçek kullanımda bu değerler daha düşük çıkıyor.
- Gülümseme algılama ışığa çok bağlı. Bazen gülümsemeyi kaçırabiliyor ya da yanlış algılayabiliyor.
- Sadece Windows'ta ve 64 bit sistemde çalışıyor. Proje klasörünün yolunda Türkçe karakter varsa OpenCV model dosyasını açamayabiliyor.
- Eşik değeri kaydedilmiyor, program her açıldığında 90'dan başlıyor.
- Kamera olarak hep bilgisayarın ilk kamerası kullanılıyor. Birden fazla kamera varsa seçme imkânı yok.

## Hazırlayan

- **Ad Soyad:** Semanur Buhan
- **Öğrenci No:** 250541007
- **Ders:** YMH219 Nesne Tabanlı Programlama
