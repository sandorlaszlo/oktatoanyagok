namespace Kalandjatek
{
    internal class Kincs : Targy
    {
        public override int Ertek { get; }

        public Kincs(string nev, int suly, int ertek) : base(nev, suly)
        {
            Ertek = ertek;
        }
    }
}
