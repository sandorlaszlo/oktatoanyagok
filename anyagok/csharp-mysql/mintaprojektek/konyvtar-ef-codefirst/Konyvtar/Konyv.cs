using System.ComponentModel.DataAnnotations.Schema;
using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace Konyvtar
{
    public class Konyv
    {
        public int Id { get; set; }
        public string Cim { get; set; } = "";
        public string Szerzo { get; set; } = "";
        public int KiadasEve { get; set; } = DateTime.Today.Year;
        public decimal Ar { get; set; }
        public bool Kolcsonozve { get; set; }
        public string? Megjegyzes { get; set; }
        public int? MufajId { get; set; }

        // A második migráció (IsbnHozzaadasa) adta hozzá a táblához
        public string? Isbn { get; set; }

        public Mufaj? Mufaj { get; set; }

        [NotMapped]
        public string? MufajNev
        {
            get
            {
                return Mufaj?.Nev;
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

        public Konyv Masolat()
        {
            return new Konyv()
            {
                Id = Id,
                Cim = Cim,
                Szerzo = Szerzo,
                KiadasEve = KiadasEve,
                Ar = Ar,
                Kolcsonozve = Kolcsonozve,
                Megjegyzes = Megjegyzes,
                MufajId = MufajId,
                Isbn = Isbn
            };
        }

        // ----------------------------------------------------------------
        // Adatbázis-műveletek (Entity Framework Core, 4. rész)
        // ----------------------------------------------------------------

        // SELECT követés nélkül: a lista csak megjelenítésre kell, a változásfigyelés felesleges
        public static List<Konyv> Betoltes()
        {
            using (var db = new KonyvtarContext())
            {
                return db.Konyvek
                    .AsNoTracking()
                    .Include(k => k.Mufaj)
                    .OrderBy(k => k.Cim)
                    .ToList();
            }
        }

        public static List<Konyv> Kereses(string szoveg, int? mufajId)
        {
            using (var db = new KonyvtarContext())
            {
                IQueryable<Konyv> lekerdezes = db.Konyvek.AsNoTracking().Include(k => k.Mufaj);

                if (!string.IsNullOrWhiteSpace(szoveg))
                {
                    string s = szoveg.Trim();
                    lekerdezes = lekerdezes.Where(k => k.Cim.Contains(s) || k.Szerzo.Contains(s));   // LIKE '%…%'
                }
                if (mufajId != null)
                {
                    lekerdezes = lekerdezes.Where(k => k.MufajId == mufajId);
                }

                return lekerdezes.OrderBy(k => k.Cim).ToList();
            }
        }

        // INSERT – Add: az objektum "Added" állapotba kerül, a SaveChanges írja ki
        public static Konyv Beszuras(Konyv konyv)
        {
            using (var db = new KonyvtarContext())
            {
                db.Konyvek.Add(konyv);
                db.SaveChanges();
            }
            return EgyKonyv(konyv.Id);
        }

        // UPDATE csak a ténylegesen megváltozott oszlopokra:
        // betöltjük a tárolt változatot, átmásoljuk rá az új értékeket, a változáskövető dönt.
        public static Konyv Modositas(Konyv konyv)
        {
            using (var db = new KonyvtarContext())
            {
                var tarolt = db.Konyvek.Find(konyv.Id);
                if (tarolt == null)
                {
                    throw new InvalidOperationException($"A(z) „{konyv.Cim}” című könyv már nincs az adatbázisban.");
                }

                // Csak az egyszerű tulajdonságokat másolja (a Mufaj navigációt nem)
                db.Entry(tarolt).CurrentValues.SetValues(konyv);
                db.SaveChanges();   // ha semmi nem változott, nem is küld UPDATE-et
            }
            return EgyKonyv(konyv.Id);
        }

        // DELETE közvetlenül az adatbázisban, betöltés nélkül
        public static void Torles(Konyv konyv)
        {
            using (var db = new KonyvtarContext())
            {
                int torolt = db.Konyvek
                    .Where(k => k.Id == konyv.Id)
                    .ExecuteDelete();

                if (torolt == 0)
                {
                    throw new InvalidOperationException($"A(z) „{konyv.Cim}” című könyv már nincs az adatbázisban.");
                }
            }
        }

        // UPDATE egy oszlopra, betöltés nélkül
        public static void Visszahozas(Konyv konyv)
        {
            using (var db = new KonyvtarContext())
            {
                db.Konyvek
                    .Where(k => k.Id == konyv.Id)
                    .ExecuteUpdate(s => s.SetProperty(k => k.Kolcsonozve, false));
            }
        }

        // Explicit tranzakció: minden könyvnél feltételes UPDATE (csak ha még szabad),
        // és ha bármelyik nem sikerül, Rollback. Ugyanaz a logika, mint az 1–2. részben.
        public static void Kolcsonzes(List<Konyv> konyvek)
        {
            using (var db = new KonyvtarContext())
            using (var tranzakcio = db.Database.BeginTransaction())
            {
                foreach (var konyv in konyvek)
                {
                    int erintett = db.Konyvek
                        .Where(k => k.Id == konyv.Id && !k.Kolcsonozve)
                        .ExecuteUpdate(s => s.SetProperty(k => k.Kolcsonozve, true));

                    if (erintett == 0)
                    {
                        tranzakcio.Rollback();
                        throw new InvalidOperationException($"A(z) „{konyv.Cim}” című könyv már ki van kölcsönözve.");
                    }
                }
                tranzakcio.Commit();
            }
        }

        public static int Darabszam()
        {
            using (var db = new KonyvtarContext())
            {
                return db.Konyvek.Count();
            }
        }

        public static int KolcsonzottDarab()
        {
            using (var db = new KonyvtarContext())
            {
                return db.Konyvek.Count(k => k.Kolcsonozve);
            }
        }

        public static decimal Osszertek()
        {
            using (var db = new KonyvtarContext())
            {
                return db.Konyvek.Sum(k => k.Ar);
            }
        }

        private static Konyv EgyKonyv(int id)
        {
            using (var db = new KonyvtarContext())
            {
                var konyv = db.Konyvek.AsNoTracking().Include(k => k.Mufaj).FirstOrDefault(k => k.Id == id);
                if (konyv == null)
                {
                    throw new InvalidOperationException($"Nincs {id} azonosítójú könyv az adatbázisban.");
                }
                return konyv;
            }
        }
    }
}
