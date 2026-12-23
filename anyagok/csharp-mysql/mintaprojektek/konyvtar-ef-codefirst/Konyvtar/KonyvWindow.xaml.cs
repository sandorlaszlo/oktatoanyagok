using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Konyvtar
{
    // Egy könyv adatainak szerkesztése. A kapott objektumot a kötések azonnal írják,
    // ezért a hívó új vagy másolt könyvet ad át, sohasem a lista elemét.
    public partial class KonyvWindow : Window
    {
        private const int MaxMeret = 200 * 1024;     // a kép az adatbázisba kerül, ezért kicsi legyen

        private readonly Konyv konyv;
        private readonly List<Konyv> konyvek;     // csak a leltári szám egyediségéhez

        public KonyvWindow(Konyv konyv, List<Konyv> konyvek, List<Mufaj> mufajok)
        {
            InitializeComponent();
            this.konyv = konyv;
            this.konyvek = konyvek;

            Title = konyv.Id == 0 ? "Új könyv" : $"{konyv.Cim} – módosítás";

            // Az első elem jelenti, hogy nincs műfaj: Id = 0, mentéskor ebből lesz null
            List<Mufaj> lista = new List<Mufaj> { new Mufaj { Id = 0, Nev = "(nincs besorolva)" } };
            lista.AddRange(mufajok);
            cboMufaj.ItemsSource = lista;
            konyv.MufajId ??= 0;

            DataContext = konyv;
            BoritoFrissites();
            txtLeltariSzam.Focus();
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            // Enternél a kurzor a mezőben maradna; így az utolsó mező is visszaíródik
            btnMentes.Focus();

            List<string> hibak = Ellenorzes();
            if (hibak.Count > 0)
            {
                tbkHibak.Text = string.Join("\n", hibak);
                return;                 // az ablak nyitva marad
            }
            if (konyv.MufajId == 0)
            {
                konyv.MufajId = null;
            }
            DialogResult = true;        // bezárja az ablakot
        }

        private List<string> Ellenorzes()
        {
            // Egységes alak: szóközök le, a leltári szám nagybetűs
            konyv.LeltariSzam = konyv.LeltariSzam.Trim().ToUpper();
            konyv.Cim = konyv.Cim.Trim();
            konyv.Szerzo = konyv.Szerzo.Trim();
            if (string.IsNullOrWhiteSpace(konyv.Isbn))
            {
                konyv.Isbn = null;
            }
            if (string.IsNullOrWhiteSpace(konyv.Megjegyzes))
            {
                konyv.Megjegyzes = null;        // az adatbázisban NULL, nem üres szöveg
            }

            List<string> hibak = new List<string>();

            if (!Regex.IsMatch(konyv.LeltariSzam, "^K-[0-9]{4}$"))
            {
                hibak.Add("A leltári szám K- és négy számjegy, pl. K-0042.");
            }
            else if (konyvek.Any(k => k.Id != konyv.Id && k.LeltariSzam == konyv.LeltariSzam))
            {
                hibak.Add($"A(z) {konyv.LeltariSzam} leltári szám már foglalt.");
            }

            if (konyv.Cim == "")
            {
                hibak.Add("A cím kötelező.");
            }
            if (konyv.Szerzo == "")
            {
                hibak.Add("A szerző kötelező.");
            }

            // GetHasError: a beírt szöveg nem alakítható számmá (az objektumban a régi érték van)
            if (Validation.GetHasError(txtKiadasEve) || konyv.KiadasEve < 1450 || konyv.KiadasEve > DateTime.Today.Year)
            {
                hibak.Add($"A kiadás éve 1450 és {DateTime.Today.Year} közötti egész szám.");
            }
            if (Validation.GetHasError(txtAr) || konyv.Ar < 0)
            {
                hibak.Add("Az ár nem negatív szám.");
            }
            if (dtpBeszerezve.SelectedDate == null || konyv.Beszerezve > DateTime.Today)
            {
                hibak.Add("A beszerzés dátuma kötelező, és nem lehet jövőbeli.");
            }
            return hibak;
        }

        // ---------- Borító ----------

        private void btnBorito_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialogus = new OpenFileDialog
            {
                Title = "Borítókép kiválasztása",
                Filter = "Képek|*.png;*.jpg;*.jpeg|Minden fájl|*.*"
            };
            if (dialogus.ShowDialog(this) != true)
            {
                return;
            }
            try
            {
                if (new FileInfo(dialogus.FileName).Length > MaxMeret)
                {
                    MessageBox.Show($"A kép legfeljebb {MaxMeret / 1024} kB lehet.", "Borító",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                byte[] adat = File.ReadAllBytes(dialogus.FileName);
                Konyv.KepBetoltes(adat);                       // ha nem kép, itt kivétel keletkezik
                konyv.Borito = Convert.ToBase64String(adat);
                BoritoFrissites();
            }
            catch (Exception ex) when (ex is IOException or NotSupportedException or FormatException)
            {
                MessageBox.Show($"A kép nem tölthető be:\n{ex.Message}", "Borító",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBoritoTorles_Click(object sender, RoutedEventArgs e)
        {
            konyv.Borito = null;
            BoritoFrissites();
        }

        private void BoritoFrissites()
        {
            BitmapImage? kep = konyv.BoritoKep;
            imgBorito.Source = kep;
            tbkNincsBorito.Visibility = kep == null ? Visibility.Visible : Visibility.Collapsed;
            btnBoritoTorles.IsEnabled = kep != null;
        }
    }
}
