namespace IskolaKonyvtar
{
    internal class Konyv
    {
        public string Kod { get; }
        public string Cim { get; }
        public Mufaj Mufaj { get; }
        public Olvaso? Kolcsonzo { get; private set; }      // null: bent van

        public Konyv(string kod, string cim, Mufaj mufaj)
        {
            Kod = kod;
            Cim = cim;
            Mufaj = mufaj;
        }

        public void Kiad(Olvaso olvaso)
        {
            if (Kolcsonzo != null)
            {
                throw new InvalidOperationException($"{Kolcsonzo.Nev} már kivette.");
            }
            Kolcsonzo = olvaso;
        }

        public void Visszahoz()
        {
            if (Kolcsonzo == null)
            {
                throw new InvalidOperationException("Ez a könyv nincs is kint.");
            }
            Kolcsonzo = null;
        }

        public override string ToString()
        {
            return $"{Kod}  {Cim,-22}{Mufaj,-17}{Kolcsonzo?.Nev ?? "bent van"}";
        }
    }
}
