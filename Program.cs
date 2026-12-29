namespace SavasciOyunu;

static class Program
{
    /// <summary>
    /// Uygulamanın ana giriş noktasıdır.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // Yüksek DPI desteği ve modern görsel stiller için standart WinForms ayarları
        ApplicationConfiguration.Initialize();
        Application.Run(new SavasciOyunu.EkOzellikler.BonusArenaForm());
    }
}
