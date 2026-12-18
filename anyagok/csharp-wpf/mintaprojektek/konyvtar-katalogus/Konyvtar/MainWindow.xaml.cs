using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Konyvtar
{
    public partial class MainWindow : Window
    {
        private const string Fajlnev = "konyvtar.json";
        private const string Mind = "(mind)";

        private KonyvtarAdatok adatok = new KonyvtarAdatok();
        private Dictionary<int, Konyv> konyvSzerint = new Dictionary<int, Konyv>();
        private Dictionary<int, Olvaso> olvasoSzerint = new Dictionary<int, Olvaso>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Betoltes();
            konyvSzerint = adatok.Konyvek.ToDictionary(k => k.Id);
            olvasoSzerint = adatok.Olvasok.ToDictionary(o => o.Id);

            // A műfajlista az adatokból készül, elöl a „(mind)” elemmel
            List<string> mufajok = new List<string> { Mind };
            mufajok.AddRange(adatok.Konyvek.Select(k => k.Mufaj).Distinct().OrderBy(m => m));
            cboMufaj.ItemsSource = mufajok;
            cboRendezes.ItemsSource = new List<string>
            {
                "cím szerint", "szerző szerint", "ár szerint (növekvő)", "ár szerint (csökkenő)", "legújabb elöl"
            };
            cboMufaj.SelectedIndex = 0;
            cboRendezes.SelectedIndex = 0;
            Szures();
        }

        private void Betoltes()
        {
            try
            {
                JsonSerializerOptions opciok = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                adatok = JsonSerializer.Deserialize<KonyvtarAdatok>(File.ReadAllText(Fajlnev), opciok) ?? new KonyvtarAdatok();
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show($"Nem található a(z) {Fajlnev} fájl.", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (JsonException ex)
            {
                MessageBox.Show($"A(z) {Fajlnev} nem érvényes JSON:\n{ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ---------- Élő szűrés ----------

        // Közös kezelő: a TextChanged, a SelectionChanged, a Checked és az Unchecked
        // eseményargumentuma is RoutedEventArgs-ból származik, ezért egy metódus elég.
        private void Szuro_Valtozott(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded)
            {
                return;   // a XAML betöltése közben még nem minden vezérlő létezik
            }
            Szures();
        }

        private void Szures()
        {
            // A lánc lépésenként épül: csak az a feltétel kerül bele, amelyik be van állítva.
            IEnumerable<Konyv> talalat = adatok.Konyvek;

            string keresett = txtKereses.Text.Trim();
            if (keresett != "")
            {
                talalat = talalat.Where(k => k.Cim.Contains(keresett, StringComparison.OrdinalIgnoreCase)
                                          || k.Szerzo.Contains(keresett, StringComparison.OrdinalIgnoreCase));
            }
            if (cboMufaj.SelectedItem is string mufaj && mufaj != Mind)
            {
                talalat = talalat.Where(k => k.Mufaj == mufaj);
            }
            if (chkPolcon.IsChecked == true)
            {
                talalat = talalat.Where(k => !k.Kolcsonozve);
            }

            switch (cboRendezes.SelectedIndex)
            {
                case 1:
                    talalat = talalat.OrderBy(k => k.Szerzo).ThenBy(k => k.Cim);
                    break;
                case 2:
                    talalat = talalat.OrderBy(k => k.Ar).ThenBy(k => k.Cim);
                    break;
                case 3:
                    talalat = talalat.OrderByDescending(k => k.Ar).ThenBy(k => k.Cim);
                    break;
                case 4:
                    talalat = talalat.OrderByDescending(k => k.KiadasEve);
                    break;
                default:
                    talalat = talalat.OrderBy(k => k.Cim);
                    break;
            }

            // Itt fut le a lekérdezés, egyszer; utána a listával dolgozunk.
            List<Konyv> lista = talalat.ToList();

            dgrKonyvek.ItemsSource = lista.Select(k => new KonyvSor(k)).ToList();
            Kartyak(lista);

            tbkOsszesites.Text = lista.Count == 0
                ? "Nincs találat."
                : $"{lista.Count} találat · összérték: {lista.Sum(k => k.Ar):N0} Ft · " +
                  $"átlagosan {lista.Average(k => k.Oldalszam):0} oldal · a polcon: {lista.Count(k => !k.Kolcsonozve)}";
        }

        // ---------- Kártyák az adatokból ----------

        private void Kartyak(List<Konyv> lista)
        {
            wrpKartyak.Children.Clear();   // a régi kártyák helyett újak
            foreach (Konyv k in lista)
            {
                wrpKartyak.Children.Add(KartyaKeszites(k));
            }
        }

        private Border KartyaKeszites(Konyv k)
        {
            StackPanel tartalom = new StackPanel();
            tartalom.Children.Add(new TextBlock { Text = k.Cim, FontWeight = FontWeights.Bold, TextWrapping = TextWrapping.Wrap });
            tartalom.Children.Add(new TextBlock { Text = k.Szerzo, Foreground = Brushes.DimGray, TextWrapping = TextWrapping.Wrap });
            tartalom.Children.Add(new TextBlock { Text = $"{k.KiadasEve} · {k.Ar} Ft", Margin = new Thickness(0, 4, 0, 0) });
            tartalom.Children.Add(new TextBlock
            {
                Text = k.Kolcsonozve ? "kölcsönözve" : "a polcon",
                Foreground = k.Kolcsonozve ? Brushes.Firebrick : Brushes.SeaGreen
            });

            Button gomb = new Button { Content = "Részletek", Tag = k, Margin = new Thickness(0, 6, 0, 0) };
            gomb.Click += Reszletek_Click;
            tartalom.Children.Add(gomb);

            return new Border
            {
                Child = tartalom,
                Width = 170,
                Padding = new Thickness(8),
                Margin = new Thickness(0, 0, 8, 8),
                CornerRadius = new CornerRadius(6),
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                Background = k.Kolcsonozve ? Brushes.MistyRose : Brushes.White
            };
        }

        private void Reszletek_Click(object sender, RoutedEventArgs e)
        {
            // A gomb Tag-jében maga a Konyv objektum van.
            if (sender is Button gomb && gomb.Tag is Konyv k)
            {
                Reszletek(k);
            }
        }

        // ---------- Kijelölés a listában ----------

        private void dgrKonyvek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // A sor egy KonyvSor; az eredeti könyvet az azonosítóval keressük vissza.
            if (dgrKonyvek.SelectedItem is KonyvSor sor)
            {
                Reszletek(konyvSzerint[sor.Id]);
            }
        }

        private void Reszletek(Konyv k)
        {
            tbkCim.Text = k.Cim;
            tbkReszletek.Text = $"{k.Szerzo}\n{k.Mufaj} · {k.KiadasEve}\n{k.Oldalszam} oldal · {k.Ar} Ft\n" +
                                (k.Kolcsonozve ? "Jelenleg kölcsönözve." : "A polcon van.");
            List<string> kolcsonzesek = k.Kolcsonzesek
                .OrderByDescending(x => x.Kiadva)
                .Select(x => $"{x.Kiadva:yyyy.MM.dd.}  {olvasoSzerint[x.OlvasoId].Nev}" +
                             (x.Visszahozva == null ? " (még nála van)" : ""))
                .ToList();
            lbxKolcsonzesek.ItemsSource = kolcsonzesek.Count > 0
                ? kolcsonzesek
                : new List<string> { "Még senki nem kölcsönözte." };
        }
    }
}
