namespace EdzesNaplo
{
    internal class Futas : Edzes
    {
        public double Km { get; }
        public double Tempo => Perc / Km;            // perc/km

        public Futas(int perc, double km) : this("futás", perc, km)
        {
        }

        protected Futas(string nev, int perc, double km) : base(nev, perc)
        {
            if (km <= 0)
            {
                throw new ArgumentException("A táv pozitív szám.");
            }
            Km = km;
        }

        public override int Kaloria()
        {
            return (int)Math.Round(Km * 70);
        }

        public override string Reszletek()
        {
            return $"{base.Reszletek()}, {Km:F1} km, {Tempo:F1} perc/km";
        }
    }
}
