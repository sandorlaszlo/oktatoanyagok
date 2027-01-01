namespace Turanaplo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Naplo naplo = new Naplo("turak.csv");
            if (naplo.HibasSorok > 0)
            {
                Console.WriteLine($"Figyelem: {naplo.HibasSorok} hibás sor kimaradt.");
            }

            char valasz;
            do
            {
                Console.WriteLine("1 – lista   2 – új túra   3 – összesítés   0 – mentés és kilépés");
                valasz = Console.ReadKey(true).KeyChar;
                try
                {
                    switch (valasz)
                    {
                        case '1':
                            foreach (Tura t in naplo.Listaz())
                            {
                                Console.WriteLine(t);
                            }
                            break;
                        case '2':
                            naplo.Uj(Beker());
                            Console.WriteLine("Rögzítve.");
                            break;
                        case '3':
                            Console.WriteLine($"Összesen {naplo.OsszKm:F1} km, a legnehezebb: {naplo.Legnehezebb()?.Hely ?? "nincs adat"}");
                            break;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Nem sikerült: {(e is FormatException ? "hibás dátum vagy szám" : e.Message)}");
                }
                if (valasz != '0')
                {
                    Console.ReadKey(true);
                }
            } while (valasz != '0');

            naplo.Ment();
            Console.WriteLine("Mentve.");
        }

        static Tura Beker()
        {
            DateTime datum = DateTime.Parse(Kerdez("Dátum (éééé-hh-nn): "));
            string hely = Kerdez("Hely: ");
            double km = double.Parse(Kerdez("Távolság (km): "));
            int szint = int.Parse(Kerdez("Szintemelkedés (m): "));
            return new Tura(datum, hely, km, szint);
        }

        static string Kerdez(string kerdes)
        {
            Console.Write(kerdes);
            return Console.ReadLine() ?? "";
        }
    }
}
