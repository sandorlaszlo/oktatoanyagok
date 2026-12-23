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
            tbkAllapot.Text = $"{konyvek.Count} könyv";
        }

        // ---------- Új könyv: üres objektum, csak Mentés után kerül a listába ----------

        private void btnUj_Click(object sender, RoutedEventArgs e)
        {
            Konyv uj = new Konyv();
            KonyvWindow ablak = new KonyvWindow(uj, konyvek) { Owner = this };
            if (ablak.ShowDialog() == true)
            {
                uj.Id = konyvek.Count == 0 ? 1 : konyvek.Max(k => k.Id) + 1;
                konyvek.Add(uj);
                MentesEsFrissites(uj);
            }
        }

        // ---------- Módosítás: másolatot szerkesztünk, Mentés után az kerül az eredeti helyére ----------

        private void btnModositas_Click(object sender, RoutedEventArgs e)
        {
            Konyv eredeti = (Konyv)((Button)sender).Tag;
            Konyv masolat = eredeti.Masolat();
            KonyvWindow ablak = new KonyvWindow(masolat, konyvek) { Owner = this };
            if (ablak.ShowDialog() == true)
            {
                konyvek[konyvek.IndexOf(eredeti)] = masolat;
                MentesEsFrissites(masolat);
            }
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
                MentesEsFrissites(null);
            }
        }

        // ---------- Minden változás után ----------

        private void MentesEsFrissites(Konyv? kijelolendo)
        {
            try
            {
                Konyv.Mentes(Fajlnev, konyvek);
                tbkAllapot.Text = $"{konyvek.Count} könyv · mentve: {DateTime.Now:HH:mm:ss}";
            }
            catch (IOException ex)
            {
                MessageBox.Show($"A mentés nem sikerült:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }

            dgrKonyvek.Items.Refresh();
            dgrKonyvek.SelectedItem = kijelolendo;
            if (kijelolendo != null)
            {
                dgrKonyvek.ScrollIntoView(kijelolendo);
            }
        }
    }
}
