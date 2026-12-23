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
            Id = Convert.ToInt32(reader["Id"]);
            Nev = reader["Nev"].ToString()!;
        }

        // ---------- Adatbázis-műveletek ----------

        private const string ConnectionString = Adatbazis.ConnectionString;

        // A lenyíló listákhoz
        public static List<Mufaj> Betoltes()
        {
            List<Mufaj> lista = new List<Mufaj>();
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand("SELECT Id, Nev FROM mufajok ORDER BY Nev", conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Mufaj(reader));
                    }
                }
            }
            return lista;
        }

        // Hány könyv van az egyes műfajokban? A LEFT JOIN miatt a könyv nélküli műfaj is látszik (0).
        public static List<string> DarabMufajonkent()
        {
            List<string> lista = new List<string>();
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT m.Nev, COUNT(k.Id) AS Darab " +
                                      "FROM mufajok m " +
                                      "LEFT JOIN konyvek k ON k.MufajId = m.Id " +
                                      "GROUP BY m.Id, m.Nev " +
                                      "ORDER BY m.Nev";
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add($"{reader["Nev"]}: {reader["Darab"]}");
                        }
                    }
                }
            }
            return lista;
        }
    }
}
