using ImageClassifier.Core.Models;
using Microsoft.ML;

namespace ImageClassifier.Core.Services;

/// <summary>Kaydedilmiş model.zip dosyasını yükler ve görüntüler için tahmin yapar.</summary>
public sealed class ImagePredictor : IDisposable
{
    private readonly MLContext _mlContext = new();
    private readonly ITransformer _model;
    private readonly PredictionEngine<ModelInput, ModelOutput> _engine;
    private readonly string[] _classNames;

    /// <summary>Modeli yükler; dosya yoksa ya da bozuk/uyumsuzsa ClassifierException fırlatır.</summary>
    public ImagePredictor(string modelPath)
    {
        if (!File.Exists(modelPath))
            throw new ClassifierException($"Model dosyası bulunamadı:\n{modelPath}\n\nÖnce Trainer ile modeli eğitin (README'ye bakın).");

        try
        {
            _model = _mlContext.Model.Load(modelPath, out _);
            _engine = _mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(_model);
            _classNames = ModelTrainer.ReadClassNames(_engine.OutputSchema);
        }
        catch (Exception ex)
        {
            throw new ClassifierException($"Model dosyası bozuk veya bu uygulamayla uyumsuz:\n{modelPath}\n\nAyrıntı: {ex.Message}", ex);
        }
    }

    /// <summary>Modelin tanıdığı kategoriler.</summary>
    public IReadOnlyList<string> ClassNames => _classNames;

    /// <summary>Tek bir görüntünün kategorisini ve tüm sınıf olasılıklarını döndürür.</summary>
    public PredictionResult Predict(string imagePath)
    {
        var output = PredictRaw(imagePath);
        var scores = _classNames.Select((name, i) => new ClassScore(name, output.Score[i])).ToList();
        return new PredictionResult(imagePath, scores);
    }

    /// <summary>Klasördeki (alt klasörler dahil) tüm JPG/PNG görselleri sırayla tahmin eder; bozuk dosyalar hata listesine eklenir.</summary>
    /// <param name="progress">Her görselden sonra işlenen dosya adını bildirir.</param>
    public BatchPredictionResult PredictFolder(string folder, IProgress<string>? progress = null)
    {
        List<string> files;
        try
        {
            files = Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Where(ImageDataLoader.IsSupportedImage).Order().ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ClassifierException($"Klasör okunamadı:\n{folder}\n\nAyrıntı: {ex.Message}", ex);
        }

        if (files.Count == 0)
            throw new ClassifierException($"Klasörde JPG veya PNG görsel bulunamadı:\n{folder}");

        var batch = new BatchPredictionResult();
        foreach (var file in files)
        {
            try
            {
                batch.AddResult(Predict(file));
            }
            catch (ClassifierException ex)
            {
                batch.AddError(file, ex.Message);
            }
            progress?.Report(file);
        }
        return batch;
    }

    /// <summary>Görseli doğrulayıp modelin ham çıktısını döndürür.</summary>
    public ModelOutput PredictRaw(string imagePath)
    {
        ImageValidator.EnsureValid(imagePath);

        ModelOutput output;
        try
        {
            output = _engine.Predict(new ModelInput { ImagePath = imagePath });
        }
        catch (Exception ex)
        {
            throw new ClassifierException($"Model bu görseli işleyemedi:\n{Path.GetFileName(imagePath)}\n\nAyrıntı: {ex.Message}", ex);
        }

        // Olasılıkların toplamı 1 olmalı; değilse TensorFlow görseli çözememiştir.
        if (output.Score.Length != _classNames.Length || Math.Abs(output.Score.Sum() - 1) > 0.01)
            throw new ClassifierException($"Model bu görseli işleyemedi (geçersiz skorlar):\n{Path.GetFileName(imagePath)}");

        return output;
    }

    public void Dispose()
    {
        _engine.Dispose();
        (_model as IDisposable)?.Dispose();
    }
}
