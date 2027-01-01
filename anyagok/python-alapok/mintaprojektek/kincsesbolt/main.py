# Kincsesbolt: vásárlás egy fantasy boltban

ARUK = ["gyógyital", "kötél", "fáklya", "varázskard"]
ARAK = [30, 15, 5, 400]

def main():
    arany = 100
    taska = []

    valasz = menu(arany)
    while valasz != 0:
        if valasz == 1:
            arulista()
        elif valasz == 2:
            arany = vasarlas(arany, taska)
        elif valasz == 3:
            taska_kiirasa(taska)
        valasz = menu(arany)

    print(f"Viszlát! Elköltöttél {100 - arany} aranyat.")

def menu(arany):
    print()
    print(f"[{arany} arany] 1: áruk, 2: vásárlás, 3: táska, 0: kilépés")
    return szamot_ker("Választás: ", 0, 3)

def szamot_ker(kerdes, also, felso):
    szam = int(input(kerdes))
    while szam < also or szam > felso:
        szam = int(input(f"{also} és {felso} között! {kerdes}"))
    return szam

def arulista():
    for i in range(len(ARUK)):
        print(f"  {i + 1}. {ARUK[i]:<12}{ARAK[i]:>4} arany")

def vasarlas(arany, taska):
    """Megveszi a kiválasztott árut, és visszaadja a megmaradt aranyat."""
    i = szamot_ker("Melyiket (1-4)? ", 1, len(ARUK)) - 1
    if ARAK[i] > arany:
        print("  Erre nincs elég aranyad.")
        return arany
    taska.append(ARUK[i])
    print(f"  Megvetted: {ARUK[i]}")
    return arany - ARAK[i]

def taska_kiirasa(taska):
    if len(taska) == 0:
        print("  Üres a táskád.")
    else:
        print(f"  A táskádban: {', '.join(taska)}")

main()
