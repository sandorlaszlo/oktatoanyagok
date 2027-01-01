namespace OkosOtthon
{
    internal class Eszkoz
    {
        public string Nev { get; }
        public string Helyiseg { get; }
        public bool Bekapcsolva { get; private set; }
        public int Fogyasztas { get; protected set; }                 // watt, ha be van kapcsolva
        public int Jelenlegi => Bekapcsolva ? Fogyasztas : 0;

        protected Eszkoz(string nev, string helyiseg, int fogyasztas)  // csak a leszármazottak hívhatják
        {
            if (nev.Trim() == "")
            {
                throw new ArgumentException("Az eszköznek név kell.");
            }
            Nev = nev.Trim();
            Helyiseg = helyiseg;
            Fogyasztas = fogyasztas;
        }

        public void Kapcsol()
        {
            Bekapcsolva = !Bekapcsolva;
        }

        public override string ToString()
        {
            return $"{(Bekapcsolva ? "[be]" : "[ki]")} {Nev,-12}{Helyiseg,-10}{Jelenlegi,5} W";
        }
    }
}
