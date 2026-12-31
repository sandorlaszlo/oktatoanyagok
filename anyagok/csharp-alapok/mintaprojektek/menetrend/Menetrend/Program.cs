namespace Menetrend
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] sorok =
            {
                "06:12;Budapest;131.4;IC",
                "06:40;Sopron;84.9;személy",
                "07:05;Wien;118.0;RJX",
                "07:31;Budapest;131.4;RJX",
                "07:55; Pápa ;47.2;személy"
            };

            int[] indul = new int[sorok.Length];          // percben, éjféltől
            string[] cel = new string[sorok.Length];
            double[] km = new double[sorok.Length];
            string[] tipus = new string[sorok.Length];

            for (int i = 0; i < sorok.Length; i++)
            {
                string[] adat = sorok[i].Split(';');
                indul[i] = Percben(adat[0]);
                cel[i] = adat[1].Trim();                  // a felesleges szóközök nélkül
                km[i] = double.Parse(adat[2].Replace('.', ','));
                tipus[i] = adat[3];
            }

            Console.WriteLine("=== INDULÓ VONATOK ===");
            for (int i = 0; i < sorok.Length; i++)
            {
                Console.WriteLine($"{Ido(indul[i])}  {cel[i],-10}{km[i],6:F1} km  {tipus[i].ToUpper()}");
            }

            Console.Write("\nHová utazol? ");
            string hova = Console.ReadLine().Trim().ToLower();
            int db = 0;
            for (int i = 0; i < sorok.Length; i++)
            {
                if (cel[i].ToLower().StartsWith(hova))
                {
                    Console.WriteLine($"  {Ido(indul[i])}, {tipus[i]}, az első vonat után {indul[i] - indul[0]} perccel");
                    db++;
                }
            }
            if (db == 0)
            {
                Console.WriteLine("  Oda innen nem indul vonat.");
            }
        }

        static int Percben(string ido)                    // "07:05" → 425
        {
            string[] r = ido.Split(':');
            return int.Parse(r[0]) * 60 + int.Parse(r[1]);
        }

        static string Ido(int perc)                       // 425 → "07:05"
        {
            return $"{perc / 60:D2}:{perc % 60:D2}";
        }
    }
}
