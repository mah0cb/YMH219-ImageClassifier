using System.Diagnostics;
using ImageClassifier.Core.Services;

// Kullanım: dotnet run --project ImageClassifier.Trainer -- [egitimKlasoru] [testKlasoru] [modelYolu]
// Doğrulama: dotnet run --project ImageClassifier.Trainer -- --dogrula [testKlasoru] [modelYolu]
if (args.ElementAtOrDefault(0) == "--dogrula")
{
    Environment.ExitCode = PredictorCheck.Run(args.ElementAtOrDefault(1) ?? "data/test", args.ElementAtOrDefault(2) ?? "model/model.zip");
    return;
}

var trainFolder = args.ElementAtOrDefault(0) ?? "data/train";
var testFolder = args.ElementAtOrDefault(1) ?? "data/test";
var modelPath = args.ElementAtOrDefault(2) ?? "model/model.zip";

try
{
    var trainer = new ModelTrainer("workspace");
    trainer.Log += Console.WriteLine;

    var stopwatch = Stopwatch.StartNew();
    var model = trainer.Train(trainFolder);
    Console.WriteLine($"\nEğitim süresi: {stopwatch.Elapsed:mm\\:ss}");

    var metrics = trainer.Evaluate(model, testFolder);
    var classNames = trainer.GetClassNames(model);
    var matrix = metrics.ConfusionMatrix;

    Console.WriteLine($"\nTest doğruluğu (micro accuracy): {metrics.MicroAccuracy:P2}");
    Console.WriteLine($"Sınıf ortalaması (macro accuracy): {metrics.MacroAccuracy:P2}");
    Console.WriteLine($"Log-loss: {metrics.LogLoss:F4}\n");
    Console.WriteLine($"{"Sınıf",-12} {"Precision",10} {"Recall",10}");
    for (var i = 0; i < classNames.Length; i++)
        Console.WriteLine($"{classNames[i],-12} {matrix.PerClassPrecision[i],10:P1} {matrix.PerClassRecall[i],10:P1}");

    Console.WriteLine("\nKarışıklık matrisi (satır: gerçek, sütun: tahmin)");
    Console.WriteLine("            " + string.Concat(classNames.Select(n => $"{n,11}")));
    for (var i = 0; i < classNames.Length; i++)
        Console.WriteLine($"{classNames[i],-12}" + string.Concat(matrix.Counts[i].Select(c => $"{c,11}")));

    trainer.Save(model, modelPath);
    Console.WriteLine($"\nModel kaydedildi: {Path.GetFullPath(modelPath)} ({new FileInfo(modelPath).Length / 1024.0 / 1024.0:F1} MB)");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Eğitim başarısız: {ex.Message}");
    Environment.ExitCode = 1;
}
