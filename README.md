# Key Event Logger

Yalnızca kendi aktif penceresinin klavye olaylarını gösteren eğitsel masaüstü uygulaması.

## Öğrenci

**Nursena Karaduman — 250541046**
Nesne Tabanlı Programlama (YMH219)

## Teknolojiler

C# / .NET 10 / Windows Forms / KeyDown, KeyUp / System.IO. Harici NuGet paketi yoktur.

## Kurulum ve çalıştırma

- Windows 10/11 x64, .NET 10 SDK ve Visual Studio 2026 (.NET masaüstü geliştirme) gerekir. Visual Studio 2022 yerine .NET 10 destekleyen Visual Studio kullanın.
- Depoyu klonlayın veya ZIP içeriğini bir klasöre çıkarın.
- `KeyEventLogger.slnx` dosyasını Visual Studio ile açın; NuGet geri yüklemesi tamamlanınca F5 ile çalıştırın.
- Alternatif olarak `Calistir.cmd` dosyasına çift tıklayın. İlk NuGet geri yüklemesi internet gerektirir.

```powershell
dotnet run --project src/KeyEventLogger/KeyEventLogger.csproj
```

## Temel özellikler

- Başlat ve Durdur ile açık kayıt kontrolü.
- Tuş adı, olay türü ve milisaniyeli tarih-saat.
- ListBox kayıt listesi, Temizle ve isteğe bağlı UTF-8 TXT dışa aktarımı.
- Odak dışındayken kayıt engeli; görünür kayıt göstergesi.
- Bellekte en fazla son 5000 olay.

## Kullanım

1. Başlat düğmesine bas.
2. Deneme alanına kişisel bilgi içermeyen bir cümle yaz.
3. Başka bir pencereye geç: bu uygulamada olay eklenmemeli.
4. Geri dönüp Durdur; yeni tuşlar listeye eklenmemeli.
5. TXT Kaydet veya Temizle düğmesini kullan.

## Sınıf düzeni

| Dosya | Görevi |
|---|---|
| `src/KeyEventLogger/KeyLogSession.cs` | Kayıt açık mı ve form aktif mi kontrollerini yapar; listeyi ve dosya kaydını yönetir. |
| `src/KeyEventLogger/MainForm.cs` | KeyPreview ile kendi formunun KeyDown/KeyUp olaylarını alır. |
| `src/KeyEventLogger/Ui.cs` | Ortak görünüm, UI iş parçacığına dönüş ve F12 yerel PNG kaydı. |

## Ekran görüntüleri

Aşağıdaki görüntüler çalışan WinForms arayüzünden alınmıştır. Test verileri kullanılmıştır; kişisel yüz fotoğrafı içermez.

**Kayıt kapalı**
![Kayıt kapalı](docs/screenshots/01-kayit-kapali.png)

**Kontrollü test tuşlarının olay kayıtları**
![Kontrollü test tuşlarının olay kayıtları](docs/screenshots/02-olay-kaydi.png)

## Bilinen sınırlamalar ve geliştirme notları

Global hook, arka plan takibi, otomatik başlangıç veya ağ aktarımı yoktur. Başka uygulamaların girişleri toplanmaz. İşletim sisteminin yakaladığı kısayollar ve bazı gezinme tuşları normal WinForms olaylarına ulaşmayabilir. Parola veya kişisel bilgiyle denenmemelidir.

## Kontrol

Derleme: `dotnet build` komutunu proje klasöründe çalıştırın.
Otomatik kontroller: `dotnet run --project tests`. Testler ilave test paketi gerektirmez.
Manuel kontroller için [TEST_PLANI.md](docs/TEST_PLANI.md) dosyasını inceleyin.

## Git ve teslim

`bin/`, `obj/`, `.vs/`, kişisel `local-data/` ve çalışma kayıtları `.gitignore` ile dışarıda tutulur. Commitler gerçek geliştirme adımlarını kaydeder. Son teslim: **30 Kasım 2026, 23.59 (Türkiye)**. Classroom’a yalnızca kendi GitHub profil bağlantısı teslim edilir.
