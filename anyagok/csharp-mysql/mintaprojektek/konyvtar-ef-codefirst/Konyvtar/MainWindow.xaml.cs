using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;

namespace Konyvtar
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // A memóriában tartott lista az adatbázis (legutóbbi lekérdezésének) tükre:
        // minden sikeres adatbázis-művelet után ezt is frissítjük.
        List<Konyv> konyvek = new List<Konyv>();
        List<Mufaj> mufajok = new List<Mufaj>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Code First: létrehozza az adatbázist, ha még nincs, és lefuttatja a még
                // alkalmazatlan migrációkat (ugyanaz, mint a dotnet ef database update)
                using (var db = new KonyvtarContext())
                {
                    db.Database.Migrate();
                }

                mufajok = Mufaj.Betoltes();
                konyvek = Konyv.Betoltes();
            }
            catch (Exception ex)
            {
                AdatbazisHiba(ex);
                return;
            }

            // A szűrő ComboBox első eleme egy "álműfaj": Id = 0 jelenti, hogy nincs szűrés
            var szuroLista = new List<Mufaj>();
            szuroLista.Add(new Mufaj() { Id = 0, Nev = "(mind)" });
            szuroLista.AddRange(mufajok);
            cbMufajSzuro.ItemsSource = szuroLista;
            cbMufajSzuro.SelectedIndex = 0;

            Frissites();
        }

        private void AdatbazisHiba(Exception ex)
        {
            // Paraméterhibánál a lényeg a belső kivételben van
            // (pl. "Fatal error..." → "Parameter '@Id' must be defined")
            string uzenet = ex.Message;
            if (ex.InnerException != null)
            {
                uzenet += "\n" + ex.InnerException.Message;
            }
            MessageBox.Show($"Adatbázis hiba: {uzenet}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        // DataGrid + összesítők frissítése egy helyen
        private void Frissites()
        {
            // Sima List<T> változását a DataGrid nem veszi észre, ezért újra beállítjuk
            dgKonyvek.ItemsSource = null;
            dgKonyvek.ItemsSource = konyvek;

            // Az összesítőket az adatbázis számolja (ExecuteScalar<T>, GROUP BY)
            try
            {
                int darab = Konyv.Darabszam();
                int kolcsonzott = Konyv.KolcsonzottDarab();
                decimal ertek = Konyv.Osszertek();
                tbStatisztika.Text = $"Összesen: {darab} könyv   |   Kölcsönözve: {kolcsonzott} db   |   Állomány értéke: {ertek:# ##0} Ft";
                // A MufajDarab.ToString() adja a "Regény: 4 db" alakú szöveget
                tbMufajok.Text = "Műfajonként: " + string.Join(",  ", Mufaj.DarabMufajonkent());
            }
            catch (Exception ex)
            {
                AdatbazisHiba(ex);
            }
        }

        private void btnKereses_Click(object sender, RoutedEventArgs e)
        {
            if (cbMufajSzuro.SelectedItem == null)
                return;   // nem sikerült a betöltés
            var mufaj = (Mufaj)cbMufajSzuro.SelectedItem;
            int? mufajId = mufaj.Id == 0 ? null : mufaj.Id;
            try
            {
                konyvek = Konyv.Kereses(txtKereses.Text, mufajId);
                Frissites();
            }
            catch (Exception ex)
            {
                AdatbazisHiba(ex);
            }
        }

        private void btnOsszes_Click(object sender, RoutedEventArgs e)
        {
            txtKereses.Text = "";
            cbMufajSzuro.SelectedIndex = 0;
            try
            {
                konyvek = Konyv.Betoltes();
                Frissites();
            }
            catch (Exception ex)
            {
                AdatbazisHiba(ex);
            }
        }

        private void btnUj_Click(object sender, RoutedEventArgs e)
        {
            var uj = new Konyv();
            var ablak = new KonyvWindow(uj, mufajok) { Owner = this };
            if (ablak.ShowDialog() == true)
            {
                try
                {
                    // 1. adatbázis: az Id-t az adatbázis adja, a visszaolvasott rekordot kapjuk vissza
                    var beszurt = Konyv.Beszuras(uj);
                    // 2. lista
                    konyvek.Add(beszurt);
                    // 3. felület
                    Frissites();
                }
                catch (Exception ex)
                {
                    AdatbazisHiba(ex);
                }
            }
        }

        private void btnModositas_Click(object sender, RoutedEventArgs e)
        {
            var eredeti = (Konyv)((Button)sender).Tag;
            // Másolaton dolgozunk, hogy a "Mégsem" után az eredeti változatlan maradjon
            var masolat = eredeti.Masolat();
            var ablak = new KonyvWindow(masolat, mufajok) { Owner = this };
            if (ablak.ShowDialog() == true)
            {
                try
                {
                    var modositott = Konyv.Modositas(masolat);   // 1. adatbázis
                    int index = konyvek.IndexOf(eredeti);
                    konyvek[index] = modositott;                  // 2. lista
                    Frissites();                                  // 3. felület
                }
                catch (Exception ex)
                {
                    AdatbazisHiba(ex);
                }
            }
        }

        private void btnTorles_Click(object sender, RoutedEventArgs e)
        {
            var konyv = (Konyv)((Button)sender).Tag;
            var uzenet = $"Biztosan törli a(z) „{konyv.Cim}” című könyvet?";
            if (MessageBox.Show(uzenet, "Törlés", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    Konyv.Torles(konyv);
                    konyvek.Remove(konyv);
                    Frissites();
                }
                catch (Exception ex)
                {
                    AdatbazisHiba(ex);
                }
            }
        }

        private void btnVisszahozas_Click(object sender, RoutedEventArgs e)
        {
            var konyv = (Konyv)((Button)sender).Tag;
            try
            {
                Konyv.Visszahozas(konyv);
                konyv.Kolcsonozve = false;
                Frissites();
            }
            catch (Exception ex)
            {
                AdatbazisHiba(ex);
            }
        }

        private void btnKolcsonzes_Click(object sender, RoutedEventArgs e)
        {
            var kijeloltek = dgKonyvek.SelectedItems.Cast<Konyv>().ToList();
            if (kijeloltek.Count == 0)
            {
                MessageBox.Show("Jelöljön ki legalább egy könyvet (Ctrl + kattintással többet is)!", "Kölcsönzés",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                Konyv.Kolcsonzes(kijeloltek);
                // Csak sikeres Commit után módosítjuk a listát
                foreach (var konyv in kijeloltek)
                {
                    konyv.Kolcsonozve = true;
                }
                Frissites();
                MessageBox.Show($"{kijeloltek.Count} könyv kölcsönzése rögzítve.", "Kölcsönzés",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (InvalidOperationException ex)
            {
                // A tranzakciót visszavontuk: egyik könyv sem lett kölcsönözve
                MessageBox.Show(ex.Message + "\nA kölcsönzés nem történt meg, egyik könyvnél sem.", "Kölcsönzés",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                AdatbazisHiba(ex);
            }
        }
    }
}
