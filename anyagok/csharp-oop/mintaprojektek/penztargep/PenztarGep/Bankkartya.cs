namespace PenztarGep
{
    internal class Bankkartya : IFizetoeszkoz
    {
        private readonly int _limit;

        public string Nev => "bankkártya";

        public Bankkartya(int limit)
        {
            _limit = limit;
        }

        public int Levon(int osszeg)                 // mindent vagy semmit
        {
            return osszeg <= _limit ? osszeg : 0;
        }
    }
}
