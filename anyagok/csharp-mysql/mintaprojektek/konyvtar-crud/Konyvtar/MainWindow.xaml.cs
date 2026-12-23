using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace Konyvtar
{
    public partial class MainWindow : Window
    {
        private const string Fajlnev = "konyvek.json";
        private const string Mind = "(mind)";

        // A teljes állomány. A DataGridbe ennek mindig egy szűrt, rendezett másolata kerül.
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
            MufajokFrissitese();
            Frissites(null);
        }

        // ---------- Megjelenítés: szűrés + rendezés + összesítők, egy helyen ----------

        private void Frissites(Konyv? kijelolendo)
        {
            IEnumerable<Konyv> talalat = konyvek;

            string keresett = txtKereses.Text.Trim();
            if (keresett != "")
            {
                talalat = talalat.Where(k => k.Cim.Contains(keresett, StringComparison.CurrentCultureIgnoreCase)
                                          || k.Szerzo.Contains(keresett, StringComparison.CurrentCultureIgnoreCase));
            }
            if (cboMufaj.SelectedItem is string mufaj && mufaj != Mind)
            {
                talalat = talalat.Where(k => k.Mufaj == mufaj);
            }
            if (chkKint.IsChecked == true)
            {
                talalat = talalat.Where(k => k.Kolcsonozve);
            }

            List<Konyv> lathato = talalat.OrderBy(k => k.Cim).ToList();
            dgrKonyvek.ItemsSource = lathato;          // új lista: Items.Refresh() nem kell
            dgrKonyvek.SelectedItem = kijelolendo;
            if (kijelolendo != null && lathato.Contains(kijelolendo))
            {
                dgrKonyvek.ScrollIntoView(kijelolendo);
            }

            tbkLathato.Text = lathato.Count == 0 ? "Nincs a szűrésnek megfelelő könyv."
                                                 : $"Látható: {lathato.Count} könyv";
            // Az összesítő mindig a teljes állományról szól, nem a szűrtről
            tbkOsszesites.Text = $"Állomány: {konyvek.Count} könyv · kint van: {konyvek.Count(k => k.Kolcsonozve)} · " +
                                 $"összérték: {konyvek.Sum(k => k.Ar):N0} Ft";
        }

        private void Szuro_Valtozott(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded)
            {
                return;
            }
            Frissites(dgrKonyvek.SelectedItem as Konyv);
        }

        // A műfajlista is az adatokból készül; a választás megmarad, ha a műfaj még létezik
        private void MufajokFrissitese()
        {
            string valasztott = cboMufaj.SelectedItem as string ?? Mind;
            List<string> mufajok = new List<string> { Mind };
            mufajok.AddRange(konyvek.Where(k => k.Mufaj != null).Select(k => k.Mufaj!).Distinct().OrderBy(m => m));
            cboMufaj.ItemsSource = mufajok;
            cboMufaj.SelectedItem = mufajok.Contains(valasztott) ? valasztott : Mind;
        }

        // ---------- Minden változás után: fájl, műfajlista, képernyő ----------

        private void MentesEsFrissites(Konyv? kijelolendo)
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
            MufajokFrissitese();
            Frissites(kijelolendo);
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

        // ---------- Egy adat átírása: itt nem kell ablak és másolat ----------

        private void btnKolcsonzes_Click(object sender, RoutedEventArgs e)
        {
            Konyv konyv = (Konyv)((Button)sender).Tag;
            konyv.Kolcsonozve = true;
            MentesEsFrissites(konyv);
        }

        private void btnVisszahozas_Click(object sender, RoutedEventArgs e)
        {
            Konyv konyv = (Konyv)((Button)sender).Tag;
            konyv.Kolcsonozve = false;
            MentesEsFrissites(konyv);
        }
    }
}
