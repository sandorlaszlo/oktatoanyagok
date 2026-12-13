using MySql.Data.MySqlClient;

namespace Konyvtar
{
    public class Mufaj
    {
        public int Id { get; set; }
        public string Nev { get; set; } = "";

        public Mufaj()
        {
        }

        public Mufaj(MySqlDataReader reader)
        {
            // Típusos olvasók: oszlopnév alapján, átalakítás nélkül
            Id = reader.GetInt32("Id");
            Nev = reader.GetString("Nev");
        }

        // ----------------------------------------------------------------
        // Adatbázis-műveletek
        // ----------------------------------------------------------------

        private static string connectionString = Adatbazis.ConnectionString;

        // SELECT – a műfajok listája a ComboBoxokhoz
        public static List<Mufaj> Betoltes()
        {
            var lista = new List<Mufaj>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT Id, Nev FROM mufajok ORDER BY Nev", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Mufaj(reader));
                    }
                }
            }
            return lista;
        }

        // JOIN + GROUP BY – hány könyv tartozik az egyes műfajokhoz.
        // A LEFT JOIN miatt a könyv nélküli műfaj is megjelenik (0 db).
        public static List<string> DarabMufajonkent()
        {
            var lista = new List<string>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT m.Nev, COUNT(k.Id) AS Darab " +
                                      "FROM mufajok m " +
                                      "LEFT JOIN konyvek k ON k.MufajId = m.Id " +
                                      "GROUP BY m.Id, m.Nev " +
                                      "ORDER BY m.Nev";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add($"{reader.GetString("Nev")}: {reader.GetInt64("Darab")} db");
                        }
                    }
                }
            }
            return lista;
        }
    }
}
