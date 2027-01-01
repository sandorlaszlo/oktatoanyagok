namespace KempingFoglalas
{
    internal class Foglalas
    {
        public Vendeg Vendeg { get; }                            // → 1 Vendeg
        public int Ejszakak { get; }

        public Foglalas(Vendeg vendeg, int ejszakak)
        {
            if (ejszakak < 1)
            {
                throw new ArgumentException("Legalább egy éjszakát kell foglalni.");
            }
            Vendeg = vendeg;
            Ejszakak = ejszakak;
        }
    }
}
