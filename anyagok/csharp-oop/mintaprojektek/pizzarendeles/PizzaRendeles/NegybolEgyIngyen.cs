namespace PizzaRendeles
{
    internal class NegybolEgyIngyen : IKedvezmeny
    {
        public string Nev => "4-ből 1 ingyen";

        public int Levonas(Rendeles r)
        {
            if (r.Tetelek.Count < 4)
            {
                return 0;
            }
            int min = r.Tetelek[0].Ar;
            foreach (Tetel t in r.Tetelek)
            {
                min = Math.Min(min, t.Ar);
            }
            return min;
        }
    }
}
