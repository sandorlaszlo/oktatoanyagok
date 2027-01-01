namespace JatekTerem
{
    internal class PalyaEredmeny : IComparable<PalyaEredmeny>
    {
        public string Nev { get; }
        public double Ido { get; }

        public PalyaEredmeny(string nev, double ido)
        {
            Nev = nev;
            Ido = ido;
        }

        public int CompareTo(PalyaEredmeny? masik)       // a kevesebb idő a jobb
        {
            return masik == null ? 1 : Ido.CompareTo(masik.Ido);
        }

        public override string ToString()
        {
            return $"{Nev,-10}{Ido,7:F1} mp";
        }
    }
}
