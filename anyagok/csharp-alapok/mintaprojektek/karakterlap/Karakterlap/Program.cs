namespace Karakterlap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int KEZDO_ELETERO = 100;
            const int GYOGYITAL_ERTEKE = 25;

            // Adatok bekérése
            Console.WriteLine("=== ÚJ HŐS LÉTREHOZÁSA ===");
            Console.Write("Név: ");
            string nev = Console.ReadLine();
            Console.Write("Kaszt (H = harcos, I = íjász, M = mágus): ");
            char kaszt = char.Parse(Console.ReadLine());
            Console.Write("Arany: ");
            int arany = int.Parse(Console.ReadLine());
            Console.Write("Magasság (m): ");
            double magassag = double.Parse(Console.ReadLine());

            // Kezdőértékek
            int eletero = KEZDO_ELETERO;
            bool vanGyogyitala = true;

            // Egy kis kaland
            eletero = eletero - 40;                     // megsebesül
            eletero = eletero + GYOGYITAL_ERTEKE;       // megissza a gyógyitalt
            vanGyogyitala = false;
            arany = arany + 35;                         // kincset talál

            // Karakterlap
            Console.WriteLine();
            Console.WriteLine($"Név:\t\t{nev}");
            Console.WriteLine($"Kaszt:\t\t{kaszt}");
            Console.WriteLine($"Magasság:\t{magassag} m");
            Console.WriteLine($"Életerő:\t{eletero}/{KEZDO_ELETERO}");
            Console.WriteLine($"Arany:\t\t{arany}");
            Console.WriteLine($"Van gyógyitala:\t{vanGyogyitala}");
        }
    }
}
