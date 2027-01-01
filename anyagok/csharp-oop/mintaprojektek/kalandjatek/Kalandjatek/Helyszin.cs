namespace Kalandjatek
{
    internal class Helyszin
    {
        private readonly Helyszin?[] _szomszedok = new Helyszin?[4];     // az index az irány
        private readonly string _leiras;

        public string Nev { get; }
        public bool Zart { get; private set; }
        public Ellenfel? Ellenfel { get; }
        public bool VanEllenfel => Ellenfel != null && Ellenfel.El;
        public Tarolo<Targy> Targyak { get; } = new Tarolo<Targy>(int.MaxValue);

        public Helyszin(string nev, string leiras, Ellenfel? ellenfel, bool zart)
        {
            Nev = nev;
            _leiras = leiras;
            Ellenfel = ellenfel;
            Zart = zart;
        }

        public Helyszin(string nev, string leiras) : this(nev, leiras, null, false)
        {
        }

        public void Osszekot(Irany i, Helyszin masik)    // oda és vissza is
        {
            _szomszedok[(int)i] = masik;
            masik._szomszedok[(int)Iranyok.Ellentete(i)] = this;
        }

        public Helyszin? Szomszed(Irany i)
        {
            return _szomszedok[(int)i];
        }

        public void Kinyit()
        {
            Zart = false;
        }

        public string Leir()
        {
            string s = $"== {Nev} ==\n{_leiras}";
            if (Ellenfel != null && Ellenfel.El)
            {
                s += $"\nVigyázz! {Ellenfel.Leir()}";
            }
            foreach (Targy t in Targyak.Sorban())
            {
                s += $"\nItt van: {t}";
            }
            s += "\nKijáratok:";
            foreach (Irany i in Enum.GetValues<Irany>())
            {
                Helyszin? sz = Szomszed(i);
                if (sz != null)
                {
                    s += $" {Iranyok.Nev(i)}{(sz.Zart ? " (zárva)" : "")}";
                }
            }
            return s;
        }
    }
}
