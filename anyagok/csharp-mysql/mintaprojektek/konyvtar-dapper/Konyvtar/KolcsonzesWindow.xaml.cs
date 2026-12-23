using System.Windows;

namespace Konyvtar
{
    // Több bent lévő könyv kikölcsönzése egyszerre. A találatokat mindig az adatbázis adja.
    public partial class KolcsonzesWindow : Window
    {
        public KolcsonzesWindow(List<Mufaj> mufajok)
        {
            InitializeComponent();
            List<Mufaj> lista = new List<Mufaj> { new Mufaj { Id = 0, Nev = "(mind)" } };
            lista.AddRange(mufajok);
            cboMufaj.ItemsSource = lista;
            cboMufaj.SelectedIndex = 0;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Kereses();
        }

        private void btnKereses_Click(object sender, RoutedEventArgs e)
        {
            Kereses();
        }

        private void Kereses()
        {
            int mufajId = ((Mufaj)cboMufaj.SelectedItem).Id;
            try
            {
                List<Konyv> talalat = Konyv.Kereses(txtKereses.Text, mufajId == 0 ? null : mufajId, true);
                lbxKonyvek.ItemsSource = talalat;
                tbkUzenet.Text = $"{talalat.Count} bent lévő könyv. Kattintással több is kijelölhető.";
            }
            catch (Exception ex)
            {
                tbkUzenet.Text = ex.Message;
            }
        }

        private void btnKolcsonzes_Click(object sender, RoutedEventArgs e)
        {
            List<Konyv> kijeloltek = lbxKonyvek.SelectedItems.Cast<Konyv>().ToList();
            if (kijeloltek.Count == 0)
            {
                tbkUzenet.Text = "Jelölj ki legalább egy könyvet.";
                return;
            }
            try
            {
                Konyv.Kolcsonzes(kijeloltek);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}\nEgyik könyv sem lett kölcsönözve.", "Kölcsönzés",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                Kereses();                          // friss lista: a foglalt könyv már nem szerepel benne
            }
        }
    }
}
