namespace Kalandjatek
{
    internal class Palya
    {
        public Helyszin Kezdet { get; }
        public Targy Cel { get; } = new Kincs("Holdkő", 3, 500);

        public Palya()
        {
            Helyszin tabor = new Helyszin("Tábor", "Pislákol a tűz, mögötted az erdő. Északra egy barlang szája ásít.");
            Helyszin csarnok = new Helyszin("Csarnok", "Hatalmas terem, a falakon nedves moha.", new Patkany(), false);
            Helyszin kamra = new Helyszin("Kamra", "Poros polcok, törött korsók.");
            Helyszin orszoba = new Helyszin("Őrszoba", "Rozsdás páncélok sorakoznak a fal mellett.", new Csontvaz(), false);
            Helyszin kincstar = new Helyszin("Kincstár", "Aranyfény vibrál a falakon.", new Sarkany(), true);

            tabor.Osszekot(Irany.Eszak, csarnok);
            csarnok.Osszekot(Irany.Nyugat, kamra);
            csarnok.Osszekot(Irany.Kelet, orszoba);
            csarnok.Osszekot(Irany.Eszak, kincstar);

            tabor.Targyak.Betesz(new Fegyver("tőr", 1, 4));
            kamra.Targyak.Betesz(new Gyogyital());
            kamra.Targyak.Betesz(new Kincs("gyűrű", 1, 80));
            orszoba.Targyak.Betesz(new Kulcs());
            orszoba.Targyak.Betesz(new Fegyver("kard", 4, 7));
            orszoba.Targyak.Betesz(new Gyogyital());
            kincstar.Targyak.Betesz(new Kincs("serleg", 5, 200));
            kincstar.Targyak.Betesz(Cel);
            Kezdet = tabor;
        }
    }
}
