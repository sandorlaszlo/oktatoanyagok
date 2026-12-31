namespace Mertekvalto
{
    internal class Program
    {
        const double KM_PER_MERFOLD = 1.609344;
        const double KG_PER_FONT = 0.45359237;

        static void Main(string[] args)
        {
            char valasz;
            do
            {
                valasz = Menu();
                switch (valasz)
                {
                    case '1':
                        double km = BekerTort("Kilométer: ", 0);
                        Kiir(km, "km", km / KM_PER_MERFOLD, "mérföld");
                        break;
                    case '2':
                        double kg = BekerTort("Kilogramm: ", 0);
                        Kiir(kg, "kg", kg / KG_PER_FONT, "font");
                        break;
                    case '3':
                        double fok = BekerTort("Celsius-fok: ", -273.15);
                        Kiir(fok, "°C", CelsiusbolFahrenheit(fok), "°F");
                        break;
                    case '0':
                        break;
                    default:
                        Console.WriteLine("Nincs ilyen menüpont.");
                        break;
                }
                if (valasz != '0')
                {
                    Varakozas();
                }
            } while (valasz != '0');
        }

        static char Menu()
        {
            Console.Clear();
            Console.WriteLine("=== MÉRTÉKVÁLTÓ ===");
            Console.WriteLine("1 – kilométer -> mérföld");
            Console.WriteLine("2 – kilogramm -> font");
            Console.WriteLine("3 – Celsius -> Fahrenheit");
            Console.WriteLine("0 – kilépés");
            return Console.ReadKey(true).KeyChar;
        }

        static double CelsiusbolFahrenheit(double celsius)
        {
            return celsius * 1.8 + 32;
        }

        static double BekerTort(string kerdes, double min)
        {
            double szam;
            bool jo;
            do
            {
                Console.Write(kerdes);
                jo = double.TryParse(Console.ReadLine(), out szam) && szam >= min;
                if (!jo)
                {
                    Console.WriteLine($"  Számot kérek, legalább {min} legyen!");
                }
            } while (!jo);
            return szam;
        }

        static void Kiir(double honnan, string egyseg1, double hova, string egyseg2, int tizedes = 2)
        {
            Console.WriteLine($"{honnan} {egyseg1} = {Math.Round(hova, tizedes)} {egyseg2}");
        }

        static void Varakozas()
        {
            Console.WriteLine("Tovább: bármelyik billentyű…");
            Console.ReadKey(true);
        }
    }
}
