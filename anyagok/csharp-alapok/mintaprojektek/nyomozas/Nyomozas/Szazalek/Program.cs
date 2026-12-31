namespace Szazalek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KiirArany("Legyen tanulmányi kirándulás?", 21, 7);
            KiirArany("Legyen hétfőn nulladik óra?", 0, 0);
            KiirArany("Legyen büfé az udvaron?", 15, 3);
        }

        static void KiirArany(string kerdes, int igen, int nem)
        {
            int szazalek = igen * 100 / (igen + nem);
            Console.WriteLine($"{kerdes} {szazalek}% igen");
        }
    }
}
