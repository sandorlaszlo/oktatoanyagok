using System.Windows;
using MySql.Data.MySqlClient;

namespace Konyvtar
{
    // Modell és adatelérés. SQL csak ebben az osztályban van, az ablakok nem tudnak az adatbázisról.
    public class Konyv
    {
        public int Id { get; set; }                     // az adatbázis adja (AUTO_INCREMENT)
        public string LeltariSzam { get; set; } = "";   // K- és négy számjegy, egyedi
        public string Cim { get; set; } = "";
        public string Szerzo { get; set; } = "";
        public int KiadasEve { get; set; } = DateTime.Today.Year;
        public decimal Ar { get; set; }
        public DateTime Beszerezve { get; set; } = DateTime.Today;
        public bool Kolcsonozve { get; set; }
        public string? Megjegyzes { get; set; }         // az adatbázisban NULL is lehet

        // Az „Új könyv” gombhoz: a readert váró konstruktor mellé ezt is ki kell írni
        public Konyv()
        {
        }

        // Az eredménytábla egy sorából egy objektum
        public Konyv(MySqlDataReader reader)
        {
            Id = Convert.ToInt32(reader["Id"]);
            LeltariSzam = reader["LeltariSzam"].ToString()!;
            Cim = reader["Cim"].ToString()!;
            Szerzo = reader["Szerzo"].ToString()!;
            KiadasEve = Convert.ToInt32(reader["KiadasEve"]);
            Ar = Convert.ToDecimal(reader["Ar"]);
            Beszerezve = Convert.ToDateTime(reader["Beszerezve"]);
            Kolcsonozve = Convert.ToBoolean(reader["Kolcsonozve"]);
            Megjegyzes = reader["Megjegyzes"] == DBNull.Value ? null : reader["Megjegyzes"].ToString();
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
                KiadasEve = KiadasEve,
                Ar = Ar,
                Beszerezve = Beszerezve,
                Kolcsonozve = Kolcsonozve,
                Megjegyzes = Megjegyzes
            };
        }

        // ---------- Számított tulajdonságok a felülethez (nem oszlopok) ----------

        public Visibility KolcsonzesLathato
        {
            get
            {
                return Kolcsonozve ? Visibility.Collapsed : Visibility.Visible;
            }
        }

        public Visibility VisszahozasLathato
        {
            get
            {
                return Kolcsonozve ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        // ---------- Adatbázis-műveletek ----------

        // XAMPP alapbeállítás: root felhasználó, üres jelszó
        private const string ConnectionString =
            "Server=localhost; Database=konyvtar; Uid=root; Pwd=; CharSet=utf8mb4;";

        // SELECT: az összes könyv, cím szerint rendezve
        public static List<Konyv> Betoltes()
        {
            List<Konyv> lista = new List<Konyv>();
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM konyvek ORDER BY Cim", conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Konyv(reader));
                    }
                }
            }
            return lista;
        }

        // INSERT: az Id-t az adatbázis adja, ezért a visszaolvasott könyvet adjuk vissza
        public static Konyv Beszuras(Konyv konyv)
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText =
                        "INSERT INTO konyvek (LeltariSzam, Cim, Szerzo, KiadasEve, Ar, Beszerezve, Kolcsonozve, Megjegyzes) " +
                        "VALUES (@LeltariSzam, @Cim, @Szerzo, @KiadasEve, @Ar, @Beszerezve, @Kolcsonozve, @Megjegyzes)";
                    cmd.Parameters.AddWithValue("@LeltariSzam", konyv.LeltariSzam);
                    cmd.Parameters.AddWithValue("@Cim", konyv.Cim);
                    cmd.Parameters.AddWithValue("@Szerzo", konyv.Szerzo);
                    cmd.Parameters.AddWithValue("@KiadasEve", konyv.KiadasEve);
                    cmd.Parameters.AddWithValue("@Ar", konyv.Ar);
                    cmd.Parameters.AddWithValue("@Beszerezve", konyv.Beszerezve);
                    cmd.Parameters.AddWithValue("@Kolcsonozve", konyv.Kolcsonozve);
                    cmd.Parameters.AddWithValue("@Megjegyzes", (object?)konyv.Megjegyzes ?? DBNull.Value);
                    cmd.ExecuteNonQuery();

                    int ujId = (int)cmd.LastInsertedId;
                    return EgyKonyv(conn, ujId);
                }
            }
        }

        // UPDATE: a WHERE nélkül a tábla összes sora átíródna
        public static Konyv Modositas(Konyv konyv)
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText =
                        "UPDATE konyvek " +
                        "SET LeltariSzam = @LeltariSzam, " +
                        "    Cim = @Cim, " +
                        "    Szerzo = @Szerzo, " +
                        "    KiadasEve = @KiadasEve, " +
                        "    Ar = @Ar, " +
                        "    Beszerezve = @Beszerezve, " +
                        "    Kolcsonozve = @Kolcsonozve, " +
                        "    Megjegyzes = @Megjegyzes " +
                        "WHERE Id = @Id";
                    cmd.Parameters.AddWithValue("@Id", konyv.Id);
                    cmd.Parameters.AddWithValue("@LeltariSzam", konyv.LeltariSzam);
                    cmd.Parameters.AddWithValue("@Cim", konyv.Cim);
                    cmd.Parameters.AddWithValue("@Szerzo", konyv.Szerzo);
                    cmd.Parameters.AddWithValue("@KiadasEve", konyv.KiadasEve);
                    cmd.Parameters.AddWithValue("@Ar", konyv.Ar);
                    cmd.Parameters.AddWithValue("@Beszerezve", konyv.Beszerezve);
                    cmd.Parameters.AddWithValue("@Kolcsonozve", konyv.Kolcsonozve);
                    cmd.Parameters.AddWithValue("@Megjegyzes", (object?)konyv.Megjegyzes ?? DBNull.Value);
                    cmd.ExecuteNonQuery();

                    return EgyKonyv(conn, konyv.Id);
                }
            }
        }

        public static void Torles(Konyv konyv)
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM konyvek WHERE Id = @Id";
                    cmd.Parameters.AddWithValue("@Id", konyv.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Egyetlen oszlop átírása: kölcsönzés (true) és visszahozás (false)
        public static void KolcsonzesAtiras(Konyv konyv, bool kint)
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE konyvek SET Kolcsonozve = @Kint WHERE Id = @Id";
                    cmd.Parameters.AddWithValue("@Kint", kint);
                    cmd.Parameters.AddWithValue("@Id", konyv.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Egy könyv visszaolvasása a már megnyitott kapcsolaton
        private static Konyv EgyKonyv(MySqlConnection conn, int id)
        {
            using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM konyvek WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Konyv(reader);
                    }
                }
            }
            throw new InvalidOperationException($"Nincs {id} azonosítójú könyv az adatbázisban.");
        }

        // ---------- Egyetlen érték: ExecuteScalar ----------

        public static long Darabszam()
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM konyvek", conn))
                {
                    return (long)cmd.ExecuteScalar()!;      // a COUNT eredménye long
                }
            }
        }

        public static long KolcsonzottDarab()
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM konyvek WHERE Kolcsonozve = TRUE", conn))
                {
                    return (long)cmd.ExecuteScalar()!;
                }
            }
        }

        // A SUM üres táblán NULL-t ad, ami itt DBNull.Value
        public static decimal Osszertek()
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand("SELECT SUM(Ar) FROM konyvek", conn))
                {
                    object? eredmeny = cmd.ExecuteScalar();
                    if (eredmeny == null || eredmeny == DBNull.Value)
                    {
                        return 0;
                    }
                    return Convert.ToDecimal(eredmeny);
                }
            }
        }
    }
}
