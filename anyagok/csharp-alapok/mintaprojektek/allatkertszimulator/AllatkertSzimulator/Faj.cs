namespace AllatkertSzimulator
{
    internal class Faj
    {
        public string Nev { get; }
        public Taplalek Taplalek { get; }
        public int NapiAdag { get; }
        public int Ar { get; }
        public int Vonzero { get; }

        public Faj(string sor)
        {
            string[] adat = sor.Split(';');
            Nev = adat[0];
            Taplalek = Enum.Parse<Taplalek>(adat[1]);
            NapiAdag = int.Parse(adat[2]);
            Ar = int.Parse(adat[3]);
            Vonzero = int.Parse(adat[4]);
        }

        public static Dictionary<string, Faj> Beolvas(string fajlnev)
        {
            Dictionary<string, Faj> fajok = new Dictionary<string, Faj>();
            using StreamReader sr = new StreamReader(fajlnev);
            sr.ReadLine();                                        // fejléc
            while (!sr.EndOfStream)
            {
                Faj f = new Faj(sr.ReadLine() ?? "");
                fajok.Add(f.Nev, f);
            }
            return fajok;
        }
    }
}
