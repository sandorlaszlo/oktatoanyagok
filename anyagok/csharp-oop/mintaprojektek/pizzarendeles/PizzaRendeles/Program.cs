namespace PizzaRendeles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Pizza> etlap = new List<Pizza> { new Pizza("Margherita", 2200), new Pizza("Sonkás", 2600), new Pizza("Négysajtos", 2900) };
            List<IKedvezmeny> kedvezmenyek = new List<IKedvezmeny>
            {
                new NincsKedvezmeny(), new DiakKedvezmeny(), new NegybolEgyIngyen(), new BoldogOra(new RendszerOra())
            };

            for (int i = 0; i < etlap.Count; i++)
            {
                Console.WriteLine($"{i + 1} – {etlap[i].Nev}, {etlap[i].Alapar:N0} Ft");
            }
            Rendeles rendeles = new Rendeles();
            int p = Szam("Pizza (0: kész): ", 0, etlap.Count);
            while (p != 0)
            {
                int m = Szam("Méret (1: 32 cm, 2: 45 cm): ", 1, 2);
                rendeles.Felvesz(new Tetel(etlap[p - 1], m == 2 ? Meret.Csaladi : Meret.Normal));
                p = Szam("Pizza (0: kész): ", 0, etlap.Count);
            }
            rendeles.Kedvezmeny = kedvezmenyek[Szam(Kerdes(kedvezmenyek), 0, kedvezmenyek.Count - 1)];

            Console.Write(new Blokk(rendeles).Szoveg());
        }

        static string Kerdes(List<IKedvezmeny> lista)    // a kérdés magától bővül az új kedvezménnyel
        {
            List<string> reszek = new List<string>();
            for (int i = 0; i < lista.Count; i++)
            {
                reszek.Add($"{i}: {lista[i].Nev}");
            }
            return $"Kedvezmény ({string.Join(", ", reszek)}): ";
        }

        static int Szam(string kerdes, int min, int max)
        {
            Console.Write(kerdes);
            int sz;
            while (!int.TryParse(Console.ReadLine(), out sz) || sz < min || sz > max)
            {
                Console.Write($"{min} és {max} közötti számot kérek: ");
            }
            return sz;
        }
    }
}
