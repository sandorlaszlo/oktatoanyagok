import tarolo
from meres import Meres, szamma

FAJL = "meresek.csv"

def main():
    meresek, hibak = tarolo.betolt(FAJL)
    print(f"{len(meresek)} mérés betöltve, {len(hibak)} hibás sor kihagyva.")
    valasz = menu()
    while valasz != "0":
        match valasz:
            case "1":
                for m in meresek:
                    print(m)
            case "2":
                meresek.append(merest_ker())
            case "3":
                if len(meresek) == 0:
                    print("Nincs adat.")
                else:
                    print(f"Átlag: {atlag(meresek):.1f} fok")
            case _:
                print("Nincs ilyen menüpont.")
        valasz = menu()
    tarolo.ment(FAJL, meresek)
    print("Elmentve.")

def menu():
    return input("1: lista, 2: új mérés, 3: átlag, 0: kilépés > ").strip()

def merest_ker():
    """Addig kérdez, amíg érvényes mérés nem jön létre."""
    nap = input("Nap: ")
    while True:
        try:
            return Meres(nap, szamma(input("Fok: ")))
        except ValueError as e:
            print(f"Nem jó: {e}")

def atlag(meresek):
    osszeg = 0
    for m in meresek:
        osszeg += m.fok
    return osszeg / len(meresek)

if __name__ == "__main__":
    main()
