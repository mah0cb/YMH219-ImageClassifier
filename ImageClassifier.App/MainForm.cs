using ImageClassifier.Core;
using ImageClassifier.Core.Models;
using ImageClassifier.Core.Services;

namespace ImageClassifier.App;

/// <summary>Ana pencere: yalnızca arayüz ve olay bağlama; tahmin işi ImagePredictor'da.</summary>
public partial class MainForm : Form
{
    private const string ModelFileName = "model.zip";
    private const string ImageFilter = "Görüntü dosyaları (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|Tüm dosyalar (*.*)|*.*";
    private const int MaxErrorsShown = 10;

    private ImagePredictor? _predictor;

    public MainForm()
    {
        InitializeComponent();
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        lblDurum.Text = "Model yükleniyor...";
        var modelPath = Path.Combine(AppContext.BaseDirectory, ModelFileName);
        try
        {
            _predictor = await Task.Run(() => new ImagePredictor(modelPath));
            lblDurum.Text = $"Model yüklendi. Kategoriler: {string.Join(", ", _predictor.ClassNames)}";
        }
        catch (Exception ex)
        {
            ShowError("Model yüklenemedi", ex);
            lblDurum.Text = "Model yüklenemedi; tahmin yapılamaz.";
        }
        SetBusy(false);
    }

    private async void btnGorselSec_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Title = "Görüntü Seç", Filter = ImageFilter };
        if (dialog.ShowDialog(this) != DialogResult.OK || _predictor == null) return;

        SetBusy(true);
        lblDurum.Text = "Tahmin yapılıyor...";
        try
        {
            var predictor = _predictor;
            var result = await Task.Run(() => predictor.Predict(dialog.FileName));
            ShowImage(result.FilePath);
            ShowResult(result);
            AddResultRow(result).Selected = true;
            lblDurum.Text = $"Tahmin tamamlandı: {Path.GetFileName(result.FilePath)}";
        }
        catch (Exception ex)
        {
            ClearResult();
            ShowError("Tahmin yapılamadı", ex);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void btnKlasorTahmin_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog { Description = "Tahmin edilecek görsellerin bulunduğu klasörü seçin" };
        if (dialog.ShowDialog(this) != DialogResult.OK || _predictor == null) return;

        SetBusy(true);
        try
        {
            var count = 0;
            var progress = new Progress<string>(file => lblDurum.Text = $"Toplu tahmin: {++count} görsel işlendi ({Path.GetFileName(file)})");
            var predictor = _predictor;
            var batch = await Task.Run(() => predictor.PredictFolder(dialog.SelectedPath, progress));

            lstSonuclar.BeginUpdate();
            foreach (var result in batch.Results)
                AddResultRow(result);
            lstSonuclar.EndUpdate();

            lblDurum.Text = $"Toplu tahmin tamamlandı: {batch.Results.Count} görsel tahmin edildi, {batch.Errors.Count} dosya okunamadı.";
            if (batch.Errors.Count > 0)
                ShowSkippedFiles(batch.Errors);
        }
        catch (Exception ex)
        {
            ShowError("Toplu tahmin yapılamadı", ex);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void btnCsvKaydet_Click(object? sender, EventArgs e)
    {
        if (_predictor == null || lstSonuclar.Items.Count == 0) return;
        using var dialog = new SaveFileDialog { Title = "Sonuçları Kaydet", Filter = "CSV dosyası (*.csv)|*.csv", FileName = "tahminler.csv" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var results = lstSonuclar.Items.Cast<ListViewItem>().Select(i => (PredictionResult)i.Tag!);
            CsvExporter.Save(dialog.FileName, results, _predictor.ClassNames);
            lblDurum.Text = $"{lstSonuclar.Items.Count} sonuç kaydedildi: {dialog.FileName}";
        }
        catch (Exception ex)
        {
            ShowError("CSV dosyası kaydedilemedi (dosya başka bir programda açık olabilir)", ex);
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        lstSonuclar.Items.Clear();
        ClearResult();
        SetBusy(false);
    }

    private void lstSonuclar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstSonuclar.SelectedItems.Count == 0) return;
        var result = (PredictionResult)lstSonuclar.SelectedItems[0].Tag!;
        ShowResult(result);
        try
        {
            ShowImage(result.FilePath);
        }
        catch (Exception ex)
        {
            picGorsel.Image?.Dispose();
            picGorsel.Image = null;
            lblDurum.Text = $"Görsel artık açılamıyor (taşınmış veya silinmiş olabilir): {ex.Message}";
        }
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

    private void ClearResult()
    {
        lblEtiket.Text = "-";
        lblGuven.Text = "-";
        lstSkorlar.Items.Clear();
        picGorsel.Image?.Dispose();
        picGorsel.Image = null;
    }

    /// <summary>ClassifierException mesajı zaten Türkçe ve açıklayıcıdır; diğer hatalarda başlık eklenir.</summary>
    private void ShowError(string title, Exception ex)
    {
        var message = ex is ClassifierException ? ex.Message : $"Beklenmeyen hata: {ex.Message}";
        lblDurum.Text = $"{title}.";
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void ShowSkippedFiles(IReadOnlyList<string> errors)
    {
        var lines = errors.Take(MaxErrorsShown).Select(e => "• " + e);
        var more = errors.Count > MaxErrorsShown ? $"\n... ve {errors.Count - MaxErrorsShown} dosya daha" : "";
        MessageBox.Show(this, $"{errors.Count} dosya okunamadığı için atlandı:\n\n{string.Join("\n", lines)}{more}",
            "Atlanan dosyalar", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
