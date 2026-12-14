using System.Windows;
using System.Windows.Controls;

namespace Konyvtar
{
    /// <summary>
    /// Interaction logic for KonyvWindow.xaml
    /// </summary>
    public partial class KonyvWindow : Window
    {
        Konyv konyv;

        public KonyvWindow(Konyv konyv, List<Mufaj> mufajok)
        {
            InitializeComponent();
            this.konyv = konyv;

            // A ComboBox első eleme: "nincs besorolva" (Id = 0). Mentéskor ebből NULL lesz.
            var lista = new List<Mufaj>();
            lista.Add(new Mufaj() { Id = 0, Nev = "(nincs besorolva)" });
            lista.AddRange(mufajok);
            cbMufaj.ItemsSource = lista;
            if (konyv.MufajId == null)
            {
                konyv.MufajId = 0;
            }

            DataContext = konyv;
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            if (Ellenorzes())
            {
                DialogResult = true;
                Close();
            }
        }

        private void btnMegse_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool Ellenorzes()
        {
            tbHiba.Text = "";

            if (string.IsNullOrWhiteSpace(konyv.Cim))
                tbHiba.Text += "Hiányzó cím! ";

            if (string.IsNullOrWhiteSpace(konyv.Szerzo))
                tbHiba.Text += "Hiányzó szerző! ";

            if (Validation.GetHasError(txtKiadasEve) || konyv.KiadasEve < 1450 || konyv.KiadasEve > DateTime.Today.Year)
                tbHiba.Text += $"A kiadás éve 1450 és {DateTime.Today.Year} között lehet! ";

            if (Validation.GetHasError(txtAr) || konyv.Ar < 0)
                tbHiba.Text += "Hibás ár! ";

            if (tbHiba.Text != "")
                return false;

            konyv.Cim = konyv.Cim.Trim();
            konyv.Szerzo = konyv.Szerzo.Trim();

            // Az adatbázisban NULL lesz: üres megjegyzés, illetve "nincs besorolva" műfaj
            if (string.IsNullOrWhiteSpace(konyv.Megjegyzes))
                konyv.Megjegyzes = null;
            else
                konyv.Megjegyzes = konyv.Megjegyzes.Trim();

            if (konyv.MufajId == 0)
                konyv.MufajId = null;

            if (string.IsNullOrWhiteSpace(konyv.Isbn))
                konyv.Isbn = null;
            else
                konyv.Isbn = konyv.Isbn.Trim();

            return true;
        }
    }
}
