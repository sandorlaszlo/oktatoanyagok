using Microsoft.EntityFrameworkCore;

namespace Konyvtar
{
    // Az adatbázis "kapuja": a DbSet tulajdonságok a táblák,
    // az OnConfiguring adja meg, melyik adatbázishoz kapcsolódunk.
    public class KonyvtarContext : DbContext
    {
        public DbSet<Konyv> Konyvek { get; set; }
        public DbSet<Mufaj> Mufajok { get; set; }

        // A szerver típusa és verziója (MariaDB vagy MySQL): a Pomelo ehhez igazítja az SQL-t.
        // Az AutoDetect kapcsolódik a szerverhez, ezért csak egyszer kérdezzük le.
        private static ServerVersion? szerverVerzio;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            szerverVerzio ??= ServerVersion.AutoDetect(Adatbazis.ConnectionString);
            optionsBuilder.UseMySql(Adatbazis.ConnectionString, szerverVerzio);
        }

        // A modell finomhangolása: ami a konvenciókból nem derül ki
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Konyv>(entity =>
            {
                entity.ToTable("konyvek");                    // a tábla neve kisbetűs
                entity.Property(k => k.Ar).HasPrecision(10, 2); // DECIMAL(10,2)
            });

            modelBuilder.Entity<Mufaj>(entity =>
            {
                entity.ToTable("mufajok");
            });
        }
    }
}
