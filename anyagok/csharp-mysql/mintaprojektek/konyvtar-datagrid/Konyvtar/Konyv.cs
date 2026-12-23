using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;

namespace Konyvtar
{
    // Egy könyv: a konyvek.json egy eleme. A kötés csak nyilvános tulajdonságot lát, mezőt nem.
    public class Konyv
    {
        public int Id { get; set; }
        public string Cim { get; set; } = "";
        public string Szerzo { get; set; } = "";
        public string? Mufaj { get; set; }              // null: még nincs besorolva
        public int KiadasEve { get; set; } = DateTime.Today.Year;
        public decimal Ar { get; set; }
        public DateTime Beszerezve { get; set; } = DateTime.Today;
        public bool Kolcsonozve { get; set; }
        public string? Megjegyzes { get; set; }         // null: nincs megjegyzés

        // ---------- Számított tulajdonságok a DataGridhez (a fájlba nem kerülnek) ----------

        // Kölcsönözni csak azt lehet, ami a polcon van…
        [JsonIgnore]
        public Visibility KolcsonzesLathato
        {
            get
            {
                return Kolcsonozve ? Visibility.Collapsed : Visibility.Visible;
            }
        }

        // …visszahozni pedig csak azt, ami kint van
        [JsonIgnore]
        public Visibility VisszahozasLathato
        {
            get
            {
                return Kolcsonozve ? Visibility.Visible : Visibility.Collapsed;
            }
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
