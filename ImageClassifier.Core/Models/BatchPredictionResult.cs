namespace ImageClassifier.Core.Models;

/// <summary>Toplu tahmin çıktısı: başarılı sonuçlar ve tahmin edilemeyen dosyaların hata mesajları.</summary>
public class BatchPredictionResult
{
    private readonly List<PredictionResult> _results = [];
    private readonly List<string> _errors = [];

    public IReadOnlyList<PredictionResult> Results => _results;

    public IReadOnlyList<string> Errors => _errors;

    public void AddResult(PredictionResult result) => _results.Add(result);

    /// <summary>Hatanın yalnızca ilk satırını "dosya: neden" biçiminde saklar.</summary>
    public void AddError(string filePath, string message) =>
        _errors.Add($"{Path.GetFileName(filePath)}: {message.Split('\n')[0].TrimEnd(':')}");
}
