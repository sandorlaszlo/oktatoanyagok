namespace PenztarGep
{
    internal class Penztar
    {
        private int _osszeg;
        private int _fizetve;

        public int Fizetendo => _osszeg - _fizetve;

        public void Beolvas(string nev, int ar)
        {
            if (ar <= 0)
            {
                throw new ArgumentException($"{nev}: hibás ár.");
            }
            _osszeg += ar;
        }

        public int Fizet(IFizetoeszkoz eszkoz)       // egyetlen metódus, akárhány fizetési módhoz
        {
            if (Fizetendo == 0)
            {
                throw new InvalidOperationException("Nincs mit fizetni.");
            }
            int levont = eszkoz.Levon(Fizetendo);
            _fizetve += levont;
            return levont;
        }
    }
}
