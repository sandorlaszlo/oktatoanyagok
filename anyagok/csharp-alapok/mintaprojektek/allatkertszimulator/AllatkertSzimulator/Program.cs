namespace AllatkertSzimulator
{
    internal class Program
    {
        private const string MentesFajl = "mentes.txt";
        private const int Cel = 3000;

        static void Main(string[] args)
        {
            Allatkert kert = Indulas();
            char valasz = ' ';
            while (valasz != '0' && !kert.Vege)
            {
                Console.Clear();
                AllapotKiir(kert);
                Console.WriteLine("\n1 etetés   2 takarmány   3 új állat   4 jegyár   5 KÖVETKEZŐ NAP   6 statisztika   0 mentés és kilépés");
                valasz = Console.ReadKey(true).KeyChar;
                try
                {
                    Vegrehajt(valasz, kert);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Nem sikerült. {e.Message}");
                }
                if (valasz != '0')
                {
                    Console.WriteLine("(tovább: bármelyik billentyű)");
                    Console.ReadKey(true);
                }
            }

            if (kert.Vege)
            {
                EredmenyKiir(kert);
                File.Delete(MentesFajl);                      // a befejezett játékot nem lehet folytatni
            }
        }

        static Allatkert Indulas()
        {
            Dictionary<string, Faj> fajok = Faj.Beolvas("fajok.csv");
            Random veletlen = new Random();
            if (File.Exists(MentesFajl))
            {
                Console.WriteLine("Van elmentett játék. Folytatod? (i/n)");
                if (Console.ReadKey(true).KeyChar == 'i')
                {
                    return Allatkert.Betolt(MentesFajl, fajok, veletlen);
                }
            }
            return new Allatkert(fajok, veletlen);
        }

        static void Vegrehajt(char valasz, Allatkert kert)
        {
            switch (valasz)
            {
                case '1': Etetes(kert); break;
                case '2': Takarmany(kert); break;
                case '3': UjAllat(kert); break;
                case '4':
                    kert.JegyaratAllit(BekerEgesz($"Új jegyár (0–{Allatkert.MaxJegyar}): "));
                    Console.WriteLine($"A jegy ára mostantól {kert.Jegyar} tallér.");
                    break;
                case '5': JelentesKiir(kert.KovetkezoNap()); break;
                case '6': StatisztikaKiir(kert); break;
                case '0': kert.Ment(MentesFajl); break;
                default: Console.WriteLine("Nincs ilyen menüpont."); break;
            }
        }

        static void AllapotKiir(Allatkert kert)
        {
            Console.WriteLine($"=== ÁLLATKERT ===   {kert.Nap}. nap / {Allatkert.UtolsoNap}   {kert.Penz} tallér   jegyár: {kert.Jegyar}   vonzerő: {kert.Vonzero}");
            foreach (Taplalek t in Enum.GetValues<Taplalek>())
            {
                Console.Write($"{t}: {kert.Raktar.Keszlet(t)} adag   ");
            }
            Console.WriteLine();
            foreach (Allat a in kert.Allatok)
            {
                string jel = (a.Beteg ? "beteg " : "") + (a.Ehes ? "éhes" : "");
                Console.WriteLine($"  {a.Nev,-14}{a.Faj.Nev,-10}[{new string('#', a.Jollakottsag / 10),-10}] {jel}");
            }
            Console.WriteLine($"  ({Allatkert.Ferohely - kert.Allatok.Count} szabad férőhely)");
        }

        static void Etetes(Allatkert kert)
        {
            string nev = Beker("Kit etetsz? (Enter: minden éhes állatot) ");
            if (nev == "")
            {
                Console.WriteLine($"{kert.EhesekEtetese()} állat evett.");
                return;
            }
            Allat? a = kert.Keres(nev);
            if (a == null)
            {
                Console.WriteLine("Nincs ilyen nevű állat.");
                return;
            }
            kert.Etet(a);
            Console.WriteLine($"{a.Nev} jóllakottsága: {a.Jollakottsag}%");
        }

        static void Takarmany(Allatkert kert)
        {
            Taplalek[] fajtak = Enum.GetValues<Taplalek>();
            for (int i = 0; i < fajtak.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {fajtak[i],-8}{Raktar.Egysegar(fajtak[i])} tallér/adag, az éheseknek hiányzik: {kert.Hianyzik(fajtak[i])}");
            }
            int melyik = BekerEgesz("Melyik? ");
            if (melyik < 1 || melyik > fajtak.Length)
            {
                Console.WriteLine("Nincs ilyen sorszám.");
                return;
            }
            kert.TakarmanytVesz(fajtak[melyik - 1], BekerEgesz("Hány adag? "));
            Console.WriteLine($"Megvan. Maradt {kert.Penz} tallér.");
        }

        static void UjAllat(Allatkert kert)
        {
            foreach (Faj f in kert.Fajok)
            {
                Console.WriteLine($"  {f.Nev,-10}{f.Ar,4} tallér   vonzerő {f.Vonzero,2}   naponta {f.NapiAdag} {f.Taplalek}");
            }
            string faj = Beker("Melyik faj? ");
            kert.AllatotVesz(faj, Beker("Mi legyen a neve? "));
            Console.WriteLine("Megérkezett az új lakó!");
        }

        static void JelentesKiir(NapiJelentes j)
        {
            Console.WriteLine($"{j.Nap}. nap, {j.Idojaras}: {j.Latogatok} látogató, bevétel {j.Bevetel}, kiadás {j.Kiadas} tallér");
            foreach (string e in j.Esemenyek)
            {
                Console.WriteLine($"  {e}");
            }
        }

        static void StatisztikaKiir(Allatkert kert)
        {
            int osszes = 0;
            NapiJelentes? legjobb = null;
            foreach (NapiJelentes j in kert.Jelentesek)
            {
                Console.WriteLine($"  {j.Nap,2}. nap {j.Idojaras,-8}{j.Latogatok,4} fő  {new string('#', j.Latogatok / 2)}");
                osszes += j.Latogatok;
                if (legjobb == null || j.Bevetel > legjobb.Bevetel)
                {
                    legjobb = j;
                }
            }
            Console.WriteLine($"Összes látogató: {osszes}");
            if (legjobb != null)
            {
                Console.WriteLine($"Legjobb bevétel: {legjobb.Bevetel} tallér ({legjobb.Nap}. nap)");
            }
        }

        static void EredmenyKiir(Allatkert kert)
        {
            Console.Clear();
            Console.WriteLine($"=== VÉGE ===   {kert.Penz} tallér, {kert.Allatok.Count} állat");
            StatisztikaKiir(kert);
            if (kert.Penz < 0)
            {
                Console.WriteLine("Az állatkert csődbe ment.");
            }
            else
            {
                Console.WriteLine(kert.Penz >= Cel ? "Elérted a célt, gratulálok!" : $"A célhoz {Cel - kert.Penz} tallér hiányzott.");
            }
        }

        static string Beker(string kerdes)
        {
            Console.Write(kerdes);
            return (Console.ReadLine() ?? "").Trim();
        }

        static int BekerEgesz(string kerdes)
        {
            int szam;
            while (!int.TryParse(Beker(kerdes), out szam))
            {
                Console.WriteLine("Egész számot kérek.");
            }
            return szam;
        }
    }
}
