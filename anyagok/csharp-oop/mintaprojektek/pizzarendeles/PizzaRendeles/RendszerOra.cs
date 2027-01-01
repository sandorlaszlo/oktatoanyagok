namespace PizzaRendeles
{
    internal class RendszerOra : IOra
    {
        public int Ora => DateTime.Now.Hour;
    }
}
