namespace Kartyabolt
{
    internal class Bolt
    {
        private readonly List<Ajandekkartya> _kartyak = new List<Ajandekkartya>();

        public int Osszegyenleg
        {
            get
            {
                int osszeg = 0;
                foreach (Ajandekkartya k in _kartyak)
                {
                    osszeg += k.Egyenleg;
                }
                return osszeg;
            }
        }

        public void Elad(Ajandekkartya kartya)
        {
            _kartyak.Add(kartya);
        }

        public Ajandekkartya Keres(string kod)
        {
            foreach (Ajandekkartya k in _kartyak)
            {
                if (k.Kod == kod.Trim().ToUpper()) { return k; }
            }
            throw new ArgumentException("Nincs ilyen kódú kártya.");
        }

        public List<Ajandekkartya> Kartyak()
        {
            return new List<Ajandekkartya>(_kartyak);
        }
    }
}
