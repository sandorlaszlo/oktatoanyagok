namespace Bemutatkozas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Bemutatkozás";

            // Címsor színesen
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== BEMUTATKOZÁS ===");
            Console.ResetColor();
            Console.WriteLine();

            // Adatok bekérése
            Console.Write("Hogy hívnak? ");
            string nev = Console.ReadLine();
            Console.Write("Hol laksz? ");
            string varos = Console.ReadLine();
            Console.Write("Mit szeretsz csinálni? ");
            string hobbi = Console.ReadLine();

            // Kiírás táblázatszerűen
            Console.WriteLine();
            Console.WriteLine($"Név:\t{nev}");
            Console.WriteLine($"Város:\t{varos}");
            Console.WriteLine($"Hobbi:\t{hobbi}");
            Console.WriteLine();
            Console.WriteLine($"\"{nev} vagyok, és szeretek {hobbi}.\"");
        }
    }
}
