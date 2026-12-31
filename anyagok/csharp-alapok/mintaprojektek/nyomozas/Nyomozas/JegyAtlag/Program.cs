namespace JegyAtlag
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int osszeg = 5 + 4 + 4;
            int db = 3;
            double atlag = osszeg / db;
            Console.WriteLine($"Átlag: {atlag:F2}");
        }
    }
}
