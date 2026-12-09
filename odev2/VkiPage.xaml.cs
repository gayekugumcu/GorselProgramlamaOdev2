namespace odev2;

public partial class VkiPage : ContentPage
{
    public VkiPage()
    {
        InitializeComponent();

        // Kilo veya boy değiştiğinde ilgili metodu çalıştırır
        KiloSlider.ValueChanged += Slider_ValueChanged;
        BoySlider.ValueChanged += Slider_ValueChanged;

        // Sayfa ilk açıldığında vki hesaplamasını yapar
        VkiHesapla();
    }

    // Slider değerleri değiştiğinde vki yeniden hesaplar
    private void Slider_ValueChanged(
        object? sender, ValueChangedEventArgs e)
    {
        VkiHesapla();
    }

    private void VkiHesapla()
    {
        // Sliderlardan seçilen kilo ve boy değerlerini yuvarlayarak alır
        double kilo = Math.Round(KiloSlider.Value);
        double boy = Math.Round(BoySlider.Value);

        // Seçilen kilo ve boy değerlerini ekranda gösterir
        KiloLabel.Text = $"{kilo} kg";
        BoyLabel.Text = $"{boy} cm";

        // Boyu santimetreden metreye dönüştürür
        double boyMetre = boy / 100;

        // Boy veya kilo sıfır ya da negatifse hesaplama yapmaz
        if (boyMetre <= 0 || kilo <= 0)
        {
            VkiLabel.Text = "—";
            DurumLabel.Text = "Geçersiz değer";
            return;
        }

        // Kiloyu boyun metre cinsinden karesine bölerek vki hesaplar
        double vki = kilo / (boyMetre * boyMetre);

        // VKİ sonucunu virgülden sonra iki basamakla gösterir
        VkiLabel.Text = vki.ToString("F2");

        // Hesaplanan VKİ değerine göre kullanıcının kilo durumunu belirler
        if (vki < 16)
            DurumLabel.Text = "İleri Derecede Zayıf";

        else if (vki < 17)
            DurumLabel.Text = "Orta Derecede Zayıf";

        else if (vki < 18.5)
            DurumLabel.Text = "Hafif Zayıf";

        else if (vki < 25)
            DurumLabel.Text = "Normal";

        else if (vki < 30)
            DurumLabel.Text = "Hafif Şişman / Fazla Kilolu";

        else if (vki < 35)
            DurumLabel.Text = "1. Derecede Obez";

        else if (vki < 40)
            DurumLabel.Text = "2. Derecede Obez";

        else
            DurumLabel.Text = "3. Derecede Obez / Morbid Obez";
    }
}