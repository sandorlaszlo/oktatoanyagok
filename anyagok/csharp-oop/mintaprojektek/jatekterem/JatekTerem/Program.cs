namespace JatekTerem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ranglista<FlipperEredmeny> flipper = new Ranglista<FlipperEredmeny>("Flipper", 3);
            Ranglista<PalyaEredmeny> palya = new Ranglista<PalyaEredmeny>("Ügyességi pálya", 3);

            Console.WriteLine("1 – flipper, 2 – pálya, 3 – ranglisták, 0 – kilépés");
            string valasz = Beker("> ");
            while (valasz != "0")
            {
                if (valasz == "1")
                {
                    string nev = Beker("Név: ");
                    if (int.TryParse(Beker("Pont: "), out int pont))
                    {
                        Hirdet(flipper.Felvesz(new FlipperEredmeny(nev, pont)));
                    }
                    else { Console.WriteLine("Ez nem egész szám."); }
                }
                else if (valasz == "2")
                {
                    string nev = Beker("Név: ");
                    if (double.TryParse(Beker("Idő (mp): "), out double ido))
                    {
                        Hirdet(palya.Felvesz(new PalyaEredmeny(nev, ido)));
                    }
                    else { Console.WriteLine("Ez nem szám."); }
                }
                else if (valasz == "3")
                {
                    Kiir(flipper);
                    Kiir(palya);
                }
                valasz = Beker("> ");
            }
        }

        static void Kiir<T>(Ranglista<T> lista) where T : IComparable<T>      // egy metódus, mindkét listához
        {
            Console.WriteLine($"=== {lista.Cim} ===");
            for (int i = 0; i < lista.Sorok.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {lista.Sorok[i]}");
            }
        }

        static void Hirdet(int helyezes)
        {
            Console.WriteLine(helyezes == 0 ? "Ez most nem fért fel a listára." : $"Gratulálunk, {helyezes}. hely!");
        }

        static string Beker(string szoveg)
        {
            Console.Write(szoveg);
            return (Console.ReadLine() ?? "").Trim();
        }
    }
}
