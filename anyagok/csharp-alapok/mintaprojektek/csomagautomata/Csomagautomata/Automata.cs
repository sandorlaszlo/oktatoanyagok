namespace Csomagautomata
{
    internal class Automata
    {
        string[] rekeszek;                          // a csomag kódja, vagy üres szöveg

        public Automata(int db)
        {
            if (db < 1)
            {
                throw new ArgumentException("Legalább egy rekesz kell.");
            }
            rekeszek = new string[db];
            Array.Fill(rekeszek, "");               // minden elem legyen üres szöveg
        }

        public int Betesz(string kod)
        {
            if (kod.Length != 4)
            {
                throw new ArgumentException("A kód pontosan négy karakter.");
            }
            if (Array.IndexOf(rekeszek, kod) != -1)
            {
                throw new InvalidOperationException("Ezzel a kóddal már van bent csomag.");
            }
            int hely = Array.IndexOf(rekeszek, "");
            if (hely == -1)
            {
                throw new InvalidOperationException("Minden rekesz foglalt.");
            }
            rekeszek[hely] = kod;
            return hely + 1;
        }

        public int Kivesz(string kod)
        {
            int hely = kod == "" ? -1 : Array.IndexOf(rekeszek, kod);
            if (hely == -1)
            {
                throw new ArgumentException("Nincs csomag ezzel a kóddal.");
            }
            rekeszek[hely] = "";
            return hely + 1;
        }

        public override string ToString()
        {
            string s = "";
            foreach (string r in rekeszek)
            {
                s += r == "" ? "[ ]" : "[#]";
            }
            return s;
        }
    }
}
