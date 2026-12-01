using ImageClassifier.Core.Models;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms;
using Microsoft.ML.Vision;

namespace ImageClassifier.Core.Services;

/// <summary>ML.NET ImageClassificationTrainer ile transfer learning (MobilenetV2): eğitim, değerlendirme ve kaydetme.</summary>
public class ModelTrainer
{
    private const string LabelKeyColumn = "LabelKey";
    private const string ImageBytesColumn = "Image";
    private const string PredictedKeyColumn = "PredictedLabelKey";

    private readonly MLContext _mlContext = new(seed: 1);
    private readonly string _workspacePath;

    /// <summary>Eğitim sırasında ilerleme mesajları bu event ile bildirilir.</summary>
    public event Action<string>? Log;

    /// <param name="workspacePath">MobilenetV2 ağırlıklarının indirildiği ve ara verilerin tutulduğu klasör.</param>
    public ModelTrainer(string workspacePath)
    {
        _workspacePath = workspacePath;
    }

    /// <summary>Eğitim çağı sayısı (erken durdurma açık).</summary>
    public int Epochs { get; set; } = 50;

    /// <summary>Eğitim verisinin doğrulama için ayrılan oranı.</summary>
    public double ValidationFraction { get; set; } = 0.2;

    /// <summary>Klasördeki etiketli görsellerle modeli eğitir.</summary>
    public ITransformer Train(string trainFolder)
    {
        var images = ImageDataLoader.LoadFromFolder(trainFolder);
        Log?.Invoke($"{images.Count} eğitim görseli, {images.Select(i => i.Label).Distinct().Count()} kategori yüklendi.");

        var data = _mlContext.Data.ShuffleRows(_mlContext.Data.LoadFromEnumerable(images), seed: 1);

        // Etiketi sayısal anahtara çevir (alfabetik sıra), görseli ham bayt olarak oku.
        var preprocessing = _mlContext.Transforms.Conversion
            .MapValueToKey(LabelKeyColumn, nameof(ModelInput.Label),
                keyOrdinality: ValueToKeyMappingEstimator.KeyOrdinality.ByValue)
            .Append(_mlContext.Transforms.LoadRawImageBytes(ImageBytesColumn, imageFolder: null, nameof(ModelInput.ImagePath)));
        var preprocessingModel = preprocessing.Fit(data);
        var split = _mlContext.Data.TrainTestSplit(preprocessingModel.Transform(data), ValidationFraction, seed: 1);

        Directory.CreateDirectory(_workspacePath);
        var options = new ImageClassificationTrainer.Options
        {
            FeatureColumnName = ImageBytesColumn,
            LabelColumnName = LabelKeyColumn,
            PredictedLabelColumnName = PredictedKeyColumn,
            ValidationSet = split.TestSet,
            Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
            Epoch = Epochs,
            BatchSize = 10,
            LearningRate = 0.01f,
            WorkspacePath = _workspacePath,
            MetricsCallback = metrics => Log?.Invoke(metrics.ToString()),
        };

        var training = _mlContext.MulticlassClassification.Trainers.ImageClassification(options)
            .Append(_mlContext.Transforms.Conversion.MapKeyToValue(nameof(ModelOutput.PredictedLabel), PredictedKeyColumn));

        var trainedModel = training.Fit(split.TrainSet);
        return preprocessingModel.Append(trainedModel);
    }

    /// <summary>Eğitimde kullanılmamış test klasörüyle modeli değerlendirir.</summary>
    public MulticlassClassificationMetrics Evaluate(ITransformer model, string testFolder)
    {
        var testData = _mlContext.Data.LoadFromEnumerable(ImageDataLoader.LoadFromFolder(testFolder));
        var predictions = model.Transform(testData);
        return _mlContext.MulticlassClassification.Evaluate(predictions, LabelKeyColumn,
            scoreColumnName: nameof(ModelOutput.Score), predictedLabelColumnName: PredictedKeyColumn);
    }

    /// <summary>Modeli .zip dosyası olarak kaydeder.</summary>
    public void Save(ITransformer model, string modelPath)
    {
        var folder = Path.GetDirectoryName(Path.GetFullPath(modelPath));
        if (folder != null) Directory.CreateDirectory(folder);
        _mlContext.Model.Save(model, InputSchema, modelPath);
    }

    /// <summary>Eğitilmiş modelin sınıf adları.</summary>
    public string[] GetClassNames(ITransformer model) => ReadClassNames(model.GetOutputSchema(InputSchema));

    private DataViewSchema InputSchema => _mlContext.Data.LoadFromEnumerable(Array.Empty<ModelInput>()).Schema;

    /// <summary>Modelin sınıf adlarını anahtar sırasıyla döndürür (Score dizisiyle aynı sıra).</summary>
    public static string[] ReadClassNames(DataViewSchema outputSchema)
    {
        VBuffer<ReadOnlyMemory<char>> keys = default;
        outputSchema[LabelKeyColumn].GetKeyValues(ref keys);
        return keys.DenseValues().Select(k => k.ToString()).ToArray();
    }
}
