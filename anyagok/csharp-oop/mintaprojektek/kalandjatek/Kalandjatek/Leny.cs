namespace Kalandjatek
{
    internal abstract class Leny
    {
        public string Nev { get; }
        public int MaxEletero { get; }
        public int Eletero { get; private set; }
        public bool El => Eletero > 0;

        public Leny(string nev, int eletero)
        {
            Nev = nev;
            MaxEletero = eletero;
            Eletero = eletero;
        }

        public virtual void Serul(int pont)
        {
            Eletero = Math.Max(0, Eletero - pont);
        }

        public void Gyogyul(int pont)
        {
            Eletero = Math.Min(MaxEletero, Eletero + pont);
        }
    }
}
