namespace Kartyabolt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bolt bolt = new Bolt();
            char valasz;
            do
            {
                Console.Clear();
                Console.WriteLine("1 – új kártya   2 – fizetés   3 – napló   4 – összes kártya   0 – kilépés");
                valasz = Console.ReadKey(true).KeyChar;
                try
                {
                    switch (valasz)
                    {
                        case '1':
                            string osszeg = Beker("Összeg (üres: 10 000 Ft): ");
                            Ajandekkartya uj = osszeg == "" ? new Ajandekkartya() : new Ajandekkartya(int.Parse(osszeg));
                            bolt.Elad(uj);
                            Console.WriteLine($"Kész: {uj}");
                            break;
                        case '2':
                            Ajandekkartya kartya = bolt.Keres(Beker("Kártya kódja: "));
                            kartya.Fizet(int.Parse(Beker("Fizetendő: ")));
                            Console.WriteLine($"Rendben. {kartya}");
                            break;
                        case '3':
                            foreach (string sor in bolt.Keres(Beker("Kártya kódja: ")).Naplo())
                            {
                                Console.WriteLine($"  {sor}");
                            }
                            break;
                        case '4':
                            foreach (Ajandekkartya k in bolt.Kartyak())
                            {
                                Console.WriteLine(k);
                            }
                            Console.WriteLine($"Összesen {bolt.Osszegyenleg:N0} Ft van a kártyákon.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Egész számot kérek.");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Nem sikerült: {e.Message}");
                }
                if (valasz != '0')
                {
                    Console.ReadKey(true);
                }
            } while (valasz != '0');
        }

        static string Beker(string kerdes)
        {
            Console.Write(kerdes);
            return Console.ReadLine() ?? "";
        }
    }
}
