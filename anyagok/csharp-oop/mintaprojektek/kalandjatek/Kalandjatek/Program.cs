namespace Kalandjatek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Hogy hívnak, kalandor? ");
            string nev = (Console.ReadLine() ?? "").Trim();
            Jatek jatek = new Jatek(new Hos(nev == "" ? "Névtelen" : nev, 30), new Palya(), new IgaziKocka());

            Console.WriteLine("Hozd el a barlangból a Holdkövet, és térj vissza vele a táborba!");
            Console.WriteLine(jatek.Vegrehajt("segítség"));
            Console.WriteLine(jatek.Vegrehajt("nézd"));
            while (jatek.Allapot == Allapot.Fut)
            {
                Console.Write("\n> ");
                string sor = Console.ReadLine() ?? "kilépés";
                Console.WriteLine(jatek.Vegrehajt(sor));
            }
        }
    }
}
