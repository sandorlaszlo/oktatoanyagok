namespace OkosOtthon
{
    internal class OtthonKozpont
    {
        private readonly List<Eszkoz> _eszkozok = new List<Eszkoz>();

        public int Fogyasztas
        {
            get
            {
                int osszeg = 0;
                foreach (Eszkoz e in _eszkozok)
                {
                    osszeg += e.Jelenlegi;
                }
                return osszeg;
            }
        }

        public void Felvesz(Eszkoz uj)                                 // bármelyik leszármazottat elfogadja
        {
            foreach (Eszkoz e in _eszkozok)
            {
                if (e.Nev.ToLower() == uj.Nev.ToLower())
                {
                    throw new ArgumentException($"Már van ilyen nevű eszköz: {uj.Nev}");
                }
            }
            _eszkozok.Add(uj);
        }

        public Eszkoz Keres(string nev)
        {
            foreach (Eszkoz e in _eszkozok)
            {
                if (e.Nev.ToLower() == nev.Trim().ToLower()) { return e; }
            }
            throw new ArgumentException($"Nincs ilyen eszköz: {nev}");
        }

        public int MindentKi()                                         // visszaadja, hányat kellett kikapcsolni
        {
            int db = 0;
            foreach (Eszkoz e in _eszkozok)
            {
                if (e.Bekapcsolva)
                {
                    e.Kapcsol();
                    db++;
                }
            }
            return db;
        }

        public List<Eszkoz> Eszkozok()
        {
            return new List<Eszkoz>(_eszkozok);
        }
    }
}
