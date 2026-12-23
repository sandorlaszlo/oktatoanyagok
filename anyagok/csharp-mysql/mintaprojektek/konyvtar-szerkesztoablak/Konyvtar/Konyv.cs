using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Konyvtar
{
    public class Konyv
    {
        public int Id { get; set; }
        public string LeltariSzam { get; set; } = "";   // K- és négy számjegy, egyedi
        public string Cim { get; set; } = "";
        public string Szerzo { get; set; } = "";
        public string? Mufaj { get; set; }              // null: még nincs besorolva
        public int KiadasEve { get; set; } = DateTime.Today.Year;
        public decimal Ar { get; set; }
        public DateTime Beszerezve { get; set; } = DateTime.Today;
        public bool Kolcsonozve { get; set; }
        public string? Megjegyzes { get; set; }         // null: nincs megjegyzés

        // Új objektum ugyanezekkel az értékekkel: ezt szerkeszti az ablak
        public Konyv Masolat()
        {
            return new Konyv()
            {
                Id = Id,
                LeltariSzam = LeltariSzam,
                Cim = Cim,
                Szerzo = Szerzo,
                Mufaj = Mufaj,
                KiadasEve = KiadasEve,
                Ar = Ar,
                Beszerezve = Beszerezve,
                Kolcsonozve = Kolcsonozve,
                Megjegyzes = Megjegyzes
            };
        }

        // ---------- Fájl ----------

        // JsonSerializerOptions.Web: camelCase nevek, a kis- és nagybetű a beolvasáskor nem számít
        private static readonly JsonSerializerOptions Opciok = new JsonSerializerOptions(JsonSerializerOptions.Web)
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   // á, nem \u00E1
        };

        public static List<Konyv> Betoltes(string fajlnev)
        {
            string json = File.ReadAllText(fajlnev);
            return JsonSerializer.Deserialize<List<Konyv>>(json, Opciok) ?? new List<Konyv>();
        }

        public static void Mentes(string fajlnev, List<Konyv> konyvek)
        {
            File.WriteAllText(fajlnev, JsonSerializer.Serialize(konyvek, Opciok));
        }
    }
}
