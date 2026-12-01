namespace ImageClassifier.Core.Models;

/// <summary>Bir sınıfın adı ve modele göre olasılığı.</summary>
public class ClassScore
{
    public ClassScore(string label, float probability)
    {
        Label = label;
        Probability = probability;
    }

    public string Label { get; }

    public float Probability { get; }
}

/// <summary>Tek bir görüntünün yorumlanmış tahmin sonucu.</summary>
public class PredictionResult
{
    public PredictionResult(string filePath, IReadOnlyList<ClassScore> scores)
    {
        FilePath = filePath;
        Scores = scores.OrderByDescending(s => s.Probability).ToList();
    }

    public string FilePath { get; }

    /// <summary>Tüm sınıfların olasılıkları, büyükten küçüğe sıralı.</summary>
    public IReadOnlyList<ClassScore> Scores { get; }

    /// <summary>En yüksek olasılıklı sınıf.</summary>
    public string Label => Scores[0].Label;

    /// <summary>Tahminin güven skoru (0–1).</summary>
    public float Confidence => Scores[0].Probability;
}
