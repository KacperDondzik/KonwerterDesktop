using System.Windows;
using System.Windows.Media;

namespace KonwerterDesktop;

public partial class MainWindow : Window
{
    private static readonly Brush KolorSukces = (Brush)new BrushConverter().ConvertFromString("#006400")!;
    private static readonly Brush KolorBlad = (Brush)new BrushConverter().ConvertFromString("#DC143C")!;

    public MainWindow()
    {
        InitializeComponent();
        TxtWynik.Text = string.Empty;
    }

    private void BtnPrzelicz_Click(object sender, RoutedEventArgs e)
    {
        string dane = TxtDane.Text.Trim();

        if (RbArabskieNaRzymskie.IsChecked == true)
        {
            if (!int.TryParse(dane, out int liczba))
            {
                UstawBlad();
                return;
            }

            string wynikRzymski = KonwerterRzymski.ArabskieNaRzymskie(liczba);
            if (string.IsNullOrEmpty(wynikRzymski))
            {
                UstawBlad();
                return;
            }

            UstawSukces(wynikRzymski, $"{liczba} = {wynikRzymski}");
        }
        else
        {
            int wynikArabski = KonwerterRzymski.RzymskieNaArabskie(dane);
            if (wynikArabski == -1)
            {
                UstawBlad();
                return;
            }

            UstawSukces(wynikArabski.ToString(), $"{dane} = {wynikArabski}");
        }
    }

    private void BtnWyczyscHistorie_Click(object sender, RoutedEventArgs e)
    {
        LstHistoria.Items.Clear();
        TxtWynik.Text = string.Empty;
    }

    private void UstawSukces(string wartoscWyniku, string wpisHistorii)
    {
        TxtWynik.Foreground = KolorSukces;
        TxtWynik.Text = $"Wynik: {wartoscWyniku}";
        LstHistoria.Items.Add(wpisHistorii);
    }

    private void UstawBlad()
    {
        TxtWynik.Foreground = KolorBlad;
        TxtWynik.Text = "Błędne dane";
    }
}