using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Konyvtar
{
    public class Konyv : Ertesito
    {
        // field: a tulajdonság mögötti mező, a fordító hozza létre (C# 14, .NET 10)
        public int Id { get; set => Beallit(ref field, value); }
        public string LeltariSzam { get; set => Beallit(ref field, value); } = "";   // K- és négy számjegy, egyedi
        public string Cim { get; set => Beallit(ref field, value); } = "";
        public string Szerzo { get; set => Beallit(ref field, value); } = "";
        public string? Mufaj { get; set => Beallit(ref field, value); }
        public int KiadasEve { get; set => Beallit(ref field, value); } = DateTime.Today.Year;
        public decimal Ar { get; set => Beallit(ref field, value); }
        public DateTime Beszerezve { get; set => Beallit(ref field, value); } = DateTime.Today;

        // Ettől a két gomb láthatósága is függ, ezért róluk is szólni kell
        public bool Kolcsonozve
        {
            get;
            set
            {
                if (Beallit(ref field, value))
                {
                    Valtozott(nameof(KolcsonzesLathato));
                    Valtozott(nameof(VisszahozasLathato));
                }
            }
        }

        public string? Megjegyzes { get; set => Beallit(ref field, value); }

        // A kép bájtjai Base64 szövegként; a BoritoKep és a VanBorito ebből adódik
        public string? Borito
        {
            get;
            set
            {
                if (Beallit(ref field, value))
                {
                    Valtozott(nameof(BoritoKep));
                    Valtozott(nameof(VanBorito));
                }
            }
        }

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
                Megjegyzes = Megjegyzes,
                Borito = Borito
            };
        }

        // ---------- Számított tulajdonságok a felülethez ----------

        [JsonIgnore]
        public Visibility KolcsonzesLathato
        {
            get
            {
                return Kolcsonozve ? Visibility.Collapsed : Visibility.Visible;
            }
        }

        [JsonIgnore]
        public Visibility VisszahozasLathato
        {
            get
            {
                return Kolcsonozve ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        [JsonIgnore]
        public bool VanBorito
        {
            get
            {
                return !string.IsNullOrEmpty(Borito);
            }
        }

        [JsonIgnore]
        public BitmapImage? BoritoKep
        {
            get
            {
                if (string.IsNullOrEmpty(Borito))
                {
                    return null;
                }
                return KepBetoltes(Convert.FromBase64String(Borito));
            }
        }

        // Bájtokból kép; ha a bájtok nem képet írnak le, kivétel
        public static BitmapImage KepBetoltes(byte[] adat)
        {
            BitmapImage kep = new BitmapImage();
            kep.BeginInit();
            kep.CacheOption = BitmapCacheOption.OnLoad;
            kep.StreamSource = new MemoryStream(adat);
            kep.EndInit();
            return kep;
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

        public static void Mentes(string fajlnev, IEnumerable<Konyv> konyvek)
        {
            File.WriteAllText(fajlnev, JsonSerializer.Serialize(konyvek, Opciok));
        }
    }
}
