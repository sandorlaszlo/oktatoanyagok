namespace Kalandjatek
{
    internal class Fegyver : Targy, IHasznalhato
    {
        public int Sebzes { get; }
        public bool Elfogy => false;

        public Fegyver(string nev, int suly, int sebzes) : base(nev, suly)
        {
            Sebzes = sebzes;
        }

        public string Hasznal(Hos hos)
        {
            hos.Kezbe(this);
            return $"Kézbe vetted: {Nev}, sebzése {Sebzes}.";
        }
    }
}
