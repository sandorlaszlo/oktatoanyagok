namespace Kalandjatek
{
    internal abstract class Targy : IComparable<Targy>
    {
        public string Nev { get; }
        public int Suly { get; }
        public virtual int Ertek => 0;                   // a legtöbb tárgy csak hasznos, nem értékes

        public Targy(string nev, int suly)
        {
            Nev = nev;
            Suly = suly;
        }

        public int CompareTo(Targy? masik)               // értékesebb elöl, azonosnál név szerint
        {
            if (masik == null)
            {
                return 1;
            }
            return Ertek != masik.Ertek ? masik.Ertek.CompareTo(Ertek) : Nev.CompareTo(masik.Nev);
        }

        public override string ToString()
        {
            return Ertek > 0 ? $"{Nev} ({Suly} kg, {Ertek} arany)" : $"{Nev} ({Suly} kg)";
        }
    }
}
