namespace KempingFoglalas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kemping kemping = new Kemping("Nádas Kemping");
            kemping.UjParcella(Tipus.Sator, 4200);
            kemping.UjParcella(Tipus.Sator, 4200);
            kemping.UjParcella(Tipus.Lakokocsi, 6900);
            kemping.UjParcella(Tipus.Fahaz, 15500);

            char valasz;
            do
            {
                Console.Clear();
                Console.WriteLine($"=== {kemping.Nev} ===");
                Console.WriteLine("1 – parcellák   2 – érkezés   3 – távozás   0 – kilépés");
                valasz = Console.ReadKey(true).KeyChar;
                try
                {
                    switch (valasz)
                    {
                        case '1':
                            foreach (Parcella p in kemping.Parcellak())
                            {
                                Console.WriteLine(p);
                            }
                            break;
                        case '2':
                            Erkezes(kemping);
                            break;
                        case '3':
                            int fizetendo = kemping.Tavozik(int.Parse(Beker("Parcella száma: ")));
                            Console.WriteLine($"Fizetendő: {fizetendo:N0} Ft. Jó utat!");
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

        static void Erkezes(Kemping kemping)
        {
            string szoveg = Beker($"Típus ({string.Join(", ", Enum.GetNames<Tipus>())}): ");
            if (!Enum.TryParse(szoveg, true, out Tipus tipus))
            {
                throw new ArgumentException("Nincs ilyen típus.");
            }
            Vendeg vendeg = new Vendeg(Beker("Név: "), Beker("Telefon: "));
            int ejszakak = int.Parse(Beker("Hány éjszaka: "));
            Parcella p = kemping.Erkezik(vendeg, tipus, ejszakak);
            Console.WriteLine($"A parcella száma: {p.Szam}. Kellemes pihenést, {vendeg.Nev}!");
        }

        static string Beker(string kerdes)
        {
            Console.Write(kerdes);
            return Console.ReadLine() ?? "";
        }
    }
}
