using System.Globalization;

namespace odev2;

public partial class KrediPage : ContentPage
{
    public KrediPage()
    {
        InitializeComponent();

        // Vade değiştiğinde ilgili metodu çalıştırır
        VadeSlider.ValueChanged += VadeSlider_ValueChanged;
        // Hesapla butonuna basıldığında hesaplama metodunu çalıştırır
        HesaplaButton.Clicked += HesaplaButton_Clicked;
    }

    // Slider değiştikçe vade değerini ekranda gösterir
    private void VadeSlider_ValueChanged(
        object? sender, ValueChangedEventArgs e)
    {
        VadeLabel.Text = Math.Round(e.NewValue).ToString();
    }

    // Girilen değerin geçerli bir sayı olup olmadığını kontrol eder
    private bool SayiOku(string metin, out double sayi)
    {
        return double.TryParse(
            metin?.Replace(',', '.'),
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out sayi) && double.IsFinite(sayi);
    }

    // Hesapla butonuna basıldığında çalışır
    private async void HesaplaButton_Clicked(
        object? sender, EventArgs e)
    {

        // Önceki hesaplama sonuçlarını temizler 
        AylikTaksitLabel.Text = "Aylık Taksit: —";
        ToplamOdemeLabel.Text = "Toplam Ödeme: —";
        ToplamFaizLabel.Text = "Toplam Faiz: —";

        // Kredi türü seçilmediyse uyarı verir
        if (KrediTuruPicker.SelectedIndex == -1)
        {
            await DisplayAlertAsync(
                "Uyarı",
                "Lütfen kredi türünü seçiniz.",
                "Tamam");
            return;
        }

        // Kredi tutarı sayı değilse veya sıfırdan büyük değilse uyarı verir
        if (!SayiOku(KrediTutariEntry.Text, out double tutar)
            || tutar <= 0)
        {
            await DisplayAlertAsync(
                "Uyarı",
                "Geçerli bir kredi tutarı giriniz.",
                "Tamam");
            return;
        }

        // Faiz oranı sayı değilse veya negatifse uyarı verir
        if (!SayiOku(FaizOraniEntry.Text, out double yillikFaiz)
            || yillikFaiz < 0)
        {
            await DisplayAlertAsync(
                "Uyarı",
                "Geçerli bir faiz oranı giriniz.",
                "Tamam");
            return;
        }

        // Slider ile seçilen vade değerini tam sayı olarak alır
        int vade = (int)Math.Round(VadeSlider.Value);

        // Yıllık faiz oranını aylık faiz oranına dönüştürür
        double oran = yillikFaiz / 12;

        // Vergi oranlarının başlangıç değerlerini sıfır olarak belirler
        double BSMV = 0;
        double KKDF = 0;

        // Seçilen kredi türüne göre vergi oranlarını belirler
        switch (KrediTuruPicker.SelectedIndex)
        {
            // İhtiyaç kredisi
            case 0: 
                BSMV = 0.10;
                KKDF = 0.15;
                break;

            // Taşıt kredisi
            case 1: 
                BSMV = 0.05;
                KKDF = 0.15;
                break;

            // Konut kredisi
            case 2: 
                BSMV = 0;
                KKDF = 0;
                break;

            // Ticari kredi
            case 3: 
                BSMV = 0.05;
                KKDF = 0;
                break;
        }

        // Aylık faiz oranına vergileri ekleyerek brüt faizi hesaplar
        double brutFaiz = (oran + (oran * BSMV) + (oran * KKDF)) / 100;

        double taksit;

        // Faizsiz krediler için kredi tutarını vade sayısına böler
        if (brutFaiz == 0)
        {
            taksit = tutar / vade;
        }
        else
        {
            // Faizli krediler için aylık taksiti formüle göre hesaplar
            double us = Math.Pow(1 + brutFaiz, vade);

            taksit = tutar * us * brutFaiz / (us - 1);
        }

        // Aylık taksit ile vadeyi çarparak toplam ödemeyi bulur
        double toplam = taksit * vade;

        // Toplam ödemeden kredi tutarını çıkararak toplam faizi bulur
        double toplamFaiz = toplam - tutar;

        // Hesaplama sonucu geçersizse kullanıcıya uyarı verir
        if (!double.IsFinite(toplam))
        {
            await DisplayAlertAsync(
                "Uyarı",
                "Hesaplanabilir değerler giriniz.",
                "Tamam");
            return;
        }

        // Hesaplanan sonuçları iki ondalık basamakla ekranda gösterir
        AylikTaksitLabel.Text =
            $"Aylık Taksit: {taksit:N2} TL";

        ToplamOdemeLabel.Text =
            $"Toplam Ödeme: {toplam:N2} TL";

        ToplamFaizLabel.Text =
            $"Toplam Faiz: {toplamFaiz:N2} TL";
    }
}