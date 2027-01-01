namespace BufeForgalom
{
    internal class Bufe
    {
        private List<Eladas> _eladasok = new List<Eladas>();

        public int Db => _eladasok.Count;

        public Bufe(string fajlnev)
        {
            using StreamReader sr = new StreamReader(fajlnev);
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                _eladasok.Add(new Eladas(sr.ReadLine() ?? ""));
            }
        }

        public Dictionary<string, int> DarabAruSzerint()
        {
            Dictionary<string, int> stat = new Dictionary<string, int>();
            foreach (Eladas e in _eladasok)
            {
                if (!stat.ContainsKey(e.Aru)) { stat.Add(e.Aru, 0); }
                stat[e.Aru] += e.Db;
            }
            return stat;
        }

        public Dictionary<string, int> BevetelAruSzerint()
        {
            Dictionary<string, int> stat = new Dictionary<string, int>();
            foreach (Eladas e in _eladasok)
            {
                if (!stat.ContainsKey(e.Aru)) { stat.Add(e.Aru, 0); }
                stat[e.Aru] += e.Bevetel;
            }
            return stat;
        }

        public Dictionary<string, int> BevetelNapSzerint()
        {
            Dictionary<string, int> stat = new Dictionary<string, int>();
            foreach (Eladas e in _eladasok)
            {
                if (!stat.ContainsKey(e.Nap)) { stat.Add(e.Nap, 0); }
                stat[e.Nap] += e.Bevetel;
            }
            return stat;
        }

        public void OsszesitoMentese(string fajlnev)
        {
            Dictionary<string, int> db = DarabAruSzerint();
            Dictionary<string, int> bevetel = BevetelAruSzerint();
            using StreamWriter sw = new StreamWriter(fajlnev);
            sw.WriteLine("aru;db;bevetel");
            foreach (string aru in db.Keys)                    // a két szótár kulcsai azonosak
            {
                sw.WriteLine($"{aru};{db[aru]};{bevetel[aru]}");
            }
        }
    }
}
