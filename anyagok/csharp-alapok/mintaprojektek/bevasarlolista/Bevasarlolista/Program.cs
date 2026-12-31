namespace Bevasarlolista
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> kell = new List<string>();
            List<string> kosar = new List<string>();

            char valasz;
            do
            {
                Console.Clear();
                Kiir("Még kell", kell);
                Kiir("A kosárban", kosar);
                Console.WriteLine("\n1 – felvétel   2 – kosárba   3 – vissza a polcra   0 – kilépés");
                valasz = Console.ReadKey(true).KeyChar;
                switch (valasz)
                {
                    case '1': Felvesz(kell, kosar); break;
                    case '2': Athelyez(kell, kosar); break;
                    case '3': Athelyez(kosar, kell); break;
                }
                if (valasz != '0')
                {
                    Console.WriteLine("Tovább: bármelyik billentyű…");
                    Console.ReadKey(true);
                }
            } while (valasz != '0');
        }

        static void Kiir(string cim, List<string> lista)
        {
            Console.WriteLine($"{cim} ({lista.Count}):");
            for (int i = 0; i < lista.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {lista[i]}");
            }
        }

        static void Felvesz(List<string> kell, List<string> kosar)
        {
            Console.Write("Mit vegyünk? (több is lehet, vesszővel) ");
            foreach (string darab in Console.ReadLine().Split(','))
            {
                string aru = darab.Trim().ToLower();
                if (aru == "")
                {
                    continue;
                }
                if (kell.Contains(aru) || kosar.Contains(aru))
                {
                    Console.WriteLine($"  {aru}: már szerepel.");
                }
                else
                {
                    kell.Add(aru);
                }
            }
            kell.Sort();
        }

        static void Athelyez(List<string> honnan, List<string> hova)
        {
            if (honnan.Count == 0)
            {
                Console.WriteLine("Ez a lista üres.");
                return;
            }
            Console.Write("Hányas tétel? ");
            if (int.TryParse(Console.ReadLine(), out int sorszam) && sorszam >= 1 && sorszam <= honnan.Count)
            {
                hova.Add(honnan[sorszam - 1]);         // előbb átmásoljuk,
                honnan.RemoveAt(sorszam - 1);          // csak utána töröljük
            }
            else
            {
                Console.WriteLine("Nincs ilyen sorszám.");
            }
        }
    }
}
