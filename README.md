# Üretim Operasyon Bildirimleri

Operatörlerin girdiği üretim bildirimlerini, fabrikanın standart duruşlarına (çay molası, yemek molası vb.) göre otomatik düzelten bir ASP.NET Core web uygulaması.

## Problem

Sahadan iş bildirimi yapan operatörler standart duruşları sisteme girmeyi unutuyor ya da gereksiz görüyor. Program iki veri kümesinden yola çıkıyor:

- **Tablo 1:** Operatörün girdiği operasyon kayıtları (üretim ve arıza)
- **Tablo 2:** Fabrikanın her gün tekrarlanan standart duruşları

Bu iki tablodan, molaların otomatik olarak işlendiği **Tablo 3** hesaplanıyor.

## Kural

- Bir **URETIM** kaydının zaman aralığına denk gelen her standart duruş, kaydı parçalara böler. Araya aynı Kayıt No ile bir **DURUŞ** satırı eklenir.
- Molanın kayda sadece bir kısmı denk geliyorsa, yalnızca kesişen kısım duruş sayılır.
- **DURUŞ** kayıtlarına (ör. ARIZA) dokunulmaz, çünkü o sırada makine zaten duruyordur.

Örnek: 12:00–13:00 arasındaki 3 numaralı üretim kaydı şu iki satıra ayrılır:

| Kayıt No | Başlangıç | Bitiş | Süre | Statü | Duruş Nedeni |
|---|---|---|---|---|---|
| 3 | 12:00 | 12:30 | 00:30 | DURUŞ | Yemek Molası |
| 3 | 12:30 | 13:00 | 00:30 | URETIM | |

Soruda istenenin dışında, gerçek sahada karşılaşılabilecek iki durum da destekleniyor:

- **Birden fazla güne yayılan kayıtlar:** Molalar her gün için ayrı ayrı uygulanır.
- **Gece yarısını aşan molalar:** Örneğin 23:45–00:15 arasındaki bir mola.

## Çözüm

| Proje | Açıklama |
|---|---|
| `src/UretimBildirim.Core` | Modeller, örnek veri ve hesaplamayı yapan `BildirimDuzenleyici` sınıfı. Arayüzden bağımsızdır. |
| `src/UretimBildirim.Web` | Razor Pages arayüzü. Tablo 1 ve 2'yi gösterir, butona basınca Tablo 3'ü hesaplar. |
| `tests/UretimBildirim.Tests` | xUnit birim testleri. |

- Veriler, istendiği gibi veritabanı kullanılmadan `List<T>` olarak bellekte tutuluyor ([OrnekVeri.cs](src/UretimBildirim.Core/Data/OrnekVeri.cs)).
- Tablo 3 elle girilmiyor, her seferinde Tablo 1 ve Tablo 2'den hesaplanıyor.
- Algoritma her üretim kaydı için kayıtla çakışan molaları bulur. Ardından kaydı bir imleçle baştan sona dolaşarak üretim ve duruş parçalarına böler ([BildirimDuzenleyici.cs](src/UretimBildirim.Core/Services/BildirimDuzenleyici.cs)).
- Aynı sonuç `GET /api/tablo3` adresinden JSON olarak da alınabilir.

## Çalıştırma

Gereksinim: [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
dotnet run --project src/UretimBildirim.Web
```

Uygulama http://localhost:5080 adresinde açılır. Sayfadaki **"Tablo 3'ü Oluştur"** butonuna basınca sonuç tablosu görünür.

## Testler

```bash
dotnet test
```

Testlerden biri, hesaplanan çıktının sorudaki Tablo 3 ile satır satır aynı olduğunu doğrular. Diğerleri şunları kontrol eder:

- Toplam sürenin korunduğu
- Arıza kayıtlarının değişmediği
- Molaya kısmen ya da tamamen denk gelen kayıtların doğru bölündüğü
- Çok günlü kayıtlar ve gece yarısını aşan molalar
- Geçersiz zaman aralığının hata verdiği
