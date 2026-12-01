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

        Console.WriteLine($"Sınıflar: {string.Join(", ", predictor.ClassNames)}");
        Console.WriteLine($"ImagePredictor doğruluğu: {correct}/{images.Count} ({(double)correct / images.Count:P1}), tutarsızlık: {problems}");
        return problems == 0 ? 0 : 1;
    }
}
