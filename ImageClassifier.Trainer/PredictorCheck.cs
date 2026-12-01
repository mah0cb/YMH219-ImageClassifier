using ImageClassifier.Core.Services;

/// <summary>Kaydedilmiş modeli ImagePredictor ile test klasöründe çalıştırıp sonuçların tutarlılığını kontrol eder.</summary>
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
        CsvExporter.Save(csvPath, batch, predictor.ClassNames);
        var csvLines = File.ReadAllLines(csvPath);
        if (batch.Count != images.Count || csvLines.Length != batch.Count + 1 || csvLines[0].Split(';').Length != 3 + predictor.ClassNames.Count)
        {
            problems++;
            Console.WriteLine($"TOPLU/CSV HATASI: toplu={batch.Count} csvSatır={csvLines.Length} başlık={csvLines[0]}");
        }
        Console.WriteLine($"CSV örnek satır: {csvLines[1]}");
        File.Delete(csvPath);

        Console.WriteLine($"Sınıflar: {string.Join(", ", predictor.ClassNames)}");
        Console.WriteLine($"ImagePredictor doğruluğu: {correct}/{images.Count} ({(double)correct / images.Count:P1}), tutarsızlık: {problems}");
        return problems == 0 ? 0 : 1;
    }
}
