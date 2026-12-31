namespace Kitalalos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random veletlen = new Random();
            int gondolt = veletlen.Next(1, 1001);
            Console.Write("Melyik számra gondoltam 1 és 1000 között? ");
            int tipp = int.Parse(Console.ReadLine());
            Console.WriteLine(tipp == gondolt ? "Elsőre! Hogy csináltad?" : $"Nem, a szám {gondolt} volt.");
        }
    }
}
