namespace KempingFoglalas
{
    internal class Kemping
    {
        private readonly List<Parcella> _parcellak = new List<Parcella>();      // → * Parcella

        public string Nev { get; }

        public Kemping(string nev)
        {
            Nev = nev;
        }

        public void UjParcella(Tipus tipus, int arEjszaka)
        {
            _parcellak.Add(new Parcella(_parcellak.Count + 1, tipus, arEjszaka));   // kompozíció: ő készíti
        }

        public Parcella Erkezik(Vendeg vendeg, Tipus tipus, int ejszakak)
        {
            foreach (Parcella p in _parcellak)
            {
                if (p.Szabad && p.Tipus == tipus)
                {
                    p.Kiad(vendeg, ejszakak);
                    return p;
                }
            }
            throw new InvalidOperationException($"Nincs szabad hely ebből: {tipus}.");
        }

        public int Tavozik(int szam)
        {
            if (szam < 1 || szam > _parcellak.Count)
            {
                throw new ArgumentException("Nincs ilyen számú parcella.");
            }
            return _parcellak[szam - 1].Felszabadit();
        }

        public List<Parcella> Parcellak()
        {
            return new List<Parcella>(_parcellak);
        }
    }
}
