namespace Menza
{
    internal class Etkezde
    {
        private const int Kiszolgalas = 2;               // ennyi adagot mernek ki egy körben

        private Queue<Diak> _sor = new Queue<Diak>();
        private Queue<Diak> _asztalnal = new Queue<Diak>();   // aki előbb ült le, előbb végez
        private Stack<int> _talcak = new Stack<int>();
        private HashSet<string> _evett = new HashSet<string>();
        private HashSet<int> _hasznaltTalcak = new HashSet<int>();
        private int _talcaDb;

        public int Varakozik => _sor.Count;
        public int Talcak => _talcak.Count;
        public int Adagok => _evett.Count;
        public int ErintetlenTalcak => _talcaDb - _hasznaltTalcak.Count;

        public Etkezde(int talcaDb)
        {
            _talcaDb = talcaDb;
            for (int i = 1; i <= talcaDb; i++)
            {
                _talcak.Push(i);                         // az 1-es kerül legalulra
            }
        }

        public void Beall(Diak d)
        {
            _sor.Enqueue(d);
        }

        public void TalcakVissza(int kor)
        {
            while (_asztalnal.Count > 0 && _asztalnal.Peek().Vegez <= kor)
            {
                _talcak.Push(_asztalnal.Dequeue().Talca);
            }
        }

        public List<string> Kiszolgal(int kor)
        {
            List<string> esemenyek = new List<string>();
            int adag = 0;
            while (adag < Kiszolgalas && _sor.Count > 0 && _talcak.Count > 0)
            {
                Diak d = _sor.Dequeue();
                if (!_evett.Add(d.Kod))                  // ma már szerepelt
                {
                    esemenyek.Add($"{d.Kod}: ma már ebédelt");
                    continue;
                }
                d.Leul(_talcak.Pop(), kor);
                _hasznaltTalcak.Add(d.Talca);
                _asztalnal.Enqueue(d);
                esemenyek.Add($"{d.Kod}: {d.Talca}. tálca, várt {kor - d.Erkezett} kört");
                adag++;
            }
            return esemenyek;
        }
    }
}
