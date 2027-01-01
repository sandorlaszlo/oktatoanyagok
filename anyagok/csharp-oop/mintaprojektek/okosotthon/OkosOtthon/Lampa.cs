namespace OkosOtthon
{
    internal class Lampa : Eszkoz
    {
        private readonly int _maxWatt;

        public int Fenyero { get; private set; } = 100;

        public Lampa(string nev, string helyiseg, int watt) : base(nev, helyiseg, watt)
        {
            _maxWatt = watt;
        }

        public void Fenyerore(int szazalek)
        {
            if (szazalek < 1 || szazalek > 100)
            {
                throw new ArgumentException("A fényerő 1 és 100 közötti lehet.");
            }
            Fenyero = szazalek;
            Fogyasztas = _maxWatt * szazalek / 100;
        }

        public override string ToString()
        {
            return $"{base.ToString()}  fényerő {Fenyero}%";
        }
    }
}
