namespace EdzesNaplo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Naplo naplo = new Naplo();
            char valasz;
            do
            {
                Console.Clear();
                Console.WriteLine("1 – új edzés   2 – napló   3 – összesítés   0 – kilépés");
                valasz = Console.ReadKey(true).KeyChar;
                try
                {
                    switch (valasz)
                    {
                        case '1':
                            Edzes uj = Beker();
                            naplo.Felvesz(uj);
                            Console.WriteLine($"Felvéve: {uj}");
                            break;
                        case '2':
                            foreach (Edzes e in naplo.Edzesek())
                            {
                                Console.WriteLine(e);
                            }
                            break;
                        case '3':
                            Console.WriteLine($"{naplo.OsszPerc} perc, {naplo.OsszKaloria} kcal, futva {naplo.FutottKm:F1} km");
                            Console.WriteLine($"A legkeményebb: {naplo.Legtobb()?.Nev ?? "még nincs edzés"}");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Számot kérek.");
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine(e.Message);
                }
                if (valasz != '0')
                {
                    Console.ReadKey(true);
                }
            } while (valasz != '0');
        }

        static Edzes Beker()                         // a visszatérési típus az ős: bármelyik leszármazott lehet
        {
            string fajta = Szoveg("Fajta (f – futás, h – hegyi futás, u – úszás, e – erősítés, más: egyéb): ");
            int perc = int.Parse(Szoveg("Hány perc? "));
            switch (fajta)
            {
                case "f": return new Futas(perc, double.Parse(Szoveg("Hány km? ")));
                case "h": return new HegyiFutas(perc, double.Parse(Szoveg("Hány km? ")), int.Parse(Szoveg("Emelkedő (m): ")));
                case "u": return new Uszas(perc, int.Parse(Szoveg("Hány hossz? ")));
                case "e": return new Erosites(perc, int.Parse(Szoveg("Hány sorozat? ")));
                default: return new Edzes(fajta, perc);
            }
        }

        static string Szoveg(string kerdes)
        {
            Console.Write(kerdes);
            return Console.ReadLine() ?? "";
        }
    }
}
