namespace Kartyabolt
{
    internal class Ajandekkartya
    {
        private const int Legkevesebb = 2000;
        private const int Legtobb = 100000;
        private static int _kovetkezo = 1001;                        // közös: a következő kártya száma

        private readonly List<string> _naplo = new List<string>();   // minden kártyának saját naplója van

        public string Kod { get; }
        public int Egyenleg { get; private set; }

        public Ajandekkartya(int osszeg)
        {
            if (osszeg < Legkevesebb || osszeg > Legtobb)
            {
                throw new ArgumentException($"Az összeg {Legkevesebb:N0} és {Legtobb:N0} Ft közötti lehet.");
            }
            Kod = $"AK-{_kovetkezo}";
            _kovetkezo++;
            Egyenleg = osszeg;
            _naplo.Add($"kiadva: {osszeg:N0} Ft");
        }

        public Ajandekkartya() : this(10000)
        {
        }

        public void Fizet(int osszeg)
        {
            if (osszeg <= 0)
            {
                throw new ArgumentException("A fizetendő összeg pozitív szám.");
            }
            if (osszeg > Egyenleg)
            {
                throw new InvalidOperationException($"Kevés a fedezet, a kártyán {Egyenleg:N0} Ft van.");
            }
            Egyenleg -= osszeg;
            _naplo.Add($"vásárlás: {osszeg:N0} Ft");
        }

        public List<string> Naplo()
        {
            return new List<string>(_naplo);                         // másolat
        }

        public override string ToString()
        {
            return $"{Kod}  {Egyenleg,9:N0} Ft";
        }
    }
}
