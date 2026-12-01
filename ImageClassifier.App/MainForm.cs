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
        SetBusy(false);
    }

    private async void btnGorselSec_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Title = "Görüntü Seç", Filter = ImageFilter };
        if (dialog.ShowDialog(this) != DialogResult.OK || _predictor == null) return;

        SetBusy(true);
        ShowImage(dialog.FileName);
        lblDurum.Text = "Tahmin yapılıyor...";
        var predictor = _predictor;
        var result = await Task.Run(() => predictor.Predict(dialog.FileName));
        ShowResult(result);
        AddResultRow(result).Selected = true;
        lblDurum.Text = $"Tahmin tamamlandı: {Path.GetFileName(result.FilePath)}";
        SetBusy(false);
    }

    private async void btnKlasorTahmin_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog { Description = "Tahmin edilecek görsellerin bulunduğu klasörü seçin" };
        if (dialog.ShowDialog(this) != DialogResult.OK || _predictor == null) return;

        SetBusy(true);
        var count = 0;
        var progress = new Progress<string>(file => lblDurum.Text = $"Toplu tahmin: {++count} görsel işlendi ({Path.GetFileName(file)})");
        var predictor = _predictor;
        var results = await Task.Run(() => predictor.PredictFolder(dialog.SelectedPath, progress));

        lstSonuclar.BeginUpdate();
        results.ForEach(r => AddResultRow(r));
        lstSonuclar.EndUpdate();
        lblDurum.Text = $"Toplu tahmin tamamlandı: {results.Count} görsel.";
        SetBusy(false);
    }

    private void btnCsvKaydet_Click(object? sender, EventArgs e)
    {
        if (_predictor == null) return;
        using var dialog = new SaveFileDialog { Title = "Sonuçları Kaydet", Filter = "CSV dosyası (*.csv)|*.csv", FileName = "tahminler.csv" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var results = lstSonuclar.Items.Cast<ListViewItem>().Select(i => (PredictionResult)i.Tag!);
        CsvExporter.Save(dialog.FileName, results, _predictor.ClassNames);
        lblDurum.Text = $"{lstSonuclar.Items.Count} sonuç kaydedildi: {dialog.FileName}";
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        lstSonuclar.Items.Clear();
        SetBusy(false);
    }

    private void lstSonuclar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstSonuclar.SelectedItems.Count == 0) return;
        var result = (PredictionResult)lstSonuclar.SelectedItems[0].Tag!;
        ShowImage(result.FilePath);
        ShowResult(result);
    }

    private ListViewItem AddResultRow(PredictionResult result)
    {
        var item = new ListViewItem([result.FilePath, result.Label, result.Confidence.ToString("P1")]) { Tag = result };
        return lstSonuclar.Items.Add(item);
    }

    /// <summary>Görseli dosyayı kilitlemeden PictureBox'a yükler.</summary>
    private void ShowImage(string path)
    {
        var old = picGorsel.Image;
        picGorsel.Image = Image.FromStream(new MemoryStream(File.ReadAllBytes(path)));
        old?.Dispose();
    }

    /// <summary>Etiketi, güven skorunu ve tüm sınıfların olasılıklarını gösterir.</summary>
    private void ShowResult(PredictionResult result)
    {
        lblEtiket.Text = result.Label;
        lblGuven.Text = result.Confidence.ToString("P1");

        lstSkorlar.BeginUpdate();
        lstSkorlar.Items.Clear();
        foreach (var score in result.Scores)
            lstSkorlar.Items.Add(new ListViewItem([score.Label, score.Probability.ToString("P1")]));
        lstSkorlar.EndUpdate();
    }

    /// <summary>İş sürerken butonları kapatır; CSV/Temizle yalnızca listede sonuç varsa açıktır.</summary>
    private void SetBusy(bool busy)
    {
        var ready = !busy && _predictor != null;
        btnGorselSec.Enabled = ready;
        btnKlasorTahmin.Enabled = ready;
        btnCsvKaydet.Enabled = ready && lstSonuclar.Items.Count > 0;
        btnTemizle.Enabled = ready && lstSonuclar.Items.Count > 0;
        UseWaitCursor = busy;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _predictor?.Dispose();
        base.OnFormClosed(e);
    }
}
