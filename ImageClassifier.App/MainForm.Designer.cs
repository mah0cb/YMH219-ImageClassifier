namespace ImageClassifier.App;

partial class MainForm
{
    /// <summary>Tasarımcı değişkeni.</summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>Kullanılan kaynakları temizler.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        btnGorselSec = new Button();
        btnKlasorTahmin = new Button();
        btnCsvKaydet = new Button();
        btnTemizle = new Button();
        picGorsel = new PictureBox();
        grpTahmin = new GroupBox();
        lblGuven = new Label();
        lblGuvenBaslik = new Label();
        lblEtiket = new Label();
        lblEtiketBaslik = new Label();
        lstSkorlar = new ListView();
        colSkorKategori = new ColumnHeader();
        colSkorOlasilik = new ColumnHeader();
        lblSonuclar = new Label();
        lstSonuclar = new ListView();
        colDosya = new ColumnHeader();
        colTahmin = new ColumnHeader();
        colGuven = new ColumnHeader();
        statusStrip = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        ((System.ComponentModel.ISupportInitialize)picGorsel).BeginInit();
        grpTahmin.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // btnGorselSec
        //
        btnGorselSec.Enabled = false;
        btnGorselSec.Location = new Point(12, 12);
        btnGorselSec.Name = "btnGorselSec";
        btnGorselSec.Size = new Size(150, 32);
        btnGorselSec.TabIndex = 0;
        btnGorselSec.Text = "Görüntü Seç...";
        btnGorselSec.UseVisualStyleBackColor = true;
        btnGorselSec.Click += btnGorselSec_Click;
        //
        // btnKlasorTahmin
        //
        btnKlasorTahmin.Enabled = false;
        btnKlasorTahmin.Location = new Point(168, 12);
        btnKlasorTahmin.Name = "btnKlasorTahmin";
        btnKlasorTahmin.Size = new Size(190, 32);
        btnKlasorTahmin.TabIndex = 1;
        btnKlasorTahmin.Text = "Klasörü Toplu Tahmin Et...";
        btnKlasorTahmin.UseVisualStyleBackColor = true;
        btnKlasorTahmin.Click += btnKlasorTahmin_Click;
        //
        // btnCsvKaydet
        //
        btnCsvKaydet.Enabled = false;
        btnCsvKaydet.Location = new Point(364, 12);
        btnCsvKaydet.Name = "btnCsvKaydet";
        btnCsvKaydet.Size = new Size(150, 32);
        btnCsvKaydet.TabIndex = 2;
        btnCsvKaydet.Text = "CSV Olarak Kaydet...";
        btnCsvKaydet.UseVisualStyleBackColor = true;
        btnCsvKaydet.Click += btnCsvKaydet_Click;
        //
        // btnTemizle
        //
        btnTemizle.Enabled = false;
        btnTemizle.Location = new Point(520, 12);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(130, 32);
        btnTemizle.TabIndex = 3;
        btnTemizle.Text = "Listeyi Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;
        //
        // picGorsel
        //
        picGorsel.BackColor = Color.WhiteSmoke;
        picGorsel.BorderStyle = BorderStyle.FixedSingle;
        picGorsel.Location = new Point(12, 52);
        picGorsel.Name = "picGorsel";
        picGorsel.Size = new Size(440, 340);
        picGorsel.SizeMode = PictureBoxSizeMode.Zoom;
        picGorsel.TabIndex = 4;
        picGorsel.TabStop = false;
        //
        // grpTahmin
        //
        grpTahmin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpTahmin.Controls.Add(lblGuven);
        grpTahmin.Controls.Add(lblGuvenBaslik);
        grpTahmin.Controls.Add(lblEtiket);
        grpTahmin.Controls.Add(lblEtiketBaslik);
        grpTahmin.Location = new Point(470, 52);
        grpTahmin.Name = "grpTahmin";
        grpTahmin.Size = new Size(518, 110);
        grpTahmin.TabIndex = 5;
        grpTahmin.TabStop = false;
        grpTahmin.Text = "Tahmin";
        //
        // lblEtiketBaslik
        //
        lblEtiketBaslik.AutoSize = true;
        lblEtiketBaslik.Location = new Point(15, 34);
        lblEtiketBaslik.Name = "lblEtiketBaslik";
        lblEtiketBaslik.Size = new Size(63, 15);
        lblEtiketBaslik.TabIndex = 0;
        lblEtiketBaslik.Text = "Kategori:";
        //
        // lblEtiket
        //
        lblEtiket.AutoSize = true;
        lblEtiket.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblEtiket.Location = new Point(120, 27);
        lblEtiket.Name = "lblEtiket";
        lblEtiket.Size = new Size(20, 25);
        lblEtiket.TabIndex = 1;
        lblEtiket.Text = "-";
        //
        // lblGuvenBaslik
        //
        lblGuvenBaslik.AutoSize = true;
        lblGuvenBaslik.Location = new Point(15, 72);
        lblGuvenBaslik.Name = "lblGuvenBaslik";
        lblGuvenBaslik.Size = new Size(79, 15);
        lblGuvenBaslik.TabIndex = 2;
        lblGuvenBaslik.Text = "Güven skoru:";
        //
        // lblGuven
        //
        lblGuven.AutoSize = true;
        lblGuven.Font = new Font("Segoe UI", 12F);
        lblGuven.Location = new Point(120, 67);
        lblGuven.Name = "lblGuven";
        lblGuven.Size = new Size(15, 21);
        lblGuven.TabIndex = 3;
        lblGuven.Text = "-";
        //
        // lstSkorlar
        //
        lstSkorlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lstSkorlar.Columns.AddRange(new ColumnHeader[] { colSkorKategori, colSkorOlasilik });
        lstSkorlar.FullRowSelect = true;
        lstSkorlar.Location = new Point(470, 172);
        lstSkorlar.Name = "lstSkorlar";
        lstSkorlar.Size = new Size(518, 220);
        lstSkorlar.TabIndex = 6;
        lstSkorlar.UseCompatibleStateImageBehavior = false;
        lstSkorlar.View = View.Details;
        //
        // colSkorKategori
        //
        colSkorKategori.Text = "Kategori";
        colSkorKategori.Width = 220;
        //
        // colSkorOlasilik
        //
        colSkorOlasilik.Text = "Olasılık";
        colSkorOlasilik.TextAlign = HorizontalAlignment.Right;
        colSkorOlasilik.Width = 120;
        //
        // lblSonuclar
        //
        lblSonuclar.AutoSize = true;
        lblSonuclar.Location = new Point(12, 402);
        lblSonuclar.Name = "lblSonuclar";
        lblSonuclar.Size = new Size(279, 15);
        lblSonuclar.TabIndex = 7;
        lblSonuclar.Text = "Tahmin sonuçları (satıra tıklayınca görsel açılır):";
        //
        // lstSonuclar
        //
        lstSonuclar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstSonuclar.Columns.AddRange(new ColumnHeader[] { colDosya, colTahmin, colGuven });
        lstSonuclar.FullRowSelect = true;
        lstSonuclar.Location = new Point(12, 422);
        lstSonuclar.MultiSelect = false;
        lstSonuclar.Name = "lstSonuclar";
        lstSonuclar.Size = new Size(976, 304);
        lstSonuclar.TabIndex = 8;
        lstSonuclar.UseCompatibleStateImageBehavior = false;
        lstSonuclar.View = View.Details;
        lstSonuclar.SelectedIndexChanged += lstSonuclar_SelectedIndexChanged;
        //
        // colDosya
        //
        colDosya.Text = "Dosya";
        colDosya.Width = 560;
        //
        // colTahmin
        //
        colTahmin.Text = "Tahmin";
        colTahmin.Width = 180;
        //
        // colGuven
        //
        colGuven.Text = "Güven";
        colGuven.TextAlign = HorizontalAlignment.Right;
        colGuven.Width = 120;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip.Location = new Point(0, 738);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1000, 22);
        statusStrip.TabIndex = 9;
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(985, 17);
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 760);
        Controls.Add(statusStrip);
        Controls.Add(lstSonuclar);
        Controls.Add(lblSonuclar);
        Controls.Add(lstSkorlar);
        Controls.Add(grpTahmin);
        Controls.Add(picGorsel);
        Controls.Add(btnTemizle);
        Controls.Add(btnCsvKaydet);
        Controls.Add(btnKlasorTahmin);
        Controls.Add(btnGorselSec);
        MinimumSize = new Size(1016, 600);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Görüntü Sınıflandırma (ML.NET)";
        Load += MainForm_Load;
        ((System.ComponentModel.ISupportInitialize)picGorsel).EndInit();
        grpTahmin.ResumeLayout(false);
        grpTahmin.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnGorselSec;
    private Button btnKlasorTahmin;
    private Button btnCsvKaydet;
    private Button btnTemizle;
    private PictureBox picGorsel;
    private GroupBox grpTahmin;
    private Label lblEtiketBaslik;
    private Label lblEtiket;
    private Label lblGuvenBaslik;
    private Label lblGuven;
    private ListView lstSkorlar;
    private ColumnHeader colSkorKategori;
    private ColumnHeader colSkorOlasilik;
    private Label lblSonuclar;
    private ListView lstSonuclar;
    private ColumnHeader colDosya;
    private ColumnHeader colTahmin;
    private ColumnHeader colGuven;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblDurum;
}
