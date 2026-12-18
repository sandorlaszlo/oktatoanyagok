using System.Windows;

namespace Konyvtar
{
    // Nem modális ablak: a főablak mellett nyitva maradhat. A főablak minden változás után
    // meghívja a Frissites()-t, így az itt látható lista követi a változásokat.
    public partial class KolcsonzesekWindow : Window
    {
        private const int Hatarido = 21;   // ennyi napra lehet kölcsönözni
        private readonly KonyvtarAdatok adatok;

        public KolcsonzesekWindow(KonyvtarAdatok adatok)
        {
            InitializeComponent();
            this.adatok = adatok;   // ugyanaz az objektum, mint a főablakban (referencia)
            Frissites();
        }

        public void Frissites()
        {
            List<string> sorok = new List<string>();
            int kesik = 0;
            foreach (Konyv k in adatok.Konyvek)
            {
                foreach (Kolcsonzes kol in k.Kolcsonzesek)
                {
                    if (kol.Visszahozva == null)
                    {
                        int nap = (DateTime.Today - kol.Kiadva).Days;
                        string jel = nap > Hatarido ? "⚠ " : "";
                        if (nap > Hatarido)
                        {
                            kesik++;
                        }
                        sorok.Add($"{jel}{k.Cim} – {OlvasoNeve(kol.OlvasoId)} – {kol.Kiadva:yyyy.MM.dd.} ({nap} napja)");
                    }
                }
            }
            lbxKint.ItemsSource = sorok;   // mindig új lista: nem kell Items.Refresh()
            tbkOsszesites.Text = $"{sorok.Count} kölcsönzött könyv, ebből {kesik} késésben (több mint {Hatarido} napja)";
        }

        private string OlvasoNeve(int id)
        {
            foreach (Olvaso o in adatok.Olvasok)
            {
                if (o.Id == id)
                {
                    return o.ToString();
                }
            }
            return $"ismeretlen olvasó ({id})";
        }
    }
}
