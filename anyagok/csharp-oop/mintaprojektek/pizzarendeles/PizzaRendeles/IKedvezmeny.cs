namespace PizzaRendeles
{
    internal interface IKedvezmeny
    {
        string Nev { get; }

        int Levonas(Rendeles r);
    }
}
