namespace MadarGyuruzes
{
    internal class Befogas
    {
        public string Gyuru { get; }
        public string Faj { get; }
        public DateTime Datum { get; }
        public double Tomeg { get; }
        public int Szarny { get; }
        public bool Visszafogas { get; }

        public double Kondicio => Tomeg / Szarny * 100;

        public Befogas(string sor)
        {
            string[] adat = sor.Split(';');
            Gyuru = adat[0];
            Faj = adat[1];
            Datum = DateTime.Parse(adat[2]);
            Tomeg = double.Parse(adat[3]);
            Szarny = int.Parse(adat[4]);
            Visszafogas = adat[5] == "1";            // a bool.Parse a 0-t és az 1-et nem érti
        }
    }
}
