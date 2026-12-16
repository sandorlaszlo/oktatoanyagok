using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace Konyvtar
{
    public partial class MainWindow : Window
    {
        private const string Fajlnev = "konyvtar.json";

        // A beolvasás és a mentés beállításai: egyszer hozzuk létre, mindkettő ezt használja.
        private static readonly JsonSerializerOptions Opciok = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,   // Cim ↔ "cim" (olvasáskor és íráskor is)
            WriteIndented = true,                                // mentéskor tagolt, olvasható fájl
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // ékezetek: á, nem \u00E1
        };

        private KonyvtarAdatok adatok = new KonyvtarAdatok();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Betoltes();
            lbxKonyvek.ItemsSource = adatok.Konyvek;
            cboOlvaso.ItemsSource = adatok.Olvasok;

            int kint = 0;
            foreach (Konyv k in adatok.Konyvek)
            {
                if (k.Kolcsonozve)
                {
                    kint++;
                }
            }
            tbkAllapot.Text = $"{adatok.Konyvek.Count} könyv, {adatok.Olvasok.Count} olvasó betöltve · " +
                              $"most kölcsönözve: {kint}";
        }

        // ----- Beolvasás és mentés -----

        private void Betoltes()
        {
            try
            {
                string json = File.ReadAllText(Fajlnev);
                KonyvtarAdatok? beolvasott = JsonSerializer.Deserialize<KonyvtarAdatok>(json, Opciok);
                if (beolvasott != null)   // a "null" szöveg is érvényes JSON: abból null lesz
                {
                    adatok = beolvasott;
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show($"Nem található a(z) {Fajlnev} fájl.", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (JsonException ex)
            {
                // hibás JSON: pl. hiányzó vessző vagy idézőjel, vagy szöveg ott, ahol számnak kell lennie
                MessageBox.Show($"A(z) {Fajlnev} nem érvényes JSON:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"A(z) {Fajlnev} nem olvasható be:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Minden változás után a teljes adatállományt visszaírjuk a fájlba.
        private void Mentes()
        {
            try
            {
                string json = JsonSerializer.Serialize(adatok, Opciok);
                File.WriteAllText(Fajlnev, json);
                tbkAllapot.Text = $"Mentve: {Fajlnev} ({DateTime.Now:HH:mm:ss})";
            }
            catch (IOException ex)
            {
                MessageBox.Show($"A mentés nem sikerült:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ----- A kiválasztott könyv -----

        private void lbxKonyvek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Reszletek();
        }

        private void Reszletek()
        {
            if (lbxKonyvek.SelectedItem is not Konyv k)
            {
                return;
            }

            tbkCim.Text = k.Cim;
            tbkSzerzo.Text = k.Szerzo;
            tbkAdatok.Text = $"{k.Mufaj} · {k.KiadasEve} · {k.Oldalszam} oldal · {k.Ar:N0} Ft";
            tbkHelyzet.Text = k.Kolcsonozve ? "Kölcsönözve" : "A polcon van";

            // A kölcsönzések szövegesen: az olvasó nevét az azonosítója alapján keressük meg.
            List<string> sorok = new List<string>();
            foreach (Kolcsonzes kol in k.Kolcsonzesek)
            {
                string vissza = kol.Visszahozva == null ? "még nincs vissza" : $"{kol.Visszahozva:yyyy.MM.dd.}";
                sorok.Add($"{OlvasoNeve(kol.OlvasoId)}: {kol.Kiadva:yyyy.MM.dd.} – {vissza}");
            }
            if (sorok.Count == 0)
            {
                sorok.Add("(még senki nem kölcsönözte)");
            }
            lbxKolcsonzesek.ItemsSource = sorok;   // minden alkalommal új lista: így frissül

            btnKolcsonzes.IsEnabled = !k.Kolcsonozve;
            cboOlvaso.IsEnabled = !k.Kolcsonozve;
            btnVisszahozas.IsEnabled = k.Kolcsonozve;
        }

        private string OlvasoNeve(int id)
        {
            foreach (Olvaso o in adatok.Olvasok)
            {
                if (o.Id == id)
                {
                    return o.Nev;
                }
            }
            return $"ismeretlen olvasó ({id})";
        }

        // ----- Kölcsönzés és visszahozás: módosítás, majd mentés -----

        private void btnKolcsonzes_Click(object sender, RoutedEventArgs e)
        {
            if (lbxKonyvek.SelectedItem is not Konyv k)
            {
                return;
            }
            if (cboOlvaso.SelectedItem is not Olvaso o)
            {
                MessageBox.Show("Válaszd ki, ki viszi el a könyvet!", "Kölcsönzés",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            k.Kolcsonzesek.Add(new Kolcsonzes { OlvasoId = o.Id, Kiadva = DateTime.Today });
            Mentes();
            Reszletek();
        }

        private void btnVisszahozas_Click(object sender, RoutedEventArgs e)
        {
            if (lbxKonyvek.SelectedItem is not Konyv k)
            {
                return;
            }

            foreach (Kolcsonzes kol in k.Kolcsonzesek)
            {
                if (kol.Visszahozva == null)
                {
                    kol.Visszahozva = DateTime.Today;
                }
            }
            Mentes();
            Reszletek();
        }
    }
}
