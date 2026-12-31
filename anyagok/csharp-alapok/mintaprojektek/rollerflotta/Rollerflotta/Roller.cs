namespace Rollerflotta
{
    internal class Roller
    {
        private const double KmSzazalekonkent = 0.35;

        public string Kod { get; }
        public double Toltottseg { get; private set; }
        public bool Berelve { get; private set; }

        public double Hatotav => Toltottseg * KmSzazalekonkent;
        public bool Berelheto => !Berelve && Toltottseg >= 20;

        public Roller(string kod, double toltottseg)
        {
            Kod = kod;
            Toltottseg = Math.Clamp(toltottseg, 0, 100);
        }

        public void Berel()
        {
            if (!Berelheto)
            {
                throw new InvalidOperationException(Berelve ? "Ezt már elvitték." : "Túl alacsony a töltöttsége.");
            }
            Berelve = true;
        }

        public void Lead(double km)
        {
            if (!Berelve)
            {
                throw new InvalidOperationException("Ez a roller nincs kiadva.");
            }
            if (km < 0 || km > Hatotav)
            {
                throw new ArgumentException($"0 és {Hatotav:F1} km közötti út lehetett.");
            }
            Toltottseg -= km / KmSzazalekonkent;
            Berelve = false;
        }

        public void Feltolt()
        {
            if (Berelve)
            {
                throw new InvalidOperationException("Úton van, nem tölthető.");
            }
            Toltottseg = 100;
        }

        public override string ToString()
        {
            return $"{Kod}  {Toltottseg,3:F0}%  {Hatotav,4:F1} km  {(Berelve ? "úton" : Berelheto ? "szabad" : "tölteni kell")}";
        }
    }
}
