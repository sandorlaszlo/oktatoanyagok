namespace Kalandjatek
{
    internal static class Iranyok
    {
        private static readonly string[] _nevek = { "észak", "kelet", "dél", "nyugat" };

        public static string Nev(Irany i)
        {
            return _nevek[(int)i];
        }

        public static Irany Ellentete(Irany i)           // kettővel odébb van a szemközti
        {
            return (Irany)(((int)i + 2) % 4);
        }
    }
}
