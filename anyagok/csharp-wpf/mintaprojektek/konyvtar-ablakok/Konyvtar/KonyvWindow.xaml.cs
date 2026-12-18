using System.Windows;

namespace Konyvtar
{
    // Egy könyv adatainak szerkesztése. A kapott könyvet csak a Mentés gombra írja át;
    // Mégse (vagy Esc, vagy X) esetén a könyv változatlan marad.
    public partial class KonyvWindow : Window
    {
        private readonly Konyv konyv;

        public KonyvWindow(Konyv konyv, List<string> mufajok)
        {
            InitializeComponent();
            this.konyv = konyv;

            cboMufaj.ItemsSource = mufajok;
            if (konyv.Id == 0)   // még nincs azonosítója: új könyv
            {
                Title = "Új könyv";
            }
            else
            {
                Title = $"Könyv szerkesztése (azonosító: {konyv.Id})";
                txtCim.Text = konyv.Cim;
                txtSzerzo.Text = konyv.Szerzo;
                cboMufaj.Text = konyv.Mufaj;
                txtEv.Text = konyv.KiadasEve.ToString();
                txtOldalszam.Text = konyv.Oldalszam.ToString();
                txtAr.Text = konyv.Ar.ToString();
            }
            txtCim.Focus();
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            List<string> hibak = Ellenorzes(txtCim.Text, txtSzerzo.Text, cboMufaj.Text,
                                            txtEv.Text, txtOldalszam.Text, txtAr.Text);
            if (hibak.Count > 0)
            {
                tbkHibak.Text = string.Join("\n", hibak);
                return;   // az ablak nyitva marad
            }

            konyv.Cim = txtCim.Text.Trim();
            konyv.Szerzo = txtSzerzo.Text.Trim();
            konyv.Mufaj = cboMufaj.Text.Trim();
            konyv.KiadasEve = int.Parse(txtEv.Text);
            konyv.Oldalszam = int.Parse(txtOldalszam.Text);
            konyv.Ar = int.Parse(txtAr.Text);

            DialogResult = true;   // bezárja az ablakot; a ShowDialog() true-val tér vissza
        }

        // Ugyanaz az ellenőrzés, mint a 11. részben.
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
    }
}
