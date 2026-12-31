namespace Toplista
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] nevek = { "Sárkány", "Pixel", "Morzsa", "Villám", "Árnyék", "Tűzfal", "Kódoló" };
            int[] pontok = { 540, 1220, 310, 890, 675, 1220, 450 };

            Rendez(pontok, nevek);

            Console.WriteLine("=== TOPLISTA ===");
            for (int i = 0; i < nevek.Length; i++)
            {
                Console.ForegroundColor = i < 3 ? ConsoleColor.Yellow : ConsoleColor.Gray;
                Console.WriteLine($"{i + 1}. {nevek[i],-10}{pontok[i],6}");
            }
            Console.ResetColor();

            double atlag = Atlag(pontok);
            string[] jok = AtlagFolott(nevek, pontok, atlag);
            Console.WriteLine($"\nÁtlag: {atlag:F0} pont, fölötte: {string.Join(", ", jok)}");

            Console.Write("\nHány pontod van? ");
            int sajat = int.Parse(Console.ReadLine());
            Console.WriteLine($"Ezzel a {Helyezes(pontok, sajat)}. helyen állnál.");
        }

        static void Rendez(int[] pontok, string[] nevek)          // csökkenő, minimumkiválasztásos mintára
        {
            for (int i = 0; i < pontok.Length - 1; i++)
            {
                int max = i;
                for (int j = i + 1; j < pontok.Length; j++)
                {
                    if (pontok[j] > pontok[max])
                    {
                        max = j;
                    }
                }
                Cserel(pontok, i, max);
                Cserel(nevek, i, max);
            }
        }

        static void Cserel(int[] t, int a, int b)
        {
            int csere = t[a];
            t[a] = t[b];
            t[b] = csere;
        }

        static void Cserel(string[] t, int a, int b)
        {
            string csere = t[a];
            t[a] = t[b];
            t[b] = csere;
        }

        static double Atlag(int[] t)
        {
            int osszeg = 0;
            foreach (int elem in t)
            {
                osszeg += elem;
            }
            return (double)osszeg / t.Length;
        }

        static string[] AtlagFolott(string[] nevek, int[] pontok, double atlag)
        {
            int db = 0;
            while (db < pontok.Length && pontok[db] > atlag)      // rendezett: a megfelelők elöl vannak
            {
                db++;
            }
            string[] uj = new string[db];
            Array.Copy(nevek, uj, db);
            return uj;
        }

        static int Helyezes(int[] pontok, int sajat)
        {
            int hely = 0;
            while (hely < pontok.Length && pontok[hely] >= sajat)
            {
                hely++;
            }
            return hely + 1;
        }
    }
}
