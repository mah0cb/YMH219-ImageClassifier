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
        picGorsel = new PictureBox();
        grpTahmin = new GroupBox();
        lblGuven = new Label();
        lblGuvenBaslik = new Label();
        lblEtiket = new Label();
        lblEtiketBaslik = new Label();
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
        // picGorsel
        //
        picGorsel.BackColor = Color.WhiteSmoke;
        picGorsel.BorderStyle = BorderStyle.FixedSingle;
        picGorsel.Location = new Point(12, 52);
        picGorsel.Name = "picGorsel";
        picGorsel.Size = new Size(440, 340);
        picGorsel.SizeMode = PictureBoxSizeMode.Zoom;
        picGorsel.TabIndex = 1;
        picGorsel.TabStop = false;
        //
        // grpTahmin
        //
        grpTahmin.Controls.Add(lblGuven);
        grpTahmin.Controls.Add(lblGuvenBaslik);
        grpTahmin.Controls.Add(lblEtiket);
        grpTahmin.Controls.Add(lblEtiketBaslik);
        grpTahmin.Location = new Point(470, 52);
        grpTahmin.Name = "grpTahmin";
        grpTahmin.Size = new Size(518, 110);
        grpTahmin.TabIndex = 2;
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
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip.Location = new Point(0, 404);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1000, 22);
        statusStrip.TabIndex = 3;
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
        ClientSize = new Size(1000, 426);
        Controls.Add(statusStrip);
        Controls.Add(grpTahmin);
        Controls.Add(picGorsel);
        Controls.Add(btnGorselSec);
        MinimumSize = new Size(1016, 465);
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
    private PictureBox picGorsel;
    private GroupBox grpTahmin;
    private Label lblEtiketBaslik;
    private Label lblEtiket;
    private Label lblGuvenBaslik;
    private Label lblGuven;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblDurum;
}
