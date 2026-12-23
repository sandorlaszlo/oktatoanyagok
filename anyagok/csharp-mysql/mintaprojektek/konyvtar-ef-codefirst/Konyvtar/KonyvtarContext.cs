using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Konyvtar
{
    // Code First: az adatbázis szerkezete ebből az osztályból és az entitásokból készül, migrációkkal
    public class KonyvtarContext : DbContext
    {
        public DbSet<Konyv> Konyvek { get; set; }
        public DbSet<Mufaj> Mufajok { get; set; }

        private static ServerVersion? szerverVerzio;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            szerverVerzio ??= ServerVersion.AutoDetect(Adatbazis.ConnectionString);
            optionsBuilder
                .UseMySql(Adatbazis.ConnectionString, szerverVerzio)
                // A generált SQL a Visual Studio Output ablakában látszik
                .LogTo(uzenet => Debug.WriteLine(uzenet), LogLevel.Information);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Magyar ábécé szerinti rendezés és összehasonlítás
            modelBuilder.UseCollation("utf8mb4_hungarian_ci");

            modelBuilder.Entity<Mufaj>(entity =>
            {
                entity.ToTable("mufajok");
                entity.Property(m => m.Nev).HasMaxLength(50);
                entity.HasIndex(m => m.Nev).IsUnique();         // két műfajnak nem lehet ugyanaz a neve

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

                entity.Property(k => k.LeltariSzam).HasMaxLength(10);
                entity.HasIndex(k => k.LeltariSzam).IsUnique();
                entity.Property(k => k.Cim).HasMaxLength(100);
                entity.Property(k => k.Szerzo).HasMaxLength(100);
                entity.Property(k => k.Isbn).HasMaxLength(17);          // pl. 978-963-07-1234-5
                entity.Property(k => k.Ar).HasPrecision(10, 2);
                entity.Property(k => k.Beszerezve).HasColumnType("date");
                entity.Property(k => k.Megjegyzes).HasMaxLength(255);
                entity.Property(k => k.Borito).HasColumnType("mediumtext");

                // Restrict: műfaj nem törölhető, amíg könyv tartozik hozzá
                entity.HasOne(k => k.Mufaj)
                      .WithMany(m => m.Konyvek)
                      .HasForeignKey(k => k.MufajId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasData(
                    new Konyv { Id = 1, LeltariSzam = "K-0001", Cim = "Egri csillagok", Szerzo = "Gárdonyi Géza", KiadasEve = 1899, Ar = 3490m, Beszerezve = new DateTime(2024, 9, 2), Kolcsonozve = true, Megjegyzes = "Kötelező olvasmány", MufajId = 1 },
                    new Konyv { Id = 2, LeltariSzam = "K-0002", Cim = "A Pál utcai fiúk", Szerzo = "Molnár Ferenc", KiadasEve = 1906, Ar = 2990m, Beszerezve = new DateTime(2024, 9, 2), Megjegyzes = "Kötelező olvasmány", MufajId = 2 },
                    new Konyv { Id = 3, LeltariSzam = "K-0003", Cim = "Abigél", Szerzo = "Szabó Magda", KiadasEve = 1970, Ar = 3990m, Beszerezve = new DateTime(2025, 2, 14), Kolcsonozve = true, MufajId = 2 },
                    new Konyv { Id = 4, LeltariSzam = "K-0004", Cim = "Tüskevár", Szerzo = "Fekete István", KiadasEve = 1957, Ar = 3290m, Beszerezve = new DateTime(2024, 11, 20), MufajId = 2 },
                    new Konyv { Id = 5, LeltariSzam = "K-0005", Cim = "A kőszívű ember fiai", Szerzo = "Jókai Mór", KiadasEve = 1869, Ar = 4290m, Beszerezve = new DateTime(2024, 9, 2), Megjegyzes = "Két kötetben", MufajId = 1 },
                    new Konyv { Id = 6, LeltariSzam = "K-0006", Cim = "Az arany ember", Szerzo = "Jókai Mór", KiadasEve = 1872, Ar = 3890m, Beszerezve = new DateTime(2025, 5, 6), MufajId = 1 },
                    new Konyv { Id = 7, LeltariSzam = "K-0007", Cim = "Légy jó mindhalálig", Szerzo = "Móricz Zsigmond", KiadasEve = 1920, Ar = 2790m, Beszerezve = new DateTime(2024, 9, 2), Kolcsonozve = true, MufajId = 1 },
                    new Konyv { Id = 8, LeltariSzam = "K-0008", Cim = "A hobbit", Szerzo = "J. R. R. Tolkien", KiadasEve = 1937, Ar = 4490m, Beszerezve = new DateTime(2026, 1, 12), Megjegyzes = "Illusztrált kiadás", MufajId = 3 },
                    new Konyv { Id = 9, LeltariSzam = "K-0009", Cim = "Harry Potter és a bölcsek köve", Szerzo = "J. K. Rowling", KiadasEve = 1997, Ar = 4990m, Beszerezve = new DateTime(2026, 1, 12), Kolcsonozve = true, MufajId = 3 },
                    new Konyv { Id = 10, LeltariSzam = "K-0010", Cim = "Gyilkosság az Orient expresszen", Szerzo = "Agatha Christie", KiadasEve = 1934, Ar = 3590m, Beszerezve = new DateTime(2025, 10, 9), MufajId = 4 },
                    new Konyv { Id = 11, LeltariSzam = "K-0011", Cim = "Toldi", Szerzo = "Arany János", KiadasEve = 1846, Ar = 1990m, Beszerezve = new DateTime(2024, 9, 2), Megjegyzes = "Kötelező olvasmány", MufajId = 5 },
                    new Konyv { Id = 12, LeltariSzam = "K-0012", Cim = "A kis herceg", Szerzo = "Antoine de Saint-Exupéry", KiadasEve = 1943, Ar = 2490m, Beszerezve = new DateTime(2026, 6, 1), Megjegyzes = "Még nincs besorolva" });
            });
        }
    }
}
