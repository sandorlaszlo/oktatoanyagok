using Microsoft.EntityFrameworkCore;

namespace Konyvtar
{
    // Entitás: a mufajok tábla egy sora
    public class Mufaj
    {
        public int Id { get; set; }
        public string Nev { get; set; } = "";

        // Navigációs tulajdonság a másik irányba: a műfaj könyvei
        public List<Konyv> Konyvek { get; set; } = new List<Konyv>();

        // ---------- Adatbázis-műveletek ----------

        // A lenyíló listákhoz
        public static List<Mufaj> Betoltes()
        {
            using (KonyvtarContext db = new KonyvtarContext())
            {
                return db.Mufajok.AsNoTracking().OrderBy(m => m.Nev).ToList();
            }
        }

        // Hány könyv van az egyes műfajokban? A könyv nélküli műfaj is látszik (0).
        public static List<MufajDarab> DarabMufajonkent()
        {
            using (KonyvtarContext db = new KonyvtarContext())
            {
                return db.Mufajok
                    .OrderBy(m => m.Nev)
                    .Select(m => new MufajDarab { Nev = m.Nev, Darab = m.Konyvek.Count })
                    .ToList();
            }
        }
    }

    // Egy lekérdezés eredményének alakja: nem tábla, ezért DbSet sincs hozzá
    public class MufajDarab
    {
        public string Nev { get; set; } = "";
        public int Darab { get; set; }

        public override string ToString()       // ezt írja ki a főablak
        {
            return $"{Nev}: {Darab}";
        }
    }
}
