from auto import Auto
from kolcsonzo import Kolcsonzo

def main():
    k = Kolcsonzo()
    minta_adatok(k)
    valasz = menu()
    while valasz != "0":
        match valasz:
            case "1":
                kiir(k.autok)
            case "2":
                kiir(k.szabadok())
            case "3":
                kiadas(k)
            case "4":
                visszavetel(k)
            case "5":
                print(f"A legtöbbet futott: {k.legtobbet_futott().tipus}")
            case _:
                print("Nincs ilyen menüpont.")
        valasz = menu()

def menu():
    return input("1: mind, 2: szabadok, 3: kiadás, 4: vissza, 5: statisztika, 0: kilépés > ").strip()

def kiir(autok):
    for a in autok:
        print(a)

def kiadas(k: Kolcsonzo):
    auto = k.keres(input("Rendszám: "))
    if auto is None:
        print("Nincs ilyen autónk.")
    elif auto.kiad():
        print(f"Jó utat! {auto.tipus}, {auto.napi_dij} Ft naponta.")
    else:
        print("Ez az autó már ki van adva.")

def visszavetel(k: Kolcsonzo):
    auto = k.keres(input("Rendszám: "))
    if auto is None or auto.szabad:
        print("Ilyen autót nem adtunk ki.")
    else:
        auto.visszavesz(int(input("Megtett km: ")))
        print("Köszönjük!")

def minta_adatok(k: Kolcsonzo):
    k.felvesz(Auto("ABC-123", "Suzuki Swift", 9000, 48200))
    k.felvesz(Auto("RTX-407", "Skoda Octavia", 14000, 48000))
    k.felvesz(Auto("KLM-555", "Toyota Yaris", 11000, 12350))

if __name__ == "__main__":
    main()
