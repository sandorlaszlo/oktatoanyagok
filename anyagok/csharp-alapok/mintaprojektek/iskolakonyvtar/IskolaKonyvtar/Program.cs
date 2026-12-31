namespace IskolaKonyvtar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Konyvtar konyvtar = new Konyvtar();
            konyvtar.UjKonyv("Egri csillagok", Mufaj.Regeny);
            konyvtar.UjKonyv("A csillagos ég", Mufaj.Ismeretterjeszto);
            konyvtar.UjKonyv("Toldi", Mufaj.Vers);
            konyvtar.UjKonyv("Madárhatározó", Mufaj.Ismeretterjeszto);

            char valasz;
            do
            {
                Console.Clear();
                Console.WriteLine("1 – lista   2 – kölcsönzés   3 – visszahozás   4 – műfaj szerint   0 – kilépés");
                valasz = Console.ReadKey(true).KeyChar;
                try
                {
                    switch (valasz)
                    {
                        case '1':
                            Kiir(konyvtar.Listaz());
                            break;
                        case '2':
                            konyvtar.Kolcsonoz(Beker("Könyv kódja: "), Beker("Olvasó neve: "));
                            Console.WriteLine("Jó olvasást!");
                            break;
                        case '3':
                            konyvtar.Visszavesz(Beker("Könyv kódja: "));
                            Console.WriteLine("Köszönjük!");
                            break;
                        case '4':
                            string szoveg = Beker($"Műfaj ({string.Join(", ", Enum.GetNames<Mufaj>())}): ");
                            if (!Enum.TryParse(szoveg, true, out Mufaj mufaj))
                            {
                                throw new ArgumentException("Nincs ilyen műfaj.");
                            }
                            Kiir(konyvtar.Listaz(mufaj));
                            break;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Nem sikerült: {e.Message}");
                }
                if (valasz != '0')
                {
                    Console.ReadKey(true);
                }
            } while (valasz != '0');
        }

        static string Beker(string kerdes)
        {
            Console.Write(kerdes);
            return Console.ReadLine() ?? "";
        }

        static void Kiir(List<Konyv> konyvek)
        {
            foreach (Konyv k in konyvek)
            {
                Console.WriteLine(k);
            }
        }
    }
}
