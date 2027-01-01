namespace KempingFoglalas
{
    internal class Vendeg
    {
        public string Nev { get; }
        public string Telefon { get; }

        public Vendeg(string nev, string telefon)
        {
            if (nev.Trim() == "")
            {
                throw new ArgumentException("Hiányzik a vendég neve.");
            }
            Nev = nev.Trim();
            Telefon = telefon.Trim();
        }
    }
}
