using System.ComponentModel.DataAnnotations.Schema;
using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace Konyvtar
{
    public class Konyv
    {
        // Az Id nevű tulajdonság a kulcs (konvenció), értékét az adatbázis adja (AUTO_INCREMENT)
        public int Id { get; set; }
        public string Cim { get; set; } = "";
        public string Szerzo { get; set; } = "";
        public int KiadasEve { get; set; } = DateTime.Today.Year;
        public decimal Ar { get; set; }
        public bool Kolcsonozve { get; set; }
        public string? Megjegyzes { get; set; }   // NULL is lehet
        public int? MufajId { get; set; }         // idegen kulcs (konvenció: <Navigáció>Id), NULL is lehet

        // Navigációs tulajdonság: a könyv műfaja egész objektumként (Include tölti be)
        public Mufaj? Mufaj { get; set; }

        // A DataGrid "Műfaj" oszlopa ezt mutatja. Nem oszlop: [NotMapped]
        [NotMapped]
        public string? MufajNev
        {
            get
            {
                return Mufaj?.Nev;
            }
        }

        // Számított tulajdonság a DataGridhez: csak kölcsönzött könyvnél látszik a gomb
        [NotMapped]
        public Visibility VisszahozasLathato
        {
            get
            {
                return Kolcsonozve ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        // A szerkesztőablak másolaton dolgozik. A Mufaj navigációt szándékosan NEM másoljuk:
        // a műfajt a MufajId határozza meg (6. fejezet).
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
                MufajId = MufajId
            };
        }

        // ----------------------------------------------------------------
        // Adatbázis-műveletek (Entity Framework Core)
        // Minden művelet saját, rövid életű KonyvtarContext-et használ.
        // ----------------------------------------------------------------

        // SELECT – az összes könyv a műfajával együtt, cím szerint rendezve
        public static List<Konyv> Betoltes()
        {
            using (var db = new KonyvtarContext())
            {
                return db.Konyvek
                    .Include(k => k.Mufaj)      // LEFT JOIN mufajok
                    .OrderBy(k => k.Cim)
                    .ToList();
            }
        }

        // SELECT feltételekkel – a lekérdezés lépésenként épül, és csak a ToList() futtatja
        public static List<Konyv> Kereses(string szoveg, int? mufajId)
        {
            using (var db = new KonyvtarContext())
            {
                IQueryable<Konyv> lekerdezes = db.Konyvek.Include(k => k.Mufaj);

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

        // INSERT – új könyv. A SaveChanges után a konyv.Id már az adatbázis által adott érték.
        public static Konyv Beszuras(Konyv konyv)
        {
            using (var db = new KonyvtarContext())
            {
                db.Konyvek.Add(konyv);
                db.SaveChanges();
            }
            // Visszaolvasás: a műfaj neve és az adatbázisban ténylegesen tárolt értékek miatt
            return EgyKonyv(konyv.Id);
        }

        // UPDATE – a konyv objektum összes oszlopa az adatbázisba kerül (WHERE Id = konyv.Id)
        public static Konyv Modositas(Konyv konyv)
        {
            using (var db = new KonyvtarContext())
            {
                db.Konyvek.Update(konyv);
                db.SaveChanges();
            }
            return EgyKonyv(konyv.Id);
        }

        // DELETE – könyv törlése
        public static void Torles(Konyv konyv)
        {
            using (var db = new KonyvtarContext())
            {
                db.Konyvek.Remove(konyv);
                db.SaveChanges();
            }
        }

        // UPDATE egy oszlopra: betöltjük, átírjuk, mentjük.
        // Az EF figyeli a változást, és csak a Kolcsonozve oszlopot írja.
        public static void Visszahozas(Konyv konyv)
        {
            using (var db = new KonyvtarContext())
            {
                var letezo = db.Konyvek.Find(konyv.Id);
                if (letezo == null)
                {
                    throw new InvalidOperationException($"A(z) „{konyv.Cim}” című könyv már nincs az adatbázisban.");
                }
                letezo.Kolcsonozve = false;
                db.SaveChanges();
            }
        }

        // Több könyv kölcsönzése egyszerre: vagy mind sikerül, vagy egyik sem.
        // Egy SaveChanges minden módosítást egyetlen tranzakcióban ír ki.
        public static void Kolcsonzes(List<Konyv> konyvek)
        {
            using (var db = new KonyvtarContext())
            {
                var idk = konyvek.Select(k => k.Id).ToList();
                var frissek = db.Konyvek.Where(k => idk.Contains(k.Id)).ToList();   // WHERE Id IN (…)

                foreach (var konyv in frissek)
                {
                    if (konyv.Kolcsonozve)
                    {
                        // Még semmi nem került az adatbázisba: a SaveChanges el sem indul
                        throw new InvalidOperationException($"A(z) „{konyv.Cim}” című könyv már ki van kölcsönözve.");
                    }
                    konyv.Kolcsonozve = true;
                }

                db.SaveChanges();   // az összes UPDATE egy tranzakcióban
            }
        }

        // Összesítők: a LINQ-ból COUNT és SUM lesz, az adatbázis számol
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

        // Egy rekord visszaolvasása Id alapján, a műfajával együtt
        private static Konyv EgyKonyv(int id)
        {
            using (var db = new KonyvtarContext())
            {
                var konyv = db.Konyvek.Include(k => k.Mufaj).FirstOrDefault(k => k.Id == id);
                if (konyv == null)
                {
                    throw new InvalidOperationException($"Nincs {id} azonosítójú könyv az adatbázisban.");
                }
                return konyv;
            }
        }
    }
}
