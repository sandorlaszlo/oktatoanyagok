namespace Rollerflotta
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Roller> rollerek = new List<Roller>
            {
                new Roller("R1", 80), new Roller("R2", 12), new Roller("R3", 100)
            };

            char valasz;
            do
            {
                Console.Clear();
                foreach (Roller r in rollerek)
                {
                    Console.WriteLine(r);
                }
                Console.WriteLine("1 – bérlés   2 – leadás   3 – töltés   0 – kilépés");
                valasz = Console.ReadKey(true).KeyChar;
                if (valasz >= '1' && valasz <= '3')
                {
                    try
                    {
                        Muvelet(valasz, Keres(rollerek));
                        Console.WriteLine("Rendben.");
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Számot kérek!");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Nem sikerült: {e.Message}");
                    }
                    Console.ReadKey(true);
                }
            } while (valasz != '0');
        }

        static void Muvelet(char valasz, Roller roller)
        {
            switch (valasz)
            {
                case '1':
                    roller.Berel();
                    break;
                case '2':
                    Console.Write("Megtett út (km): ");
                    roller.Lead(double.Parse(Console.ReadLine()));
                    break;
                case '3':
                    roller.Feltolt();
                    break;
            }
        }

        static Roller Keres(List<Roller> rollerek)
        {
            Console.Write("Kód: ");
            string kod = Console.ReadLine().Trim().ToUpper();
            foreach (Roller r in rollerek)
            {
                if (r.Kod == kod)
                {
                    return r;
                }
            }
            throw new ArgumentException("nincs ilyen roller.");
        }
    }
}
