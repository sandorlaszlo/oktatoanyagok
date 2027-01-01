namespace Kalandjatek
{
    internal class Tamadj : IParancs
    {
        private const int KockaOldal = 4;

        public string Nev => "támadj";
        public string Leiras => "egy kör harc";

        public string Vegrehajt(Jatek j, string mit)
        {
            Ellenfel? e = j.Itt.Ellenfel;
            if (e == null || !e.El)
            {
                return "Nincs itt kivel harcolni.";
            }
            int sebzes = j.Hos.Sebzes + j.Kocka.Dob(KockaOldal);
            e.Serul(sebzes);
            string s = $"Ütsz: -{sebzes}. {e.Leir()}";
            if (!e.El)
            {
                return s + "\nLegyőzted!";
            }
            int vissza = e.Tamad();
            j.Hos.Serul(vissza);
            return s + $"\nVisszaüt: -{vissza}. Életerőd: {j.Hos.Eletero}/{j.Hos.MaxEletero}";
        }
    }
}
