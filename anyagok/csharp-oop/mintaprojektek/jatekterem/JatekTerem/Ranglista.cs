namespace JatekTerem
{
    internal class Ranglista<T> where T : IComparable<T>
    {
        private readonly int _hely;
        private readonly List<T> _sorok = new List<T>();

        public string Cim { get; }
        public IReadOnlyList<T> Sorok => _sorok;

        public Ranglista(string cim, int hely)
        {
            Cim = cim;
            _hely = hely;
        }

        public int Felvesz(T uj)                         // a helyezést adja vissza, 0: nem fért fel
        {
            int i = 0;
            while (i < _sorok.Count && _sorok[i].CompareTo(uj) <= 0)
            {
                i++;                                     // egyenlőnél a korábbi marad előrébb
            }
            if (i == _hely)
            {
                return 0;
            }
            _sorok.Insert(i, uj);
            if (_sorok.Count > _hely)
            {
                _sorok.RemoveAt(_hely);
            }
            return i + 1;
        }
    }
}
