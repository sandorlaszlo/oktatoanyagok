using System.Windows;
using System.Windows.Controls;
using MySql.Data.MySqlClient;

namespace Konyvtar
{
    public partial class MainWindow : Window
    {
        private List<Konyv> konyvek = new List<Konyv>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Frissites(null);
        }

        // Minden változás után újra lekérdezzük az adatokat: a képernyő mindig az adatbázist mutatja
        private void Frissites(int? kijelolendoId)
        {
            try
            {
                konyvek = Konyv.Betoltes();
                dgrKonyvek.ItemsSource = konyvek;
                dgrKonyvek.SelectedItem = konyvek.FirstOrDefault(k => k.Id == kijelolendoId);
                tbkOsszesites.Text = $"Állomány: {Konyv.Darabszam()} könyv · kint van: {Konyv.KolcsonzottDarab()} · " +
                                     $"összérték: {Konyv.Osszertek():N0} Ft";
            }
            catch (Exception ex)
            {
                AdatbazisHiba(ex);
            }
        }

        private void btnUj_Click(object sender, RoutedEventArgs e)
        {
            Konyv uj = new Konyv();
            KonyvWindow ablak = new KonyvWindow(uj, konyvek) { Owner = this };
            if (ablak.ShowDialog() == true)
            {
                try
                {
                    Konyv beszurt = Konyv.Beszuras(uj);     // már az adatbázis által adott Id-vel
                    Frissites(beszurt.Id);
                }
                catch (Exception ex)
                {
                    AdatbazisHiba(ex);
                }
            }
        }

        private void btnModositas_Click(object sender, RoutedEventArgs e)
        {
            Konyv masolat = ((Konyv)((Button)sender).Tag).Masolat();
            KonyvWindow ablak = new KonyvWindow(masolat, konyvek) { Owner = this };
            if (ablak.ShowDialog() == true)
            {
                try
                {
                    Konyv modositott = Konyv.Modositas(masolat);
                    Frissites(modositott.Id);
                }
                catch (Exception ex)
                {
                    AdatbazisHiba(ex);
                }
            }
        }

        private void btnTorles_Click(object sender, RoutedEventArgs e)
        {
            Konyv konyv = (Konyv)((Button)sender).Tag;
            if (MessageBox.Show($"Biztosan törlöd: {konyv.Szerzo}: {konyv.Cim}?", "Törlés",
                                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }
            try
            {
                Konyv.Torles(konyv);
                Frissites(null);
            }
            catch (Exception ex)
            {
                AdatbazisHiba(ex);
            }
        }

        private void btnKolcsonzes_Click(object sender, RoutedEventArgs e)
        {
            KolcsonzesAtiras((Konyv)((Button)sender).Tag, true);
        }

        private void btnVisszahozas_Click(object sender, RoutedEventArgs e)
        {
            KolcsonzesAtiras((Konyv)((Button)sender).Tag, false);
        }

        private void KolcsonzesAtiras(Konyv konyv, bool kint)
        {
            try
            {
                Konyv.KolcsonzesAtiras(konyv, kint);
                Frissites(konyv.Id);
            }
            catch (Exception ex)
            {
                AdatbazisHiba(ex);
            }
        }

        // ---------- Adatbázis-hiba: minden kezelő ide fut ----------

        private void AdatbazisHiba(Exception ex)
        {
            string uzenet = ex.Message;
            if (ex is MySqlException { Number: 1062 })
            {
                uzenet = "Ilyen leltári számú könyv már van az adatbázisban.";
            }
            else if (ex.InnerException != null)
            {
                uzenet += "\n" + ex.InnerException.Message;     // paraméterhibánál itt van a lényeg
            }
            MessageBox.Show(uzenet, "Adatbázis-hiba", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
