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

        private static readonly JsonSerializerOptions Opciok = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private List<Konyv> konyvek = new List<Konyv>();

        private readonly string[] tetelek =
        {
            "Összegzés: az összes könyv ára",
            "Összegzés: az átlagos oldalszám",
            "Megszámlálás: hány könyv adott műfajú",
            "Eldöntés: van-e az adott évnél régebbi könyv",
            "Eldöntés: minden könyv legalább ennyibe kerül-e",
            "Kiválasztás: a szerző első könyve",
            "Keresés: az első könyv, amelynek címében szerepel",
            "Szélsőérték: a leghosszabb könyv",
            "Kiválogatás: az adott műfajú könyvek",
            "Másolás: cím (év) szövegek",
            "Rendezés: kiadási év, azon belül cím szerint"
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Betoltes();
            lbxTetelek.ItemsSource = tetelek;

            // A műfajok és a szerzők, mindegyik egyszer, ábécérendben.
            // (Distinct: ismétlődések nélkül – a 14. részben részletesen.)
            cboMufaj.ItemsSource = konyvek.Select(k => k.Mufaj).Distinct().OrderBy(m => m).ToList();
            cboSzerzo.ItemsSource = konyvek.Select(k => k.Szerzo).Distinct().OrderBy(s => s).ToList();
            cboMufaj.SelectedItem = "regény";
            cboSzerzo.SelectedItem = "Jókai Mór";
            tbkAllapot.Text = $"{konyvek.Count} könyv betöltve";
        }

        private void Betoltes()
        {
            try
            {
                KonyvtarAdatok? adatok = JsonSerializer.Deserialize<KonyvtarAdatok>(File.ReadAllText(Fajlnev), Opciok);
                if (adatok != null)
                {
                    konyvek = adatok.Konyvek;
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show($"Nem található a(z) {Fajlnev} fájl.", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (JsonException ex)
            {
                MessageBox.Show($"A(z) {Fajlnev} nem érvényes JSON:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"A(z) {Fajlnev} nem olvasható be:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void lbxTetelek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Futtatas();
        }

        private void btnFuttatas_Click(object sender, RoutedEventArgs e)
        {
            Futtatas();
        }

        private void Futtatas()
        {
            int index = lbxTetelek.SelectedIndex;
            if (index < 0 || konyvek.Count == 0)
            {
                return;
            }
            string mufaj = cboMufaj.SelectedItem as string ?? "";
            string szerzo = cboSzerzo.SelectedItem as string ?? "";
            string keresett = txtKeresett.Text.Trim();
            if (!int.TryParse(txtEv.Text, out int ev))
            {
                MessageBox.Show("Az év egész szám legyen.", "Paraméterek",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(txtAr.Text, out int ar))
            {
                MessageBox.Show("Az ár egész szám legyen.", "Paraméterek",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            tbkKerdes.Text = tetelek[index];
            lbxEredmeny.ItemsSource = null;
            switch (index)
            {
                case 0:
                    Kiir(Tetelek.OsszAr_Ciklus(konyvek), Tetelek.OsszAr_Linq(konyvek), " Ft");
                    break;
                case 1:
                    Kiir(Tetelek.AtlagOldal_Ciklus(konyvek).ToString("0.0"),
                         Tetelek.AtlagOldal_Linq(konyvek).ToString("0.0"), " oldal");
                    break;
                case 2:
                    tbkKerdes.Text += $" ({mufaj})";
                    Kiir(Tetelek.Darab_Ciklus(konyvek, mufaj), Tetelek.Darab_Linq(konyvek, mufaj), " db");
                    break;
                case 3:
                    tbkKerdes.Text += $" ({ev})";
                    Kiir(IgenNem(Tetelek.VanRegebbi_Ciklus(konyvek, ev)), IgenNem(Tetelek.VanRegebbi_Linq(konyvek, ev)), "");
                    break;
                case 4:
                    tbkKerdes.Text += $" ({ar} Ft)";
                    Kiir(IgenNem(Tetelek.MindLegalabb_Ciklus(konyvek, ar)), IgenNem(Tetelek.MindLegalabb_Linq(konyvek, ar)), "");
                    break;
                case 5:
                    tbkKerdes.Text += $" ({szerzo})";
                    Kiir(Tetelek.ElsoSzerzotol_Ciklus(konyvek, szerzo), Tetelek.ElsoSzerzotol_Linq(konyvek, szerzo), "");
                    break;
                case 6:
                    tbkKerdes.Text += $" („{keresett}”)";
                    Konyv? c = Tetelek.Kereses_Ciklus(konyvek, keresett);
                    Konyv? l = Tetelek.Kereses_Linq(konyvek, keresett);
                    Kiir(c?.ToString() ?? "nincs ilyen", l?.ToString() ?? "nincs ilyen", "");
                    break;
                case 7:
                    Konyv max = Tetelek.Leghosszabb_Linq(konyvek);
                    Kiir(Tetelek.Leghosszabb_Ciklus(konyvek), max, $" – {max.Oldalszam} oldal");
                    break;
                case 8:
                    tbkKerdes.Text += $" ({mufaj})";
                    KiirLista(Tetelek.Mufaju_Ciklus(konyvek, mufaj), Tetelek.Mufaju_Linq(konyvek, mufaj));
                    break;
                case 9:
                    KiirLista(Tetelek.Cimek_Ciklus(konyvek), Tetelek.Cimek_Linq(konyvek));
                    break;
                case 10:
                    KiirLista(Tetelek.Rendezett_Ciklus(konyvek), Tetelek.Rendezett_Linq(konyvek));
                    break;
            }
        }

        private static string IgenNem(bool ertek)
        {
            return ertek ? "igen" : "nem";
        }

        // Egy értékes eredmény: a két szöveg és az egyezés.
        private void Kiir(object ciklus, object linq, string utotag)
        {
            tbkCiklus.Text = ciklus + utotag;
            tbkLinq.Text = linq + utotag;
            Egyezes(Equals(ciklus, linq));
        }

        // Listás eredmény: a darabszám, az egyezés elemenként, a lista a LINQ-os változatból.
        // A <T> miatt bármilyen elemű listával működik (List<Konyv>, List<string>).
        private void KiirLista<T>(List<T> ciklus, List<T> linq)
        {
            tbkCiklus.Text = $"{ciklus.Count} elem";
            tbkLinq.Text = $"{linq.Count} elem (lent)";
            Egyezes(ciklus.SequenceEqual(linq));
            lbxEredmeny.ItemsSource = linq;
        }

        private void Egyezes(bool egyezik)
        {
            tbkEgyezik.Text = egyezik ? "✔ A két eredmény egyezik." : "✘ A két eredmény különbözik!";
            tbkEgyezik.Foreground = egyezik ? Brushes.SeaGreen : Brushes.Firebrick;
        }
    }
}
