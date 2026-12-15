using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Konyvtar
{
    public partial class MainWindow : Window
    {
        private const string Fajlnev = "konyvek.txt";

        // Az összes beolvasott könyv: ezt mutatja a ListBox és a DataGrid is.
        private List<Konyv> konyvek = new List<Konyv>();

        public MainWindow()
        {
            InitializeComponent();
        }

        // Az ablak már látszik: ha a beolvasás hibát jelez, a hibaüzenet az ablak fölött jelenik meg.
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            int hibasSorok = Beolvasas();

            lbxKonyvek.ItemsSource = konyvek;
            dgrKonyvek.ItemsSource = konyvek;

            int kolcsonzott = 0;
            foreach (Konyv k in konyvek)
            {
                if (k.Kolcsonozve)
                {
                    kolcsonzott++;
                }
            }
            tbkAllapot.Text = $"{konyvek.Count} könyv betöltve · ebből {kolcsonzott} kölcsönözve · hibás sor: {hibasSorok}";
        }

        // Beolvassa a fájlt a konyvek listába. Visszaadja, hány sort kellett kihagyni.
        private int Beolvasas()
        {
            string[] sorok;
            try
            {
                sorok = File.ReadAllLines(Fajlnev);
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show($"Nem található a(z) {Fajlnev} fájl.\nEllenőrizd, hogy a fájl tulajdonságainál a " +
                                "Copy to Output Directory értéke „Copy if newer”.", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return 0;
            }
            catch (IOException ex)
            {
                // pl. a fájlt egy másik program (Excel) nyitva tartja
                MessageBox.Show($"A(z) {Fajlnev} nem olvasható be:\n{ex.Message}", "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return 0;
            }

            int hibas = 0;
            // Az első sor a fejléc: 1-től indulunk.
            for (int i = 1; i < sorok.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(sorok[i]))
                {
                    continue;   // üres sor (pl. a fájl végén): nem hiba
                }
                try
                {
                    konyvek.Add(new Konyv(sorok[i]));
                }
                catch (FormatException)
                {
                    hibas++;    // nem szám ott, ahol számnak kell lennie
                }
                catch (IndexOutOfRangeException)
                {
                    hibas++;    // kevesebb adat van a sorban, mint kellene
                }
            }
            return hibas;
        }

        // ----- 1. lap: lista és részletek -----

        private void lbxKonyvek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // A SelectedItem object típusú: Konyv-ként kell kezelni.
            if (lbxKonyvek.SelectedItem is Konyv k)
            {
                Reszletek(k);
            }
        }

        private void Reszletek(Konyv k)
        {
            tbkCim.Text = k.Cim;
            tbkSzerzo.Text = k.Szerzo;
            tbkMufaj.Text = $"Műfaj: {k.Mufaj}";
            tbkKiadas.Text = $"Első kiadás: {k.KiadasEve}";
            tbkOldal.Text = $"Terjedelem: {k.Oldalszam} oldal";
            tbkAr.Text = $"Ár: {k.Ar:N0} Ft";
            if (k.Kolcsonozve)
            {
                tbkAllapotKonyv.Text = "Kölcsönözve";
            }
            else
            {
                tbkAllapotKonyv.Text = "A polcon van";
            }
        }

        // ----- 2. lap: DataGrid -----

        // Minden automatikusan létrejövő oszlopnál lefut: itt adunk magyar fejlécet,
        // és itt hagyjuk ki az Id-t. (Adatkötés nélkül, csak az oszlop tulajdonságait állítjuk.)
        private void dgrKonyvek_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Id":
                    e.Cancel = true;   // ez az oszlop nem jön létre
                    break;
                case "Cim":
                    e.Column.Header = "Cím";
                    break;
                case "Szerzo":
                    e.Column.Header = "Szerző";
                    break;
                case "Mufaj":
                    e.Column.Header = "Műfaj";
                    break;
                case "KiadasEve":
                    e.Column.Header = "Kiadás éve";
                    break;
                case "Oldalszam":
                    e.Column.Header = "Oldal";
                    break;
                case "Ar":
                    e.Column.Header = "Ár (Ft)";
                    break;
                case "Kolcsonozve":
                    e.Column.Header = "Kölcsönözve";
                    break;
            }
        }

        private void dgrKonyvek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgrKonyvek.SelectedItem is Konyv k)
            {
                tbkAllapot.Text = $"Kiválasztva: {k.Cim} · {k.Szerzo} · {k.KiadasEve}";
            }
        }
    }
}
