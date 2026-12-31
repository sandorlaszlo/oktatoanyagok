namespace Helyfoglalas
{
    internal class Program
    {
        const int SZEKEK = 12;

        static void Main(string[] args)
        {
            bool[] foglalt = new bool[SZEKEK];       // induláskor mind false, vagyis szabad

            char valasz;
            do
            {
                Console.Clear();
                KiirSor(foglalt);
                Console.WriteLine("1 – foglalás   2 – lemondás   3 – egymás melletti helyek   0 – kilépés");
                valasz = Console.ReadKey(true).KeyChar;
                switch (valasz)
                {
                    case '1': Foglal(foglalt); break;
                    case '2': Lemond(foglalt); break;
                    case '3': EgymasMellett(foglalt); break;
                }
                if (valasz != '0')
                {
                    Console.WriteLine("Tovább: bármelyik billentyű…");
                    Console.ReadKey(true);
                }
            } while (valasz != '0');
        }

        static void KiirSor(bool[] foglalt)
        {
            int szabad = 0;
            for (int i = 0; i < foglalt.Length; i++)
            {
                if (foglalt[i])
                {
                    Console.Write(" [X]");
                }
                else
                {
                    Console.Write($"[{i + 1,2}]");
                    szabad++;
                }
            }
            Console.WriteLine($"   szabad: {szabad}");
        }

        static void Foglal(bool[] foglalt)
        {
            int i = BekerEgesz("Hányas szék? ", 1, foglalt.Length) - 1;
            if (foglalt[i])
            {
                Console.WriteLine("Ez a szék már foglalt.");
            }
            else
            {
                foglalt[i] = true;                   // az eredeti tömb változik
                Console.WriteLine($"Lefoglaltuk a {i + 1}. széket.");
            }
        }

        static void Lemond(bool[] foglalt)
        {
            int i = BekerEgesz("Hányas széket mondod le? ", 1, foglalt.Length) - 1;
            Console.WriteLine(foglalt[i] ? "Lemondva." : "Ez a szék nem is volt foglalt.");
            foglalt[i] = false;
        }

        static void EgymasMellett(bool[] foglalt)
        {
            int kell = BekerEgesz("Hány hely kell egymás mellett? ", 1, foglalt.Length);
            int sorozat = 0;
            for (int i = 0; i < foglalt.Length; i++)
            {
                sorozat = foglalt[i] ? 0 : sorozat + 1;
                if (sorozat == kell)
                {
                    Console.WriteLine($"Van: {i - kell + 2}–{i + 1}. szék.");
                    return;
                }
            }
            Console.WriteLine("Sajnos nincs ennyi szabad hely egymás mellett.");
        }

        static int BekerEgesz(string kerdes, int min, int max)
        {
            int szam;
            bool jo;
            do
            {
                Console.Write(kerdes);
                jo = int.TryParse(Console.ReadLine(), out szam) && szam >= min && szam <= max;
            } while (!jo);
            return szam;
        }
    }
}
