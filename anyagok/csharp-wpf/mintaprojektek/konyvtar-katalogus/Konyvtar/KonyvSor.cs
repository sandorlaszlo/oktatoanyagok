namespace Konyvtar
{
    // Egy sor a DataGridben: csak azok az adatok, amelyeket mutatni akarunk.
    // Az Id-ből a kijelöléskor visszakereshető az eredeti Konyv objektum.
    public class KonyvSor
    {
        public int Id { get; }
        public string Cim { get; }
        public string Szerzo { get; }
        public string Mufaj { get; }
        public int Kiadas { get; }
        public int Ar { get; }
        public string Allapot { get; }

        public KonyvSor(Konyv k)
        {
            Id = k.Id;
            Cim = k.Cim;
            Szerzo = k.Szerzo;
            Mufaj = k.Mufaj;
            Kiadas = k.KiadasEve;
            Ar = k.Ar;
            Allapot = k.Kolcsonozve ? "kölcsönözve" : "a polcon";
        }
    }
}
