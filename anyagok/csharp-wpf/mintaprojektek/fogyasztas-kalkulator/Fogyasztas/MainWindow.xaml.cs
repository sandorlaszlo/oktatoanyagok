using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Fogyasztas
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnSzamitas_Click(object sender, RoutedEventArgs e)
        {
            List<string> hibak = new List<string>();
            double tavolsag = MezoEllenorzese(tbxTavolsag, "A távolság", 1, 5000, hibak);
            double mennyiseg = MezoEllenorzese(tbxMennyiseg, "A tankolt mennyiség", 1, 200, hibak);
            double ar = MezoEllenorzese(tbxAr, "Az üzemanyagár", 300, 1500, hibak);

            if (hibak.Count > 0)
            {
                tbkHibak.Text = string.Join("\n", hibak);
                tbkHibak.Visibility = Visibility.Visible;
                brdEredmeny.Visibility = Visibility.Collapsed;
                return;
            }

            double fogyasztas = mennyiseg / tavolsag * 100;
            double koltseg = mennyiseg * ar;

            runFogyasztas.Text = fogyasztas.ToString("0.0");
            runKoltseg.Text = koltseg.ToString("N0");
            runKilometer.Text = (koltseg / tavolsag).ToString("0.0");
            tbkHibak.Visibility = Visibility.Collapsed;
            brdEredmeny.Visibility = Visibility.Visible;
        }

        // Visszaadja a mező számértékét. Ha hibás, felveszi a hibát a listába,
        // pirosra színezi a mezőt, és 0-t ad vissza.
        private double MezoEllenorzese(TextBox mezo, string nev, double min, double max, List<string> hibak)
        {
            if (string.IsNullOrWhiteSpace(mezo.Text))
            {
                HibasMezo(mezo, $"{nev} megadása kötelező.", hibak);
                return 0;
            }
            if (!TizedesTortOlvasasa(mezo.Text, out double ertek))
            {
                HibasMezo(mezo, $"{nev} nem szám.", hibak);
                return 0;
            }
            if (ertek < min || ertek > max)
            {
                HibasMezo(mezo, $"{nev} {min} és {max} között lehet.", hibak);
                return 0;
            }
            return ertek;
        }

        private void HibasMezo(TextBox mezo, string uzenet, List<string> hibak)
        {
            if (hibak.Count == 0)        // az első hibás mezőbe tesszük a kurzort
            {
                mezo.Focus();
                mezo.SelectAll();
            }
            hibak.Add(uzenet);
            mezo.BorderBrush = Brushes.Red;
        }

        private static bool TizedesTortOlvasasa(string szoveg, out double ertek)
        {
            string egyseges = szoveg.Trim().Replace(',', '.');
            return double.TryParse(egyseges, NumberStyles.Float, CultureInfo.InvariantCulture, out ertek);
        }

        // Ha a felhasználó javít egy mezőt, eltűnik róla a piros keret.
        private void Mezo_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox mezo = (TextBox)sender;
            mezo.ClearValue(Control.BorderBrushProperty);
        }

        private void Szam_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c) && c != ',' && c != '.')
                {
                    e.Handled = true;
                }
            }
        }

        private void btnTorles_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult valasz = MessageBox.Show("Biztosan törlöd a beírt adatokat?", "Törlés",
                                                      MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (valasz != MessageBoxResult.Yes)
            {
                return;
            }
            tbxTavolsag.Clear();
            tbxMennyiseg.Clear();
            tbxAr.Clear();
            tbkHibak.Visibility = Visibility.Collapsed;
            brdEredmeny.Visibility = Visibility.Collapsed;
            tbxTavolsag.Focus();
        }
    }
}
