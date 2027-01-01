namespace PizzaRendeles
{
    internal class Blokk                                 // nem számol és nem ír a konzolra, csak formáz
    {
        private readonly Rendeles _rendeles;

        public Blokk(Rendeles rendeles)
        {
            _rendeles = rendeles;
        }

        public string Szoveg()
        {
            string s = "";
            foreach (Tetel t in _rendeles.Tetelek)
            {
                s += Sor(t.ToString(), t.Ar);
            }
            if (_rendeles.Levonas > 0)
            {
                s += Sor("Kedvezmény", -_rendeles.Levonas);
            }
            if (_rendeles.Szallitas > 0)
            {
                s += Sor("Kiszállítás", _rendeles.Szallitas);
            }
            return s + Sor("Fizetendő", _rendeles.Fizetendo);
        }

        private static string Sor(string mi, int osszeg)
        {
            return $"{mi,-22}{osszeg,8:N0} Ft\n";
        }
    }
}
