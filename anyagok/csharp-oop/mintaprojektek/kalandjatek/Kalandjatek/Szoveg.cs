namespace Kalandjatek
{
    internal static class Szoveg
    {
        public static bool Egyezik(string nev, string beirt)     // „kar”, „KARD” és „kardot” is jó a kardhoz
        {
            string a = Egyszerusit(nev);
            string b = Egyszerusit(beirt);
            return b.Length >= 2 && (a.StartsWith(b) || b.StartsWith(a));
        }

        private static string Egyszerusit(string s)
        {
            s = s.Trim().ToLower();
            string mit = "áéíóöőúüű";
            string mire = "aeiooouuu";
            for (int i = 0; i < mit.Length; i++)
            {
                s = s.Replace(mit[i], mire[i]);
            }
            return s;
        }
    }
}
