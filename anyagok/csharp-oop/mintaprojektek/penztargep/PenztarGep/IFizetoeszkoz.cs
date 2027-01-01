namespace PenztarGep
{
    internal interface IFizetoeszkoz
    {
        string Nev { get; }

        int Levon(int osszeg);                       // visszaadja, mennyit sikerült ebből kifizetni
    }
}
