namespace OkosOtthon
{
    internal class Termosztat : Eszkoz
    {
        public double Cel { get; private set; } = 21;

        public Termosztat(string nev, string helyiseg) : base(nev, helyiseg, 3)
        {
        }

        public void Beallit(double fok)
        {
            if (fok < 5 || fok > 30)
            {
                throw new ArgumentException("5 és 30 fok között állítható.");
            }
            Cel = fok;
        }

        public override string ToString()
        {
            return $"{base.ToString()}  cél {Cel:F1} fok";
        }
    }
}
