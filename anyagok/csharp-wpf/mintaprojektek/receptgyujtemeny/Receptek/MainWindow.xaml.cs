using System.Windows;

namespace Receptek
{
    public partial class MainWindow : Window
    {
        private double betumeret = 14;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnNagyobb_Click(object sender, RoutedEventArgs e)
        {
            if (betumeret < 24)
            {
                betumeret += 2;
                BetumeretAlkalmazasa();
            }
        }

        private void btnKisebb_Click(object sender, RoutedEventArgs e)
        {
            if (betumeret > 10)
            {
                betumeret -= 2;
                BetumeretAlkalmazasa();
            }
        }

        private void BetumeretAlkalmazasa()
        {
            // A ScrollViewer betűméretét a benne lévő TextBlockok öröklik,
            // kivéve a címeket, amelyeknek saját FontSize-uk van.
            svrRecept.FontSize = betumeret;
            tbkBetumeret.Text = $"Betűméret: {betumeret}";
            btnNagyobb.IsEnabled = betumeret < 24;
            btnKisebb.IsEnabled = betumeret > 10;
        }
    }
}
