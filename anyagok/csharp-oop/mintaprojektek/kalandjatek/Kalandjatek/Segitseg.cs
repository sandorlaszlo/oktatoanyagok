namespace Kalandjatek
{
    internal class Segitseg : IParancs
    {
        public string Nev => "segítség";
        public string Leiras => "ez a lista";

        public string Vegrehajt(Jatek j, string mit)
        {
            string s = "Parancsok (elég az elejük, ékezet nélkül is):";
            foreach (IParancs p in j.Parancsok)          // az új parancs magától megjelenik
            {
                s += $"\n  {p.Nev,-9} {p.Leiras}";
            }
            return s;
        }
    }
}
