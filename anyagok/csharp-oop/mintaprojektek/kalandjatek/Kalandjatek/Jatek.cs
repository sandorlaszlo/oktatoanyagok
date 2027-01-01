namespace Kalandjatek
{
    internal class Jatek
    {
        private readonly Palya _palya;
        private readonly List<IParancs> _parancsok = new List<IParancs>
        {
            new Nezd(), new Menj(), new Vedd(), new Hasznald(),
            new Tamadj(), new TaskaMutat(), new Segitseg(), new Kilepes()
        };

        public Hos Hos { get; }
        public IKocka Kocka { get; }
        public Helyszin Itt { get; private set; }
        public Helyszin? Elozo { get; private set; }
        public Allapot Allapot { get; private set; } = Allapot.Fut;
        public IReadOnlyList<IParancs> Parancsok => _parancsok;

        public Jatek(Hos hos, Palya palya, IKocka kocka)
        {
            Hos = hos;
            _palya = palya;
            Kocka = kocka;
            Itt = palya.Kezdet;
        }

        public void Bovit(IParancs parancs)              // új parancs kívülről, a játék módosítása nélkül
        {
            _parancsok.Add(parancs);
        }

        public void Atlep(Helyszin uj)
        {
            Elozo = Itt;
            Itt = uj;
        }

        public void Kilep()
        {
            Allapot = Allapot.Kilepett;
        }

        public string Vegrehajt(string sor)
        {
            string[] r = sor.Trim().Split(' ', 2);       // legfeljebb két részre: parancs és a többi
            foreach (IParancs p in _parancsok)
            {
                if (Szoveg.Egyezik(p.Nev, r[0]))
                {
                    string valasz = p.Vegrehajt(this, r.Length > 1 ? r[1] : "");
                    return valasz + Ertekel();
                }
            }
            return "Ezt nem értem. Írd be: segítség";
        }

        private string Ertekel()
        {
            if (!Hos.El)
            {
                Allapot = Allapot.Veszitett;
                return "\n*** Elestél. A barlang őrzi tovább a titkát. ***";
            }
            if (Itt == _palya.Kezdet && Hos.Taska.Keres(_palya.Cel.Nev) != null)
            {
                Allapot = Allapot.Nyert;
                return $"\n*** Megmentetted a Holdkövet! Zsákmányod értéke: {Hos.Taska.Ertek} arany ***";
            }
            return "";
        }
    }
}
