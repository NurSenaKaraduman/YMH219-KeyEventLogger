# Key Event Logger

Yalnızca kendi penceresi odaktayken klavye olaylarını gösteren eğitsel masaüstü uygulaması. Gerçek bir keylogger değildir.

## Öğrenci

**Nursena Karaduman — 250541046**
Nesne Tabanlı Programlama (YMH219)

## Teknolojiler

C# / .NET 10 / Windows Forms / `KeyDown`, `KeyUp` / `System.IO`. Harici NuGet paketi yok.

## Kurulum ve çalıştırma

- Windows 10/11 x64, .NET 10 SDK ve Visual Studio 2026 (.NET masaüstü geliştirme) gerekir.
- Depoyu klonla, `KeyEventLogger.slnx` dosyasını Visual Studio ile aç ve F5 ile çalıştır. İlk açılışta NuGet paketlerini indirmek için internet gerekir.
- Alternatif: `Calistir.cmd` dosyasına çift tıkla ya da terminalde:

```powershell
dotnet run --project src/KeyEventLogger/KeyEventLogger.csproj
```

## Temel özellikler

- Başlat ve Durdur ile kayıt kontrolü; ekranda "KAYIT AÇIK" göstergesi.
- Tuş adı, olay türü (KeyDown/KeyUp) ve milisaniyeli tarih-saat bilgisi.
- ListBox'ta kayıt listesi, Temizle düğmesi, isteğe bağlı UTF-8 .txt dışa aktarımı.
- Uygulama odakta değilken kayıt yapılmaz; bellekte en fazla son 5000 olay tutulur.

## Sınıf düzeni (`src/KeyEventLogger/`)

| Dosya | Görevi |
|---|---|
| `KeyLogSession.cs` | Kayıt açık mı / form aktif mi kontrolü, liste ve dosyaya kaydetme |
| `MainForm.cs` | `KeyPreview` ile kendi formunun KeyDown/KeyUp olaylarını alır |
| `Ui.cs` | Ortak form görünümü ve F12 ile ekran görüntüsü |

## Ekran görüntüleri

**Kayıt açıkken tuş olayları**

![Kayıt açıkken tuş olayları](docs/screenshots/01-olay-kaydi.png)

**Kayıtları .txt dosyasına kaydetme penceresi**

![Kayıtları .txt dosyasına kaydetme penceresi](docs/screenshots/02-txt-kaydet.png)

## Nasıl test ettim

Başlat'a basıp deneme alanına "deneme" yazdım; tuş adları ve zaman bilgisi listede göründü. Temizle ve TXT Kaydet düğmelerini denedim. Win tuşu gibi sistem kısayolları da listeye düşebiliyor.

## Bilinen sınırlamalar ve geliştirme notları

Global hook, arka plan takibi, otomatik başlangıç veya ağ aktarımı yoktur; başka uygulamaların girişleri toplanmaz. İşletim sisteminin yakaladığı bazı kısayollar WinForms olaylarına ulaşmayabilir. Parola veya kişisel bilgiyle denenmemelidir.

## Geliştirme süreci ve yapay zeka kullanımı

Bu projede ChatGPT'den yardım aldım: proje iskeleti, dosya yapısı ve kodun büyük kısmı onunla, yaptıklarını açıklatarak hazırlandı. Uygulamayı kendi bilgisayarımda çalıştırıp denedim; denerken fark ettiğim sorunlar düzeltildi (ayrıntılar yukarıda). İlk sürüm 27 Kasım 2026'da yüklendi; sonraki commitler test sonrası düzeltmeleri, ekran görüntülerini ve belgeleri içerir.

## Kontrol

Derleme: `dotnet build`. Otomatik kontroller: `dotnet run --project tests`. Elle test maddeleri için [TEST_PLANI.md](docs/TEST_PLANI.md) dosyasına bak.
