using System.Text.Json.Serialization;

namespace Konyvtar
{
    // A konyvtar.json gyökere: egy objektum, benne két lista.
    // (Nem lehet Konyvtar a neve, mert az a névtér neve: a WPF generált kódjában ütközne.)
    // A JSON-hoz kell egy paraméter nélküli konstruktor (itt az alapértelmezett),
    // és nyilvános tulajdonságok { get; set; }.
    public class KonyvtarAdatok
    {
        public List<Olvaso> Olvasok { get; set; } = new List<Olvaso>();
        public List<Konyv> Konyvek { get; set; } = new List<Konyv>();
    }

    public class Olvaso
    {
        public int Id { get; set; }
        public string Nev { get; set; } = "";
        public string Osztaly { get; set; } = "";

        public override string ToString()
        {
            return $"{Nev} ({Osztaly})";
        }
    }

    public class Konyv
    {
        public int Id { get; set; }
        public string Cim { get; set; } = "";
        public string Szerzo { get; set; } = "";
        public string Mufaj { get; set; } = "";
        public int KiadasEve { get; set; }
        public int Oldalszam { get; set; }
        public int Ar { get; set; }

        // Beágyazott adat: a könyv kölcsönzései (a JSON-ban egy tömb a könyvön belül).
        public List<Kolcsonzes> Kolcsonzesek { get; set; } = new List<Kolcsonzes>();

        // Számított tulajdonság: a kölcsönzésekből adódik, ezért nem mentjük a fájlba.
        [JsonIgnore]
        public bool Kolcsonozve
        {
            get
            {
                foreach (Kolcsonzes k in Kolcsonzesek)
                {
                    if (k.Visszahozva == null)
                    {
                        return true;   // van le nem zárt kölcsönzés
                    }
                }
                return false;
            }
        }

        public override string ToString()
        {
            return $"{Cim} ({Szerzo})";
        }
    }

    public class Kolcsonzes
    {
        public int OlvasoId { get; set; }
        public DateTime Kiadva { get; set; }
        public DateTime? Visszahozva { get; set; }   // null: még nincs visszahozva
    }
}
