namespace IskolaKonyvtar
{
    internal class Konyvtar
    {
        private const int MaxKonyv = 2;
        private List<Konyv> _konyvek = new List<Konyv>();
        private List<Olvaso> _olvasok = new List<Olvaso>();

        public void UjKonyv(string cim, Mufaj mufaj)
        {
            _konyvek.Add(new Konyv($"K{_konyvek.Count + 1}", cim, mufaj));
        }

        public void Kolcsonoz(string kod, string nev)
        {
            Konyv konyv = Keres(kod);
            Olvaso olvaso = OlvasoKeres(nev);
            int db = 0;
            foreach (Konyv k in _konyvek)
            {
                if (k.Kolcsonzo == olvaso) { db++; }        // ugyanarra az objektumra mutat?
            }
            if (db >= MaxKonyv)
            {
                throw new InvalidOperationException($"Egyszerre legfeljebb {MaxKonyv} könyv lehet kint.");
            }
            konyv.Kiad(olvaso);
        }

        public void Visszavesz(string kod)
        {
            Keres(kod).Visszahoz();
        }

        public List<Konyv> Listaz()
        {
            return new List<Konyv>(_konyvek);               // másolat: az eredetit nem adjuk ki
        }

        public List<Konyv> Listaz(Mufaj mufaj)              // túlterhelés: ugyanaz a név, más paraméter
        {
            List<Konyv> uj = new List<Konyv>();
            foreach (Konyv k in _konyvek)
            {
                if (k.Mufaj == mufaj) { uj.Add(k); }
            }
            return uj;
        }

        private Konyv Keres(string kod)
        {
            foreach (Konyv k in _konyvek)
            {
                if (k.Kod == kod.Trim().ToUpper()) { return k; }
            }
            throw new ArgumentException("Nincs ilyen kódú könyv.");
        }

        private Olvaso OlvasoKeres(string nev)              // ha még nem járt itt, felvesszük
        {
            nev = nev.Trim();
            if (nev == "")
            {
                throw new ArgumentException("Hiányzik az olvasó neve.");
            }
            foreach (Olvaso o in _olvasok)
            {
                if (o.Nev == nev) { return o; }
            }
            Olvaso uj = new Olvaso(nev);
            _olvasok.Add(uj);
            return uj;
        }
    }
}
