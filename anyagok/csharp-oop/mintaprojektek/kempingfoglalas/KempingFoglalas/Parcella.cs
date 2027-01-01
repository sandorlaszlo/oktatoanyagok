namespace KempingFoglalas
{
    internal class Parcella
    {
        private Foglalas? _foglalas;                             // → 0..1 Foglalas

        public int Szam { get; }
        public Tipus Tipus { get; }
        public int ArEjszaka { get; }
        public bool Szabad => _foglalas == null;

        public Parcella(int szam, Tipus tipus, int arEjszaka)
        {
            Szam = szam;
            Tipus = tipus;
            ArEjszaka = arEjszaka;
        }

        public void Kiad(Vendeg vendeg, int ejszakak)
        {
            if (!Szabad)
            {
                throw new InvalidOperationException($"{Szam}. parcella: foglalt.");
            }
            _foglalas = new Foglalas(vendeg, ejszakak);
        }

        public int Felszabadit()                                 // visszaadja a fizetendő összeget
        {
            if (_foglalas == null)
            {
                throw new InvalidOperationException($"{Szam}. parcella: nem lakik itt senki.");
            }
            int fizetendo = _foglalas.Ejszakak * ArEjszaka;
            _foglalas = null;
            return fizetendo;
        }

        public override string ToString()
        {
            string lako = _foglalas == null ? "szabad" : $"{_foglalas.Vendeg.Nev}, {_foglalas.Ejszakak} éj";
            return $"{Szam,2}. {Tipus,-10}{ArEjszaka,7:N0} Ft/éj  {lako}";
        }
    }
}
