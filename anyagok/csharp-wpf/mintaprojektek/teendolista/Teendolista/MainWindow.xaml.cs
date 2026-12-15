using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Teendolista
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            lbxTeendok.Items.Add("Bevásárlás");
            lbxTeendok.Items.Add("Matek házi");
            lbxTeendok.Items.Add("Edzés 17:00");
            lbxKesz.Items.Add("Fogorvos");
            FrissitFelulet();
        }

        // ---- Új teendő ----
        private void btnHozzaad_Click(object sender, RoutedEventArgs e)
        {
            string szoveg = tbxUj.Text.Trim();
            if (lbxTeendok.Items.Contains(szoveg) || lbxKesz.Items.Contains(szoveg))
            {
                MessageBox.Show("Ez a teendő már szerepel valamelyik listában.", "Ismétlődés",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                tbxUj.SelectAll();
                tbxUj.Focus();
                return;
            }
            lbxTeendok.Items.Add(szoveg);
            lbxTeendok.SelectedItem = szoveg;
            lbxTeendok.ScrollIntoView(szoveg);
            tbxUj.Clear();
            tbxUj.Focus();
            FrissitFelulet();
        }

        private void tbxUj_TextChanged(object sender, TextChangedEventArgs e)
        {
            FrissitFelulet();
        }

        // ---- Áthelyezés a két lista között ----
        private void Athelyez(ListBox honnan, ListBox hova)
        {
            // A törléskor a kijelölés is változik, ezért mindig az elsőt vesszük ki.
            while (honnan.SelectedItems.Count > 0)
            {
                object elem = honnan.SelectedItems[0];
                honnan.Items.Remove(elem);
                hova.Items.Add(elem);
            }
            FrissitFelulet();
        }

        private void btnKesz_Click(object sender, RoutedEventArgs e)
        {
            Athelyez(lbxTeendok, lbxKesz);
        }

        private void btnVissza_Click(object sender, RoutedEventArgs e)
        {
            Athelyez(lbxKesz, lbxTeendok);
        }

        private void lbxTeendok_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lbxTeendok.SelectedItem != null)
            {
                Athelyez(lbxTeendok, lbxKesz);
            }
        }

        // ---- Mozgatás ----
        private void btnFel_Click(object sender, RoutedEventArgs e)
        {
            Mozgat(-1);
        }

        private void btnLe_Click(object sender, RoutedEventArgs e)
        {
            Mozgat(+1);
        }

        private void Mozgat(int irany)
        {
            int i = lbxTeendok.SelectedIndex;
            int uj = i + irany;
            if (i < 0 || uj < 0 || uj >= lbxTeendok.Items.Count)
            {
                return;
            }
            object elem = lbxTeendok.Items[i];
            lbxTeendok.Items.RemoveAt(i);
            lbxTeendok.Items.Insert(uj, elem);
            lbxTeendok.SelectedIndex = uj;
        }

        // ---- Törlés ----
        private void btnTorles_Click(object sender, RoutedEventArgs e)
        {
            Torles();
        }

        private void Lista_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete)
            {
                Torles();
            }
        }

        private void Torles()
        {
            int db = lbxTeendok.SelectedItems.Count + lbxKesz.SelectedItems.Count;
            if (db == 0)
            {
                return;
            }
            MessageBoxResult valasz = MessageBox.Show($"Biztosan törlöd a kijelölt {db} elemet?", "Törlés",
                                                      MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (valasz != MessageBoxResult.Yes)
            {
                return;
            }
            while (lbxTeendok.SelectedItems.Count > 0)
            {
                lbxTeendok.Items.Remove(lbxTeendok.SelectedItems[0]);
            }
            while (lbxKesz.SelectedItems.Count > 0)
            {
                lbxKesz.Items.Remove(lbxKesz.SelectedItems[0]);
            }
            FrissitFelulet();
        }

        // ---- Rendezés ----
        private void btnRendezes_Click(object sender, RoutedEventArgs e)
        {
            List<string> elemek = new List<string>();
            foreach (object elem in lbxTeendok.Items)
            {
                elemek.Add((string)elem);
            }
            elemek.Sort();
            lbxTeendok.Items.Clear();
            foreach (string elem in elemek)
            {
                lbxTeendok.Items.Add(elem);
            }
            FrissitFelulet();
        }

        // ---- A felület állapota ----
        private void Lista_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FrissitFelulet();
        }

        private void FrissitFelulet()
        {
            int teendoKijelolt = lbxTeendok.SelectedItems.Count;
            int keszKijelolt = lbxKesz.SelectedItems.Count;

            btnHozzaad.IsEnabled = tbxUj.Text.Trim() != "";
            btnKesz.IsEnabled = teendoKijelolt > 0;
            btnVissza.IsEnabled = keszKijelolt > 0;
            btnFel.IsEnabled = teendoKijelolt == 1 && lbxTeendok.SelectedIndex > 0;
            btnLe.IsEnabled = teendoKijelolt == 1 && lbxTeendok.SelectedIndex < lbxTeendok.Items.Count - 1;
            btnTorles.IsEnabled = teendoKijelolt + keszKijelolt > 0;
            btnRendezes.IsEnabled = lbxTeendok.Items.Count > 1;

            tbkAllapot.Text = $"{lbxTeendok.Items.Count} teendő, {lbxKesz.Items.Count} kész" +
                              $" · kijelölve: {teendoKijelolt + keszKijelolt}";
        }
    }
}
