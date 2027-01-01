namespace Vetelkedo
{
    internal class ValasztosKerdes : Kerdes
    {
        private readonly string[] _lehetosegek;
        private readonly int _jo;

        public override string Megoldas => $"{Betu(_jo)}) {_lehetosegek[_jo]}";

        public ValasztosKerdes(string szoveg, int pont, string[] lehetosegek, int jo) : base(szoveg, pont)
        {
            if (jo < 0 || jo >= lehetosegek.Length)
            {
                throw new ArgumentException($"Nincs ilyen sorszámú lehetőség: {szoveg}");
            }
            _lehetosegek = lehetosegek;
            _jo = jo;
        }

        public override bool Helyes(string valasz)
        {
            return valasz.Trim().ToLower() == Betu(_jo).ToString();
        }

        protected override string Segitseg()
        {
            string s = "";
            for (int i = 0; i < _lehetosegek.Length; i++)
            {
                s += $"   {Betu(i)}) {_lehetosegek[i]}";
            }
            return s;
        }

        private static char Betu(int index)
        {
            return (char)('a' + index);
        }
    }
}
