using System.IO.Compression;
using ImageClassifier.Core;
using ImageClassifier.Core.Services;

/// <summary>Kaydedilmiş modeli ImagePredictor ile test klasöründe çalıştırıp sonuçları ve hata yönetimini kontrol eder.</summary>
static class PredictorCheck
{
    public static int Run(string testFolder, string modelPath)
    {
        using var predictor = new ImagePredictor(modelPath);
        var images = ImageDataLoader.LoadFromFolder(testFolder);
        var correct = 0;
        var problems = 0;

        foreach (var image in images)
        {
            var result = predictor.Predict(image.ImagePath);
            var raw = predictor.PredictRaw(image.ImagePath);
            var sum = result.Scores.Sum(s => s.Probability);

            // Sınıf adı sırası doğruysa skorlardan çıkan etiket, modelin kendi PredictedLabel çıktısıyla aynı olmalı.
            if (result.Label != raw.PredictedLabel || Math.Abs(sum - 1) > 0.01)
            {
                problems++;
                Console.WriteLine($"TUTARSIZ: {image.ImagePath} skor={result.Label} model={raw.PredictedLabel} toplam={sum:F3}");
            }
            if (result.Label == image.Label) correct++;
        }

        // Toplu tahmin tek tek tahminle aynı sayıda sonuç vermeli; CSV başlık + her sonuç için bir satır içermeli.
        var batch = predictor.PredictFolder(testFolder);
        var csvPath = Path.Combine(Path.GetTempPath(), "imageclassifier-dogrulama.csv");
        CsvExporter.Save(csvPath, batch.Results, predictor.ClassNames);
        var csvLines = File.ReadAllLines(csvPath);
        if (batch.Results.Count != images.Count || batch.Errors.Count != 0 || csvLines.Length != batch.Results.Count + 1
            || csvLines[0].Split(';').Length != 3 + predictor.ClassNames.Count)
        {
            problems++;
            Console.WriteLine($"TOPLU/CSV HATASI: toplu={batch.Results.Count} hata={batch.Errors.Count} csvSatır={csvLines.Length}");
        }
        File.Delete(csvPath);

        problems += CheckInvalidInputs(predictor, images[0].ImagePath);

        Console.WriteLine($"Sınıflar: {string.Join(", ", predictor.ClassNames)}");
        Console.WriteLine($"ImagePredictor doğruluğu: {correct}/{images.Count} ({(double)correct / images.Count:P1}), sorun: {problems}");
        return problems == 0 ? 0 : 1;
    }

    /// <summary>Bozuk/desteklenmeyen görseller ve bozuk model ClassifierException vermeli; ardından geçerli tahmin değişmemeli.</summary>
    private static int CheckInvalidInputs(ImagePredictor predictor, string validJpg)
    {
        var folder = Path.Combine(Path.GetTempPath(), "imageclassifier-hatali");
        Directory.CreateDirectory(folder);
        var bytes = File.ReadAllBytes(validJpg);
        var random = new byte[5000];
        new Random(1).NextBytes(random);

        var badFiles = new Dictionary<string, byte[]>
        {
            ["bos.jpg"] = [],
            ["metin.jpg"] = "bu bir görsel değil"u8.ToArray(),
            ["rastgele.png"] = random,
            ["yarim.jpg"] = bytes[..2048],
            ["gorsel.bmp"] = bytes,
        };
        var expected = predictor.Predict(validJpg);
        var problems = 0;

        foreach (var (name, content) in badFiles.Append(new("yok.jpg", null!)))
        {
            var path = Path.Combine(folder, name);
            if (content != null) File.WriteAllBytes(path, content);
            try
            {
                var r = predictor.Predict(path);
                problems++;
                Console.WriteLine($"HATA YAKALANMADI: {name} -> {r.Label} {r.Confidence:P1}");
            }
            catch (ClassifierException ex)
            {
                Console.WriteLine($"Beklenen hata ({name}): {ex.Message.Split('\n')[0]}");
            }

            var again = predictor.Predict(validJpg);
            if (again.Label != expected.Label || Math.Abs(again.Confidence - expected.Confidence) > 1e-4)
            {
                problems++;
                Console.WriteLine($"GEÇERLİ TAHMİN DEĞİŞTİ: {name} sonrası");
            }
        }

        var notAModel = Path.Combine(folder, "model-degil.zip");
        File.Delete(notAModel);
        using (var zip = ZipFile.Open(notAModel, ZipArchiveMode.Create))
            zip.CreateEntry("bilgi.txt");
        File.WriteAllBytes(Path.Combine(folder, "bozuk.zip"), random);

        foreach (var model in new[] { "yok.zip", "bozuk.zip", "model-degil.zip" })
        {
            try
            {
                using var _ = new ImagePredictor(Path.Combine(folder, model));
                problems++;
                Console.WriteLine($"MODEL HATASI YAKALANMADI: {model}");
            }
            catch (ClassifierException ex)
            {
                Console.WriteLine($"Beklenen hata ({model}): {ex.Message.Split('\n')[0]}");
            }
        }

        Directory.Delete(folder, recursive: true);
        return problems;
    }
}
