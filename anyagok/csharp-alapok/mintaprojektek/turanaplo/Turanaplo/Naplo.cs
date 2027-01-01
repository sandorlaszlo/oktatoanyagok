namespace Turanaplo
{
    internal class Naplo
    {
        private const string Fejlec = "datum;hely;km;szint";
        private string _fajlnev;
        private List<Tura> _turak = new List<Tura>();

        public int HibasSorok { get; private set; }

        public double OsszKm
        {
            get
            {
                double osszeg = 0;
                foreach (Tura t in _turak)
                {
                    osszeg += t.Km;
                }
                return osszeg;
            }
        }

        public Naplo(string fajlnev)
        {
            _fajlnev = fajlnev;
            if (!File.Exists(_fajlnev))                    // első indítás: üres napló
            {
                return;
            }
            using StreamReader sr = new StreamReader(_fajlnev);
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                try
                {
                    _turak.Add(Tura.Sorbol(sr.ReadLine() ?? ""));
                }
                catch (Exception)
                {
                    HibasSorok++;
                }
            }
        }

        public void Uj(Tura t)
        {
            _turak.Add(t);
        }

        public void Ment()
        {
            using StreamWriter sw = new StreamWriter(_fajlnev);
            sw.WriteLine(Fejlec);
            foreach (Tura t in _turak)
            {
                sw.WriteLine(t.Sorba());
            }
        }

        public List<Tura> Listaz()
        {
            return new List<Tura>(_turak);
        }

        public Tura? Legnehezebb()                         // a legtöbb szintemelkedés
        {
            Tura? max = null;
            foreach (Tura t in _turak)
            {
                if (max == null || t.Szint > max.Szint)
                {
                    max = t;
                }
            }
            return max;
        }
    }
}
