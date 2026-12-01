using System.Text;
using ImageClassifier.Core.Models;

namespace ImageClassifier.Core.Services;

/// <summary>Tahmin sonuçlarını Excel'in açabileceği ';' ayraçlı CSV dosyasına yazar.</summary>
public static class CsvExporter
{
    private const char Separator = ';';

    /// <summary>Her satır: dosya, tahmin, güven ve her sınıfın olasılığı.</summary>
    public static void Save(string path, IEnumerable<PredictionResult> results, IReadOnlyList<string> classNames)
    {
        var lines = new List<string>
        {
            string.Join(Separator, new[] { "Dosya", "Tahmin", "Guven" }.Concat(classNames).Select(Escape)),
        };

        foreach (var result in results)
        {
            var probabilities = classNames.Select(name =>
                result.Scores.FirstOrDefault(s => s.Label == name)?.Probability.ToString("0.0000") ?? "");
            lines.Add(string.Join(Separator,
                new[] { result.FilePath, result.Label, result.Confidence.ToString("0.0000") }.Concat(probabilities).Select(Escape)));
        }

        // BOM'lu UTF-8: Excel Türkçe karakterleri doğru gösterir.
        File.WriteAllLines(path, lines, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    private static string Escape(string field) =>
        field.IndexOfAny([Separator, '"', '\n', '\r']) >= 0 ? $"\"{field.Replace("\"", "\"\"")}\"" : field;
}
