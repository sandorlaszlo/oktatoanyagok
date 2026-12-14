using Dapper;
using MySql.Data.MySqlClient;

namespace Konyvtar
{
    public class Mufaj
    {
        public int Id { get; set; }
        public string Nev { get; set; } = "";

        // ----------------------------------------------------------------
        // Adatbázis-műveletek (Dapper)
        // ----------------------------------------------------------------

        private static string connectionString = Adatbazis.ConnectionString;

        // SELECT – a műfajok listája a ComboBoxokhoz
        public static List<Mufaj> Betoltes()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                return conn.Query<Mufaj>("SELECT Id, Nev FROM mufajok ORDER BY Nev").ToList();
            }
        }

        // JOIN + GROUP BY – hány könyv tartozik az egyes műfajokhoz.
        // A LEFT JOIN miatt a könyv nélküli műfaj is megjelenik (0 db).
        // Az eredmény nem Mufaj, hanem egy kis segédosztály (MufajDarab) soraiba kerül.
        public static List<MufajDarab> DarabMufajonkent()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                string sql = "SELECT m.Nev, COUNT(k.Id) AS Darab " +
                             "FROM mufajok m " +
                             "LEFT JOIN konyvek k ON k.MufajId = m.Id " +
                             "GROUP BY m.Id, m.Nev " +
                             "ORDER BY m.Nev";
                return conn.Query<MufajDarab>(sql).ToList();
            }
        }
    }

    // Egy lekérdezés eredményének "alakja": nem tábla, csak két oszlop (Nev, Darab)
    public class MufajDarab
    {
        public string Nev { get; set; } = "";
        public int Darab { get; set; }   // a COUNT long, a Dapper int-té alakítja

        public override string ToString()
        {
            return $"{Nev}: {Darab} db";
        }
    }
}
