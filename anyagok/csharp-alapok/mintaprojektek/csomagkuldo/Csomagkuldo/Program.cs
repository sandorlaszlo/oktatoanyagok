namespace Csomagkuldo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const double MAX_SULY = 30;
            const int TOREKENY_FELAR = 600;

            Console.WriteLine("=== CSOMAGKÜLDŐ ===");
            Console.Write("Súly (kg): ");
            double suly = double.Parse(Console.ReadLine());

            // Hibás adattal nem számolunk tovább
            if (suly <= 0 || suly > MAX_SULY)
            {
                Console.WriteLine($"Csak 0 és {MAX_SULY} kg közötti csomagot veszünk fel.");
            }
            else
            {
                Console.Write("Méret (k = kicsi, n = nagy): ");
                char meret = char.Parse(Console.ReadLine().ToLower());
                Console.Write("Törékeny? (i/n): ");
                bool torekeny = Console.ReadLine().ToLower() == "i";

                // Alapdíj súlysávok szerint
                int dij;
                if (suly <= 2)
                {
                    dij = 1490;
                }
                else if (suly <= 10)
                {
                    dij = 2290;
                }
                else
                {
                    dij = 3990;
                }

                // Méret szerinti módosítás
                string meretNev;
                switch (meret)
                {
                    case 'k':
                        meretNev = "kicsi";
                        break;
                    case 'n':
                        meretNev = "nagy";
                        dij += 800;
                        break;
                    default:
                        meretNev = "ismeretlen, kicsinek számoljuk";
                        break;
                }

                if (torekeny)
                {
                    dij += TOREKENY_FELAR;
                }

                Console.WriteLine();
                Console.WriteLine($"{"Méret:",-12}{meretNev}");
                Console.WriteLine($"{"Törékeny:",-12}{(torekeny ? "igen" : "nem")}");
                Console.WriteLine($"{"Fizetendő:",-12}{dij:N0} Ft");
            }
        }
    }
}
