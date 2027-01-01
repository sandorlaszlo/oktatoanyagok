namespace Kalandjatek
{
    internal class IgaziKocka : IKocka
    {
        private readonly Random _veletlen = new Random();

        public int Dob(int oldal)
        {
            return _veletlen.Next(1, oldal + 1);
        }
    }
}
