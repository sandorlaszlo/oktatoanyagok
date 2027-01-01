namespace Kalandjatek
{
    internal class Kilepes : IParancs
    {
        public string Nev => "kilépés";
        public string Leiras => "feladod";

        public string Vegrehajt(Jatek j, string mit)
        {
            j.Kilep();
            return "Hazaindulsz. Talán majd holnap.";
        }
    }
}
