namespace AllatkertSzimulator
{
    internal class Allat
    {
        private const int EtetesErteke = 45;
        private const int NapiEhezes = 30;

        public string Nev { get; }
        public Faj Faj { get; }
        public int Jollakottsag { get; private set; }             // 0–100
        public bool Beteg { get; private set; }

        public bool Ehes => Jollakottsag <= 60;
        public bool Latogathato => !Beteg && Jollakottsag >= 30;

        public Allat(string nev, Faj faj, int jollakottsag = 70)
        {
            Nev = nev;
            Faj = faj;
            Jollakottsag = jollakottsag;
        }

        public void Eszik()
        {
            Jollakottsag = Math.Min(100, Jollakottsag + EtetesErteke);
        }

        public void Megehezik()
        {
            Jollakottsag = Math.Max(0, Jollakottsag - NapiEhezes);
        }

        public void Megbetegszik()
        {
            Beteg = true;
        }

        public void Meggyogyul()
        {
            Beteg = false;
        }
    }
}
