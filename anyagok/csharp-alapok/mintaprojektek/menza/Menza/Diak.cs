namespace Menza
{
    internal class Diak
    {
        private const int EvesIdo = 3;                   // ennyi körig tart az ebéd

        public string Kod { get; }
        public int Erkezett { get; }
        public int Talca { get; private set; }
        public int Vegez { get; private set; }

        public Diak(string kod, int erkezett)
        {
            Kod = kod;
            Erkezett = erkezett;
        }

        public void Leul(int talca, int kor)
        {
            Talca = talca;
            Vegez = kor + EvesIdo;
        }
    }
}
