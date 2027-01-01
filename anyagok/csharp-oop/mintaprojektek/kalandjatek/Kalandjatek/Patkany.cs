namespace Kalandjatek
{
    internal class Patkany : Ellenfel
    {
        public Patkany() : base("óriáspatkány", 10, 3)
        {
        }

        protected override int Csapas()
        {
            return Ero;
        }
    }
}
