namespace ImageClassifier.Core;

/// <summary>Kullanıcıya doğrudan gösterilebilecek Türkçe mesajlı hata (model veya görüntü sorunu).</summary>
public class ClassifierException : Exception
{
    public ClassifierException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}
