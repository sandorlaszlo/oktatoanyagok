using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace Konyvtar
{
    public partial class MainWindow : Window
    {
        // A legutóbb lekérdezett teljes állomány. Minden sikeres adatbázis-művelet után ez is változik.
        private List<Konyv> konyvek = new List<Konyv>();
        private List<Mufaj> mufajok = new List<Mufaj>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Létrehozza az adatbázist, ha még nincs, és lefuttatja a hiányzó migrációkat
                using (KonyvtarContext db = new KonyvtarContext())
                {
                    db.Database.Migrate();
                }
            }
            catch (Exception ex)
            {
                AdatbazisHiba(ex);
                return;
            }
            Ujratoltes();
        }

        private void btnFrissites_Click(object sender, RoutedEventArgs e)
        {
            Ujratoltes();
        }

        // ---------- Minden adat újra az adatbázisból (mások módosításai is látszanak) ----------

        private void Ujratoltes()
        {
            try
            {
                mufajok = Mufaj.Betoltes();
                konyvek = Konyv.Betoltes();
            }
            catch (Exception ex)
            {
                AdatbazisHiba(ex);
                return;                     // marad a legutóbbi állapot
            }
            MufajSzuroFrissitese();
            ValtozasUtan(null);
        }

        // A szűrő első eleme nem az adatbázisból jön: Id = 0 jelenti, hogy nincs szűrés
        private void MufajSzuroFrissitese()
        {
            int valasztott = (cboMufaj.SelectedItem as Mufaj)?.Id ?? 0;
            List<Mufaj> lista = new List<Mufaj> { new Mufaj { Id = 0, Nev = "(mind)" } };
            lista.AddRange(mufajok);
            cboMufaj.ItemsSource = lista;
            cboMufaj.SelectedItem = lista.Find(m => m.Id == valasztott) ?? lista[0];
        }

        // ---------- Megjelenítés: szűrés és rendezés a memóriában, mint a 4. részben ----------

        private void Frissites(Konyv? kijelolendo)
        {
            IEnumerable<Konyv> talalat = konyvek;

            string keresett = txtKereses.Text.Trim();
            if (keresett != "")
            {
                talalat = talalat.Where(k => k.Cim.Contains(keresett, StringComparison.CurrentCultureIgnoreCase)
                                          || k.Szerzo.Contains(keresett, StringComparison.CurrentCultureIgnoreCase));
            }
            if (cboMufaj.SelectedItem is Mufaj mufaj && mufaj.Id != 0)
            {
                talalat = talalat.Where(k => k.MufajId == mufaj.Id);
            }
            if (chkKint.IsChecked == true)
            {
                talalat = talalat.Where(k => k.Kolcsonozve);
            }

            List<Konyv> lathato = talalat.OrderBy(k => k.Cim).ToList();
            dgrKonyvek.ItemsSource = lathato;
            dgrKonyvek.SelectedItem = kijelolendo;
            if (kijelolendo != null && lathato.Contains(kijelolendo))
            {
                dgrKonyvek.ScrollIntoView(kijelolendo);
            }
            tbkLathato.Text = lathato.Count == 0 ? "Nincs a szűrésnek megfelelő könyv."
                                                 : $"Látható: {lathato.Count} könyv";
        }

        private void Szuro_Valtozott(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded)
            {
                return;
            }
            Frissites(dgrKonyvek.SelectedItem as Konyv);
        }

        // Adatváltozás után a táblázat mellett az összesítők is; ezeket az adatbázis számolja
        private void ValtozasUtan(Konyv? kijelolendo)
        {
            Frissites(kijelolendo);
            try
            {
                tbkOsszesites.Text = $"Állomány: {Konyv.Darabszam()} könyv · kint van: {Konyv.KolcsonzottDarab()} · " +
                                     $"összérték: {Konyv.Osszertek():N0} Ft";
                tbkMufajok.Text = string.Join(" · ", Mufaj.DarabMufajonkent());
            }
            catch (Exception ex)
            {
                AdatbazisHiba(ex);
            }
        }

        // ---------- Módosító műveletek: 1. adatbázis, 2. lista, 3. képernyő ----------

        private void btnUj_Click(object sender, RoutedEventArgs e)
        {
            Konyv uj = new Konyv();
            KonyvWindow ablak = new KonyvWindow(uj, konyvek, mufajok) { Owner = this };
            if (ablak.ShowDialog() == true)
            {
                try
                {
                    Konyv beszurt = Konyv.Beszuras(uj);
                    konyvek.Add(beszurt);
                    ValtozasUtan(beszurt);
                }
                catch (Exception ex)
                {
                    AdatbazisHiba(ex);
                }
            }
        }

        private void btnModositas_Click(object sender, RoutedEventArgs e)
        {
            Konyv eredeti = (Konyv)((Button)sender).Tag;
            Konyv masolat = eredeti.Masolat();
            KonyvWindow ablak = new KonyvWindow(masolat, konyvek, mufajok) { Owner = this };
            if (ablak.ShowDialog() == true)
            {
                try
                {
                    Konyv modositott = Konyv.Modositas(masolat);
                    konyvek[konyvek.IndexOf(eredeti)] = modositott;
                    ValtozasUtan(modositott);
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
            if (konyv.Kolcsonozve)
            {
                MessageBox.Show($"A(z) „{konyv.Cim}” kölcsönözve van, ezért nem törölhető.", "Törlés",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (MessageBox.Show($"Biztosan törlöd: {konyv.Szerzo}: {konyv.Cim}?", "Törlés",
                                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    Konyv.Torles(konyv);
                    konyvek.Remove(konyv);
                    ValtozasUtan(null);
                }
                catch (Exception ex)
                {
                    AdatbazisHiba(ex);
                }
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
                konyv.Kolcsonozve = kint;           // csak akkor, ha az adatbázisban már megtörtént
                ValtozasUtan(konyv);
            }
            catch (Exception ex)
            {
                AdatbazisHiba(ex);
            }
        }

        // Több könyv egyszerre: külön ablakban, tranzakcióval
        private void btnTobbKolcsonzes_Click(object sender, RoutedEventArgs e)
        {
            KolcsonzesWindow ablak = new KolcsonzesWindow(mufajok) { Owner = this };
            if (ablak.ShowDialog() == true)
            {
                Ujratoltes();
            }
        }

        // ---------- Adatbázis-hiba: minden kezelő ide fut ----------

        private void AdatbazisHiba(Exception ex)
        {
            string uzenet = ex.Message;
            if (ex.InnerException is MySqlException { Number: 1062 })
            {
                uzenet = "Ilyen leltári számú könyv már van az adatbázisban.";
            }
            else if (ex.InnerException != null)
            {
                uzenet += "\n" + ex.InnerException.Message;     // a SaveChanges hibájánál itt van a lényeg
            }
            MessageBox.Show(uzenet, "Adatbázis-hiba", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
