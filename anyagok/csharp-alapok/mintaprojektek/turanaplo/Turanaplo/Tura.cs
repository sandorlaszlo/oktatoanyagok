namespace Turanaplo
{
    internal class Tura
    {
        public DateTime Datum { get; }
        public string Hely { get; }
        public double Km { get; }
        public int Szint { get; }

        public Tura(DateTime datum, string hely, double km, int szint)
        {
            if (hely.Trim() == "" || km <= 0 || szint < 0)
            {
                throw new ArgumentException("Hiányos vagy lehetetlen adat.");
            }
            Datum = datum;
            Hely = hely.Trim();
            Km = km;
            Szint = szint;
        }

        public static Tura Sorbol(string sor)              // szövegből objektum
        {
            string[] adat = sor.Split(';');
            return new Tura(DateTime.Parse(adat[0]), adat[1], double.Parse(adat[2]), int.Parse(adat[3]));
        }

        public string Sorba()                              // objektumból szöveg: ugyanaz a forma
        {
            return $"{Datum:yyyy-MM-dd};{Hely};{Km:F1};{Szint}";
        }

        public override string ToString()
        {
            return $"{Datum:yyyy.MM.dd}  {Hely,-9}{Km,5:F1} km {Szint,5} m";
        }
    }
}
