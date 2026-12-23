using Microsoft.EntityFrameworkCore;

namespace Konyvtar
{
    // Az adatbázis „kapuja”: egy DbSet egy tábla
    public class KonyvtarContext : DbContext
    {
        public DbSet<Konyv> Konyvek { get; set; }
        public DbSet<Mufaj> Mufajok { get; set; }

        // MariaDB vagy MySQL, és melyik változat? Az AutoDetect a szervertől kérdezi meg, elég egyszer.
        private static ServerVersion? szerverVerzio;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            szerverVerzio ??= ServerVersion.AutoDetect(Adatbazis.ConnectionString);
            optionsBuilder.UseMySql(Adatbazis.ConnectionString, szerverVerzio);
        }

        // Ami a nevekből nem derül ki
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Mufaj>().ToTable("mufajok");
            modelBuilder.Entity<Konyv>(entity =>
            {
                entity.ToTable("konyvek");
                entity.Property(k => k.Ar).HasPrecision(10, 2);             // DECIMAL(10,2)
                entity.Property(k => k.Beszerezve).HasColumnType("date");   // DATE, időpont nélkül
            });
        }
    }
}
