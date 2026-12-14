using System.Windows;
using Dapper;
using MySql.Data.MySqlClient;

namespace Konyvtar
{
    public class Konyv
    {
        // A tulajdonságnevek egyeznek a SELECT oszlopneveivel: a Dapper ez alapján tölti fel őket
        public int Id { get; set; }
        public string Cim { get; set; } = "";
        public string Szerzo { get; set; } = "";
        public int KiadasEve { get; set; } = DateTime.Today.Year;
        public decimal Ar { get; set; }
        public bool Kolcsonozve { get; set; }
        public string? Megjegyzes { get; set; }   // NULL is lehet: a Dapper null-t ír bele
        public int? MufajId { get; set; }         // idegen kulcs, NULL is lehet

        // Nem a konyvek tábla oszlopa: a JOIN hozza (m.Nev AS MufajNev)
        public string? MufajNev { get; set; }

        // Számított tulajdonság a DataGridhez: csak kölcsönzött könyvnél látszik a gomb.
        // Nincs ilyen oszlop, a Dapper békén hagyja.
        public Visibility VisszahozasLathato
        {
            get
            {
                return Kolcsonozve ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        // A Dapper a paraméter nélküli konstruktorral hozza létre az objektumot,
        // a readert váró konstruktorra már nincs szükség.
        public Konyv()
        {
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
        // Adatbázis-műveletek (Dapper)
        // A kapcsolatot nem kell megnyitni: a Dapper megnyitja, és a művelet után le is zárja.
        // ----------------------------------------------------------------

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
            using (var conn = new MySqlConnection(connectionString))
            {
                return conn.Query<Konyv>(SELECT_ALAP + "ORDER BY k.Cim").ToList();
            }
        }

        // SELECT feltételekkel – keresés címben/szerzőben és szűrés műfajra.
        // Csak azok a feltételek kerülnek az SQL-be, amelyeket a felhasználó megadott;
        // a hozzájuk tartozó paramétereket a DynamicParameters gyűjti.
        public static List<Konyv> Kereses(string szoveg, int? mufajId)
        {
            string sql = SELECT_ALAP + "WHERE 1 = 1 ";
            var parameterek = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(szoveg))
            {
                // A % jelek az ÉRTÉKBE kerülnek, nem az SQL-szövegbe
                sql += "AND (k.Cim LIKE @Szoveg OR k.Szerzo LIKE @Szoveg) ";
                parameterek.Add("Szoveg", "%" + szoveg.Trim() + "%");
            }
            if (mufajId != null)
            {
                sql += "AND k.MufajId = @MufajId ";
                parameterek.Add("MufajId", mufajId);
            }

            using (var conn = new MySqlConnection(connectionString))
            {
                return conn.Query<Konyv>(sql + "ORDER BY k.Cim", parameterek).ToList();
            }
        }

        // INSERT – új könyv; az Id-t az adatbázis adja (AUTO_INCREMENT).
        // A paraméterek értékét maga a konyv objektum adja: @Cim ← konyv.Cim, és így tovább.
        // A null értékből a Dapper magától NULL-t csinál, DBNull.Value nem kell.
        public static Konyv Beszuras(Konyv konyv)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                string sql = "INSERT INTO konyvek (Cim, Szerzo, KiadasEve, Ar, Kolcsonozve, Megjegyzes, MufajId) " +
                             "VALUES (@Cim, @Szerzo, @KiadasEve, @Ar, @Kolcsonozve, @Megjegyzes, @MufajId); " +
                             "SELECT LAST_INSERT_ID();";

                // Két utasítás egy menetben: az INSERT után a második az új Id-t adja vissza
                int ujId = conn.ExecuteScalar<int>(sql, konyv);
                return EgyKonyv(conn, ujId);
            }
        }

        // UPDATE – meglévő könyv összes adatának módosítása
        public static Konyv Modositas(Konyv konyv)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                string sql = "UPDATE konyvek " +
                             "SET Cim = @Cim, " +
                             "    Szerzo = @Szerzo, " +
                             "    KiadasEve = @KiadasEve, " +
                             "    Ar = @Ar, " +
                             "    Kolcsonozve = @Kolcsonozve, " +
                             "    Megjegyzes = @Megjegyzes, " +
                             "    MufajId = @MufajId " +
                             "WHERE Id = @Id";
                conn.Execute(sql, konyv);

                return EgyKonyv(conn, konyv.Id);
            }
        }

        // DELETE – könyv törlése
        public static void Torles(Konyv konyv)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Execute("DELETE FROM konyvek WHERE Id = @Id", new { konyv.Id });
            }
        }

        // UPDATE – csak egy oszlopot módosít: a könyvet visszahozták
        public static void Visszahozas(Konyv konyv)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Execute("UPDATE konyvek SET Kolcsonozve = FALSE WHERE Id = @Id", new { konyv.Id });
            }
        }

        // TRANZAKCIÓ – több könyv kölcsönzése egyszerre: vagy mind sikerül, vagy egyik sem.
        // Ha valamelyik könyv már ki van kölcsönözve, a többi sem kerül kölcsönzésre.
        public static void Kolcsonzes(List<Konyv> konyvek)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                // Tranzakcióhoz a kapcsolatot nekünk kell megnyitni
                conn.Open();
                using (var tranzakcio = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var konyv in konyvek)
                        {
                            // Az Execute az érintett sorok számát adja vissza.
                            // A tranzakciót minden hívásnak át kell adni!
                            int erintett = conn.Execute(
                                "UPDATE konyvek SET Kolcsonozve = TRUE WHERE Id = @Id AND Kolcsonozve = FALSE",
                                new { konyv.Id },
                                tranzakcio);

                            if (erintett == 0)
                            {
                                throw new InvalidOperationException($"A(z) „{konyv.Cim}” című könyv már ki van kölcsönözve.");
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

        // ExecuteScalar<T> – egyetlen érték, rögtön a kért típusra alakítva
        public static int Darabszam()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                return conn.ExecuteScalar<int>("SELECT COUNT(*) FROM konyvek");
            }
        }

        public static int KolcsonzottDarab()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                return conn.ExecuteScalar<int>("SELECT COUNT(*) FROM konyvek WHERE Kolcsonozve = TRUE");
            }
        }

        // A SUM üres táblára NULL-t ad: decimal? típusként kérjük, és a null helyett 0
        public static decimal Osszertek()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                return conn.ExecuteScalar<decimal?>("SELECT SUM(Ar) FROM konyvek") ?? 0;
            }
        }

        // Egy rekord visszaolvasása Id alapján (ugyanazon a kapcsolaton)
        private static Konyv EgyKonyv(MySqlConnection conn, int id)
        {
            var konyv = conn.QuerySingleOrDefault<Konyv>(SELECT_ALAP + "WHERE k.Id = @Id", new { Id = id });
            if (konyv == null)
            {
                throw new InvalidOperationException($"Nincs {id} azonosítójú könyv az adatbázisban.");
            }
            return konyv;
        }
    }
}
