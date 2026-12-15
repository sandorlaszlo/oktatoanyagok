using System.Windows;
using System.Windows.Media;

namespace Regisztracio
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnRegisztracio_Click(object sender, RoutedEventArgs e)
        {
            // Az adatok ellenőrzése az 5. rész témája; most csak visszajelzünk.
            tbkAllapot.Text = $"Köszönjük, {tbxNev.Text}! A regisztráció elkészült.";
            tbkAllapot.Foreground = Brushes.Green;
        }

        private void btnMegse_Click(object sender, RoutedEventArgs e)
        {
            Close();   // az ablak bezárása; a főablakkal a program is véget ér
        }
    }
}
