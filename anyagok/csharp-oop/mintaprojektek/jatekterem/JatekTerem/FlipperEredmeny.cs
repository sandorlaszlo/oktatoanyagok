namespace JatekTerem
{
    internal class FlipperEredmeny : IComparable<FlipperEredmeny>
    {
        public string Nev { get; }
        public int Pont { get; }

        public FlipperEredmeny(string nev, int pont)
        {
            Nev = nev;
            Pont = pont;
        }

        public int CompareTo(FlipperEredmeny? masik)     // a több pont a jobb
        {
            return masik == null ? 1 : masik.Pont.CompareTo(Pont);
        }

        public override string ToString()
        {
            return $"{Nev,-10}{Pont,7:N0} pont";
        }
    }
}
