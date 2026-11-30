# Kuş Uçuşu — YMH219 Flappy Bird Ödevi

Kuş Uçuşu, hareketli engellerin arasından geçerek puan topladığın
Flappy Bird benzeri bir Windows masaüstü oyunudur.

## Derlenmiş Release sürümü

**v1.0.0 · Windows · AnyCPU**: [Derlenmiş Release ZIP’ini indir](https://github.com/melikegcncodes/YMH219-FlappyBird/releases/download/v1.0.0/YMH219-FlappyBird-Release-Windows-AnyCPU.zip).

1. ZIP dosyasının tamamını bir klasöre çıkarın.
2. İçindeki `FlappyBird.exe` dosyasını çalıştırın.
3. EXE ile birlikte gelen `.config`, DLL ve varsa `Models` klasörünü aynı dosya düzeninde tutun.

Gereksinimler: Windows ve **.NET Framework 4.7.2** veya uyumlu daha yeni sürümü. Hazır paketi çalıştırmak için Visual Studio kurulumu gerekmez.

[Sürüm ayrıntıları ve SHA-256 doğrulama dosyası](https://github.com/melikegcncodes/YMH219-FlappyBird/releases/tag/v1.0.0).

## Kullanılan teknolojiler

- C#
- Windows Forms
- .NET Framework 4.7.2
- Visual Studio

## Kurulum ve çalıştırma

1. Depoyu indir veya klonla.
2. Windows’ta Visual Studio ile `FlappyBird.slnx` dosyasını aç.
3. Visual Studio’da .NET masaüstü geliştirme bileşeninin kurulu olduğundan emin ol.
4. Üstteki Start düğmesine tıkla.
5. Oyun penceresinde Yeni Oyun’a tıkla. Kuşu sıçratmak için Space tuşuna bas.

## Temel özellikler

- Kuş yer çekimiyle düşer ve Space ile sıçrar.
- İki engel çifti sola hareket eder ve soldan çıkınca sağdan geri gelir.
- Geçilen her engel çifti bir puan kazandırır.
- Kuş zemine veya bir engele çarparsa Game Over görünür.
- Yeni Oyun düğmesi kuşu, engelleri ve skoru başlangıca döndürür.

## Ekran görüntüleri

![Oyun sırasında](docs/oyun.png)
![Game Over ekranı](docs/game-over.png)

## Bilinen sınırlamalar

- Oyun Windows üzerinde çalışır.
- Skor her yeni oyunda sıfırlanır.

## Öğrenci bilgileri

- **Ad soyad** — Melike Gücin
- **Öğrenci numarası** — 240541081
