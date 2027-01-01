namespace EdzesNaplo
{
    internal class HegyiFutas : Futas
    {
        public int Szint { get; }

        public HegyiFutas(int perc, double km, int szint) : base("hegyi futás", perc, km)
        {
            Szint = szint;
        }

        public override int Kaloria()
        {
            return base.Kaloria() + Szint / 2;
        }

        public override string Reszletek()
        {
            return $"{base.Reszletek()}, {Szint} m emelkedő";
        }
    }
}
