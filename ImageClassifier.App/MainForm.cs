using ImageClassifier.Core.Models;
using ImageClassifier.Core.Services;

namespace ImageClassifier.App;

/// <summary>Ana pencere: yalnızca arayüz ve olay bağlama; tahmin işi ImagePredictor'da.</summary>
public partial class MainForm : Form
{
    private const string ModelFileName = "model.zip";
    private const string ImageFilter = "Görüntü dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar (*.*)|*.*";

    private ImagePredictor? _predictor;

    public MainForm()
    {
        InitializeComponent();
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        lblDurum.Text = "Model yükleniyor...";
        var modelPath = Path.Combine(AppContext.BaseDirectory, ModelFileName);
        _predictor = await Task.Run(() => new ImagePredictor(modelPath));
        lblDurum.Text = $"Model yüklendi. Kategoriler: {string.Join(", ", _predictor.ClassNames)}";
        btnGorselSec.Enabled = true;
    }

    private async void btnGorselSec_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Title = "Görüntü Seç", Filter = ImageFilter };
        if (dialog.ShowDialog(this) != DialogResult.OK || _predictor == null) return;

        ShowImage(dialog.FileName);
        lblDurum.Text = "Tahmin yapılıyor...";
        var predictor = _predictor;
        var result = await Task.Run(() => predictor.Predict(dialog.FileName));
        ShowResult(result);
        lblDurum.Text = $"Tahmin tamamlandı: {Path.GetFileName(result.FilePath)}";
    }

    /// <summary>Görseli dosyayı kilitlemeden PictureBox'a yükler.</summary>
    private void ShowImage(string path)
    {
        var old = picGorsel.Image;
        picGorsel.Image = Image.FromStream(new MemoryStream(File.ReadAllBytes(path)));
        old?.Dispose();
    }

    private void ShowResult(PredictionResult result)
    {
        lblEtiket.Text = result.Label;
        lblGuven.Text = result.Confidence.ToString("P1");
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _predictor?.Dispose();
        base.OnFormClosed(e);
    }
}
