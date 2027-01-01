import teendok
from bevitel import nem_ures, sorszam

def main():
    print("=== TEENDŐLISTA ===")
    valasz = menu()
    while valasz != "0":
        match valasz:
            case "1":
                teendok.uj(nem_ures("Új teendő: "))
            case "2":
                lista()
            case "3":
                if van_mit():
                    teendok.pipal(sorszam("Melyik? ", len(teendok.szovegek)))
            case "4":
                if van_mit():
                    i = sorszam("Melyik? ", len(teendok.szovegek))
                    print(f"Törölve: {teendok.torol(i)}")
            case _:
                print("Nincs ilyen menüpont.")
        valasz = menu()
    print("Viszlát!")

def menu():
    return input("1: új, 2: lista, 3: pipa, 4: törlés, 0: kilépés > ").strip()

def van_mit():
    if len(teendok.szovegek) == 0:
        print("Üres a lista.")
        return False
    return True

def lista():
    for sor in teendok.sorok():
        print(sor)
    print(f"Hátravan: {teendok.hatravan()}")

if __name__ == "__main__":
    main()
