namespace PizzaRendeles
{
    internal class Tetel
    {
        public Pizza Pizza { get; }
        public Meret Meret { get; }
        public int Ar => Meret == Meret.Csaladi ? Pizza.Alapar * 3 / 2 : Pizza.Alapar;

        public Tetel(Pizza pizza, Meret meret)
        {
            Pizza = pizza;
            Meret = meret;
        }

        public override string ToString()
        {
            return $"{Pizza.Nev} {(int)Meret} cm";
        }
    }
}
