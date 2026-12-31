namespace Toltes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int toltottseg = 15;
            int ora = 0;
            while (toltottseg < 80)
            {
                toltottseg += 18;
                ora++;
            }
            Console.WriteLine($"{ora} óra után {toltottseg}%");
        }
    }
}
