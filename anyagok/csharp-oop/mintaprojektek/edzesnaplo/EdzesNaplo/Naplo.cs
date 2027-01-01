namespace EdzesNaplo
{
    internal class Naplo
    {
        private readonly List<Edzes> _edzesek = new List<Edzes>();

        public int OsszKaloria
        {
            get
            {
                int osszeg = 0;
                foreach (Edzes e in _edzesek)
                {
                    osszeg += e.Kaloria();           // mindenki a saját képletével
                }
                return osszeg;
            }
        }

        public int OsszPerc
        {
            get
            {
                int osszeg = 0;
                foreach (Edzes e in _edzesek)
                {
                    osszeg += e.Perc;
                }
                return osszeg;
            }
        }

        public double FutottKm
        {
            get
            {
                double osszeg = 0;
                foreach (Edzes e in _edzesek)
                {
                    if (e is Futas f)                // a hegyi futás is futás
                    {
                        osszeg += f.Km;
                    }
                }
                return osszeg;
            }
        }

        public void Felvesz(Edzes e)
        {
            _edzesek.Add(e);
        }

        public Edzes? Legtobb()
        {
            Edzes? max = null;
            foreach (Edzes e in _edzesek)
            {
                if (max == null || e.Kaloria() > max.Kaloria()) { max = e; }
            }
            return max;
        }

        public List<Edzes> Edzesek()
        {
            return new List<Edzes>(_edzesek);
        }
    }
}
