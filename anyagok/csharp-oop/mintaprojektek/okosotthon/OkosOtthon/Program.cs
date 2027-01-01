namespace OkosOtthon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lampa csillar = new Lampa("Csillár", "nappali", 60);
            Termosztat futes = new Termosztat("Fűtés", "nappali");
            Porszivo robi = new Porszivo("Robi", "előszoba");

            OtthonKozpont otthon = new OtthonKozpont();
            otthon.Felvesz(csillar);
            otthon.Felvesz(futes);
            otthon.Felvesz(robi);
            otthon.Felvesz(new Lampa("Olvasólámpa", "háló", 12));

            char valasz;
            do
            {
                Console.Clear();
                Console.WriteLine("1 – állapot   2 – kapcsolás   3 – csillár fényereje   4 – fűtés   5 – porszívózás   6 – mindent ki   0 – kilépés");
                valasz = Console.ReadKey(true).KeyChar;
                try
                {
                    switch (valasz)
                    {
                        case '1':
                            foreach (Eszkoz e in otthon.Eszkozok())
                            {
                                Console.WriteLine(e);
                            }
                            Console.WriteLine($"Összes fogyasztás: {otthon.Fogyasztas} W");
                            break;
                        case '2':
                            Eszkoz eszkoz = otthon.Keres(Beker("Eszköz neve: "));
                            eszkoz.Kapcsol();
                            Console.WriteLine(eszkoz);
                            break;
                        case '3':
                            csillar.Fenyerore(int.Parse(Beker("Fényerő (%): ")));
                            break;
                        case '4':
                            futes.Beallit(double.Parse(Beker("Hány fok legyen? ")));
                            break;
                        case '5':
                            robi.Takarit(int.Parse(Beker("Hány perc? ")));
                            Console.WriteLine($"Kész. Az akku {robi.Akku}%-on áll.");
                            break;
                        case '6':
                            Console.WriteLine($"Kikapcsolva: {otthon.MindentKi()} eszköz. Jó éjt!");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Számot kérek.");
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
