using Microsoft.EntityFrameworkCore;

namespace Konyvtar
{
    public class Mufaj
    {
        public int Id { get; set; }
        public string Nev { get; set; } = "";

        // Navigációs tulajdonság: a műfajhoz tartozó könyvek (1:N kapcsolat "sok" oldala)
        public List<Konyv> Konyvek { get; set; } = new List<Konyv>();

        // ----------------------------------------------------------------
        // Adatbázis-műveletek (Entity Framework Core)
        // ----------------------------------------------------------------

        // SELECT – a műfajok listája a ComboBoxokhoz
        public static List<Mufaj> Betoltes()
        {
            using (var db = new KonyvtarContext())
            {
                return db.Mufajok.AsNoTracking().OrderBy(m => m.Nev).ToList();
            }
        }

        // Hány könyv tartozik az egyes műfajokhoz. A LINQ-ból az EF készít
        // SQL-t: a m.Konyvek.Count egy allekérdezés lesz, a könyv nélküli műfaj is 0-val jelenik meg.
        public static List<MufajDarab> DarabMufajonkent()
        {
            using (var db = new KonyvtarContext())
            {
                return db.Mufajok
                    .OrderBy(m => m.Nev)
                    .Select(m => new MufajDarab { Nev = m.Nev, Darab = m.Konyvek.Count })
                    .ToList();
            }
        }
    }

    // Egy lekérdezés eredményének "alakja": nem tábla, ezért nincs DbSet-je
    public class MufajDarab
    {
        public string Nev { get; set; } = "";
        public int Darab { get; set; }

        public override string ToString()
        {
            return $"{Nev}: {Darab} db";
        }
    }
}
