namespace ImageClassifier.Core.Models;

/// <summary>Modele verilen bir görüntü: dosya yolu ve (eğitimde) bilinen etiketi.</summary>
public class ModelInput
{
    public string ImagePath { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;
}
