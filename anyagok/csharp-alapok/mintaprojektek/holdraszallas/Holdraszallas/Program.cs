namespace Holdraszallas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const double GRAVITACIO = 1.6;
            const double BIZTONSAGOS = 3;
            const int MAX_EGETES = 5;

            double magassag = 100;
            double sebesseg = 10;           // lefelé pozitív
            int uzemanyag = 26;
            int ido = 0;

            Console.WriteLine("=== HOLDRASZÁLLÁS ===");

            while (magassag > 0)
            {
                Console.WriteLine($"{ido,2}. mp | magasság {magassag,5:F1} m | süllyedés {sebesseg,4:F1} m/s | üzemanyag {uzemanyag}");

                int egetes = 0;
                if (uzemanyag > 0)
                {
                    int max = Math.Min(MAX_EGETES, uzemanyag);
                    bool jo;
                    do
                    {
                        Console.Write($"   Égetés (0–{max}): ");
                        jo = int.TryParse(Console.ReadLine(), out egetes) && egetes >= 0 && egetes <= max;
                    } while (!jo);
                }

                uzemanyag -= egetes;
                sebesseg += GRAVITACIO - egetes;
                magassag -= sebesseg;
                ido++;
            }

            Console.WriteLine();
            Console.WriteLine($"Leszállás {ido} mp után, {sebesseg:F1} m/s sebességgel.");
            Console.WriteLine(sebesseg <= BIZTONSAGOS ? "Sima landolás, gratulálunk!" : "Becsapódás! Próbáld újra.");
        }
    }
}
