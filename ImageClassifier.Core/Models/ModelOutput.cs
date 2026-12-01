namespace ImageClassifier.Core.Models;

/// <summary>Modelin ham çıktısı: tahmin edilen etiket ve her sınıfın olasılığı.</summary>
public class ModelOutput
{
    public string PredictedLabel { get; set; } = string.Empty;

    /// <summary>Sınıf olasılıkları; sırası modeldeki sınıf adlarının sırasıyla aynıdır.</summary>
    public float[] Score { get; set; } = [];
}
