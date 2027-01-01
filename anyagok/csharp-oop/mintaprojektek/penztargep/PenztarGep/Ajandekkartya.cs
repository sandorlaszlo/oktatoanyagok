namespace PenztarGep
{
    internal class Ajandekkartya : IFizetoeszkoz
    {
        private static int _kovetkezo = 1001;
        private readonly List<string> _naplo = new List<string>();

        public string Kod { get; }
        public int Egyenleg { get; private set; }
        public string Nev => $"ajándékkártya {Kod} ({Egyenleg:N0} Ft)";
        public IReadOnlyList<string> Naplo => _naplo;

        public Ajandekkartya(int osszeg)
        {
            Kod = $"AK-{_kovetkezo}";
            _kovetkezo++;
            Egyenleg = osszeg;
        }

        public int Levon(int osszeg)                 // részfizetés: amennyi van rajta
        {
            int levont = Math.Min(osszeg, Egyenleg);
            Egyenleg -= levont;
            if (levont > 0)
            {
                _naplo.Add($"vásárlás: {levont:N0} Ft");
            }
            return levont;
        }
    }
}
