namespace Kalandjatek
{
    internal class TaskaMutat : IParancs
    {
        public string Nev => "táska";
        public string Leiras => "mi van nálad, hogy vagy";

        public string Vegrehajt(Jatek j, string mit)
        {
            Hos h = j.Hos;
            string s = $"{h.Nev}, életerő: {h.Eletero}/{h.MaxEletero}, sebzés: {h.Sebzes}, teher: {h.Taska.Suly} kg";
            foreach (Targy t in h.Taska.Sorban())
            {
                s += $"\n- {t}{(t == h.Fegyver ? ", kézben" : "")}";
            }
            return s;
        }
    }
}
