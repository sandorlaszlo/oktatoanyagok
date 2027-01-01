namespace MadarGyuruzes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Madarvarta varta = new Madarvarta("madarak.csv");
            Console.WriteLine($"3. feladat: Befogások száma: {varta.Db}");
            Console.WriteLine($"4. feladat: Visszafogások aránya: {varta.VisszafogasArany:F2}%");

            Befogas? legjobb = varta.LegjobbKondicio("széncinege");
            Console.WriteLine("5. feladat: A legjobb kondíciójú széncinege:");
            if (legjobb != null)
            {
                Console.WriteLine($"\tGyűrű: {legjobb.Gyuru}");
                Console.WriteLine($"\tDátum: {legjobb.Datum:yyyy-MM-dd}");
                Console.WriteLine($"\tIndex: {legjobb.Kondicio:F2}");
            }

            bool volt = varta.VoltNehez(new DateTime(2026, 9, 10), 30);
            Console.WriteLine($"6. feladat: {(volt ? "Volt" : "Nem volt")} ilyen madár.");

            Console.Write("7. feladat: Kérek egy fajt: ");
            string faj = (Console.ReadLine() ?? "").Trim().ToLower();
            List<Befogas> talalat = varta.FajSzerint(faj);
            if (talalat.Count == 0)
            {
                Console.WriteLine("\tIlyen fajt nem fogtak.");
            }
            else
            {
                double osszeg = 0;
                foreach (Befogas b in talalat)
                {
                    osszeg += b.Tomeg;
                }
                Console.WriteLine($"\t{talalat.Count} példány, átlagos tömeg: {osszeg / talalat.Count:F2} g");
            }

            Console.WriteLine("8. feladat: Fajok legalább öt példánnyal:");
            foreach (var p in varta.FajStatisztika())
            {
                if (p.Value >= 5)
                {
                    Console.WriteLine($"\t{p.Key}: {p.Value}");
                }
            }

            varta.VisszafogottakMentese("visszafogott.txt");
        }
    }
}
