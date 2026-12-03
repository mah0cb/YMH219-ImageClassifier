# YMH219-ImageClassifier (Görüntü Sınıflandırma)

ML.NET ile eğitilmiş bir modelle çiçek fotoğraflarını 5 kategoriye ayıran C# Windows Forms uygulaması. Kullanıcı bir görüntü seçer; uygulama görseli gösterir, tahmin edilen kategoriyi, güven skorunu ve tüm kategorilerin olasılıklarını listeler. Bir klasördeki tüm görseller toplu tahmin edilip sonuçlar CSV dosyasına kaydedilebilir. Model, MobilenetV2 üzerinde transfer learning ile kodla (Model Builder kullanmadan) eğitilmiştir. YMH 219 Nesne Tabanlı Programlama dersi ek uygulama ödevidir.

## Kullanılan teknolojiler

- C# / .NET 10. Arayüz Windows Forms (`net10.0-windows`), model ve eğitim kodu `net10.0`
- NuGet paketleri (hepsi `ImageClassifier.Core` projesinde):

| Paket | Sürüm | Kullanım |
|---|---|---|
| `Microsoft.ML` | 6.0.0 | `MLContext`, veri işleme, model kaydetme/yükleme, `PredictionEngine` |
| `Microsoft.ML.Vision` | 6.0.0 | `ImageClassificationTrainer` (MobilenetV2 ile transfer learning) |
| `Microsoft.ML.ImageAnalytics` | 6.0.0 | `LoadRawImageBytes`: görseli ham bayt olarak modele verme |
| `SciSharp.TensorFlow.Redist` | 2.16.0 | TensorFlow yerel kütüphanesi (yalnızca Windows x64) |
| `SkiaSharp` | 3.119.2 | Tahminden önce görselin bozuk olup olmadığını denetleme |

### Projeler

| Proje | Görevi |
|---|---|
| `ImageClassifier.Core` | `ModelInput`, `ModelOutput`, `PredictionResult`, `ModelTrainer` (eğitim + değerlendirme + kaydetme), `ImagePredictor` (model yükleme, `Predict`, toplu tahmin), `ImageValidator`, `CsvExporter` |
| `ImageClassifier.Trainer` | Konsol: modeli eğitir, metrikleri yazdırır, `model/model.zip` üretir. `--dogrula` ile kendi kendini test eder |
| `ImageClassifier.App` | Windows Forms arayüzü. Yalnızca arayüz ve olay bağlama içerir, tüm mantık Core'dadır |

## Veri seti ve model

- **Veri seti:** TensorFlow [`flower_photos`](https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz). 5 sınıfta 3670 Flickr fotoğrafı bulunur.
- **Lisans:** Creative Commons Attribution 2.0 ([CC BY 2.0](https://creativecommons.org/licenses/by/2.0/)). Fotoğrafçıların listesi arşivdeki `LICENSE.txt` dosyasındadır.
- **Kullanılan alt küme:** 5 kategori (daisy, dandelion, roses, sunflowers, tulips). Her kategoriden dosya adına göre sıralanmış ilk 150 görsel eğitim (`data/train`), sonraki 30 görsel test (`data/test`) için ayrıldı: toplam 750 eğitim ve 150 test görseli. Test görselleri eğitimde hiç kullanılmaz. Eğitim verisinin %20'si eğitim sırasında doğrulama için ayrılır.
- Veri seti repoya eklenmez (`data/` klasörü `.gitignore` içindedir). Aşağıdaki betikle indirilir.
- **Eğitim ortamı:** yalnızca CPU (AMD Ryzen 5 8400F, GPU kullanılmadı). MobilenetV2, öğrenme oranı 0,01, batch 10, en fazla 50 epoch. Erken durdurma 21. epoch'ta devreye girdi. Eğitim yaklaşık 40 saniye sürer.
- **Model dosyası:** `model/model.zip` (21,7 MB) repoya eklidir. Klonlayan kişi eğitim yapmadan uygulamayı çalıştırabilir.

### Test sonuçları (150 test görseli)

**Doğruluk (accuracy): %90,0** (135/150), log-loss 0,363

| Sınıf | Precision | Recall |
|---|---|---|
| daisy | %93,3 | %93,3 |
| dandelion | %90,6 | %96,7 |
| roses | %82,8 | %80,0 |
| sunflowers | %96,6 | %93,3 |
| tulips | %86,7 | %86,7 |

Karışıklık matrisi (satır: gerçek, sütun: tahmin):

| | daisy | dandelion | roses | sunflowers | tulips |
|---|---|---|---|---|---|
| **daisy** | 28 | 1 | 1 | 0 | 0 |
| **dandelion** | 0 | 29 | 0 | 1 | 0 |
| **roses** | 1 | 1 | 24 | 0 | 4 |
| **sunflowers** | 1 | 0 | 1 | 28 | 0 |
| **tulips** | 0 | 1 | 3 | 0 | 26 |

## Kurulum ve çalıştırma

Gereksinim: .NET 10 SDK; tasarımcı için Visual Studio 2026 veya dotnet run. Windows x64 (TensorFlow yerel kütüphanesi yalnızca x64'tür).

```
git clone https://github.com/mah0cb/YMH219-ImageClassifier.git
cd YMH219-ImageClassifier
```

### dotnet run ile (VS Code)

```
dotnet run --project ImageClassifier.App
```

Derleme sırasında `model/model.zip` dosyası exe'nin yanına kopyalanır ve uygulama açılışta bu dosyayı yükler.

### Visual Studio ile

1. `YMH219-ImageClassifier.sln` dosyasını açın.
2. `ImageClassifier.App` projesine sağ tıklayıp **Set as Startup Project** seçin, ardından F5 ile çalıştırın. Form tasarımcısı için `ImageClassifier.App/MainForm.cs` dosyasına çift tıklayın.

### Veri setini hazırlama ve modeli yeniden eğitme (isteğe bağlı)

Repo kök klasöründe:

```
powershell -ExecutionPolicy Bypass -File scripts\veri-hazirla.ps1
dotnet run --project ImageClassifier.Trainer -c Release
```

1. Betik arşivi (yaklaşık 220 MB) `data/` klasörüne indirir, açar ve `data/train` ile `data/test` klasörlerini oluşturur.
2. Trainer modeli eğitir; doğruluğu, sınıf bazlı precision/recall değerlerini ve karışıklık matrisini yazdırır, ardından modeli `model/model.zip` olarak kaydeder. İlk çalıştırmada MobilenetV2 ağırlıkları `workspace/` klasörüne indirilir.
3. Farklı klasörler için: `dotnet run --project ImageClassifier.Trainer -c Release -- <egitimKlasoru> <testKlasoru> <modelYolu>`. Klasör yapısı `klasor/<kategori>/*.jpg` biçiminde olmalı ve en az iki kategori içermelidir.

Doğrulama: `dotnet run --project ImageClassifier.Trainer -c Release -- --dogrula`. Bu komut test görsellerini uygulamanın kullandığı `ImagePredictor` ile tahmin eder. Ayrıca toplu tahmini, CSV çıktısını ve bozuk görsel/model durumlarındaki hata yönetimini kontrol eder.

## Temel özellikler

- **Görüntü Seç**: JPG/PNG görseli PictureBox'ta gösterir; tahmin edilen kategoriyi ve güven skorunu (olasılık) yazar.
- **Tüm sınıf skorları**: 5 kategorinin olasılıkları büyükten küçüğe listelenir.
- **Klasörü Toplu Tahmin Et**: Klasördeki (alt klasörler dahil) tüm görseller arka planda tahmin edilir ve sonuçlar listeye eklenir. İlerleme durum çubuğunda görünür. Listede bir satıra tıklayınca o görsel ve skorları üstte gösterilir.
- **CSV Olarak Kaydet**: Listedeki sonuçlar dosya, tahmin, güven ve her sınıfın olasılığı sütunlarıyla kaydedilir. Dosya `;` ayraçlı ve BOM'lu UTF-8'dir, Excel'de doğrudan açılır.
- **Hata yönetimi**: Uygulama hiçbir durumda kapanmaz; Türkçe uyarı veya durum çubuğu mesajı gösterir.
  - Model dosyası yoksa ya da bozuk veya uyumsuzsa uyarı gösterilir ve butonlar kapalı kalır.
  - Görsel bulunamadıysa, boş, bozuk, yarım kalmış ya da desteklenmeyen formattaysa (ör. BMP) uyarı gösterilir.
  - Toplu tahminde okunamayan dosyalar atlanır ve listelenir. Klasörde görsel yoksa uyarı gösterilir.
  - CSV dosyası yazılamıyorsa (ör. Excel'de açıksa) uyarı gösterilir.
  - TensorFlow bozuk bir görselde hata vermeden sıfır skor ya da bir önceki tahmini döndürür. Bu yüzden her görsel önce `ImageValidator` ile SkiaSharp'ta tamamen çözülür; ayrıca olasılık toplamının 1 olduğu kontrol edilir.

## Ekran görüntüleri

Tek görüntü tahmini: kategori, güven skoru ve tüm sınıfların olasılıkları

![Tek görüntü tahmini](docs/screenshots/01.png)

Klasörden toplu tahmin: sonuç listesi ve seçili satırın ayrıntısı

![Toplu tahmin](docs/screenshots/02.png)

## Bilinen sınırlamalar / geliştirme notları

- Model yalnızca 5 çiçek türünü bilir; başka görseller en yakın sınıfa atanır, düşük güven skoru bunu gösterir.
- En çok karışan sınıflar roses ve tulips: test setinde 4 gül lale, 3 lale gül olarak tahmin edildi. Bu yüzden bu iki sınıfın precision/recall değerleri (%80–87) diğerlerinden düşüktür. Daha fazla eğitim görseli veya veri artırma (döndürme, kırpma) bunu iyileştirebilir.
- Yalnızca JPG ve PNG desteklenir; modelin TensorFlow çözücüsü BMP/GIF dosyalarını okuyamaz.
- Model küçük bir alt kümeyle eğitildi (sınıf başına 150 görsel); tam veri setiyle doğruluk artabilir ama eğitim süresi uzar.
- TensorFlow yerel kütüphanesi nedeniyle uygulama yalnızca Windows x64'te çalışır. Eğitim CPU'da yapıldı; GPU için CUDA/cuDNN kurulumu gerekir.
- Model, MobilenetV2'nin yaptığı 224x224 yeniden boyutlandırmadan sonra çalışır; çok küçük veya çok geniş görsellerde doğruluk düşebilir.

## Öğrenci

Mahmut Başcı, 205542016
