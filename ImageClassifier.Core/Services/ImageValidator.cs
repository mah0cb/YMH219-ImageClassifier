using SkiaSharp;

namespace ImageClassifier.Core.Services;

/// <summary>
/// Görseli modele vermeden önce denetler. TensorFlow bozuk veya desteklenmeyen dosyada hata vermeden
/// sıfır skor ya da bir önceki tahmini döndürdüğü için bu kontrol zorunludur.
/// </summary>
public static class ImageValidator
{
    /// <summary>Dosya yoksa, JPG/PNG değilse ya da tam olarak çözülemiyorsa ClassifierException fırlatır.</summary>
    public static void EnsureValid(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ClassifierException("Görüntü seçilmedi.");
        if (!File.Exists(path))
            throw new ClassifierException($"Görüntü dosyası bulunamadı:\n{path}");
        if (!ImageDataLoader.IsSupportedImage(path))
            throw new ClassifierException($"Desteklenmeyen dosya türü ({Path.GetExtension(path)}). Yalnızca JPG ve PNG desteklenir.");

        using var codec = SKCodec.Create(path)
            ?? throw new ClassifierException($"Dosya geçerli bir görüntü değil veya bozuk:\n{Path.GetFileName(path)}");

        if (codec.EncodedFormat is not (SKEncodedImageFormat.Jpeg or SKEncodedImageFormat.Png))
            throw new ClassifierException($"Dosyanın içeriği {codec.EncodedFormat} biçiminde. Yalnızca JPG ve PNG desteklenir.");

        // Tüm pikselleri çözmeyi dene: yarım kalmış (kesik) dosyalar burada yakalanır.
        using var bitmap = new SKBitmap(codec.Info);
        var decodeResult = codec.GetPixels(bitmap.Info, bitmap.GetPixels());
        if (decodeResult != SKCodecResult.Success)
            throw new ClassifierException($"Görüntü bozuk veya eksik, tam okunamadı:\n{Path.GetFileName(path)}");
    }
}
