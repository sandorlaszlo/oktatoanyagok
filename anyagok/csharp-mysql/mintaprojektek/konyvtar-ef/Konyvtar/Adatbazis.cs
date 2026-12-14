namespace Konyvtar
{
    // Két adatelérő osztály (Konyv, Mufaj) is használja a kapcsolati sztringet,
    // ezért egy közös helyre került: ha más a szerver vagy az adatbázis neve,
    // csak itt kell átírni.
    public static class Adatbazis
    {
        // XAMPP alapbeállítás: root felhasználó, üres jelszó
        public const string ConnectionString = "Server=localhost; Database=konyvtar; Uid=root; Pwd=; CharSet=utf8mb4;";
    }
}
