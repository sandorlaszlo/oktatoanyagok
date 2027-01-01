from tura import Tura

def main():
    turak = beolvas("turak.csv")
    print(f"1. feladat: {len(turak)} túra adatai beolvasva.")
    print(f"2. feladat: Összesen {osszes_tav(turak):.1f} km.")

    t = leggyorsabb(turak)
    print(f"3. feladat: A leggyorsabb: {t.nev}, {t.sebesseg():.2f} km/h.")

    if van_hosszu(turak, 7 * 60):
        print("4. feladat: Volt 7 óránál hosszabb túra.")
    else:
        print("4. feladat: Nem volt 7 óránál hosszabb túra.")

    taj = input("5. feladat: Tájegység: ")
    print(f"   Átlagos szintemelkedés: {atlag_szint(turak, taj):.0f} m")

    db = mentes(turak, "nehéz", "nehez_turak.csv")
    print(f"6. feladat: {db} túra a nehez_turak.csv fájlban.")

def beolvas(fajlnev):
    turak: list[Tura] = []
    with open(fajlnev, encoding="utf-8") as f:
        f.readline()
        for sor in f:
            turak.append(Tura(sor))
    return turak

def osszes_tav(turak):
    osszeg = 0
    for t in turak:
        osszeg += t.tav
    return osszeg

def leggyorsabb(turak):
    legjobb = turak[0]
    for t in turak:
        if t.sebesseg() > legjobb.sebesseg():
            legjobb = t
    return legjobb

def van_hosszu(turak, perc):
    for t in turak:
        if t.percek > perc:
            return True
    return False

def atlag_szint(turak, tajegyseg):
    osszeg = 0
    db = 0
    for t in turak:
        if t.tajegyseg == tajegyseg:
            osszeg += t.szint
            db += 1
    if db == 0:                          # ilyen tájegység nincs
        return 0
    return osszeg / db

def mentes(turak, nehezseg, fajlnev):
    db = 0
    with open(fajlnev, "w", encoding="utf-8") as f:
        f.write("nev;tav;ido\n")
        for t in turak:
            if t.nehezseg == nehezseg:
                f.write(f"{t.nev};{str(t.tav).replace(".", ",")};{t.ido}\n")
                db += 1
    return db

if __name__ == "__main__":
    main()
