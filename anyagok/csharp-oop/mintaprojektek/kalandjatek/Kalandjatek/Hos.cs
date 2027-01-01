namespace Kalandjatek
{
    internal class Hos : Leny
    {
        private const int PusztaKez = 1;

        public Fegyver? Fegyver { get; private set; }
        public Tarolo<Targy> Taska { get; } = new Tarolo<Targy>(12);
        public int Sebzes => Fegyver == null ? PusztaKez : Fegyver.Sebzes;

        public Hos(string nev, int eletero) : base(nev, eletero)
        {
        }

        public void Kezbe(Fegyver fegyver)
        {
            Fegyver = fegyver;
        }
    }
}
