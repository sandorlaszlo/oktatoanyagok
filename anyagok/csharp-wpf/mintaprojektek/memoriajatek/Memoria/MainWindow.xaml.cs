using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Memoria
{
    public partial class MainWindow : Window
    {
        private readonly string[] jelek = { "★", "♥", "♦", "♣", "♠", "☀", "☂", "♪", "✿",
                                            "☘", "⚑", "✈", "☎", "⌛", "✂", "☕", "⚓", "♞" };
        private readonly Random rnd = new Random();
        private readonly Brush hatlap = Brushes.SteelBlue;

        private Button? elsoKartya = null;   // az elsőként felfordított kártya (ha van)
        private bool varakozas = false;      // két rossz kártya látszik, még nem fordultak vissza
        private int lepesek, parok, osszesPar;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            UjJatek();
        }

        private void cboMeret_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            UjJatek();
        }

        private void btnUj_Click(object sender, RoutedEventArgs e)
        {
            UjJatek();
        }

        private void UjJatek()
        {
            int sorok = 4, oszlopok = 4;
            if (cboMeret.SelectedIndex == 1) { oszlopok = 5; }
            if (cboMeret.SelectedIndex == 2) { sorok = 6; oszlopok = 6; }
            osszesPar = sorok * oszlopok / 2;

            // A párok elkészítése és összekeverése
            List<string> kartyak = new List<string>();
            for (int i = 0; i < osszesPar; i++)
            {
                kartyak.Add(jelek[i]);
                kartyak.Add(jelek[i]);
            }
            for (int i = kartyak.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);           // véletlen hely 0..i között
                string csere = kartyak[i];         // az i. és a j. elem cseréje
                kartyak[i] = kartyak[j];
                kartyak[j] = csere;
            }

            // A tábla felépítése
            grdTabla.Children.Clear();
            grdTabla.RowDefinitions.Clear();
            grdTabla.ColumnDefinitions.Clear();
            for (int r = 0; r < sorok; r++)
            {
                grdTabla.RowDefinitions.Add(new RowDefinition());
            }
            for (int c = 0; c < oszlopok; c++)
            {
                grdTabla.ColumnDefinitions.Add(new ColumnDefinition());
            }

            int k = 0;
            for (int r = 0; r < sorok; r++)
            {
                for (int c = 0; c < oszlopok; c++)
                {
                    Button kartya = new Button
                    {
                        Content = "",
                        Tag = kartyak[k],
                        FontSize = 30,
                        Margin = new Thickness(4),
                        Background = hatlap
                    };
                    kartya.Click += Kartya_Click;
                    Grid.SetRow(kartya, r);
                    Grid.SetColumn(kartya, c);
                    grdTabla.Children.Add(kartya);
                    k++;
                }
            }

            elsoKartya = null;
            varakozas = false;
            lepesek = 0;
            parok = 0;
            Allapot();
        }

        private async void Kartya_Click(object sender, RoutedEventArgs e)
        {
            Button kartya = (Button)sender;
            if (varakozas || kartya == elsoKartya || (string)kartya.Content != "")
            {
                return;   // várunk, ugyanarra kattintott, vagy már fel van fordítva
            }

            Felfordit(kartya);
            if (elsoKartya == null)
            {
                elsoKartya = kartya;
                return;
            }

            Button elso = elsoKartya;
            elsoKartya = null;
            lepesek++;

            if ((string)elso.Tag == (string)kartya.Tag)
            {
                elso.IsEnabled = false;     // a megtalált pár kiesik a játékból
                kartya.IsEnabled = false;
                parok++;
                Allapot();
                if (parok == osszesPar)
                {
                    MessageBox.Show($"Gratulálok! {lepesek} lépésből megvan mind a {osszesPar} pár.",
                                    "Vége", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                Allapot();
                varakozas = true;
                await Task.Delay(800);      // a játékos lássa a két kártyát
                Lefordit(elso);
                Lefordit(kartya);
                varakozas = false;
            }
        }

        private void Felfordit(Button kartya)
        {
            kartya.Content = kartya.Tag;
            kartya.Background = Brushes.White;
        }

        private void Lefordit(Button kartya)
        {
            kartya.Content = "";
            kartya.Background = hatlap;
        }

        private void Allapot()
        {
            tbkAllapot.Text = $"Lépések: {lepesek} · Párok: {parok}/{osszesPar}";
        }
    }
}
