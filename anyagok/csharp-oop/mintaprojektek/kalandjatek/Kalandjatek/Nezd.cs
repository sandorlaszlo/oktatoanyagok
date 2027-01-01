namespace Kalandjatek
{
    internal class Nezd : IParancs
    {
        public string Nev => "nézd";
        public string Leiras => "körülnézel";

        public string Vegrehajt(Jatek j, string mit)
        {
            return j.Itt.Leir();
        }
    }
}
