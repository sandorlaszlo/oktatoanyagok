using System.Windows;

namespace Szamlalo
{
    public partial class MainWindow : Window
    {
        private int kattintasok = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnKattints_Click(object sender, RoutedEventArgs e)
        {
            kattintasok++;
            KiirSzamlalo();
        }

        private void btnNullazas_Click(object sender, RoutedEventArgs e)
        {
            kattintasok = 0;
            KiirSzamlalo();
        }

        // Egy helyen frissítjük a feliratot, hogy a két gomb ugyanúgy írja ki.
        private void KiirSzamlalo()
        {
            lblSzamlalo.Content = $"Kattintások: {kattintasok}";
        }
    }
}
