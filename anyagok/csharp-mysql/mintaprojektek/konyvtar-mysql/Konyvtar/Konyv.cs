using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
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
        public string? Megjegyzes { get; set; }         // null: nincs megjegyzés
        public int? MufajId { get; set; }               // idegen kulcs; null: még nincs besorolva
        public string? MufajNev { get; set; }           // nem a konyvek oszlopa: a JOIN hozza
        public string? Borito { get; set; }             // a kép bájtjai Base64 szövegként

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
            MufajId = reader["MufajId"] == DBNull.Value ? null : Convert.ToInt32(reader["MufajId"]);
            MufajNev = reader["MufajNev"] == DBNull.Value ? null : reader["MufajNev"].ToString();
            Borito = reader["Borito"] == DBNull.Value ? null : reader["Borito"].ToString();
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
                Megjegyzes = Megjegyzes,
                MufajId = MufajId,
                MufajNev = MufajNev,
                Borito = Borito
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

        public BitmapImage? BoritoKep
        {
            get
            {
                if (string.IsNullOrEmpty(Borito))
                {
                    return null;
                }
                return KepBetoltes(Convert.FromBase64String(Borito));
            }
        }

        // Bájtokból kép; ha a bájtok nem képet írnak le, kivétel
        public static BitmapImage KepBetoltes(byte[] adat)
        {
            BitmapImage kep = new BitmapImage();
            kep.BeginInit();
            kep.CacheOption = BitmapCacheOption.OnLoad;
            kep.StreamSource = new MemoryStream(adat);
            kep.EndInit();
            return kep;
        }

        // ---------- Adatbázis-műveletek ----------

        private const string ConnectionString = Adatbazis.ConnectionString;

        // Minden SELECT ugyanezzel kezdődik: a könyv összes oszlopa és a műfaj neve.
        // LEFT JOIN: a műfaj nélküli könyv is benne marad.
        private const string SelectAlap =
            "SELECT k.*, m.Nev AS MufajNev " +
            "FROM konyvek k " +
            "LEFT JOIN mufajok m ON k.MufajId = m.Id ";

        // SELECT: az összes könyv, cím szerint rendezve
        public static List<Konyv> Betoltes()
        {
            List<Konyv> lista = new List<Konyv>();
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(SelectAlap + "ORDER BY k.Cim", conn))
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

        // SELECT nem kötelező feltételekkel: csak a megadottak kerülnek az SQL-be
        public static List<Konyv> Kereses(string szoveg, int? mufajId, bool csakBent)
        {
            List<Konyv> lista = new List<Konyv>();
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = conn.CreateCommand())
                {
                    string sql = SelectAlap + "WHERE 1 = 1 ";
                    if (!string.IsNullOrWhiteSpace(szoveg))
                    {
                        sql += "AND (k.Cim LIKE @Szoveg OR k.Szerzo LIKE @Szoveg) ";
                        cmd.Parameters.AddWithValue("@Szoveg", "%" + szoveg.Trim() + "%");
                    }
                    if (mufajId != null)
                    {
                        sql += "AND k.MufajId = @MufajId ";
                        cmd.Parameters.AddWithValue("@MufajId", mufajId);
                    }
                    if (csakBent)
                    {
                        sql += "AND k.Kolcsonozve = FALSE ";
                    }
                    cmd.CommandText = sql + "ORDER BY k.Cim";

                    using (MySqlDataReader reader = cmd.ExecuteReader())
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

        // INSERT: az Id-t az adatbázis adja, ezért a visszaolvasott könyvet adjuk vissza
        public static Konyv Beszuras(Konyv konyv)
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText =
                        "INSERT INTO konyvek (LeltariSzam, Cim, Szerzo, KiadasEve, Ar, Beszerezve, " +
                        "                     Kolcsonozve, Megjegyzes, MufajId, Borito) " +
                        "VALUES (@LeltariSzam, @Cim, @Szerzo, @KiadasEve, @Ar, @Beszerezve, " +
                        "        @Kolcsonozve, @Megjegyzes, @MufajId, @Borito)";
                    cmd.Parameters.AddWithValue("@LeltariSzam", konyv.LeltariSzam);
                    cmd.Parameters.AddWithValue("@Cim", konyv.Cim);
                    cmd.Parameters.AddWithValue("@Szerzo", konyv.Szerzo);
                    cmd.Parameters.AddWithValue("@KiadasEve", konyv.KiadasEve);
                    cmd.Parameters.AddWithValue("@Ar", konyv.Ar);
                    cmd.Parameters.AddWithValue("@Beszerezve", konyv.Beszerezve);
                    cmd.Parameters.AddWithValue("@Kolcsonozve", konyv.Kolcsonozve);
                    cmd.Parameters.AddWithValue("@Megjegyzes", (object?)konyv.Megjegyzes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MufajId", (object?)konyv.MufajId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Borito", (object?)konyv.Borito ?? DBNull.Value);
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
                        "    Megjegyzes = @Megjegyzes, " +
                        "    MufajId = @MufajId, " +
                        "    Borito = @Borito " +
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
                    cmd.Parameters.AddWithValue("@MufajId", (object?)konyv.MufajId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Borito", (object?)konyv.Borito ?? DBNull.Value);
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

        // Tranzakció: több könyv kölcsönzése, vagy mind sikerül, vagy egyik sem
        public static void Kolcsonzes(List<Konyv> konyvek)
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (MySqlTransaction tranzakcio = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (Konyv konyv in konyvek)
                        {
                            using (MySqlCommand cmd = conn.CreateCommand())
                            {
                                cmd.Transaction = tranzakcio;
                                cmd.CommandText = "UPDATE konyvek SET Kolcsonozve = TRUE " +
                                                  "WHERE Id = @Id AND Kolcsonozve = FALSE";
                                cmd.Parameters.AddWithValue("@Id", konyv.Id);
                                if (cmd.ExecuteNonQuery() == 0)     // egy sort sem érintett
                                {
                                    throw new InvalidOperationException($"„{konyv.Cim}”: időközben kikölcsönözték.");
                                }
                            }
                        }
                        tranzakcio.Commit();        // minden rendben: véglegesítés
                    }
                    catch
                    {
                        tranzakcio.Rollback();      // hiba: minden visszavonása
                        throw;                      // a hibát megkapja a felület
                    }
                }
            }
        }

        // Egy könyv visszaolvasása a már megnyitott kapcsolaton
        private static Konyv EgyKonyv(MySqlConnection conn, int id)
        {
            using (MySqlCommand cmd = new MySqlCommand(SelectAlap + "WHERE k.Id = @Id", conn))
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
