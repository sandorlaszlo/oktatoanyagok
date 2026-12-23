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
            dgrKonyvek.ItemsSource = konyvek;
            Frissites();
        }

        // ---------- A sorok gombjai: a Tag-ben az a könyv van, amelyiknek a sorában a gomb áll ----------

        private void btnKolcsonzes_Click(object sender, RoutedEventArgs e)
        {
            Konyv konyv = (Konyv)((Button)sender).Tag;
            konyv.Kolcsonozve = true;
            MentesEsFrissites();
        }

        private void btnVisszahozas_Click(object sender, RoutedEventArgs e)
        {
            Konyv konyv = (Konyv)((Button)sender).Tag;
            konyv.Kolcsonozve = false;
            MentesEsFrissites();
        }

        private void btnTorles_Click(object sender, RoutedEventArgs e)
        {
            Konyv konyv = (Konyv)((Button)sender).Tag;
            if (konyv.Kolcsonozve)
            {
                MessageBox.Show($"A(z) „{konyv.Cim}” kölcsönözve van, ezért nem törölhető.", "Törlés",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (MessageBox.Show($"Biztosan törlöd: {konyv.Szerzo}: {konyv.Cim}?", "Törlés",
                                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                konyvek.Remove(konyv);
                MentesEsFrissites();
            }
        }

        // ---------- Frissítés ----------

        private void MentesEsFrissites()
        {
            try
            {
                Konyv.Mentes(Fajlnev, konyvek);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"A mentés nem sikerült:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
            Frissites();
        }

        // A könyvet kódból írtuk át, erről a DataGrid nem értesül: a sorokat újra ki kell rajzoltatni.
        private void Frissites()
        {
            dgrKonyvek.Items.Refresh();
            int kint = konyvek.Count(k => k.Kolcsonozve);
            tbkOsszesites.Text = $"{konyvek.Count} könyv · {kint} kint van · összérték: {konyvek.Sum(k => k.Ar):N0} Ft";
        }
    }
}
