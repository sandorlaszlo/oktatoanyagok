namespace Konyvtar
{
    // Code First: a konyvtar_ef adatbázist a migrációk hozzák létre, előre nem kell léteznie.
    public static class Adatbazis
    {
        // XAMPP alapbeállítás: root felhasználó, üres jelszó
        public const string ConnectionString =
            "Server=localhost; Database=konyvtar_ef; Uid=root; Pwd=; CharSet=utf8mb4;";
    }
}
