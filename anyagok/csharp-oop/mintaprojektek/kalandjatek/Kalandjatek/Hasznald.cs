namespace Kalandjatek
{
    internal class Hasznald : IParancs
    {
        public string Nev => "használd";
        public string Leiras => "pl. használd gyógyital";

        public string Vegrehajt(Jatek j, string mit)
        {
            Targy? t = j.Hos.Taska.Keres(mit);
            if (t == null)
            {
                return "Ilyen nincs nálad.";
            }
            if (t is IHasznalhato h)                     // nem érdekli, mi az, csak hogy használható-e
            {
                if (h.Elfogy)
                {
                    j.Hos.Taska.Kivesz(t);
                }
                return h.Hasznal(j.Hos);
            }
            return $"{t.Nev}: ezzel most nem tudsz mit kezdeni.";
        }
    }
}
