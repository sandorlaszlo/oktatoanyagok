namespace PenztarGep
{
    internal class Keszpenz : IFizetoeszkoz
    {
        private int _penztarca;

        public string Nev => $"készpénz ({_penztarca:N0} Ft)";

        public Keszpenz(int penztarca)
        {
            _penztarca = penztarca;
        }

        public int Levon(int osszeg)
        {
            int kerek = (osszeg + 2) / 5 * 5;        // csak készpénznél kerekítünk
            if (kerek > _penztarca)
            {
                return 0;
            }
            _penztarca -= kerek;
            return osszeg;                           // a kerekítéssel együtt az egész rendezve van
        }
    }
}
