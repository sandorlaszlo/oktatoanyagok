namespace OkosOtthon
{
    internal class Porszivo : Eszkoz
    {
        public int Akku { get; private set; } = 100;

        public Porszivo(string nev, string helyiseg) : base(nev, helyiseg, 30)
        {
        }

        public void Takarit(int perc)                                  // percenként 1% akku
        {
            if (!Bekapcsolva)
            {
                Kapcsol();                                             // örökölt metódus, saját magán
            }
            if (perc > Akku)
            {
                throw new InvalidOperationException($"{Nev}: {perc} perchez kevés az akku ({Akku}%).");
            }
            Akku -= perc;
        }

        public override string ToString()
        {
            return $"{base.ToString()}  akku {Akku}%";
        }
    }
}
