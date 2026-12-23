using Dapper;
using MySql.Data.MySqlClient;

namespace Konyvtar
{
    public class Mufaj
    {
        public int Id { get; set; }
        public string Nev { get; set; } = "";

        // ---------- Adatbázis-műveletek Dapperrel ----------

        private const string ConnectionString = Adatbazis.ConnectionString;

        // A lenyíló listákhoz
        public static List<Mufaj> Betoltes()
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                return conn.Query<Mufaj>("SELECT Id, Nev FROM mufajok ORDER BY Nev").ToList();
            }
        }

        // Hány könyv van az egyes műfajokban? A LEFT JOIN miatt a könyv nélküli műfaj is látszik (0).
        public static List<MufajDarab> DarabMufajonkent()
        {
            string sql = "SELECT m.Nev, COUNT(k.Id) AS Darab " +
                         "FROM mufajok m " +
                         "LEFT JOIN konyvek k ON k.MufajId = m.Id " +
                         "GROUP BY m.Id, m.Nev " +
                         "ORDER BY m.Nev";
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                return conn.Query<MufajDarab>(sql).ToList();
            }
        }
    }

    // Egy lekérdezés eredményének alakja: nem tábla, csak két oszlop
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
