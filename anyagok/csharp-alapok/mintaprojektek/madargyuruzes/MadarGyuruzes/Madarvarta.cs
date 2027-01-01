namespace MadarGyuruzes
{
    internal class Madarvarta
    {
        private List<Befogas> _befogasok = new List<Befogas>();

        public int Db => _befogasok.Count;

        public double VisszafogasArany
        {
            get
            {
                int db = 0;
                foreach (Befogas b in _befogasok)
                {
                    if (b.Visszafogas)
                    {
                        db++;
                    }
                }
                return db * 100.0 / Db;              // 100.0: különben egészosztás lenne
            }
        }

        public Madarvarta(string fajlnev)
        {
            using StreamReader sr = new StreamReader(fajlnev);
            sr.ReadLine();                           // fejléc
            while (!sr.EndOfStream)
            {
                _befogasok.Add(new Befogas(sr.ReadLine() ?? ""));
            }
        }

        public Befogas? LegjobbKondicio(string faj)
        {
            Befogas? max = null;
            foreach (Befogas b in _befogasok)
            {
                if (b.Faj == faj && (max == null || b.Kondicio > max.Kondicio))
                {
                    max = b;
                }
            }
            return max;
        }

        public bool VoltNehez(DateTime utan, double gramm)
        {
            foreach (Befogas b in _befogasok)
            {
                if (b.Datum > utan && b.Tomeg > gramm)
                {
                    return true;                     // megvan a válasz, nem megyünk tovább
                }
            }
            return false;
        }

        public List<Befogas> FajSzerint(string faj)
        {
            List<Befogas> lista = new List<Befogas>();
            foreach (Befogas b in _befogasok)
            {
                if (b.Faj == faj)
                {
                    lista.Add(b);
                }
            }
            return lista;
        }

        public Dictionary<string, int> FajStatisztika()
        {
            Dictionary<string, int> stat = new Dictionary<string, int>();
            foreach (Befogas b in _befogasok)
            {
                if (stat.ContainsKey(b.Faj))
                {
                    stat[b.Faj]++;
                }
                else
                {
                    stat.Add(b.Faj, 1);
                }
            }
            return stat;
        }

        public void VisszafogottakMentese(string fajlnev)
        {
            using StreamWriter sw = new StreamWriter(fajlnev);
            foreach (Befogas b in _befogasok)
            {
                if (b.Visszafogas)
                {
                    sw.WriteLine($"{b.Gyuru};{b.Faj};{b.Datum:yyyy-MM-dd}");
                }
            }
        }
    }
}
