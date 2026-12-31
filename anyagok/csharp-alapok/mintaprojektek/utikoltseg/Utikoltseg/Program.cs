namespace Utikoltseg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Adatok bekérése
            Console.WriteLine("=== ÚTIKÖLTSÉG ===");
            Console.Write("Távolság egy irányban (km): ");
            int tavolsag = int.Parse(Console.ReadLine());
            Console.Write("Fogyasztás (l/100 km): ");
            double fogyasztas = double.Parse(Console.ReadLine());
            Console.Write("Üzemanyag ára (Ft/l): ");
            double literAr = double.Parse(Console.ReadLine());
            Console.Write("Utasok száma: ");
            int utas = int.Parse(Console.ReadLine());
            Console.Write("Átlagsebesség (km/h): ");
            int sebesseg = int.Parse(Console.ReadLine());

            // Számítás: oda-vissza út
            int osszesKm = tavolsag * 2;
            double liter = osszesKm / 100.0 * fogyasztas;      // 100.0: így nem egészosztás
            double koltseg = liter * literAr;
            int fejenkent = (int)Math.Ceiling(koltseg / utas); // felfelé, hogy kijöjjön a teljes ár

            // Menetidő percben, majd óra és perc
            int percek = (int)Math.Round((double)osszesKm / sebesseg * 60);
            int ora = percek / 60;
            int perc = percek % 60;

            // Kiírás
            Console.WriteLine();
            Console.WriteLine($"{"Összes út:",-14}{osszesKm,10:N0} km");
            Console.WriteLine($"{"Üzemanyag:",-14}{liter,10:F1} l");
            Console.WriteLine($"{"Költség:",-14}{koltseg,10:N0} Ft");
            Console.WriteLine($"{"Fejenként:",-14}{fejenkent,10:N0} Ft");
            Console.WriteLine($"{"Menetidő:",-14}{ora,7}:{perc:D2} óra");
        }
    }
}
