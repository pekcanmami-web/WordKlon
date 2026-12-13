# WordKlon

![WordKlon](ekran.png)

C# ve WPF ile yazılmış basit bir masaüstü metin editörü. Belgeleri parola ile şifreleyerek kaydedebilir.

## Özellikler

- Yeni belge, açma, kaydetme
- Kalın, italik ve altı çizili yazı biçimlendirme
- Yazdırma
- Kaydederken isteğe bağlı parola koruması
  - RTF, TXT ve HTML: AES-256 ile şifrelenir (PBKDF2 anahtar türetme, her kayıtta rastgele salt ve IV)
  - PDF: AES-128 şifreli PDF olarak kaydedilir
- Şifreli belge açılırken parola sorulur

## Kayıt formatları

| Format | Not |
|--------|-----|
| RTF | Biçimlendirme korunur |
| TXT | Düz metin |
| HTML | Sadece düz metin içerir, biçimlendirme yok |
| PDF | Sadece düz metin yazılır, biçimlendirme yok. Sadece kaydedilir, uygulamada açılamaz |

## Gereksinimler

- Windows
- .NET 8 SDK

## Çalıştırma

    git clone https://github.com/pekcanmami-web/WordKlon.git
    cd WordKlon
    dotnet run

Veya `WordKlon.csproj` dosyasını Visual Studio 2022 ile açıp F5'e bas.

## Kullanılan paketler

- iTextSharp.LGPLv2.Core (PDF üretimi)
