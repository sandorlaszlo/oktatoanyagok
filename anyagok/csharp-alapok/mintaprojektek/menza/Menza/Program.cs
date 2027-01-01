namespace Menza
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random veletlen = new Random(3);             // fix kezdőérték, hogy összehasonlítható legyen
            Etkezde menza = new Etkezde(9);

            for (int kor = 1; kor <= 10; kor++)
            {
                menza.TalcakVissza(kor);

                int erkezett = veletlen.Next(0, 5);
                for (int i = 0; i < erkezett; i++)
                {
                    menza.Beall(new Diak($"D{veletlen.Next(10, 40)}", kor));
                }

                List<string> esemenyek = menza.Kiszolgal(kor);
                Console.WriteLine($"{kor,2}. kör: {erkezett} érkezett, {menza.Varakozik} vár, {menza.Talcak} szabad tálca");
                foreach (string e in esemenyek)
                {
                    Console.WriteLine($"         {e}");
                }
            }

            Console.WriteLine($"\nKiadott adagok: {menza.Adagok}");
            Console.WriteLine($"Tálcák, amelyek végig a halom alján maradtak: {menza.ErintetlenTalcak}");
        }
    }
}
