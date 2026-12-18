using System.Windows;

namespace Konyvtar
{
    // Kérdőablak tetszőleges gombfeliratokkal. Használat:
    // if (KerdesWindow.Kerdez(this, "Törlés", "Biztosan törlöd?", "Törlés", "Megtartás")) { ... }
    public partial class KerdesWindow : Window
    {
        public KerdesWindow(string cim, string szoveg, string igenFelirat, string nemFelirat)
        {
            InitializeComponent();
            Title = cim;
            tbkSzoveg.Text = szoveg;
            btnIgen.Content = igenFelirat;
            btnNem.Content = nemFelirat;
        }

        private void btnIgen_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        // true: az első gombot választották; false: a másodikat, az Esc-et vagy az X-et.
        public static bool Kerdez(Window tulajdonos, string cim, string szoveg, string igenFelirat, string nemFelirat)
        {
            KerdesWindow ablak = new KerdesWindow(cim, szoveg, igenFelirat, nemFelirat);
            ablak.Owner = tulajdonos;
            return ablak.ShowDialog() == true;
        }
    }
}
