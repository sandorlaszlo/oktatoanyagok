namespace BufeForgalom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bufe bufe = new Bufe("eladasok.csv");
            Console.WriteLine($"{bufe.Db} tétel beolvasva");

            Console.WriteLine("\nNapi bevétel:");
            Dictionary<string, int> napok = bufe.BevetelNapSzerint();
            foreach (var p in napok)
            {
                Console.WriteLine($"  {p.Key,-10}{p.Value,7} Ft  {new string('#', p.Value / 1000)}");
            }
            Console.WriteLine($"Legjobb nap: {Legnagyobb(napok)}");

            Dictionary<string, int> db = bufe.DarabAruSzerint();
            Dictionary<string, int> bevetel = bufe.BevetelAruSzerint();
            Console.WriteLine($"\nA legtöbb darab ebből fogyott: {Legnagyobb(db)}");
            Console.WriteLine($"A legtöbb bevételt ez hozta: {Legnagyobb(bevetel)}");

            bufe.OsszesitoMentese("osszesito.csv");
        }

        static string Legnagyobb(Dictionary<string, int> stat)
        {
            string max = "";
            foreach (var p in stat)
            {
                if (max == "" || p.Value > stat[max])
                {
                    max = p.Key;
                }
            }
            return max == "" ? "nincs adat" : $"{max} ({stat[max]})";
        }
    }
}
