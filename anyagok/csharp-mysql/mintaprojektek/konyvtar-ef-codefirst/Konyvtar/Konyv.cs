using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Konyvtar
{
    // Entitás: a konyvek tábla egy sora
    public class Konyv
    {
        public int Id { get; set; }                     // az adatbázis adja (AUTO_INCREMENT)
        public string LeltariSzam { get; set; } = "";   // K- és négy számjegy, egyedi
        public string Cim { get; set; } = "";
        public string Szerzo { get; set; } = "";
        public string? Isbn { get; set; }               // a második migráció adta hozzá
        public int KiadasEve { get; set; } = DateTime.Today.Year;
        public decimal Ar { get; set; }
        public DateTime Beszerezve { get; set; } = DateTime.Today;
        public bool Kolcsonozve { get; set; }
        public string? Megjegyzes { get; set; }         // null: nincs megjegyzés
        public int? MufajId { get; set; }               // idegen kulcs; null: még nincs besorolva
        public string? Borito { get; set; }             // a kép bájtjai Base64 szövegként

        // Navigációs tulajdonság: a könyv műfaja egész objektumként. Az Include tölti fel.
        public Mufaj? Mufaj { get; set; }

        // ---------- Nem oszlopok, csak a felület használja ----------

        [NotMapped]
        public string? MufajNev
        {
            get
            {
                return Mufaj?.Nev;
            }
        }

        [NotMapped]
        public Visibility KolcsonzesLathato
        {
            get
            {
                return Kolcsonozve ? Visibility.Collapsed : Visibility.Visible;
            }
        }

        [NotMapped]
        public Visibility VisszahozasLathato
        {
            get
            {
                return Kolcsonozve ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        [NotMapped]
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

        // Ezt szerkeszti az ablak. A Mufaj szándékosan kimarad: a műfajt a MufajId adja meg.
        public Konyv Masolat()
        {
            return new Konyv()
            {
                Id = Id,
                LeltariSzam = LeltariSzam,
                Cim = Cim,
                Szerzo = Szerzo,
                Isbn = Isbn,
                KiadasEve = KiadasEve,
                Ar = Ar,
                Beszerezve = Beszerezve,
                Kolcsonozve = Kolcsonozve,
                Megjegyzes = Megjegyzes,
                MufajId = MufajId,
                Borito = Borito
            };
        }

        // ---------- Adatbázis-műveletek: minden metódus saját, rövid életű contextet használ ----------

        // AsNoTracking: csak megjelenítjük, a változáskövetés felesleges
        public static List<Konyv> Betoltes()
        {
            using (KonyvtarContext db = new KonyvtarContext())
            {
                return db.Konyvek.AsNoTracking().Include(k => k.Mufaj).OrderBy(k => k.Cim).ToList();
            }
        }

        // A lekérdezés lépésenként épül, és csak a ToList() futtatja
        public static List<Konyv> Kereses(string szoveg, int? mufajId, bool csakBent)
        {
            using (KonyvtarContext db = new KonyvtarContext())
            {
                IQueryable<Konyv> lekerdezes = db.Konyvek.AsNoTracking().Include(k => k.Mufaj);
                if (!string.IsNullOrWhiteSpace(szoveg))
                {
                    string s = szoveg.Trim();
                    lekerdezes = lekerdezes.Where(k => k.Cim.Contains(s) || k.Szerzo.Contains(s));
                }
                if (mufajId != null)
                {
                    lekerdezes = lekerdezes.Where(k => k.MufajId == mufajId);
                }
                if (csakBent)
                {
                    lekerdezes = lekerdezes.Where(k => !k.Kolcsonozve);
                }
                return lekerdezes.OrderBy(k => k.Cim).ToList();
            }
        }

        // INSERT: a SaveChanges után a konyv.Id már az adatbázistól kapott érték
        public static Konyv Beszuras(Konyv konyv)
        {
            using (KonyvtarContext db = new KonyvtarContext())
            {
                db.Konyvek.Add(konyv);
                db.SaveChanges();
            }
            return EgyKonyv(konyv.Id);
        }

        // UPDATE: csak a megváltozott oszlopok
        public static Konyv Modositas(Konyv konyv)
        {
            using (KonyvtarContext db = new KonyvtarContext())
            {
                Konyv tarolt = db.Konyvek.Find(konyv.Id)
                    ?? throw new InvalidOperationException($"„{konyv.Cim}”: már nincs az adatbázisban.");
                db.Entry(tarolt).CurrentValues.SetValues(konyv);    // a Mufaj navigációt nem másolja
                db.SaveChanges();
            }
            return EgyKonyv(konyv.Id);
        }

        // DELETE betöltés nélkül
        public static void Torles(Konyv konyv)
        {
            using (KonyvtarContext db = new KonyvtarContext())
            {
                int torolt = db.Konyvek.Where(k => k.Id == konyv.Id).ExecuteDelete();
                if (torolt == 0)
                {
                    throw new InvalidOperationException($"„{konyv.Cim}”: már nincs az adatbázisban.");
                }
            }
        }

        // UPDATE egyetlen oszlopra, betöltés nélkül
        public static void KolcsonzesAtiras(Konyv konyv, bool kint)
        {
            using (KonyvtarContext db = new KonyvtarContext())
            {
                db.Konyvek.Where(k => k.Id == konyv.Id)
                          .ExecuteUpdate(s => s.SetProperty(k => k.Kolcsonozve, kint));
            }
        }

        // Explicit tranzakció: a feltétel az UPDATE része, így más közben nem viheti el a könyvet
        public static void Kolcsonzes(List<Konyv> konyvek)
        {
            using (KonyvtarContext db = new KonyvtarContext())
            using (IDbContextTransaction tranzakcio = db.Database.BeginTransaction())
            {
                foreach (Konyv konyv in konyvek)
                {
                    int erintett = db.Konyvek
                        .Where(k => k.Id == konyv.Id && !k.Kolcsonozve)
                        .ExecuteUpdate(s => s.SetProperty(k => k.Kolcsonozve, true));
                    if (erintett == 0)
                    {
                        throw new InvalidOperationException($"„{konyv.Cim}”: időközben kikölcsönözték.");
                    }
                }
                tranzakcio.Commit();        // enélkül a using vége mindent visszavon
            }
        }

        // Egy könyv visszaolvasása a műfajával együtt
        private static Konyv EgyKonyv(int id)
        {
            using (KonyvtarContext db = new KonyvtarContext())
            {
                return db.Konyvek.AsNoTracking().Include(k => k.Mufaj).FirstOrDefault(k => k.Id == id)
                       ?? throw new InvalidOperationException($"Nincs {id} azonosítójú könyv az adatbázisban.");
            }
        }

        // ---------- Összesítők: a LINQ-ból COUNT és SUM lesz, az adatbázis számol ----------

        public static int Darabszam()
        {
            using (KonyvtarContext db = new KonyvtarContext())
            {
                return db.Konyvek.Count();
            }
        }

        public static int KolcsonzottDarab()
        {
            using (KonyvtarContext db = new KonyvtarContext())
            {
                return db.Konyvek.Count(k => k.Kolcsonozve);
            }
        }

        public static decimal Osszertek()
        {
            using (KonyvtarContext db = new KonyvtarContext())
            {
                return db.Konyvek.Sum(k => k.Ar);
            }
        }
    }
}
