using System.Windows;
using MySql.Data.MySqlClient;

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
        public string? Megjegyzes { get; set; }   // NULL is lehet az adatbázisban
        public int? MufajId { get; set; }         // idegen kulcs, NULL is lehet

        // Nem a konyvek tábla oszlopa: a JOIN hozza a mufajok táblából
        public string? MufajNev { get; set; }

        // Számított tulajdonság a DataGridhez: csak kölcsönzött könyvnél látszik a gomb
        public Visibility VisszahozasLathato
        {
            get
            {
                return Kolcsonozve ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        public Konyv()
        {
        }

        // Egy rekord (sor) átalakítása objektummá: az oszlopnevek a lekérdezésből jönnek
        public Konyv(MySqlDataReader reader)
        {
            Id = Convert.ToInt32(reader["Id"]);
            Cim = reader["Cim"].ToString()!;
            Szerzo = reader["Szerzo"].ToString()!;
            KiadasEve = Convert.ToInt32(reader["KiadasEve"]);
            Ar = Convert.ToDecimal(reader["Ar"]);
            Kolcsonozve = Convert.ToBoolean(reader["Kolcsonozve"]);

            // Az adatbázisbeli NULL a readerben DBNull.Value, nem C#-os null!
            Megjegyzes = reader["Megjegyzes"] == DBNull.Value ? null : reader["Megjegyzes"].ToString();
            MufajId = reader["MufajId"] == DBNull.Value ? null : Convert.ToInt32(reader["MufajId"]);
            MufajNev = reader["MufajNev"] == DBNull.Value ? null : reader["MufajNev"].ToString();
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
                MufajNev = MufajNev
            };
        }

        // ----------------------------------------------------------------
        // Adatbázis-műveletek
        // ----------------------------------------------------------------

        // A kapcsolati sztring egyetlen helyen van: az Adatbazis osztályban
        private static string connectionString = Adatbazis.ConnectionString;

        // Minden SELECT ugyanezzel kezdődik: a könyv összes oszlopa + a műfaj neve.
        // LEFT JOIN: a műfaj nélküli (MufajId = NULL) könyvek is benne maradnak.
        private const string SELECT_ALAP =
            "SELECT k.*, m.Nev AS MufajNev " +
            "FROM konyvek k " +
            "LEFT JOIN mufajok m ON k.MufajId = m.Id ";

        // SELECT – az összes könyv beolvasása cím szerint rendezve
        public static List<Konyv> Betoltes()
        {
            var lista = new List<Konyv>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(SELECT_ALAP + "ORDER BY k.Cim", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Konyv(reader));
                    }
                }
            }
            return lista;
        }

        // SELECT feltételekkel – keresés címben/szerzőben és szűrés műfajra.
        // Csak azok a feltételek kerülnek az SQL-be, amelyeket a felhasználó megadott.
        public static List<Konyv> Kereses(string szoveg, int? mufajId)
        {
            var lista = new List<Konyv>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    string sql = SELECT_ALAP + "WHERE 1 = 1 ";

                    if (!string.IsNullOrWhiteSpace(szoveg))
                    {
                        // A % jelek az ÉRTÉKBE kerülnek, nem az SQL-szövegbe
                        sql += "AND (k.Cim LIKE @Szoveg OR k.Szerzo LIKE @Szoveg) ";
                        cmd.Parameters.AddWithValue("@Szoveg", "%" + szoveg.Trim() + "%");
                    }
                    if (mufajId != null)
                    {
                        sql += "AND k.MufajId = @MufajId ";
                        cmd.Parameters.AddWithValue("@MufajId", mufajId);
                    }

                    cmd.CommandText = sql + "ORDER BY k.Cim";

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Konyv(reader));
                        }
                    }
                }
            }
            return lista;
        }

        // INSERT – új könyv; az Id-t az adatbázis adja (AUTO_INCREMENT)
        public static Konyv Beszuras(Konyv konyv)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO konyvek (Cim, Szerzo, KiadasEve, Ar, Kolcsonozve, Megjegyzes, MufajId) " +
                                      "VALUES (@Cim, @Szerzo, @KiadasEve, @Ar, @Kolcsonozve, @Megjegyzes, @MufajId)";
                    cmd.Parameters.AddWithValue("@Cim", konyv.Cim);
                    cmd.Parameters.AddWithValue("@Szerzo", konyv.Szerzo);
                    cmd.Parameters.AddWithValue("@KiadasEve", konyv.KiadasEve);
                    cmd.Parameters.AddWithValue("@Ar", konyv.Ar);
                    cmd.Parameters.AddWithValue("@Kolcsonozve", konyv.Kolcsonozve);
                    // C#-os null helyett DBNull.Value kell
                    cmd.Parameters.AddWithValue("@Megjegyzes", (object?)konyv.Megjegyzes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MufajId", (object?)konyv.MufajId ?? DBNull.Value);
                    cmd.ExecuteNonQuery();

                    // Az imént generált AUTO_INCREMENT érték
                    int ujId = (int)cmd.LastInsertedId;
                    return EgyKonyv(conn, ujId);
                }
            }
        }

        // UPDATE – meglévő könyv összes adatának módosítása
        public static Konyv Modositas(Konyv konyv)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE konyvek " +
                                      "SET Cim = @Cim, " +
                                      "    Szerzo = @Szerzo, " +
                                      "    KiadasEve = @KiadasEve, " +
                                      "    Ar = @Ar, " +
                                      "    Kolcsonozve = @Kolcsonozve, " +
                                      "    Megjegyzes = @Megjegyzes, " +
                                      "    MufajId = @MufajId " +
                                      "WHERE Id = @Id";
                    cmd.Parameters.AddWithValue("@Id", konyv.Id);
                    cmd.Parameters.AddWithValue("@Cim", konyv.Cim);
                    cmd.Parameters.AddWithValue("@Szerzo", konyv.Szerzo);
                    cmd.Parameters.AddWithValue("@KiadasEve", konyv.KiadasEve);
                    cmd.Parameters.AddWithValue("@Ar", konyv.Ar);
                    cmd.Parameters.AddWithValue("@Kolcsonozve", konyv.Kolcsonozve);
                    cmd.Parameters.AddWithValue("@Megjegyzes", (object?)konyv.Megjegyzes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MufajId", (object?)konyv.MufajId ?? DBNull.Value);
                    cmd.ExecuteNonQuery();

                    return EgyKonyv(conn, konyv.Id);
                }
            }
        }

        // DELETE – könyv törlése
        public static void Torles(Konyv konyv)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM konyvek WHERE Id = @Id";
                    cmd.Parameters.AddWithValue("@Id", konyv.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // UPDATE – csak egy oszlopot módosít: a könyvet visszahozták
        public static void Visszahozas(Konyv konyv)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE konyvek SET Kolcsonozve = FALSE WHERE Id = @Id";
                    cmd.Parameters.AddWithValue("@Id", konyv.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // TRANZAKCIÓ – több könyv kölcsönzése egyszerre: vagy mind sikerül, vagy egyik sem.
        // Ha valamelyik könyv már ki van kölcsönözve, a többi sem kerül kölcsönzésre.
        public static void Kolcsonzes(List<Konyv> konyvek)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var tranzakcio = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var konyv in konyvek)
                        {
                            using (var cmd = conn.CreateCommand())
                            {
                                cmd.Transaction = tranzakcio;
                                cmd.CommandText = "UPDATE konyvek SET Kolcsonozve = TRUE " +
                                                  "WHERE Id = @Id AND Kolcsonozve = FALSE";
                                cmd.Parameters.AddWithValue("@Id", konyv.Id);

                                // Az ExecuteNonQuery az érintett sorok számát adja vissza
                                int erintett = cmd.ExecuteNonQuery();
                                if (erintett == 0)
                                {
                                    throw new InvalidOperationException($"A(z) „{konyv.Cim}” című könyv már ki van kölcsönözve.");
                                }
                            }
                        }
                        tranzakcio.Commit();     // minden rendben: véglegesítés
                    }
                    catch
                    {
                        tranzakcio.Rollback();   // hiba: minden visszavonása
                        throw;                   // a hibát továbbadjuk a felületnek
                    }
                }
            }
        }

        // ExecuteScalar – egyetlen érték lekérdezése (az első sor első oszlopa)
        public static long Darabszam()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM konyvek", conn))
                {
                    return (long)cmd.ExecuteScalar()!;   // MySQL-ben a COUNT eredménye long
                }
            }
        }

        public static long KolcsonzottDarab()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM konyvek WHERE Kolcsonozve = TRUE", conn))
                {
                    return (long)cmd.ExecuteScalar()!;
                }
            }
        }

        // A SUM üres halmazra NULL-t ad, ami a C#-ban DBNull.Value
        public static decimal Osszertek()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT SUM(Ar) FROM konyvek", conn))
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

        // Egy rekord visszaolvasása Id alapján (a már megnyitott kapcsolaton)
        private static Konyv EgyKonyv(MySqlConnection conn, int id)
        {
            using (var cmd = new MySqlCommand(SELECT_ALAP + "WHERE k.Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Konyv(reader);
                    }
                    else
                    {
                        throw new InvalidOperationException($"Nincs {id} azonosítójú könyv az adatbázisban.");
                    }
                }
            }
        }
    }
}
