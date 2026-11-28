# YMH219-SpeechApp

C# (.NET 9.0 Windows Forms) ve `System.Speech` kütüphanesi kullanılarak geliştirilmiş **Metin Okuma (Text-to-Speech) ve Konuşma Tanıma (Speech-to-Text)** masaüstü uygulaması.

## Özellikler
- **Metin Okuma (TTS):** Girilen metni seslendirme, duraklatma/devam ettirme, durdurma ve temizleme; ses ve konuşma hızı ayarı.
- **Konuşma Tanıma (STT):** Mikrofon üzerinden konuşmayı metne çevirme, dinlemeyi başlatma/durdurma, tanınan ifadeleri listeleme ve `.txt` dosyası olarak kaydetme.
- **Durum ve Hata Yönetimi:** Aktif işlem durumunu arayüzde gösterme ve mikrofon/dil paketi/servis hatalarında kullanıcıyı bilgilendirme.

## Gereksinimler
- Windows işletim sistemi ve .NET 9.0 (`net9.0-windows`)
- `System.Speech` NuGet paketi
- Çalışan bir mikrofon ve Windows gizlilik ayarlarında mikrofon erişim izni
- Sistemde kurulu konuşma tanıma ve metin okuma dil paketleri (örneğin `English (United States)`)

## Çalıştırma
1. Depoyu bilgisayarına klonla veya indir.
2. `YMH219-SpeechApp.sln` dosyasını Visual Studio ile aç.
3. Gerekirse `System.Speech` NuGet paketini geri yükle/kur.
4. Projeyi derleyip `F5` ile çalıştır.

## Ekran Görüntüleri

### Metin Okuma ve Arayüz Görünümü
![TTS ve Durum Göstergesi](screenshots/tts-speaking.png)

### Konuşma Tanıma Çalışma Anı
![STT Konuşma Tanıma](screenshots/stt-recognizing.png)

## Öğrenci Bilgileri
* **Ad Soyad:** Yiğit Alper Ayhan
* **Öğrenci Numarası:** 250542014