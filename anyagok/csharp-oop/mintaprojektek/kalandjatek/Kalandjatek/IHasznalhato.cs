namespace Kalandjatek
{
    internal interface IHasznalhato
    {
        bool Elfogy { get; }
        string Hasznal(Hos hos);                         // elvégzi, és elmondja, mi történt
    }
}
