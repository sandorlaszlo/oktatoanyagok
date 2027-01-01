namespace PizzaRendeles
{
    internal class Rendeles
    {
        private const int IngyenesHatar = 6000;
        private const int SzallitasiDij = 800;
        private readonly List<Tetel> _tetelek = new List<Tetel>();

        public IReadOnlyList<Tetel> Tetelek => _tetelek;
        public IKedvezmeny Kedvezmeny { get; set; } = new NincsKedvezmeny();
        public int Levonas => Kedvezmeny.Levonas(this);
        public int Szallitas => Reszosszeg - Levonas < IngyenesHatar ? SzallitasiDij : 0;
        public int Fizetendo => Reszosszeg - Levonas + Szallitas;

        public int Reszosszeg
        {
            get
            {
                int osszeg = 0;
                foreach (Tetel t in _tetelek)
                {
                    osszeg += t.Ar;
                }
                return osszeg;
            }
        }

        public void Felvesz(Tetel t)
        {
            _tetelek.Add(t);
        }
    }
}
