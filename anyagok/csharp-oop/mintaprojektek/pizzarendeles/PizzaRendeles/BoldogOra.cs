namespace PizzaRendeles
{
    internal class BoldogOra : IKedvezmeny
    {
        private const int Kezdet = 14;
        private const int Veg = 16;
        private readonly IOra _ora;

        public string Nev => "boldog óra";

        public BoldogOra(IOra ora)
        {
            _ora = ora;
        }

        public int Levonas(Rendeles r)
        {
            return _ora.Ora >= Kezdet && _ora.Ora < Veg ? r.Reszosszeg / 5 : 0;
        }
    }
}
