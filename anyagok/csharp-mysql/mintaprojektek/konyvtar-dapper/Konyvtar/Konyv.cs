using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Dapper;
using MySql.Data.MySqlClient;

namespace Konyvtar
{
    // Modell és adatelérés. SQL csak ebben az osztályban van, az ablakok nem tudnak az adatbázisról.
    public class Konyv
    {
        // A Dapper név alapján tölti fel: a tulajdonság neve egyezzen az oszlopéval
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

        // ---------- Adatbázis-műveletek Dapperrel ----------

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
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                return conn.Query<Konyv>(SelectAlap + "ORDER BY k.Cim").ToList();
            }
        }

        // SELECT nem kötelező feltételekkel: csak a megadottak kerülnek az SQL-be
        public static List<Konyv> Kereses(string szoveg, int? mufajId, bool csakBent)
        {
            string sql = SelectAlap + "WHERE 1 = 1 ";
            if (!string.IsNullOrWhiteSpace(szoveg))
            {
                sql += "AND (k.Cim LIKE @Szoveg OR k.Szerzo LIKE @Szoveg) ";
            }
            if (mufajId != null)
            {
                sql += "AND k.MufajId = @MufajId ";
            }
            if (csakBent)
            {
                sql += "AND k.Kolcsonozve = FALSE ";
            }

            // Amelyik név nem szerepel az SQL-ben, azt a Dapper nem küldi el
            var parameterek = new { Szoveg = $"%{szoveg.Trim()}%", MufajId = mufajId };
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                return conn.Query<Konyv>(sql + "ORDER BY k.Cim", parameterek).ToList();
            }
        }

        // INSERT: a paraméterek értékét a konyv tulajdonságai adják (@Cim ← konyv.Cim)
        public static Konyv Beszuras(Konyv konyv)
        {
            string sql =
                "INSERT INTO konyvek (LeltariSzam, Cim, Szerzo, KiadasEve, Ar, Beszerezve, " +
                "                     Kolcsonozve, Megjegyzes, MufajId, Borito) " +
                "VALUES (@LeltariSzam, @Cim, @Szerzo, @KiadasEve, @Ar, @Beszerezve, " +
                "        @Kolcsonozve, @Megjegyzes, @MufajId, @Borito); " +
                "SELECT LAST_INSERT_ID();";
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                int ujId = conn.ExecuteScalar<int>(sql, konyv);     // a második utasítás eredménye
                return EgyKonyv(conn, ujId);
            }
        }

        // UPDATE: a WHERE nélkül a tábla összes sora átíródna
        public static Konyv Modositas(Konyv konyv)
        {
            string sql =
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
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Execute(sql, konyv);
                return EgyKonyv(conn, konyv.Id);
            }
        }

        public static void Torles(Konyv konyv)
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Execute("DELETE FROM konyvek WHERE Id = @Id", new { konyv.Id });
            }
        }

        // Egyetlen oszlop átírása: kölcsönzés (true) és visszahozás (false)
        public static void KolcsonzesAtiras(Konyv konyv, bool kint)
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Execute("UPDATE konyvek SET Kolcsonozve = @Kint WHERE Id = @Id", new { Kint = kint, konyv.Id });
            }
        }

        // Tranzakció: több könyv kölcsönzése, vagy mind sikerül, vagy egyik sem
        public static void Kolcsonzes(List<Konyv> konyvek)
        {
            string sql = "UPDATE konyvek SET Kolcsonozve = TRUE WHERE Id = @Id AND Kolcsonozve = FALSE";
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();        // tranzakcióhoz nekünk kell megnyitni
                using (MySqlTransaction tranzakcio = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (Konyv konyv in konyvek)
                        {
                            if (conn.Execute(sql, new { konyv.Id }, tranzakcio) == 0)
                            {
                                throw new InvalidOperationException($"„{konyv.Cim}”: időközben kikölcsönözték.");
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

        // Egy könyv visszaolvasása ugyanazon a kapcsolaton
        private static Konyv EgyKonyv(MySqlConnection conn, int id)
        {
            return conn.QuerySingleOrDefault<Konyv>(SelectAlap + "WHERE k.Id = @Id", new { Id = id })
                   ?? throw new InvalidOperationException($"Nincs {id} azonosítójú könyv az adatbázisban.");
        }

        // ---------- Egyetlen érték: ExecuteScalar<T>, rögtön a kért típusra alakítva ----------

        public static int Darabszam()
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                return conn.ExecuteScalar<int>("SELECT COUNT(*) FROM konyvek");
            }
        }

        public static int KolcsonzottDarab()
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                return conn.ExecuteScalar<int>("SELECT COUNT(*) FROM konyvek WHERE Kolcsonozve = TRUE");
            }
        }

        // A SUM üres táblán NULL: decimal? típusként kérjük, és a null helyett 0
        public static decimal Osszertek()
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                return conn.ExecuteScalar<decimal?>("SELECT SUM(Ar) FROM konyvek") ?? 0;
            }
        }
    }
}
