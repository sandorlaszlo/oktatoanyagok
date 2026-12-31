namespace Menhely
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Kutya> kutyak = new List<Kutya>
            {
                new Kutya("Bodza", 3, 7.5, true),
                new Kutya("Morzsa", 8, 12),
                new Kutya("Fickó", 0, 6.2),
                new Kutya("Lola", 5, 19.9, true)
            };

            char valasz;
            do
            {
                Console.Clear();
                Console.WriteLine("1 – összes kutya   2 – keresés   3 – oltás   0 – kilépés");
                valasz = Console.ReadKey(true).KeyChar;
                switch (valasz)
                {
                    case '1': Kiir(kutyak); break;
                    case '2': Keres(kutyak); break;
                    case '3': Oltas(kutyak); break;
                }
                if (valasz != '0')
                {
                    Console.WriteLine("Tovább: bármelyik billentyű…");
                    Console.ReadKey(true);
                }
            } while (valasz != '0');
        }

        static void Kiir(List<Kutya> kutyak)
        {
            double eledel = 0;
            for (int i = 0; i < kutyak.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {kutyak[i]}");
                eledel += kutyak[i].NapiAdag();
            }
            Console.WriteLine($"Napi eledel összesen: {eledel:F2} kg");
        }

        static void Keres(List<Kutya> kutyak)
        {
            Console.Write("Név vagy „oltatlan”: ");
            string mit = Console.ReadLine().Trim().ToLower();
            int db = 0;
            foreach (Kutya k in kutyak)
            {
                if (k.nev.ToLower() == mit || (mit == "oltatlan" && !k.oltott))
                {
                    Console.WriteLine($"  {k}");
                    db++;
                }
            }
            Console.WriteLine($"{db} találat");
        }

        static void Oltas(List<Kutya> kutyak)
        {
            Kiir(kutyak);
            Console.Write("Hányas kutya kap oltást? ");
            if (int.TryParse(Console.ReadLine(), out int sorszam) && sorszam >= 1 && sorszam <= kutyak.Count)
            {
                kutyak[sorszam - 1].oltott = true;
                Console.WriteLine($"{kutyak[sorszam - 1].nev} megkapta az oltást.");
            }
            else
            {
                Console.WriteLine("Nincs ilyen sorszám.");
            }
        }
    }
}
