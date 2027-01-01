namespace AllatkertSzimulator
{
    internal class Allatkert
    {
        public const int Ferohely = 8;
        public const int UtolsoNap = 20;
        public const int MaxJegyar = 20;
        private const int AlapKoltseg = 20;
        private const int OrvosDij = 25;

        private Dictionary<string, Faj> _fajok;
        private Random _veletlen;
        private List<Allat> _allatok = new List<Allat>();
        private Queue<Allat> _orvosnal = new Queue<Allat>();
        private List<NapiJelentes> _jelentesek = new List<NapiJelentes>();

        public Raktar Raktar { get; } = new Raktar();
        public int Nap { get; private set; } = 1;
        public int Penz { get; private set; } = 500;
        public int Jegyar { get; private set; } = 5;

        public bool Vege => Nap > UtolsoNap || Penz < 0;
        public List<Allat> Allatok => new List<Allat>(_allatok);          // másolat: az eredetit nem adjuk ki
        public List<Faj> Fajok => new List<Faj>(_fajok.Values);
        public List<NapiJelentes> Jelentesek => new List<NapiJelentes>(_jelentesek);

        public int Vonzero
        {
            get
            {
                int osszeg = 0;
                HashSet<string> lathatoFajok = new HashSet<string>();
                foreach (Allat a in _allatok)
                {
                    if (a.Latogathato)
                    {
                        osszeg += a.Faj.Vonzero;
                        lathatoFajok.Add(a.Faj.Nev);
                    }
                }
                return osszeg + 3 * lathatoFajok.Count;                   // a változatosság is vonzó
            }
        }

        public Allatkert(Dictionary<string, Faj> fajok, Random veletlen)
        {
            _fajok = fajok;
            _veletlen = veletlen;
        }

        public Allat? Keres(string nev)
        {
            foreach (Allat a in _allatok)
            {
                if (a.Nev.ToLower() == nev.ToLower())
                {
                    return a;
                }
            }
            return null;
        }

        private void Fizet(int osszeg)
        {
            if (osszeg > Penz)
            {
                throw new InvalidOperationException($"Nincs elég pénz: {osszeg} tallér kell, {Penz} van.");
            }
            Penz -= osszeg;
        }

        public void AllatotVesz(string fajnev, string nev)
        {
            if (_allatok.Count == Ferohely)
            {
                throw new InvalidOperationException("Nincs több férőhely.");
            }
            if (!_fajok.TryGetValue(fajnev.ToLower(), out Faj? faj))
            {
                throw new ArgumentException($"Nincs ilyen faj: {fajnev}");
            }
            if (nev == "" || nev.Contains(';') || Keres(nev) != null)     // a pontosvessző a mentést rontaná el
            {
                throw new ArgumentException("Egyedi név kell, pontosvessző nélkül.");
            }
            Fizet(faj.Ar);                                                // csak ha már minden rendben
            _allatok.Add(new Allat(nev, faj));
        }

        public void TakarmanytVesz(Taplalek t, int adag)
        {
            if (adag <= 0)
            {
                throw new ArgumentException("A mennyiség legyen pozitív.");
            }
            Fizet(adag * Raktar.Egysegar(t));
            Raktar.Betesz(t, adag);
        }

        public int Hianyzik(Taplalek t)                                   // mennyi kell még az éheseknek?
        {
            int kell = 0;
            foreach (Allat a in _allatok)
            {
                if (a.Ehes && a.Faj.Taplalek == t)
                {
                    kell += a.Faj.NapiAdag;
                }
            }
            return Math.Max(0, kell - Raktar.Keszlet(t));
        }

        public void JegyaratAllit(int ar)
        {
            if (ar < 0 || ar > MaxJegyar)
            {
                throw new ArgumentException($"A jegyár 0 és {MaxJegyar} tallér között lehet.");
            }
            Jegyar = ar;
        }

        public void Etet(Allat a)
        {
            Raktar.Kivesz(a.Faj.Taplalek, a.Faj.NapiAdag);                // ha nincs elég, itt kivétel keletkezik
            a.Eszik();
        }

        public int EhesekEtetese()
        {
            int db = 0;
            foreach (Allat a in _allatok)
            {
                if (a.Ehes)
                {
                    Etet(a);
                    db++;
                }
            }
            return db;
        }

        public NapiJelentes KovetkezoNap()
        {
            NapiJelentes j = new NapiJelentes(Nap, (Idojaras)_veletlen.Next(3));
            LatogatokJonnek(j);
            OrvosDolgozik(j);
            EjszakaTelik(j);
            Penz += j.Bevetel - j.Kiadas;
            _jelentesek.Add(j);
            Nap++;
            return j;
        }

        private void LatogatokJonnek(NapiJelentes j)
        {
            int szazalek = 100;
            switch (j.Idojaras)
            {
                case Idojaras.Napos: szazalek = 130; break;
                case Idojaras.Zivatar: szazalek = 60; break;
            }
            int alap = Vonzero * (MaxJegyar - Jegyar) / MaxJegyar;        // drágább jegyre kevesebben jönnek
            j.Latogatok = alap * szazalek / 100;
            j.Bevetel = j.Latogatok * Jegyar;
            j.Kiadas = AlapKoltseg;
        }

        private void OrvosDolgozik(NapiJelentes j)
        {
            if (_orvosnal.TryDequeue(out Allat? a))                       // naponta egy állat: aki a legrégebben vár
            {
                a.Meggyogyul();
                j.Kiadas += OrvosDij;
                j.Esemenyek.Add($"{a.Nev} meggyógyult.");
            }
        }

        private void EjszakaTelik(NapiJelentes j)
        {
            for (int i = _allatok.Count - 1; i >= 0; i--)                 // hátulról, mert törölhetünk is
            {
                Allat a = _allatok[i];
                a.Megehezik();
                if (a.Beteg)
                {
                    continue;                                             // már az orvosra vár
                }
                if (a.Jollakottsag == 0)
                {
                    _allatok.RemoveAt(i);
                    j.Esemenyek.Add($"{a.Nev} túl sokat éhezett, másik állatkertbe költözött.");
                }
                else if (_veletlen.Next(100) < (a.Jollakottsag < 30 ? 25 : 5))
                {
                    a.Megbetegszik();
                    _orvosnal.Enqueue(a);
                    j.Esemenyek.Add($"{a.Nev} megbetegedett, az orvosra vár.");
                }
            }
        }

        public void Ment(string fajlnev)
        {
            using StreamWriter sw = new StreamWriter(fajlnev);
            sw.WriteLine($"{Nap};{Penz};{Jegyar}");
            foreach (Taplalek t in Enum.GetValues<Taplalek>())
            {
                sw.WriteLine($"{t};{Raktar.Keszlet(t)}");
            }
            foreach (Allat a in _allatok)
            {
                sw.WriteLine($"{a.Nev};{a.Faj.Nev};{a.Jollakottsag};{(a.Beteg ? 1 : 0)}");
            }
        }

        public static Allatkert Betolt(string fajlnev, Dictionary<string, Faj> fajok, Random veletlen)
        {
            Allatkert kert = new Allatkert(fajok, veletlen);
            string[] sorok = File.ReadAllLines(fajlnev);
            string[] elso = sorok[0].Split(';');
            kert.Nap = int.Parse(elso[0]);
            kert.Penz = int.Parse(elso[1]);
            kert.Jegyar = int.Parse(elso[2]);

            int takarmanyDb = Enum.GetValues<Taplalek>().Length;
            for (int i = 1; i < sorok.Length; i++)
            {
                string[] adat = sorok[i].Split(';');
                if (i <= takarmanyDb)
                {
                    int adag = int.Parse(adat[1]);
                    if (adag > 0)
                    {
                        kert.Raktar.Betesz(Enum.Parse<Taplalek>(adat[0]), adag);
                    }
                    continue;
                }
                Allat a = new Allat(adat[0], fajok[adat[1]], int.Parse(adat[2]));
                kert._allatok.Add(a);
                if (adat[3] == "1")
                {
                    a.Megbetegszik();
                    kert._orvosnal.Enqueue(a);                            // a várakozók sorrendje nincs elmentve
                }
            }
            return kert;
        }
    }
}
