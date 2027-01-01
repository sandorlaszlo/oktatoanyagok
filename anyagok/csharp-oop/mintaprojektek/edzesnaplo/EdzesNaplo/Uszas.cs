namespace EdzesNaplo
{
    internal class Uszas : Edzes
    {
        private const int MedenceMeter = 25;

        public int Hossz { get; }

        public Uszas(int perc, int hossz) : base("úszás", perc)
        {
            Hossz = hossz;
        }

        public override int Kaloria()
        {
            return Hossz * 12;
        }

        public override string Reszletek()
        {
            return $"{base.Reszletek()}, {Hossz * MedenceMeter} m";
        }
    }
}
