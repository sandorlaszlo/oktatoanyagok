namespace Konyvtar
{
    // Egy könyv a könyvtár állományából: a konyvek.txt egy sora.
    // Tulajdonságok (get; set;), nem mezők: a ListBox DisplayMemberPath-ja és a DataGrid
    // oszlopai csak tulajdonságokat látnak.
    public class Konyv
    {
        public int Id { get; set; }
        public string Cim { get; set; }
        public string Szerzo { get; set; }
        public string Mufaj { get; set; }
        public int KiadasEve { get; set; }
        public int Oldalszam { get; set; }
        public int Ar { get; set; }
        public bool Kolcsonozve { get; set; }

        // Egy sor feldolgozása, pl.:
        // 1;Egri csillagok;Gárdonyi Géza;történelmi;1899;624;3990;igen
        // Ha a sor hibás, kivételt dob: kevés adat → IndexOutOfRangeException,
        // nem szám ott, ahol számnak kell lennie → FormatException.
        public Konyv(string sor)
        {
            string[] adatok = sor.Split(';');
            Id = int.Parse(adatok[0]);
            Cim = adatok[1];
            Szerzo = adatok[2];
            Mufaj = adatok[3];
            KiadasEve = int.Parse(adatok[4]);
            Oldalszam = int.Parse(adatok[5]);
            Ar = int.Parse(adatok[6]);
            Kolcsonozve = adatok[7] == "igen";
        }

        // Ezt a szöveget mutatja a ListBox (és a ComboBox), ha nincs DisplayMemberPath.
        public override string ToString()
        {
            return $"{Cim} ({Szerzo})";
        }
    }
}
