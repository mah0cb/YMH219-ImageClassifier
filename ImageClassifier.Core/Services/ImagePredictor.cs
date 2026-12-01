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

    public ImagePredictor(string modelPath)
    {
        _model = _mlContext.Model.Load(modelPath, out _);
        _engine = _mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(_model);
        _classNames = ModelTrainer.ReadClassNames(_engine.OutputSchema);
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

    /// <summary>Klasördeki (alt klasörler dahil) tüm desteklenen görselleri sırayla tahmin eder.</summary>
    /// <param name="progress">Her görselden sonra işlenen dosya adını bildirir.</param>
    public List<PredictionResult> PredictFolder(string folder, IProgress<string>? progress = null)
    {
        var results = new List<PredictionResult>();
        foreach (var file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Where(ImageDataLoader.IsSupportedImage).Order())
        {
            results.Add(Predict(file));
            progress?.Report(file);
        }
        return results;
    }

    /// <summary>Modelin ham çıktısı (doğrulama için).</summary>
    public ModelOutput PredictRaw(string imagePath) => _engine.Predict(new ModelInput { ImagePath = imagePath });

    public void Dispose()
    {
        _engine.Dispose();
        (_model as IDisposable)?.Dispose();
    }
}
