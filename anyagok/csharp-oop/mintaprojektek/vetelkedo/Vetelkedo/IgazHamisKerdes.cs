namespace Vetelkedo
{
    internal class IgazHamisKerdes : Kerdes
    {
        private readonly bool _igaz;

        public override string Megoldas => _igaz ? "igaz" : "hamis";

        public IgazHamisKerdes(string szoveg, int pont, bool igaz) : base(szoveg, pont)
        {
            _igaz = igaz;
        }

        public override bool Helyes(string valasz)
        {
            string v = valasz.Trim().ToLower();
            return _igaz ? v == "i" || v == "igaz" : v == "h" || v == "hamis";
        }

        protected override string Segitseg()
        {
            return "   i – igaz, h – hamis";
        }
    }
}
