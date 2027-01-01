namespace Vetelkedo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Jatek jatek = new Jatek();
            jatek.Felvesz(new ValasztosKerdes("Melyik a legnagyobb bolygó?", 1, new string[] { "Szaturnusz", "Jupiter", "Neptunusz" }, 1));
            jatek.Felvesz(new IgazHamisKerdes("A pók rovar.", 1, false));
            jatek.Felvesz(new BecslosKerdes("Hány oldala van egy dobókockának?", 1, 6, 0));
            jatek.Felvesz(new BecslosKerdes("Hány méter magas a Mont Blanc?", 3, 4806, 300));
            jatek.Lejatszik();
            Console.WriteLine($"Eredmény: {jatek.Pont} / {jatek.Elerheto} pont");
        }
    }
}
