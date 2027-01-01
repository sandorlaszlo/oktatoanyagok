namespace Kalandjatek
{
    internal class Menj : IParancs
    {
        public string Nev => "menj";
        public string Leiras => "pl. menj észak";

        public string Vegrehajt(Jatek j, string mit)
        {
            foreach (Irany i in Enum.GetValues<Irany>())
            {
                if (Szoveg.Egyezik(Iranyok.Nev(i), mit))
                {
                    return Indul(j, j.Itt.Szomszed(i));
                }
            }
            return "Merre? Észak, kelet, dél vagy nyugat.";
        }

        private static string Indul(Jatek j, Helyszin? cel)
        {
            if (cel == null)
            {
                return "Arra nincs út.";
            }
            if (j.Itt.VanEllenfel && cel != j.Elozo)
            {
                return "Az ellenfeled elállja az utat. Csak visszafelé mehetsz.";
            }
            string s = "";
            if (cel.Zart)
            {
                if (!j.Hos.Taska.Van<Kulcs>())
                {
                    return "Zárva van. Kulcs kellene hozzá.";
                }
                cel.Kinyit();
                s = "A kulcs nagyot kattan a zárban.\n";
            }
            j.Atlep(cel);
            return s + cel.Leir();
        }
    }
}
