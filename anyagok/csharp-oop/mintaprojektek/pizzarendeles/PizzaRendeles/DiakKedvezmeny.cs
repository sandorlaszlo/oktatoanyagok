namespace PizzaRendeles
{
    internal class DiakKedvezmeny : IKedvezmeny
    {
        public string Nev => "diák";

        public int Levonas(Rendeles r)
        {
            return r.Reszosszeg / 10;
        }
    }
}
