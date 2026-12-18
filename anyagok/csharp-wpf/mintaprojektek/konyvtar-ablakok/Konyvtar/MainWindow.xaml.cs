using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Konyvtar
{
    public partial class MainWindow : Window
    {
        private const string Fajlnev = "konyvtar.json";

        private static readonly JsonSerializerOptions Opciok = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // ékezetek: á, nem \u00E1
        };

        private KonyvtarAdatok adatok = new KonyvtarAdatok();

        // A nem modális ablak: egyszerre csak egy lehet nyitva. null, ha nincs nyitva.
        private KolcsonzesekWindow? kolcsonzesekAblak;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Betoltes();
            lbxKonyvek.ItemsSource = adatok.Konyvek;
            tbkAllapot.Text = $"{adatok.Konyvek.Count} könyv betöltve";
        }

        // ---------- Fájl (mint a 10–11. részben) ----------

        private void Betoltes()
        {
            try
            {
                KonyvtarAdatok? beolvasott = JsonSerializer.Deserialize<KonyvtarAdatok>(File.ReadAllText(Fajlnev), Opciok);
                if (beolvasott != null)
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
                MessageBox.Show($"A(z) {Fajlnev} nem érvényes JSON:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"A(z) {Fajlnev} nem olvasható be:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Mentes()
        {
            try
            {
                File.WriteAllText(Fajlnev, JsonSerializer.Serialize(adatok, Opciok));
                tbkAllapot.Text = $"{adatok.Konyvek.Count} könyv · mentve: {DateTime.Now:HH:mm:ss}";
            }
            catch (IOException ex)
            {
                MessageBox.Show($"A mentés nem sikerült:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Változás után: mentés, a lista és a nyitott kölcsönzés-ablak frissítése.
        private void Valtozott(Konyv? kijelolendo)
        {
            Mentes();
            lbxKonyvek.Items.Refresh();
            lbxKonyvek.SelectedItem = kijelolendo;
            if (kijelolendo != null)
            {
                lbxKonyvek.ScrollIntoView(kijelolendo);
            }
            if (kolcsonzesekAblak != null)
            {
                kolcsonzesekAblak.Frissites();
            }
        }

        private List<string> Mufajok()
        {
            List<string> mufajok = new List<string>();
            foreach (Konyv k in adatok.Konyvek)
            {
                if (!mufajok.Contains(k.Mufaj))
                {
                    mufajok.Add(k.Mufaj);
                }
            }
            mufajok.Sort();
            return mufajok;
        }

        private int KovetkezoId()
        {
            int max = 0;
            foreach (Konyv k in adatok.Konyvek)
            {
                if (k.Id > max)
                {
                    max = k.Id;
                }
            }
            return max + 1;
        }

        // ---------- A lista ----------

        private void lbxKonyvek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool van = lbxKonyvek.SelectedItem != null;
            btnSzerkesztes.IsEnabled = van;
            btnTorles.IsEnabled = van;
        }

        private void lbxKonyvek_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Szerkesztes();
        }

        // ---------- Modális ablakok: ShowDialog ----------

        private void btnUj_Click(object sender, RoutedEventArgs e)
        {
            Konyv uj = new Konyv();
            KonyvWindow ablak = new KonyvWindow(uj, Mufajok());
            ablak.Owner = this;
            if (ablak.ShowDialog() == true)   // itt vár, amíg az ablak be nem zárul
            {
                uj.Id = KovetkezoId();
                adatok.Konyvek.Add(uj);
                Valtozott(uj);
            }
        }

        private void btnSzerkesztes_Click(object sender, RoutedEventArgs e)
        {
            Szerkesztes();
        }

        private void Szerkesztes()
        {
            if (lbxKonyvek.SelectedItem is not Konyv k)
            {
                return;
            }
            KonyvWindow ablak = new KonyvWindow(k, Mufajok());
            ablak.Owner = this;
            if (ablak.ShowDialog() == true)   // Mégse esetén a könyv változatlan
            {
                Valtozott(k);
            }
        }

        private void btnTorles_Click(object sender, RoutedEventArgs e)
        {
            if (lbxKonyvek.SelectedItem is not Konyv k)
            {
                return;
            }
            if (k.Kolcsonozve)
            {
                MessageBox.Show($"A(z) „{k.Cim}” ki van kölcsönözve, ezért nem törölhető.", "Törlés",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // Saját kérdőablak, saját gombfeliratokkal (a MessageBox csak Igen/Nem-et tud).
            if (KerdesWindow.Kerdez(this, "Törlés", $"Biztosan törlöd a könyvtárból?\n\n{k}", "Törlés", "Megtartás"))
            {
                adatok.Konyvek.Remove(k);
                Valtozott(null);
            }
        }

        // ---------- Nem modális ablak: Show ----------

        private void btnKolcsonzesek_Click(object sender, RoutedEventArgs e)
        {
            if (kolcsonzesekAblak == null)
            {
                kolcsonzesekAblak = new KolcsonzesekWindow(adatok);
                kolcsonzesekAblak.Owner = this;
                kolcsonzesekAblak.Closed += KolcsonzesekAblak_Closed;
                kolcsonzesekAblak.Show();   // nem vár: a főablak tovább használható
            }
            else
            {
                kolcsonzesekAblak.Activate();   // már nyitva van: előre hozzuk
            }
        }

        private void KolcsonzesekAblak_Closed(object? sender, EventArgs e)
        {
            kolcsonzesekAblak = null;   // bezárták: legközelebb újat kell nyitni
        }
    }
}
