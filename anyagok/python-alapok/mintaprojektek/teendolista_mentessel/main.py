import tarolo
from teendo import Teendo

def main():
    teendok = tarolo.betolt()
    print(f"{len(teendok)} teendő betöltve.")
    valasz = menu()
    while valasz != "0":
        match valasz:
            case "1":
                kiir(teendok)
            case "2":
                teendok.append(Teendo(input("Új teendő: ")))
            case "3":
                i = sorszam(teendok)
                if i != -1:
                    teendok[i].pipal()
            case "4":
                maradnak = []
                for t in teendok:
                    if not t.kesz:
                        maradnak.append(t)
                print(f"{len(teendok) - len(maradnak)} kész teendő törölve.")
                teendok = maradnak
            case _:
                print("Nincs ilyen menüpont.")
        valasz = menu()
    tarolo.ment(teendok)
    print("Elmentve. Viszlát!")

def menu():
    return input("1: lista, 2: új, 3: pipa, 4: készek törlése, 0: kilépés > ").strip()

def kiir(teendok):
    for i in range(len(teendok)):
        print(f"{i + 1}. {teendok[i]}")

def sorszam(teendok):
    """A kiválasztott teendő indexe, vagy -1."""
    valasz = input("Melyik? ").strip()
    if valasz.isdigit() and 1 <= int(valasz) <= len(teendok):
        return int(valasz) - 1
    print("Nincs ilyen sorszám.")
    return -1

if __name__ == "__main__":
    main()
