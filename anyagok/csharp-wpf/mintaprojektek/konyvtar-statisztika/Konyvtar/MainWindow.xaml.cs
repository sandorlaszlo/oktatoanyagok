using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace Konyvtar
{
    public partial class MainWindow : Window
    {
        private const string Fajlnev = "konyvtar.json";

        private KonyvtarAdatok adatok = new KonyvtarAdatok();
        private Dictionary<int, Konyv> azonositoSzerint = new Dictionary<int, Konyv>();
        private Dictionary<int, Olvaso> olvasok = new Dictionary<int, Olvaso>();
        private int oldal = 1;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Betoltes();
            List<Konyv> konyvek = adatok.Konyvek;

            // Distinct: minden szerző és műfaj egyszer
            int szerzok = konyvek.Select(k => k.Szerzo).Distinct().Count();
            int mufajok = konyvek.Select(k => k.Mufaj).Distinct().Count();
            tbkFejlec.Text = $"{konyvek.Count} könyv · {szerzok} szerző · {mufajok} műfaj";

            // ToDictionary: gyors keresés kulcs (azonosító) szerint
            azonositoSzerint = konyvek.ToDictionary(k => k.Id);
            olvasok = adatok.Olvasok.ToDictionary(o => o.Id);

            MufajStatisztika();
            Evtizedek();

            cboTop.ItemsSource = new List<string> { "legdrágább", "leghosszabb", "legrégebbi", "legújabb" };
            cboTop.SelectedIndex = 0;
            cboMeret.ItemsSource = new List<int> { 5, 8, 10 };
            cboMeret.SelectedItem = 8;
            Toplista();
            Lapozas();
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

        // ---------- 1. Műfajok: GroupBy ----------

        private void MufajStatisztika()
        {
            // Csoportonként egy névtelen objektum: a DataGrid a tulajdonságaiból készít oszlopokat.
            dgrMufajok.ItemsSource = adatok.Konyvek
                .GroupBy(k => k.Mufaj)
                .Select(g => new
                {
                    Mufaj = g.Key,
                    Darab = g.Count(),
                    Osszertek = g.Sum(k => k.Ar),
                    AtlagOldal = Math.Round(g.Average(k => k.Oldalszam)),
                    Legdragabb = g.MaxBy(k => k.Ar)!.Cim
                })
                .OrderByDescending(s => s.Darab)
                .ThenBy(s => s.Mufaj)
                .ToList();

            // A csoportok bejárása: a csoport kulcsa, aztán az elemei.
            List<string> sorok = new List<string>();
            foreach (IGrouping<string, Konyv> csoport in adatok.Konyvek.GroupBy(k => k.Mufaj).OrderBy(g => g.Key))
            {
                sorok.Add($"{csoport.Key.ToUpper()} ({csoport.Count()})");
                foreach (Konyv k in csoport.OrderBy(k => k.KiadasEve))
                {
                    sorok.Add($"    {k.KiadasEve}  {k.Cim}");
                }
            }
            lbxCsoportok.ItemsSource = sorok;
        }

        private void dgrMufajok_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Mufaj":
                    e.Column.Header = "Műfaj";
                    break;
                case "Darab":
                    e.Column.Header = "Darab";
                    break;
                case "Osszertek":
                    e.Column.Header = "Összérték (Ft)";
                    break;
                case "AtlagOldal":
                    e.Column.Header = "Átlagos oldalszám";
                    break;
                case "Legdragabb":
                    e.Column.Header = "Legdrágább";
                    break;
            }
        }

        // ---------- 2. Évtizedek: csoportosítás számolt kulccsal ----------

        private void Evtizedek()
        {
            lbxEvtizedek.ItemsSource = adatok.Konyvek
                .GroupBy(k => k.KiadasEve / 10 * 10)   // 1937 / 10 * 10 = 1930 (egész osztás)
                .OrderBy(g => g.Key)
                .Select(g => $"{g.Key}-as évek: {g.Count()} könyv – {string.Join(", ", g.Select(k => k.Cim))}")
                .ToList();
        }

        // ---------- 3. Toplista: OrderBy + Take ----------

        private void Toplista_Valtozott(object sender, RoutedEventArgs e)
        {
            if (IsLoaded)
            {
                Toplista();
            }
        }

        private void Toplista()
        {
            int db = (int)sldTop.Value;
            tbkTop.Text = db.ToString();
            List<Konyv> konyvek = adatok.Konyvek;
            List<string> lista;
            switch (cboTop.SelectedIndex)
            {
                case 1:
                    lista = konyvek.OrderByDescending(k => k.Oldalszam).Take(db)
                                   .Select(k => $"{k.Oldalszam} oldal – {k}").ToList();
                    break;
                case 2:
                    lista = konyvek.OrderBy(k => k.KiadasEve).Take(db)
                                   .Select(k => $"{k.KiadasEve} – {k}").ToList();
                    break;
                case 3:
                    lista = konyvek.OrderByDescending(k => k.KiadasEve).Take(db)
                                   .Select(k => $"{k.KiadasEve} – {k}").ToList();
                    break;
                default:
                    lista = konyvek.OrderByDescending(k => k.Ar).Take(db)
                                   .Select(k => $"{k.Ar} Ft – {k}").ToList();
                    break;
            }
            lbxTop.ItemsSource = lista;
        }

        // ---------- 4. Lapozás: Skip + Take ----------

        private int OldalMeret()
        {
            return cboMeret.SelectedItem is int meret ? meret : 8;
        }

        private int OldalakSzama()
        {
            return (int)Math.Ceiling(adatok.Konyvek.Count / (double)OldalMeret());
        }

        private void Lapozas()
        {
            int meret = OldalMeret();
            lbxOldal.ItemsSource = adatok.Konyvek
                .OrderBy(k => k.Cim)
                .Skip((oldal - 1) * meret)   // az előző oldalak elemeit átugorja
                .Take(meret)                 // ennyit vesz
                .ToList();
            tbkOldal.Text = $"{oldal}. oldal / {OldalakSzama()}";
            btnElozo.IsEnabled = oldal > 1;
            btnKovetkezo.IsEnabled = oldal < OldalakSzama();
        }

        private void btnElozo_Click(object sender, RoutedEventArgs e)
        {
            oldal--;
            Lapozas();
        }

        private void btnKovetkezo_Click(object sender, RoutedEventArgs e)
        {
            oldal++;
            Lapozas();
        }

        private void cboMeret_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                oldal = 1;
                Lapozas();
            }
        }

        // ---------- 5. Keresés azonosítóra: Dictionary ----------

        private void btnKeres_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                tbkTalalat.Text = "Az azonosító egész szám.";
                return;
            }
            if (!azonositoSzerint.TryGetValue(id, out Konyv? k))
            {
                tbkTalalat.Text = $"Nincs {id} azonosítójú könyv.";
                return;
            }
            string kint = "a polcon van";
            Kolcsonzes? nyitott = k.Kolcsonzesek.FirstOrDefault(x => x.Visszahozva == null);
            if (nyitott != null)
            {
                kint = $"kölcsönözve: {olvasok[nyitott.OlvasoId]}, {nyitott.Kiadva:yyyy.MM.dd.} óta";
            }
            tbkTalalat.Text = $"{k.Cim}\n{k.Szerzo} · {k.Mufaj} · {k.KiadasEve} · {k.Oldalszam} oldal · {k.Ar} Ft\n{kint}";
        }
    }
}
