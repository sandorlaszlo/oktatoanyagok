namespace Kalandjatek
{
    internal class Vedd : IParancs
    {
        public string Nev => "vedd";
        public string Leiras => "pl. vedd tőr";

        public string Vegrehajt(Jatek j, string mit)
        {
            if (j.Itt.VanEllenfel)
            {
                return "Előbb az ellenfeleddel kell elbánnod.";
            }
            Targy? t = j.Itt.Targyak.Keres(mit);
            if (t == null)
            {
                return "Ilyen itt nincs.";
            }
            if (!j.Hos.Taska.Betesz(t))
            {
                return $"{t.Nev}: már nem bírod el. Most {j.Hos.Taska.Suly} kg van nálad.";
            }
            j.Itt.Targyak.Kivesz(t);
            return $"Eltetted: {t}";
        }
    }
}
