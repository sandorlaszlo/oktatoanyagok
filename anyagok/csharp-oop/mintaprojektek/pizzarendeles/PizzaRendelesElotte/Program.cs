namespace PizzaRendelesElotte
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> pizzak = new List<int>();
            List<int> meretek = new List<int>();
            Console.WriteLine("1 – Margherita, 2 200 Ft");
            Console.WriteLine("2 – Sonkás, 2 600 Ft");
            Console.WriteLine("3 – Négysajtos, 2 900 Ft");
            int p = Szam("Pizza (0: kész): ");
            while (p != 0)
            {
                pizzak.Add(p);
                meretek.Add(Szam("Méret (1: 32 cm, 2: 45 cm): "));
                p = Szam("Pizza (0: kész): ");
            }
            int k = Szam("Kedvezmény (0: nincs, 1: diák, 2: 4-ből 1 ingyen, 3: boldog óra): ");

            int osszeg = 0;
            for (int i = 0; i < pizzak.Count; i++)
            {
                int ar = 0;
                string nev = "";
                if (pizzak[i] == 1) { ar = 2200; nev = "Margherita"; }
                else if (pizzak[i] == 2) { ar = 2600; nev = "Sonkás"; }
                else if (pizzak[i] == 3) { ar = 2900; nev = "Négysajtos"; }
                if (meretek[i] == 2) { ar = ar * 3 / 2; }
                Console.WriteLine($"{nev + (meretek[i] == 2 ? " 45 cm" : " 32 cm"),-22}{ar,8:N0} Ft");
                osszeg += ar;
            }

            int levonas = 0;
            if (k == 1) { levonas = osszeg / 10; }
            else if (k == 2 && pizzak.Count >= 4)
            {
                int min = int.MaxValue;
                for (int i = 0; i < pizzak.Count; i++)
                {
                    int ar = 0;
                    if (pizzak[i] == 1) { ar = 2200; }
                    else if (pizzak[i] == 2) { ar = 2600; }
                    else if (pizzak[i] == 3) { ar = 2900; }
                    if (meretek[i] == 2) { ar = ar * 3 / 2; }
                    if (ar < min) { min = ar; }
                }
                levonas = min;
            }
            else if (k == 3 && DateTime.Now.Hour >= 14 && DateTime.Now.Hour < 16) { levonas = osszeg / 5; }
            if (levonas > 0) { Console.WriteLine($"{"Kedvezmény",-22}{-levonas,8:N0} Ft"); }
            osszeg -= levonas;
            if (osszeg < 6000)
            {
                Console.WriteLine($"{"Kiszállítás",-22}{800,8:N0} Ft");
                osszeg += 800;
            }
            Console.WriteLine($"{"Fizetendő",-22}{osszeg,8:N0} Ft");
        }

        static int Szam(string kerdes)
        {
            Console.Write(kerdes);
            return int.TryParse(Console.ReadLine(), out int sz) ? sz : 0;
        }
    }
}
