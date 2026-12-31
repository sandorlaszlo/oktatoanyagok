namespace Csomagautomata
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Automata automata = new Automata(3);
            char valasz;
            do
            {
                Console.Clear();
                Console.WriteLine($"{automata}   1 – feladás   2 – átvétel   0 – kilépés");
                valasz = Console.ReadKey(true).KeyChar;
                try
                {
                    switch (valasz)
                    {
                        case '1':
                            Console.WriteLine($"Betéve, rekesz: {automata.Betesz(BekerKod())}");
                            break;
                        case '2':
                            Console.WriteLine($"Kinyílt, rekesz: {automata.Kivesz(BekerKod())}");
                            break;
                    }
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine($"Hibás adat: {e.Message}");
                }
                catch (InvalidOperationException e)
                {
                    Console.WriteLine($"Most nem lehet: {e.Message}");
                }
                if (valasz != '0')
                {
                    Console.WriteLine("Tovább: bármelyik billentyű…");
                    Console.ReadKey(true);
                }
            } while (valasz != '0');
        }

        static string BekerKod()
        {
            Console.Write("Kód: ");
            return Console.ReadLine().Trim().ToUpper();
        }
    }
}
