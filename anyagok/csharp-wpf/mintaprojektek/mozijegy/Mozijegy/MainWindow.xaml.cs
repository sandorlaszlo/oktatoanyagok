using System.Windows;
using System.Windows.Controls;

namespace Mozijegy
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            dtpDatum.DisplayDateStart = DateTime.Today;
            dtpDatum.DisplayDateEnd = DateTime.Today.AddDays(13);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Osszesites();
        }

        // A különböző vezérlők eseményei mind az Osszesites()-t hívják.
        private void Valtozas(object sender, RoutedEventArgs e)
        {
            Osszesites();
        }

        private void cboFilm_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Osszesites();
        }

        private void dtpDatum_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            Osszesites();
        }

        private void sldDarab_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Osszesites();
        }

        private void Osszesites()
        {
            if (!IsLoaded) return;   // induláskor még nem létezik minden vezérlő

            ComboBoxItem film = (ComboBoxItem)cboFilm.SelectedItem;
            string cim = (string)film.Content;
            int jegyar = Convert.ToInt32(film.Tag);

            // A 3D szemüveg csak 3D-s filmhez választható.
            bool haromD = cim.Contains("3D");
            chkSzemuveg.IsEnabled = haromD;
            if (!haromD)
            {
                chkSzemuveg.IsChecked = false;
            }

            int darab = (int)sldDarab.Value;
            tbkDarab.Text = $"{darab} db";

            double egysegar = jegyar;
            if (chkDiak.IsChecked == true)
            {
                egysegar *= 0.8;
            }
            if (chkSzemuveg.IsChecked == true)
            {
                egysegar += 300;
            }
            if (chkMenu.IsChecked == true)
            {
                egysegar += 1500;
            }
            double osszeg = Math.Round(egysegar * darab);

            string datum = dtpDatum.SelectedDate.HasValue
                ? dtpDatum.SelectedDate.Value.ToString("yyyy. MM. dd. (dddd)")
                : "válassz dátumot";

            tbkOsszesito.Text = $"{cim} · {datum}, {KivalasztottIdopont()} · {darab} db jegy";
            runOsszeg.Text = osszeg.ToString("N0");
        }

        private string KivalasztottIdopont()
        {
            if (rdo14.IsChecked == true) return "14:00";
            if (rdo17.IsChecked == true) return "17:30";
            return "20:15";
        }

        private void btnFoglalas_Click(object sender, RoutedEventArgs e)
        {
            if (!dtpDatum.SelectedDate.HasValue)
            {
                MessageBox.Show("Válaszd ki az előadás napját.", "Hiányzó adat",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                dtpDatum.Focus();
                return;
            }
            MessageBox.Show($"Sikeres foglalás!\n{tbkOsszesito.Text}\nFizetendő: {runOsszeg.Text} Ft",
                            "Foglalás", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
