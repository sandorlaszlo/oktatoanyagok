using System.Windows;
using System.Windows.Media;

namespace Nevjegykartya
{
    public partial class MainWindow : Window
    {
        private bool sotetMod = false;

        // A világos mód saját színei; egyszer hozzuk létre őket.
        private readonly Brush vilagosHatter = new SolidColorBrush(Color.FromRgb(0xEE, 0xF3, 0xF7));
        private readonly Brush kek = new SolidColorBrush(Color.FromRgb(0x2A, 0x3E, 0x79));

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnReszletek_Click(object sender, RoutedEventArgs e)
        {
            if (tbkReszletek.Visibility == Visibility.Collapsed)
            {
                tbkReszletek.Visibility = Visibility.Visible;
                btnReszletek.Content = "Kevesebb";
            }
            else
            {
                tbkReszletek.Visibility = Visibility.Collapsed;
                btnReszletek.Content = "Részletek";
            }
        }

        private void btnSotet_Click(object sender, RoutedEventArgs e)
        {
            sotetMod = !sotetMod;   // átváltjuk az állapotot

            if (sotetMod)
            {
                Background = new SolidColorBrush(Color.FromRgb(18, 22, 33));
                brdKartya.Background = new SolidColorBrush(Color.FromRgb(30, 36, 52));
                brdKartya.BorderBrush = Brushes.Gold;
                Foreground = Brushes.White;      // a TextBlockok öröklik
                tbkNev.Foreground = Brushes.Gold;
                btnSotet.Content = "Világos mód";
            }
            else
            {
                Background = vilagosHatter;
                brdKartya.Background = Brushes.White;
                brdKartya.BorderBrush = kek;
                Foreground = Brushes.Black;
                tbkNev.Foreground = kek;
                btnSotet.Content = "Sötét mód";
            }
        }
    }
}
