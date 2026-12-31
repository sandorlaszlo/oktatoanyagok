namespace Kolcsonzo
{
    internal class Program
    {
        const int ELSO_ORA = 800;
        const int TOVABBI_ORA = 500;
        const int NAPI_MAX = 3000;

        static void Main(string[] args)
        {
            Teszt(45, 800);
            Teszt(60, 800);
            Teszt(61, 1300);
            Teszt(150, 1800);
            Teszt(600, 3000);
        }

        static void Teszt(int perc, int vart)
        {
            int kapott = Dij(perc);
            string jel = kapott == vart ? "OK  " : "HIBA";
            Console.WriteLine($"{jel} {perc,4} perc: várt {vart}, kapott {kapott}");
        }

        static int Dij(int perc)
        {
            int orak = perc / 60;
            int dij = ELSO_ORA;
            for (int i = 1; i <= orak; i++)
            {
                dij += TOVABBI_ORA;
            }
            if (dij > NAPI_MAX)
            {
                dij = ELSO_ORA;
            }
            return dij;
        }
    }
}
