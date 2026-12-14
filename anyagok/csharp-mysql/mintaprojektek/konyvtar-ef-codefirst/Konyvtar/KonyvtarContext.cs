using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Konyvtar
{
    // Code First: az adatbázis szerkezete ebből az osztályból és a modell osztályokból készül,
    // a migrációk (Migrations mappa) segítségével.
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
            optionsBuilder
                .UseMySql(Adatbazis.ConnectionString, szerverVerzio)
                // A generált SQL a Visual Studio Output ablakában (Debug) látszik
                .LogTo(uzenet => Debug.WriteLine(uzenet), LogLevel.Information);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Magyar ábécé szerinti rendezés és összehasonlítás (mint az eredeti konyvtar adatbázisban)
            modelBuilder.UseCollation("utf8mb4_hungarian_ci");

            modelBuilder.Entity<Mufaj>(entity =>
            {
                entity.ToTable("mufajok");
                entity.Property(m => m.Nev).HasMaxLength(50);
                entity.HasIndex(m => m.Nev).IsUnique();   // két műfajnak nem lehet ugyanaz a neve

                // Kezdő adatok: a migráció INSERT-ként viszi be őket
                entity.HasData(
                    new Mufaj { Id = 1, Nev = "Regény" },
                    new Mufaj { Id = 2, Nev = "Ifjúsági" },
                    new Mufaj { Id = 3, Nev = "Fantasy" },
                    new Mufaj { Id = 4, Nev = "Krimi" },
                    new Mufaj { Id = 5, Nev = "Verses epika" },
                    new Mufaj { Id = 6, Nev = "Ismeretterjesztő" });
            });

            modelBuilder.Entity<Konyv>(entity =>
            {
                entity.ToTable("konyvek", t =>
                {
                    t.HasCheckConstraint("chk_ar", "Ar >= 0");
                    t.HasCheckConstraint("chk_kiadas", "KiadasEve BETWEEN 1450 AND 2100");
                });

                entity.Property(k => k.Cim).HasMaxLength(100);
                entity.Property(k => k.Szerzo).HasMaxLength(100);
                entity.Property(k => k.Ar).HasPrecision(10, 2);
                entity.Property(k => k.Megjegyzes).HasMaxLength(255);
                entity.Property(k => k.Isbn).HasMaxLength(17);

                // 1:N kapcsolat. Restrict: műfaj nem törölhető, amíg könyv tartozik hozzá
                entity.HasOne(k => k.Mufaj)
                      .WithMany(m => m.Konyvek)
                      .HasForeignKey(k => k.MufajId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasData(
                    new Konyv { Id = 1, Cim = "Egri csillagok", Szerzo = "Gárdonyi Géza", KiadasEve = 1899, Ar = 3490m, Kolcsonozve = true, Megjegyzes = "Kötelező olvasmány", MufajId = 1 },
                    new Konyv { Id = 2, Cim = "A Pál utcai fiúk", Szerzo = "Molnár Ferenc", KiadasEve = 1906, Ar = 2990m, Kolcsonozve = false, Megjegyzes = "Kötelező olvasmány", MufajId = 2 },
                    new Konyv { Id = 3, Cim = "Abigél", Szerzo = "Szabó Magda", KiadasEve = 1970, Ar = 3990m, Kolcsonozve = true, MufajId = 2 },
                    new Konyv { Id = 4, Cim = "Tüskevár", Szerzo = "Fekete István", KiadasEve = 1957, Ar = 3290m, Kolcsonozve = false, MufajId = 2 },
                    new Konyv { Id = 5, Cim = "A kőszívű ember fiai", Szerzo = "Jókai Mór", KiadasEve = 1869, Ar = 4290m, Kolcsonozve = false, Megjegyzes = "Két kötetben", MufajId = 1 },
                    new Konyv { Id = 6, Cim = "Az arany ember", Szerzo = "Jókai Mór", KiadasEve = 1872, Ar = 3890m, Kolcsonozve = false, MufajId = 1 },
                    new Konyv { Id = 7, Cim = "Légy jó mindhalálig", Szerzo = "Móricz Zsigmond", KiadasEve = 1920, Ar = 2790m, Kolcsonozve = true, MufajId = 1 },
                    new Konyv { Id = 8, Cim = "A hobbit", Szerzo = "J. R. R. Tolkien", KiadasEve = 1937, Ar = 4490m, Kolcsonozve = false, Megjegyzes = "Illusztrált kiadás", MufajId = 3 },
                    new Konyv { Id = 9, Cim = "Harry Potter és a bölcsek köve", Szerzo = "J. K. Rowling", KiadasEve = 1997, Ar = 4990m, Kolcsonozve = true, MufajId = 3 },
                    new Konyv { Id = 10, Cim = "Gyilkosság az Orient expresszen", Szerzo = "Agatha Christie", KiadasEve = 1934, Ar = 3590m, Kolcsonozve = false, MufajId = 4 },
                    new Konyv { Id = 11, Cim = "Toldi", Szerzo = "Arany János", KiadasEve = 1846, Ar = 1990m, Kolcsonozve = false, Megjegyzes = "Kötelező olvasmány", MufajId = 5 },
                    new Konyv { Id = 12, Cim = "A kis herceg", Szerzo = "Antoine de Saint-Exupéry", KiadasEve = 1943, Ar = 2490m, Kolcsonozve = false, Megjegyzes = "Még nincs besorolva" });
            });
        }
    }
}
