namespace Leghidegebb
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int legkisebb = 0;
            for (int i = 1; i <= 4; i++)
            {
                Console.Write($"{i}. mérés: ");
                int fok = int.Parse(Console.ReadLine());
                if (fok < legkisebb)
                {
                    legkisebb = fok;
                }
            }
            Console.WriteLine($"Leghidegebb: {legkisebb} °C");
        }
    }
}
