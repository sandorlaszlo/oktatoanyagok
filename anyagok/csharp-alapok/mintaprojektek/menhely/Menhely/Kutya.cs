namespace Menhely
{
    internal class Kutya
    {
        public string nev;
        public int kor;
        public double suly;
        public bool oltott;

        public Kutya(string nev, int kor, double suly, bool oltott = false)
        {
            this.nev = nev;
            this.kor = kor;
            this.suly = suly;
            this.oltott = oltott;
        }

        public double NapiAdag()
        {
            double adag = suly * 0.025;
            return kor < 1 ? adag * 2 : adag;
        }

        public override string ToString()
        {
            return $"{nev,-8}{kor,3} éves {suly,5:F1} kg  {(oltott ? "oltott" : "OLTATLAN")}";
        }
    }
}
