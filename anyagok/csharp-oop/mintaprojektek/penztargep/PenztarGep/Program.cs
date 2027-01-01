namespace PenztarGep
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Penztar penztar = new Penztar();
            penztar.Beolvas("könyv", 4490);
            penztar.Beolvas("füzet", 389);
            penztar.Beolvas("tolltartó", 2799);

            List<IFizetoeszkoz> zseb = new List<IFizetoeszkoz>
            {
                new Keszpenz(4000),
                new Bankkartya(3000),
                new Ajandekkartya(5000)
            };

            while (penztar.Fizetendo > 0)
            {
                Console.WriteLine($"Fizetendő: {penztar.Fizetendo:N0} Ft");
                for (int i = 0; i < zseb.Count; i++)
                {
                    Console.WriteLine($"  {i + 1} – {zseb[i].Nev}");
                }
                Console.Write("Mivel fizetsz? ");
                if (!int.TryParse(Console.ReadLine(), out int n) || n < 1 || n > zseb.Count)
                {
                    Console.WriteLine("Nincs ilyen lehetőség.");
                    continue;
                }
                int levont = penztar.Fizet(zseb[n - 1]);
                Console.WriteLine(levont == 0 ? "Sikertelen, próbáld mással!" : $"Elfogadva: {levont:N0} Ft");
            }
            Console.WriteLine("Köszönjük a vásárlást!");

            foreach (IFizetoeszkoz f in zseb)
            {
                if (f is Ajandekkartya kartya && kartya.Naplo.Count > 0)
                {
                    Console.WriteLine($"{kartya.Kod} naplója: {string.Join(", ", kartya.Naplo)}");
                }
            }
        }
    }
}
