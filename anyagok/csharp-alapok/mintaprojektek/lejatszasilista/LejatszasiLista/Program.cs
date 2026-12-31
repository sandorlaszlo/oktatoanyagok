namespace LejatszasiLista
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] cimek = { "Hajnal", "Zivatar", "Hosszú út", "Kavics", "Tücsök", "Hídon" };
            int[] hosszak = { 214, 187, 342, 205, 156, 251 };

            for (int i = 0; i < cimek.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {cimek[i],-12}{Ido(hosszak[i])}");
            }

            int osszes = Osszeg(hosszak);                                  // összegzés
            Console.WriteLine($"\nTeljes hossz: {Ido(osszes)}, átlag: {Ido(osszes / hosszak.Length)}");

            Console.WriteLine($"Három percnél hosszabb: {HosszabbDb(hosszak, 180)} dal");         // megszámlálás
            Console.WriteLine($"Van öt perc fölötti? {(VanHosszabb(hosszak, 300) ? "igen" : "nem")}");   // eldöntés

            int max = MaxHely(hosszak);                                    // maximumkiválasztás
            Console.WriteLine($"Leghosszabb: {cimek[max]}");

            Console.Write("\nMelyik dalt keresed? ");
            int hely = Keres(cimek, Console.ReadLine());                   // keresés
            if (hely == -1)
            {
                Console.WriteLine("Nincs a listán.");
            }
            else
            {
                int elotte = 0;
                for (int i = 0; i < hely; i++)
                {
                    elotte += hosszak[i];
                }
                Console.WriteLine($"{cimek[hely]}: {hely + 1}. a listán, {Ido(elotte)} múlva kezdődik.");
            }
        }

        static string Ido(int mp)
        {
            return $"{mp / 60}:{mp % 60:D2}";
        }

        static int Osszeg(int[] t)
        {
            int osszeg = 0;
            foreach (int elem in t)
            {
                osszeg += elem;
            }
            return osszeg;
        }

        static int HosszabbDb(int[] t, int hatar)
        {
            int db = 0;
            foreach (int elem in t)
            {
                if (elem > hatar)
                {
                    db++;
                }
            }
            return db;
        }

        static bool VanHosszabb(int[] t, int hatar)
        {
            foreach (int elem in t)
            {
                if (elem > hatar)
                {
                    return true;
                }
            }
            return false;
        }

        static int MaxHely(int[] t)
        {
            int max = 0;
            for (int i = 1; i < t.Length; i++)
            {
                if (t[i] > t[max])
                {
                    max = i;
                }
            }
            return max;
        }

        static int Keres(string[] t, string mit)
        {
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i].ToLower() == mit.ToLower())
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
