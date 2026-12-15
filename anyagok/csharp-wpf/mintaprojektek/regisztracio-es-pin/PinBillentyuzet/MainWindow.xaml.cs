using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PinBillentyuzet
{
    public partial class MainWindow : Window
    {
        private const string HelyesPin = "1234";
        private string pin = "";   // az eddig beütött számjegyek

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Szamjegy_Click(object sender, RoutedEventArgs e)
        {
            Button gomb = (Button)sender;    // melyik gombot nyomták meg?
            if (pin.Length < 4)
            {
                pin += gomb.Content.ToString();
                KijelzoFrissitese();
            }
        }

        private void btnVissza_Click(object sender, RoutedEventArgs e)
        {
            if (pin.Length > 0)
            {
                pin = pin.Substring(0, pin.Length - 1);   // az utolsó számjegy törlése
                KijelzoFrissitese();
            }
        }

        private void btnTorol_Click(object sender, RoutedEventArgs e)
        {
            pin = "";
            KijelzoFrissitese();
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            if (pin == HelyesPin)
            {
                tbkKijelzo.Text = "Belépve ✔";
                tbkKijelzo.Foreground = Brushes.LightGreen;
            }
            else
            {
                tbkKijelzo.Text = "Hibás PIN";
                tbkKijelzo.Foreground = Brushes.Salmon;
            }
            pin = "";
        }

        // A kijelző a beütött számjegyek helyett pontokat mutat.
        private void KijelzoFrissitese()
        {
            tbkKijelzo.Foreground = Brushes.White;
            if (pin.Length == 0)
            {
                tbkKijelzo.Text = "PIN-kód";
            }
            else
            {
                tbkKijelzo.Text = new string('●', pin.Length);
            }
        }
    }
}
