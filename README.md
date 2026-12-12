# YMH219-Translator – Çok Dilli Sözlük ve Çeviri Uygulaması

## 1. Proje Adı ve Kısa Açıklama

**YMH219-Translator**, Windows Forms ile yazılmış çok dilli bir çeviri uygulamasıdır. Kullanıcı kaynak dili ve hedef dili seçer, metni yazar ve **Çevir** düğmesine basar. Uygulama metni internetteki ücretsiz **MyMemory** çeviri API'sine **asenkron** olarak gönderir ve gelen çeviriyi ekranda gösterir.

Çeviri sürerken arayüz donmaz. İnternet yoksa ya da servis cevap vermezse anlaşılır bir hata mesajı gösterilir ve uygulama kapanmaz.

Ders: Nesne Tabanlı Programlama (YMH 219) – Ek Ödev 8

## 2. Kullanılan Teknolojiler ve NuGet Paketleri

- C#, .NET 10, Windows Forms, Visual Studio 2026
- `HttpClient` ile asenkron istek (`async/await`)
- `System.Text.Json` ile JSON çözümleme
- **Çeviri API'si:** MyMemory (ücretsiz, **API anahtarı gerektirmez**) – https://mymemory.translated.net/doc/spec.php
- **NuGet paketi:** Ek bir NuGet paketi kullanılmadı, yalnızca .NET'in kendi kütüphaneleri kullanıldı.
- API anahtarı kullanılmadığı için repoda anahtar veya şifre yoktur.

## 3. Kurulum ve Çalıştırma Adımları

1. Gereksinimler: Windows, Visual Studio (".NET masaüstü geliştirme" iş yükü), .NET 10 SDK ve internet bağlantısı.
2. Repoyu indir: `git clone https://github.com/ZehraOzdmr/YMH219-Translator.git` komutuyla ya da GitHub'da yeşil **Code** → **Download ZIP** ile.
3. Çözüm dosyasını (`.slnx`) Visual Studio ile aç.
4. `F5` tuşuna bas (ya da yeşil **Başlat** düğmesi). Uygulama açılır.
5. Herhangi bir API anahtarı veya ayar girmek gerekmez.

## 4. Ana Özellikler

- 12 dil arasında çeviri: Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Portekizce, Rusça, Arapça, Japonca, Korece, Çince.
- Kaynak ve hedef dil açılır listelerden (`ComboBox`) seçilir. **Değiştir** düğmesi dilleri yer değiştirir.
- Asenkron istek (`HttpClient` + `async/await`): çeviri sürerken pencere donmaz, ilerleme çubuğu döner, düğmeler kilitlenir.
- Metin uzunluğu sayacı (en fazla 500 bayt). `Ctrl+Enter` ile de çeviri yapılır.
- Çeviri sonrası eşleşme oranı durum çubuğunda gösterilir.
- Hata yönetimi: internet yok, servis hatası, zaman aşımı, günlük limit, boş metin, çok uzun metin ve aynı dil seçimi için anlaşılır Türkçe mesajlar. Uygulama hata olunca kapanmaz.
- Kod yapısı:
  - `CeviriServisi.cs`: API ile konuşan ayrı servis sınıfı
  - `CeviriModelleri.cs`: `CeviriSonucu` ve `CeviriHatasi` sınıfları
  - `Dil.cs`: hazır dil listesi
  - `Form1.cs`: arayüz

## 5. Ekran Görüntüleri

### Ekran 1 – İngilizce → Türkçe çeviri

<img width="892" height="686" alt="Ekran görüntüsü 2026-12-12 090644" src="https://github.com/user-attachments/assets/d8896db7-a884-4dd1-96ab-45f8bc2821fb" />


### Ekran 2 – İnternet yokken hata mesajı (Uçak modu)

<img width="900" height="692" alt="Ekran görüntüsü 2026-12-12 090752" src="https://github.com/user-attachments/assets/a1d80446-9b1c-491b-baae-0eb119ba15c4" />

### Ekran 3 – İngilizce → Fransızca çeviri

<img width="490" height="526" alt="Ekran görüntüsü 2026-12-12 090821" src="https://github.com/user-attachments/assets/422e955d-1785-49fa-8fd2-793b0ac5839a" />


### Ekran 4 – Çince → Türkçe çeviri

<img width="895" height="687" alt="Ekran görüntüsü 2026-12-12 090902" src="https://github.com/user-attachments/assets/b30d0713-ee22-479a-bafa-ea7af632cf85" />


## 6. Bilinen Sınırlamalar ve Geliştirme Notları

- Servis tek istekte en fazla 500 bayt (yaklaşık 250 harf) kabul eder. Daha uzun metinler için uyarı verilir.
- Anahtarsız kullanımda günlük yaklaşık 5.000 karakterlik limit vardır. Limit dolarsa uygulama uyarı gösterir.
- Çeviri kalitesi servise bağlıdır. Deyimlerde ve özel isimlerde hatalı çeviri olabilir.
- Çeviri için internet bağlantısı gerekir.
- Geliştirme fikirleri: çeviri geçmişi listesi, geçmişi dosyaya kaydetme, çeviriyi sesli okuma.

## 7. Öğrenci Bilgileri

- **Ad Soyad:** Zehra Özdemir
- **Öğrenci No:** 250541082
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
- **GitHub:** https://github.com/ZehraOzdmr
