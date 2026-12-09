namespace odev2;

public partial class RenkPage : ContentPage
{
    // Başlangıç rengini beyaz olarak belirler
    private string renkKodu = "#FFFFFF";

    public RenkPage()
    {
        InitializeComponent();

        // Slider değerleri değiştiğinde ilgili metodu çalıştırır
        KirmiziSlider.ValueChanged += Slider_ValueChanged;
        YesilSlider.ValueChanged += Slider_ValueChanged;
        MaviSlider.ValueChanged += Slider_ValueChanged;

        // Butonlara basıldığında ilgili metotları çalıştırır
        KopyalaButton.Clicked += KopyalaButton_Clicked;
        RastgeleButton.Clicked += RastgeleButton_Clicked;

        // Sayfa ilk açıldığında rengi günceller
        RengiGuncelle();
    }

    // Slider değerlerinden biri değiştiğinde rengi günceller
    private void Slider_ValueChanged(
        object? sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }

    private void RengiGuncelle()
    {
        // Sliderlardan kırmızı, yeşil ve mavi değerlerini alır
        int r = (int)Math.Round(KirmiziSlider.Value);
        int g = (int)Math.Round(YesilSlider.Value);
        int b = (int)Math.Round(MaviSlider.Value);

        // Seçilen renk değerlerini ekranda gösterir
        KirmiziLabel.Text = r.ToString();
        YesilLabel.Text = g.ToString();
        MaviLabel.Text = b.ToString();

        // RGB değerlerini HEX renk koduna dönüştürür
        renkKodu = $"#{r:X2}{g:X2}{b:X2}";

        // Oluşturulan renk kodunu ekranda gösterir
        RenkKoduLabel.Text = renkKodu;

        // Sayfanın arka planını seçilen renge göre değiştirir
        BackgroundColor = Color.FromRgb(r, g, b);

        // Oluşturulan rengin ne kadar açık veya koyu olduğunu hesaplar
        double parlaklik =
            (r * 0.299) + (g * 0.587) + (b * 0.114);

        // Arka plan açık renkse siyah, koyu renkse beyaz yazı kullanır böylece yazıların arkaplanda kaybolması önlenir
        Color yaziRengi =
            parlaklik > 150 ? Colors.Black : Colors.White;

        // Sayfadaki tüm labelların yazı rengini günceller
        BaslikLabel.TextColor = yaziRengi;

        KirmiziBaslikLabel.TextColor = yaziRengi;
        YesilBaslikLabel.TextColor = yaziRengi;
        MaviBaslikLabel.TextColor = yaziRengi;

        KirmiziLabel.TextColor = yaziRengi;
        YesilLabel.TextColor = yaziRengi;
        MaviLabel.TextColor = yaziRengi;

        RenkKoduLabel.TextColor = yaziRengi;

        // Butonların arka plan rengini günceller
        KopyalaButton.BackgroundColor = yaziRengi;
        RastgeleButton.BackgroundColor = yaziRengi;

        // Buton yazılarının okunabilmesi için uygun rengi belirler
        Color butonYaziRengi =
            parlaklik > 150 ? Colors.White : Colors.Black;

        KopyalaButton.TextColor = butonYaziRengi;
        RastgeleButton.TextColor = butonYaziRengi;
    }

    // Kopyala butonuna basıldığında çalışır
    private async void KopyalaButton_Clicked(
        object? sender, EventArgs e)
    {
        try
        {
            // Renk kodunu panoya kopyalar
            await Clipboard.SetTextAsync(renkKodu);

            // Kopyalama işleminin başarılı olduğunu bildirir
            await DisplayAlertAsync(
                "Kopyalandı",
                renkKodu,
                "Tamam");
        }
        catch (Exception)
        {
            // Kopyalama sırasında hata oluşursa uyarı verir
            await DisplayAlertAsync(
                "Hata",
                "Renk kodu kopyalanamadı.",
                "Tamam");
        }
    } 

    // Rastgele Renk butonuna basıldığında çalışır
    private void RastgeleButton_Clicked(
        object? sender, EventArgs e)
    {
        // Her slider için 0 ile 255 arasında rastgele değer üretir
        KirmiziSlider.Value = Random.Shared.Next(0, 256);
        YesilSlider.Value = Random.Shared.Next(0, 256);
        MaviSlider.Value = Random.Shared.Next(0, 256);

        // Oluşturulan renge göre sayfayı günceller
        RengiGuncelle();
    }
}