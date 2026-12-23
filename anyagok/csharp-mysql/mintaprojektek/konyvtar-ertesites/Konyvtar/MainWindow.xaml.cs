using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Konyvtar
{
    public partial class MainWindow : Window
    {
        private const string Fajlnev = "konyvek.json";
        private const string Mind = "(mind)";

        // A teljes állomány; a hozzáadásról, törlésről és cseréről a lista maga értesíti a rácsot
        private ObservableCollection<Konyv> konyvek = new ObservableCollection<Konyv>();

        // A lista szűrt, rendezett nézete: ezt mutatja a rács. A listát nem másolja le.
        private ICollectionView nezet;

        public MainWindow()
        {
            InitializeComponent();
            nezet = CollectionViewSource.GetDefaultView(konyvek);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                konyvek = new ObservableCollection<Konyv>(Konyv.Betoltes(Fajlnev));
            }
            catch (Exception ex) when (ex is IOException or JsonException)
            {
                MessageBox.Show($"A(z) {Fajlnev} nem olvasható be:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }

            nezet = CollectionViewSource.GetDefaultView(konyvek);
            dgrKonyvek.ItemsSource = nezet;             // csak egyszer, induláskor
            nezet.Culture = CultureInfo.CurrentCulture; // magyar ábécé szerint
            nezet.SortDescriptions.Add(new SortDescription(nameof(Konyv.Cim), ListSortDirection.Ascending));
            nezet.Filter = Megfelel;

            MufajokFrissitese();
            Osszesites();
        }

        // ---------- Szűrés: a nézet minden könyvre megkérdezi, látszódjon-e ----------

        private bool Megfelel(object elem)
        {
            Konyv k = (Konyv)elem;
            string keresett = txtKereses.Text.Trim();
            return (k.Cim.Contains(keresett, StringComparison.CurrentCultureIgnoreCase)
                    || k.Szerzo.Contains(keresett, StringComparison.CurrentCultureIgnoreCase))
                && (cboMufaj.SelectedItem is not string mufaj || mufaj == Mind || k.Mufaj == mufaj)
                && (chkKint.IsChecked != true || k.Kolcsonozve);
        }

        private void Szuro_Valtozott(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded)
            {
                return;
            }
            nezet.Refresh();        // a feltétel változott: minden könyvet újra meg kell nézni
            Osszesites();
        }

        private void MufajokFrissitese()
        {
            List<string> mufajok = new List<string> { Mind };
            mufajok.AddRange(konyvek.Where(k => k.Mufaj != null).Select(k => k.Mufaj!).Distinct().OrderBy(m => m));
            if (cboMufaj.ItemsSource is List<string> regi && regi.SequenceEqual(mufajok))
            {
                return;             // nem változott, a szűrőhöz nem kell nyúlni
            }
            string valasztott = cboMufaj.SelectedItem as string ?? Mind;
            cboMufaj.ItemsSource = mufajok;
            cboMufaj.SelectedItem = mufajok.Contains(valasztott) ? valasztott : Mind;
        }

        // ---------- Műveletek: a rács frissítésével egyik sem foglalkozik ----------

        private void btnUj_Click(object sender, RoutedEventArgs e)
        {
            Konyv uj = new Konyv();
            KonyvWindow ablak = new KonyvWindow(uj, konyvek) { Owner = this };
            if (ablak.ShowDialog() == true)
            {
                uj.Id = konyvek.Count == 0 ? 1 : konyvek.Max(k => k.Id) + 1;
                konyvek.Add(uj);
                Mentes();
                Kijeloles(uj);
            }
        }

        private void btnModositas_Click(object sender, RoutedEventArgs e)
        {
            Konyv eredeti = (Konyv)((Button)sender).Tag;
            Konyv masolat = eredeti.Masolat();
            KonyvWindow ablak = new KonyvWindow(masolat, konyvek) { Owner = this };
            if (ablak.ShowDialog() == true)
            {
                konyvek[konyvek.IndexOf(eredeti)] = masolat;
                Mentes();
                Kijeloles(masolat);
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
                Mentes();
            }
        }

        private void btnKolcsonzes_Click(object sender, RoutedEventArgs e)
        {
            KolcsonzesAtiras((Konyv)((Button)sender).Tag, true);
        }

        private void btnVisszahozas_Click(object sender, RoutedEventArgs e)
        {
            KolcsonzesAtiras((Konyv)((Button)sender).Tag, false);
        }

        private void KolcsonzesAtiras(Konyv konyv, bool kint)
        {
            konyv.Kolcsonozve = kint;       // a pipa, a sor színe és a gombok maguktól váltanak
            if (chkKint.IsChecked == true)
            {
                nezet.Refresh();            // a szűrő is ezt az adatot nézi
            }
            Mentes();
        }

        // ---------- Mentés és összesítők ----------

        private void Mentes()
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
            Osszesites();
        }

        private void Osszesites()
        {
            int lathato = nezet.Cast<Konyv>().Count();
            tbkLathato.Text = lathato == 0 ? "Nincs a szűrésnek megfelelő könyv." : $"Látható: {lathato} könyv";
            tbkOsszesites.Text = $"Állomány: {konyvek.Count} könyv · kint van: {konyvek.Count(k => k.Kolcsonozve)} · " +
                                 $"összérték: {konyvek.Sum(k => k.Ar):N0} Ft";
        }

        private void Kijeloles(Konyv konyv)
        {
            dgrKonyvek.SelectedItem = konyv;
            if (dgrKonyvek.SelectedItem != null)
            {
                dgrKonyvek.ScrollIntoView(dgrKonyvek.SelectedItem);
            }
        }
    }
}
