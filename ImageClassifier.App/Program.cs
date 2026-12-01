namespace ImageClassifier.App;

static class Program
{
    /// <summary>Uygulamanın giriş noktası.</summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Güvenlik ağı: yakalanmamış bir arayüz hatası uygulamayı kapatmaz, kullanıcıya bildirilir.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            MessageBox.Show($"Beklenmeyen hata: {e.Exception.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        Application.Run(new MainForm());
    }
}
