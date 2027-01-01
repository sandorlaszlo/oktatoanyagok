namespace Kalandjatek
{
    internal class Tarolo<T> where T : Targy
    {
        private readonly int _teherbiras;
        private readonly List<T> _elemek = new List<T>();

        public IReadOnlyList<T> Elemek => _elemek;

        public int Suly
        {
            get
            {
                int osszeg = 0;
                foreach (T e in _elemek)
                {
                    osszeg += e.Suly;
                }
                return osszeg;
            }
        }

        public int Ertek
        {
            get
            {
                int osszeg = 0;
                foreach (T e in _elemek)
                {
                    osszeg += e.Ertek;
                }
                return osszeg;
            }
        }

        public Tarolo(int teherbiras)
        {
            _teherbiras = teherbiras;
        }

        public bool Betesz(T elem)
        {
            if (Suly + elem.Suly > _teherbiras)
            {
                return false;
            }
            _elemek.Add(elem);
            return true;
        }

        public void Kivesz(T elem)
        {
            _elemek.Remove(elem);
        }

        public T? Keres(string nev)
        {
            foreach (T e in _elemek)
            {
                if (Szoveg.Egyezik(e.Nev, nev))
                {
                    return e;
                }
            }
            return null;
        }

        public bool Van<U>() where U : T                 // van-e ilyen fajta: Van<Kulcs>()
        {
            foreach (T e in _elemek)
            {
                if (e is U)
                {
                    return true;
                }
            }
            return false;
        }

        public List<T> Sorban()
        {
            List<T> masolat = new List<T>(_elemek);
            masolat.Sort();
            return masolat;
        }
    }
}
