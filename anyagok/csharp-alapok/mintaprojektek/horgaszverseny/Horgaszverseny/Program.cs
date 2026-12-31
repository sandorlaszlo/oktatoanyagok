namespace Horgaszverseny
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int DOBASOK = 6;          // ennyiszer dob be mindenki
            const int KAPAS_ESELY = 45;     // százalék

            Random veletlen = new Random();

            Console.WriteLine("=== HORGÁSZVERSENY ===");
            Console.Write("Versenyzők száma: ");
            int versenyzok = int.Parse(Console.ReadLine());
            Console.WriteLine();

            double legtobb = -1;            // a legjobb összsúly
            int gyoztes = 0;
            double legnagyobbHal = 0;

            for (int v = 1; v <= versenyzok; v++)
            {
                double osszsuly = 0;
                int halak = 0;
                Console.Write($"{v}. versenyző: ");

                for (int d = 1; d <= DOBASOK; d++)
                {
                    if (veletlen.Next(100) < KAPAS_ESELY)
                    {
                        double hal = veletlen.Next(3, 61) / 10.0;     // 0,3 – 6,0 kg
                        halak++;
                        osszsuly += hal;
                        if (hal > legnagyobbHal)
                        {
                            legnagyobbHal = hal;
                        }
                        Console.Write($"{hal,5:F1}");
                    }
                    else
                    {
                        Console.Write("    -");
                    }
                }
                Console.WriteLine($"   | {halak} hal, {osszsuly:F1} kg");

                if (osszsuly > legtobb)
                {
                    legtobb = osszsuly;
                    gyoztes = v;
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Győztes: {gyoztes}. versenyző, {legtobb:F1} kg");
            Console.WriteLine($"A nap hala: {legnagyobbHal:F1} kg");
        }
    }
}
