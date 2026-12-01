using ImageClassifier.Core.Models;

namespace ImageClassifier.Core.Services;

/// <summary>Klasör yapısından etiketli görüntü listesi çıkarır: her alt klasörün adı bir etikettir.</summary>
public static class ImageDataLoader
{
    /// <summary>Desteklenen görüntü uzantıları (modelin TensorFlow çözücüsü BMP/GIF okuyamaz).</summary>
    public static readonly string[] SupportedExtensions = [".jpg", ".jpeg", ".png"];

    public static bool IsSupportedImage(string path) =>
        SupportedExtensions.Contains(Path.GetExtension(path).ToLowerInvariant());

    /// <summary>klasor/etiket/*.jpg yapısındaki tüm görselleri okur.</summary>
    public static List<ModelInput> LoadFromFolder(string rootFolder)
    {
        if (!Directory.Exists(rootFolder))
            throw new DirectoryNotFoundException($"Veri klasörü bulunamadı: {rootFolder}");

        var images = Directory.GetDirectories(rootFolder)
            .SelectMany(labelFolder => Directory.GetFiles(labelFolder)
                .Where(IsSupportedImage)
                .Select(file => new ModelInput { ImagePath = file, Label = Path.GetFileName(labelFolder) }))
            .ToList();

        if (images.Select(i => i.Label).Distinct().Count() < 2)
            throw new InvalidDataException($"En az iki kategori (alt klasör) gerekli: {rootFolder}");

        return images;
    }
}
