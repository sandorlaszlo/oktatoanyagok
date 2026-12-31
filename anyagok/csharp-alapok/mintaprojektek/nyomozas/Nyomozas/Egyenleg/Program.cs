namespace Egyenleg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int egyenleg = 200;
            for (int nap = 1; nap <= 365; nap++)
            {
                int mozgas = nap * 37 % 101 - 52;
                egyenleg += mozgas;
                if (nap % 30 == 0)
                {
                    egyenleg += 25;
                }
            }
            Console.WriteLine($"Év végén: {egyenleg} euró");
        }
    }
}
