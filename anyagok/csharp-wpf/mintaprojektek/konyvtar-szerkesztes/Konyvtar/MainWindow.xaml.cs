using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Konyvtar
{
    public partial class MainWindow : Window
    {
        private static readonly JsonSerializerOptions Opciok = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // ékezetek: á, nem á
        };

        // A megnyitott fájl útvonala: a Megnyitás és a Mentés másként megváltoztatja.
        private string fajlnev = "konyvtar.json";
        private KonyvtarAdatok adatok = new KonyvtarAdatok();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (Betoltes(fajlnev))
            {
                Megjelenites();
                Allapot($"{adatok.Konyvek.Count} könyv betöltve");
            }
        }

        // ---------- Fájlműveletek ----------

        // true, ha sikerült; hiba esetén üzenet, és az eddigi adatok maradnak.
        private bool Betoltes(string utvonal)
        {
            try
            {
                string json = File.ReadAllText(utvonal);
                KonyvtarAdatok? beolvasott = JsonSerializer.Deserialize<KonyvtarAdatok>(json, Opciok);
                if (beolvasott == null)
                {
                    MessageBox.Show("A fájl üres (null).", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                adatok = beolvasott;
                fajlnev = utvonal;
                return true;
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show($"Nem található a(z) {utvonal} fájl.", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (JsonException ex)
            {
                MessageBox.Show($"A(z) {utvonal} nem érvényes JSON:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"A(z) {utvonal} nem olvasható be:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return false;
        }

        private void Mentes()
        {
            try
            {
                File.WriteAllText(fajlnev, JsonSerializer.Serialize(adatok, Opciok));
                Allapot($"{adatok.Konyvek.Count} könyv · mentve: {DateTime.Now:HH:mm:ss}");
            }
            catch (IOException ex)
            {
                MessageBox.Show($"A mentés nem sikerült:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnMegnyitas_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "Könyvtár megnyitása",
                Filter = "JSON-fájlok (*.json)|*.json|Minden fájl (*.*)|*.*"
            };
            if (dlg.ShowDialog() == true && Betoltes(dlg.FileName))
            {
                Megjelenites();   // új lista-objektum: az ItemsSource-t újra be kell állítani
                Allapot($"{adatok.Konyvek.Count} könyv betöltve");
            }
        }

        private void btnMentesMaskent_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "Mentés másként",
                Filter = "JSON-fájlok (*.json)|*.json",
                FileName = Path.GetFileName(fajlnev)
            };
            if (dlg.ShowDialog() == true)
            {
                fajlnev = dlg.FileName;   // innentől minden mentés ide megy
                Mentes();
                tbkFajl.Text = Path.GetFileName(fajlnev);
                Title = $"Könyvtár – {Path.GetFileName(fajlnev)}";
            }
        }

        // ---------- Megjelenítés ----------

        // Teljes újrarajzolás: új adatok (betöltés után).
        private void Megjelenites()
        {
            lbxKonyvek.ItemsSource = adatok.Konyvek;
            cboMufaj.ItemsSource = Mufajok();
            tbkFajl.Text = Path.GetFileName(fajlnev);
            Title = $"Könyvtár – {Path.GetFileName(fajlnev)}";
            UrlapUrites();
        }

        // A műfajok listája ábécérendben, mindegyik egyszer.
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

        private void Allapot(string szoveg)
        {
            tbkAllapot.Text = szoveg;
        }

        // ---------- Az űrlap ----------

        private void lbxKonyvek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbxKonyvek.SelectedItem is Konyv k)
            {
                UrlapKitoltes(k);
            }
            else
            {
                UrlapUrites();
            }
        }

        private void UrlapKitoltes(Konyv k)
        {
            txtCim.Text = k.Cim;
            txtSzerzo.Text = k.Szerzo;
            cboMufaj.Text = k.Mufaj;
            txtEv.Text = k.KiadasEve.ToString();
            txtOldalszam.Text = k.Oldalszam.ToString();
            txtAr.Text = k.Ar.ToString();
            tbkHibak.Text = "";
            grpUrlap.Header = $"Módosítás (azonosító: {k.Id})";
            btnMentes.Content = "Mentés";
            btnTorles.IsEnabled = true;
        }

        private void UrlapUrites()
        {
            txtCim.Text = "";
            txtSzerzo.Text = "";
            cboMufaj.Text = "";
            txtEv.Text = "";
            txtOldalszam.Text = "";
            txtAr.Text = "";
            tbkHibak.Text = "";
            grpUrlap.Header = "Új könyv";
            btnMentes.Content = "Felvétel";
            btnTorles.IsEnabled = false;
        }

        // Az űrlap ellenőrzése: üres lista = minden rendben.
        private static List<string> Ellenorzes(string cim, string szerzo, string mufaj,
                                               string ev, string oldalszam, string ar)
        {
            List<string> hibak = new List<string>();
            if (cim.Trim() == "")
            {
                hibak.Add("A cím nem lehet üres.");
            }
            if (szerzo.Trim() == "")
            {
                hibak.Add("A szerző nem lehet üres.");
            }
            if (mufaj.Trim() == "")
            {
                hibak.Add("Válassz vagy írj be egy műfajt.");
            }
            if (!int.TryParse(ev, out int e) || e < 1450 || e > DateTime.Today.Year)
            {
                hibak.Add($"A kiadás éve 1450 és {DateTime.Today.Year} közötti egész szám legyen.");
            }
            if (!int.TryParse(oldalszam, out int o) || o < 1 || o > 5000)
            {
                hibak.Add("Az oldalszám 1 és 5000 közötti egész szám legyen.");
            }
            if (!int.TryParse(ar, out int a) || a < 0)
            {
                hibak.Add("Az ár nem negatív egész szám legyen (forintban).");
            }
            return hibak;
        }

        // Az új könyv azonosítója: a legnagyobb eddigi + 1.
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

        // ---------- Felvétel, módosítás, törlés ----------

        private void btnUj_Click(object sender, RoutedEventArgs e)
        {
            lbxKonyvek.SelectedItem = null;   // ez üríti az űrlapot (SelectionChanged)
            UrlapUrites();                    // ha már eddig sem volt kijelölés
            txtCim.Focus();
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            List<string> hibak = Ellenorzes(txtCim.Text, txtSzerzo.Text, cboMufaj.Text,
                                            txtEv.Text, txtOldalszam.Text, txtAr.Text);
            if (hibak.Count > 0)
            {
                tbkHibak.Text = string.Join("\n", hibak);
                return;
            }

            // Van kijelölt könyv: azt módosítjuk. Nincs: újat veszünk fel.
            Konyv k;
            if (lbxKonyvek.SelectedItem is Konyv kivalasztott)
            {
                k = kivalasztott;   // ugyanaz az objektum, ami a listában van
            }
            else
            {
                k = new Konyv { Id = KovetkezoId() };
                adatok.Konyvek.Add(k);
            }

            k.Cim = txtCim.Text.Trim();
            k.Szerzo = txtSzerzo.Text.Trim();
            k.Mufaj = cboMufaj.Text.Trim();
            k.KiadasEve = int.Parse(txtEv.Text);
            k.Oldalszam = int.Parse(txtOldalszam.Text);
            k.Ar = int.Parse(txtAr.Text);

            Mentes();
            lbxKonyvek.Items.Refresh();          // a lista újra lekéri a ToString()-eket
            cboMufaj.ItemsSource = Mufajok();    // ha új műfaj került be
            lbxKonyvek.SelectedItem = k;         // a felvett / módosított könyv kijelölve
            lbxKonyvek.ScrollIntoView(k);
            UrlapKitoltes(k);                    // módosításnál a kijelölés nem változott: nincs SelectionChanged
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
            MessageBoxResult valasz = MessageBox.Show($"Biztosan törlöd: {k}?", "Törlés",
                                                      MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (valasz != MessageBoxResult.Yes)
            {
                return;
            }

            adatok.Konyvek.Remove(k);
            Mentes();
            lbxKonyvek.Items.Refresh();
            cboMufaj.ItemsSource = Mufajok();
            UrlapUrites();
        }
    }
}
