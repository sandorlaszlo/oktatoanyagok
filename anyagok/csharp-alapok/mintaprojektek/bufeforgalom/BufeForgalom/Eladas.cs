namespace BufeForgalom
{
    internal class Eladas
    {
        public string Nap { get; }
        public string Aru { get; }
        public int Db { get; }
        public int Ar { get; }
        public int Bevetel => Db * Ar;

        public Eladas(string sor)
        {
            string[] adat = sor.Split(';');
            Nap = adat[0];
            Aru = adat[1];
            Db = int.Parse(adat[2]);
            Ar = int.Parse(adat[3]);
        }
    }
}
