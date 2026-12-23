using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace Konyvtar
{
    public partial class MainWindow : Window
    {
        private const string Fajlnev = "konyvek.json";

        private List<Konyv> konyvek = new List<Konyv>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                konyvek = Konyv.Betoltes(Fajlnev);
            }
            catch (Exception ex) when (ex is IOException or JsonException)
            {
                MessageBox.Show($"A(z) {Fajlnev} nem olvasható be:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }

            // A ComboBox elemei szövegek, ezért a SelectedItem köthető a Mufaj (string) tulajdonsághoz
            cboMufaj.ItemsSource = konyvek.Where(k => k.Mufaj != null).Select(k => k.Mufaj)
                                          .Distinct().OrderBy(m => m).ToList();

            lbxKonyvek.ItemsSource = konyvek;
            lbxKonyvek.SelectedIndex = 0;
            tbkAllapot.Text = $"{konyvek.Count} könyv betöltve";
        }

        // Egyetlen értékadás: a nyolc mező és a cédula magától kitöltődik
        private void lbxKonyvek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            grbReszletek.DataContext = lbxKonyvek.SelectedItem;
            grbReszletek.IsEnabled = lbxKonyvek.SelectedItem != null;
        }

        // Nem kell a mezőkből kiolvasni semmit: a kötések már beírták az objektumokba
        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Konyv.Mentes(Fajlnev, konyvek);
                tbkAllapot.Text = $"Mentve: {DateTime.Now:HH:mm:ss}";
            }
            catch (IOException ex)
            {
                MessageBox.Show($"A mentés nem sikerült:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Kódból átírt értékről a felület nem értesül, ezért a kötéseket újra ki kell olvastatni
        private void btnAremeles_Click(object sender, RoutedEventArgs e)
        {
            foreach (Konyv k in konyvek)
            {
                k.Ar = Math.Round(k.Ar * 1.1m);
            }

            grbReszletek.DataContext = null;
            grbReszletek.DataContext = lbxKonyvek.SelectedItem;
            tbkAllapot.Text = "Az árak 10%-kal emelkedtek (még nincs mentve)";
        }
    }
}
