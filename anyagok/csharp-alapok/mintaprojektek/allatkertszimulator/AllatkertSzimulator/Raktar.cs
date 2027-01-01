namespace AllatkertSzimulator
{
    internal class Raktar
    {
        private Dictionary<Taplalek, int> _keszlet = new Dictionary<Taplalek, int>();

        public Raktar()
        {
            foreach (Taplalek t in Enum.GetValues<Taplalek>())
            {
                _keszlet.Add(t, 0);                               // minden kulcs létezik, később nem kell ellenőrizni
            }
        }

        public static int Egysegar(Taplalek t)
        {
            switch (t)
            {
                case Taplalek.Csirke: return 5;
                case Taplalek.Hal: return 4;
                default: return 2;
            }
        }

        public int Keszlet(Taplalek t)
        {
            return _keszlet[t];
        }

        public void Betesz(Taplalek t, int adag)
        {
            if (adag <= 0)
            {
                throw new ArgumentException("A mennyiség legyen pozitív.");
            }
            _keszlet[t] += adag;
        }

        public void Kivesz(Taplalek t, int adag)
        {
            if (adag > _keszlet[t])
            {
                throw new InvalidOperationException($"Kevés a takarmány ({t}): {adag} adag kell, {_keszlet[t]} van.");
            }
            _keszlet[t] -= adag;
        }
    }
}
