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
        private Dictionary<int, Olvaso> olvasok = new Dictionary<int, Olvaso>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Betoltes();
            olvasok = adatok.Olvasok.ToDictionary(o => o.Id);

            // SelectMany: a könyvekbe ágyazott kölcsönzések egyetlen listában
            List<Kolcsonzes> osszes = adatok.Konyvek.SelectMany(k => k.Kolcsonzesek).ToList();
            int nyitott = osszes.Count(x => x.Visszahozva == null);
            int kolcsonzok = osszes.Select(x => x.OlvasoId).Distinct().Count();
            tbkFejlec.Text = $"{osszes.Count} kölcsönzés · {nyitott} nyitott · {kolcsonzok} olvasó kölcsönzött már";

            NyitottKolcsonzesek();
            lbxOlvasok.ItemsSource = adatok.Olvasok.OrderBy(o => o.Nev).ToList();
            Rangsor(osszes);

            List<string> mufajok = adatok.Konyvek.Select(k => k.Mufaj).Distinct().OrderBy(m => m).ToList();
            cboMufajA.ItemsSource = mufajok;
            cboMufajB.ItemsSource = mufajok;
            cboMufajA.SelectedItem = "krimi";
            cboMufajB.SelectedItem = "sci-fi";
            Kimaradtak(osszes);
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

        // ---------- 1. Nyitott kölcsönzések: lekérdező forma ----------

        private void NyitottKolcsonzesek()
        {
            // két from: minden könyv minden kölcsönzése (SelectMany);
            // join: a kölcsönzés olvasóazonosítójához az olvasó (Join)
            var nyitott = from k in adatok.Konyvek
                          from x in k.Kolcsonzesek
                          where x.Visszahozva == null
                          join o in adatok.Olvasok on x.OlvasoId equals o.Id
                          orderby x.Kiadva
                          select new
                          {
                              Kiadva = x.Kiadva.ToString("yyyy.MM.dd."),
                              Hatarido = x.Kiadva.AddDays(21).ToString("yyyy.MM.dd."),
                              k.Cim,
                              Olvaso = o.Nev,
                              o.Osztaly
                          };
            dgrNyitott.ItemsSource = nyitott.ToList();
        }

        // ---------- 2. Egy olvasó kölcsönzései: SelectMany metódusos formában ----------

        private void lbxOlvasok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbxOlvasok.SelectedItem is not Olvaso olvaso)
            {
                return;
            }

            // A második lambda (eredményválasztó) a könyvet és a kölcsönzést is megkapja.
            var sajat = adatok.Konyvek
                .SelectMany(k => k.Kolcsonzesek, (k, x) => new { Konyv = k, Kolcsonzes = x })
                .Where(p => p.Kolcsonzes.OlvasoId == olvaso.Id)
                .OrderByDescending(p => p.Kolcsonzes.Kiadva)
                .Select(p => new
                {
                    Kiadva = p.Kolcsonzes.Kiadva.ToString("yyyy.MM.dd."),
                    Visszahozva = p.Kolcsonzes.Visszahozva?.ToString("yyyy.MM.dd.") ?? "még nála van",
                    p.Konyv.Cim,
                    p.Konyv.Szerzo
                })
                .ToList();

            int nalaVan = sajat.Count(s => s.Visszahozva == "még nála van");
            tbkOlvaso.Text = sajat.Count == 0
                ? $"{olvaso}: még nem kölcsönzött."
                : $"{olvaso}: {sajat.Count} kölcsönzés, ebből {nalaVan} nyitott";
            dgrOlvasoKolcsonzesei.ItemsSource = sajat;
        }

        // ---------- 3. Rangsor és osztályok ----------

        private void Rangsor(List<Kolcsonzes> osszes)
        {
            // Minden olvasó szerepel, az is, akinek nincs kölcsönzése (Count = 0).
            dgrRangsor.ItemsSource = adatok.Olvasok
                .Select(o => new
                {
                    o.Nev,
                    o.Osztaly,
                    Kolcsonzes = osszes.Count(x => x.OlvasoId == o.Id),
                    Nyitott = osszes.Count(x => x.OlvasoId == o.Id && x.Visszahozva == null)
                })
                .OrderByDescending(r => r.Kolcsonzes)
                .ThenBy(r => r.Nev)
                .ToList();

            // Join: kölcsönzés + olvasó párok; ebből csak az osztály kell, aztán GroupBy
            lbxOsztalyok.ItemsSource = osszes
                .Join(adatok.Olvasok,
                      x => x.OlvasoId,        // kulcs a kölcsönzésben
                      o => o.Id,              // kulcs az olvasóban
                      (x, o) => o.Osztaly)    // mi legyen egy párból
                .GroupBy(osztaly => osztaly)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .Select(g => $"{g.Key}: {g.Count()} kölcsönzés")
                .ToList();
        }

        // ---------- 4. Halmazműveletek ----------

        // Kik kölcsönöztek az adott műfajból? (olvasóazonosítók, mindegyik egyszer)
        private IEnumerable<int> Kolcsonzok(string mufaj)
        {
            return adatok.Konyvek
                .Where(k => k.Mufaj == mufaj)
                .SelectMany(k => k.Kolcsonzesek)
                .Select(x => x.OlvasoId)
                .Distinct();
        }

        private List<string> Nevek(IEnumerable<int> azonositok)
        {
            return azonositok.Select(id => olvasok[id].Nev).OrderBy(n => n).ToList();
        }

        private void Mufaj_Valtozott(object sender, SelectionChangedEventArgs e)
        {
            if (cboMufajA.SelectedItem is not string a || cboMufajB.SelectedItem is not string b)
            {
                return;   // indításkor az egyik még üres
            }

            List<int> aOlvasok = Kolcsonzok(a).ToList();
            List<int> bOlvasok = Kolcsonzok(b).ToList();

            List<string> mindketto = Nevek(aOlvasok.Intersect(bOlvasok));
            List<string> barmelyik = Nevek(aOlvasok.Union(bOlvasok));
            List<string> csakA = Nevek(aOlvasok.Except(bOlvasok));
            List<string> csakB = Nevek(bOlvasok.Except(aOlvasok));

            lbxMindketto.ItemsSource = mindketto;
            lbxBarmelyik.ItemsSource = barmelyik;
            lbxCsakA.ItemsSource = csakA;
            lbxCsakB.ItemsSource = csakB;
            tbkMindketto.Text = $"Mindkettőből ({mindketto.Count})";
            tbkBarmelyik.Text = $"Bármelyikből ({barmelyik.Count})";
            tbkCsakA.Text = $"Csak {a} ({csakA.Count})";
            tbkCsakB.Text = $"Csak {b} ({csakB.Count})";
        }

        private void Kimaradtak(List<Kolcsonzes> osszes)
        {
            // Except: az összes olvasó azonosítójából elvesszük a kölcsönzőkét
            IEnumerable<int> senkiNem = adatok.Olvasok.Select(o => o.Id)
                .Except(osszes.Select(x => x.OlvasoId));
            List<string> konyvek = adatok.Konyvek
                .Where(k => k.Kolcsonzesek.Count == 0)
                .Select(k => k.Cim)
                .ToList();
            tbkKimaradtak.Text = $"Még nem kölcsönzött: {string.Join(", ", Nevek(senkiNem))}\n" +
                                 $"Még senki nem kölcsönözte: {string.Join(", ", konyvek)}";
        }
    }
}
