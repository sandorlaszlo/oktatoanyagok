namespace Vetelkedo
{
    internal class BecslosKerdes : Kerdes
    {
        private readonly int _ertek;
        private readonly int _tures;

        public override string Megoldas => _tures == 0 ? $"{_ertek}" : $"{_ertek} (legfeljebb {_tures} eltéréssel)";

        public BecslosKerdes(string szoveg, int pont, int ertek, int tures) : base(szoveg, pont)
        {
            _ertek = ertek;
            _tures = tures;
        }

        public override bool Helyes(string valasz)
        {
            return int.TryParse(valasz, out int szam) && Math.Abs(szam - _ertek) <= _tures;
        }
    }
}
