namespace EdzesNaplo
{
    internal class Edzes
    {
        public string Nev { get; }
        public int Perc { get; }

        public Edzes(string nev, int perc)
        {
            if (perc <= 0)
            {
                throw new ArgumentException("Az edzés hossza pozitív szám.");
            }
            Nev = nev;
            Perc = perc;
        }

        public virtual int Kaloria()
        {
            return Perc * 4;
        }

        public virtual string Reszletek()
        {
            return $"{Perc} perc";
        }

        public override string ToString()            // ezt senkinek nem kell felülírnia
        {
            return $"{Nev,-12}{Kaloria(),5} kcal  {Reszletek()}";
        }
    }
}
