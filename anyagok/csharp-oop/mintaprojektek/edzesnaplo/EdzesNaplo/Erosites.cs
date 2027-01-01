namespace EdzesNaplo
{
    internal class Erosites : Edzes
    {
        public int Sorozat { get; }

        public Erosites(int perc, int sorozat) : base("erősítés", perc)
        {
            Sorozat = sorozat;
        }

        public override int Kaloria()
        {
            return base.Kaloria() + Sorozat * 5;     // a részletek maradnak az ősé
        }
    }
}
