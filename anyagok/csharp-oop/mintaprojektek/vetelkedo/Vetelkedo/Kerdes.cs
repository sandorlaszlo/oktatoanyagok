namespace Vetelkedo
{
    internal abstract class Kerdes
    {
        public string Szoveg { get; }
        public int Pont { get; }
        public abstract string Megoldas { get; }

        public Kerdes(string szoveg, int pont)
        {
            Szoveg = szoveg;
            Pont = pont;
        }

        public abstract bool Helyes(string valasz);        // hogyan kell ellenőrizni? a leszármazott tudja

        protected virtual string Segitseg()                // alapból nincs mit mutatni
        {
            return "";
        }

        public void Kiir(int sorszam)                      // sablon: minden kérdés így jelenik meg
        {
            Console.WriteLine($"{sorszam}. {Szoveg} ({Pont} pont)");
            string segitseg = Segitseg();
            if (segitseg != "")
            {
                Console.WriteLine(segitseg);
            }
        }
    }
}
