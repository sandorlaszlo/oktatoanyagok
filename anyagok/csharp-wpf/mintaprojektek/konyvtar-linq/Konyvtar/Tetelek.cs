namespace Konyvtar
{
    // A programozási tételek kétféleképpen: ciklussal és LINQ-kal.
    // Mindegyik pár ugyanazt az eredményt adja; a felület egymás mellett mutatja a kettőt.
    public static class Tetelek
    {
        // ---------- Összegzés: az összes könyv ára ----------
        public static int OsszAr_Ciklus(List<Konyv> konyvek)
        {
            int osszeg = 0;
            foreach (Konyv k in konyvek)
            {
                osszeg += k.Ar;
            }
            return osszeg;
        }

        public static int OsszAr_Linq(List<Konyv> konyvek)
        {
            return konyvek.Sum(k => k.Ar);
        }

        // ---------- Összegzés (átlag): az átlagos oldalszám ----------
        public static double AtlagOldal_Ciklus(List<Konyv> konyvek)
        {
            int osszeg = 0;
            foreach (Konyv k in konyvek)
            {
                osszeg += k.Oldalszam;
            }
            return (double)osszeg / konyvek.Count;
        }

        public static double AtlagOldal_Linq(List<Konyv> konyvek)
        {
            return konyvek.Average(k => k.Oldalszam);
        }

        // ---------- Megszámlálás: hány könyv adott műfajú ----------
        public static int Darab_Ciklus(List<Konyv> konyvek, string mufaj)
        {
            int db = 0;
            foreach (Konyv k in konyvek)
            {
                if (k.Mufaj == mufaj)
                {
                    db++;
                }
            }
            return db;
        }

        public static int Darab_Linq(List<Konyv> konyvek, string mufaj)
        {
            return konyvek.Count(k => k.Mufaj == mufaj);
        }

        // ---------- Eldöntés: van-e az adott évnél régebbi könyv ----------
        public static bool VanRegebbi_Ciklus(List<Konyv> konyvek, int ev)
        {
            int i = 0;
            while (i < konyvek.Count && !(konyvek[i].KiadasEve < ev))
            {
                i++;
            }
            return i < konyvek.Count;
        }

        public static bool VanRegebbi_Linq(List<Konyv> konyvek, int ev)
        {
            return konyvek.Any(k => k.KiadasEve < ev);
        }

        // ---------- Eldöntés (mind): minden könyv legalább ennyibe kerül-e ----------
        public static bool MindLegalabb_Ciklus(List<Konyv> konyvek, int ar)
        {
            int i = 0;
            while (i < konyvek.Count && konyvek[i].Ar >= ar)
            {
                i++;
            }
            return i == konyvek.Count;
        }

        public static bool MindLegalabb_Linq(List<Konyv> konyvek, int ar)
        {
            return konyvek.All(k => k.Ar >= ar);
        }

        // ---------- Kiválasztás: az adott szerző első könyve (tudjuk, hogy van) ----------
        public static Konyv ElsoSzerzotol_Ciklus(List<Konyv> konyvek, string szerzo)
        {
            int i = 0;
            while (konyvek[i].Szerzo != szerzo)
            {
                i++;
            }
            return konyvek[i];
        }

        public static Konyv ElsoSzerzotol_Linq(List<Konyv> konyvek, string szerzo)
        {
            return konyvek.First(k => k.Szerzo == szerzo);
        }

        // ---------- Keresés: az első könyv, amelynek címében szerepel a szöveg (lehet, hogy nincs) ----------
        public static Konyv? Kereses_Ciklus(List<Konyv> konyvek, string szoveg)
        {
            int i = 0;
            while (i < konyvek.Count && !konyvek[i].Cim.ToLower().Contains(szoveg.ToLower()))
            {
                i++;
            }
            if (i < konyvek.Count)
            {
                return konyvek[i];
            }
            return null;
        }

        public static Konyv? Kereses_Linq(List<Konyv> konyvek, string szoveg)
        {
            return konyvek.FirstOrDefault(k => k.Cim.ToLower().Contains(szoveg.ToLower()));
        }

        // ---------- Szélsőérték: a leghosszabb könyv ----------
        public static Konyv Leghosszabb_Ciklus(List<Konyv> konyvek)
        {
            Konyv max = konyvek[0];
            foreach (Konyv k in konyvek)
            {
                if (k.Oldalszam > max.Oldalszam)
                {
                    max = k;
                }
            }
            return max;
        }

        public static Konyv Leghosszabb_Linq(List<Konyv> konyvek)
        {
            return konyvek.MaxBy(k => k.Oldalszam)!;   // a ! : tudjuk, hogy a lista nem üres, így nem null
        }

        // ---------- Kiválogatás: az adott műfajú könyvek ----------
        public static List<Konyv> Mufaju_Ciklus(List<Konyv> konyvek, string mufaj)
        {
            List<Konyv> eredmeny = new List<Konyv>();
            foreach (Konyv k in konyvek)
            {
                if (k.Mufaj == mufaj)
                {
                    eredmeny.Add(k);
                }
            }
            return eredmeny;
        }

        public static List<Konyv> Mufaju_Linq(List<Konyv> konyvek, string mufaj)
        {
            return konyvek.Where(k => k.Mufaj == mufaj).ToList();
        }

        // ---------- Másolás: a könyvek címe és kiadási éve szövegként ----------
        public static List<string> Cimek_Ciklus(List<Konyv> konyvek)
        {
            List<string> eredmeny = new List<string>();
            foreach (Konyv k in konyvek)
            {
                eredmeny.Add($"{k.Cim} ({k.KiadasEve})");
            }
            return eredmeny;
        }

        public static List<string> Cimek_Linq(List<Konyv> konyvek)
        {
            return konyvek.Select(k => $"{k.Cim} ({k.KiadasEve})").ToList();
        }

        // ---------- Rendezés: kiadási év szerint, azon belül cím szerint ----------
        // Ciklussal: minimumkiválasztásos rendezés egy másolaton (az eredeti lista sorrendje marad).
        public static List<Konyv> Rendezett_Ciklus(List<Konyv> konyvek)
        {
            List<Konyv> lista = new List<Konyv>(konyvek);
            for (int i = 0; i < lista.Count - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < lista.Count; j++)
                {
                    if (Elobb(lista[j], lista[min]))
                    {
                        min = j;
                    }
                }
                (lista[i], lista[min]) = (lista[min], lista[i]);   // csere
            }
            return lista;
        }

        private static bool Elobb(Konyv a, Konyv b)
        {
            if (a.KiadasEve != b.KiadasEve)
            {
                return a.KiadasEve < b.KiadasEve;
            }
            return string.Compare(a.Cim, b.Cim) < 0;
        }

        public static List<Konyv> Rendezett_Linq(List<Konyv> konyvek)
        {
            return konyvek.OrderBy(k => k.KiadasEve).ThenBy(k => k.Cim).ToList();
        }
    }
}
