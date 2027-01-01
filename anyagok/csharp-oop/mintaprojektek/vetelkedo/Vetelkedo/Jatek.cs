namespace Vetelkedo
{
    internal class Jatek
    {
        private readonly List<Kerdes> _kerdesek = new List<Kerdes>();

        public int Pont { get; private set; }

        public int Elerheto
        {
            get
            {
                int osszeg = 0;
                foreach (Kerdes k in _kerdesek)
                {
                    osszeg += k.Pont;
                }
                return osszeg;
            }
        }

        public void Felvesz(Kerdes k)
        {
            _kerdesek.Add(k);
        }

        public void Lejatszik()
        {
            Pont = 0;
            for (int i = 0; i < _kerdesek.Count; i++)
            {
                Kerdes k = _kerdesek[i];
                k.Kiir(i + 1);
                Console.Write("> ");
                string valasz = Console.ReadLine() ?? "";
                if (k.Helyes(valasz))
                {
                    Pont += k.Pont;
                    Console.WriteLine("Helyes!\n");
                }
                else
                {
                    Console.WriteLine($"Nem talált. A megoldás: {k.Megoldas}\n");
                }
            }
        }
    }
}
