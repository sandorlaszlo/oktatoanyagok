namespace Kalandjatek
{
    internal interface IParancs
    {
        string Nev { get; }
        string Leiras { get; }
        string Vegrehajt(Jatek j, string mit);           // a választ adja vissza, nem ír a konzolra
    }
}
