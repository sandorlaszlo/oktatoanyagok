# Meccsnapló: egy kézilabdacsapat szezonja, minden kérdésre egy tétel

ELLENFEL = ["Sasok", "Medvék", "Farkasok", "Hiúzok", "Bölények", "Keselyűk"]
LOTT = [28, 31, 24, 30, 27, 35]
KAPOTT = [25, 31, 29, 22, 26, 20]

def main():
    print("=== MECCSNAPLÓ ===")
    print(f"Lőtt gólok: {osszeg(LOTT)}, átlag: {osszeg(LOTT) / len(LOTT):.1f}")
    print(f"Győzelmek: {gyozelmek()}")

    if volt_e_dontetlen():
        print("Volt döntetlen.")
    else:
        print("Nem volt döntetlen.")

    i = elso_vereseg()
    if i == -1:
        print("Veretlenek maradtunk!")
    else:
        print(f"Az első vereség: {i + 1}. meccs, {ELLENFEL[i]} ellen")

    i = legnagyobb_gyozelem()
    print(f"A legsimább meccs: {ELLENFEL[i]}, {LOTT[i]}-{KAPOTT[i]}")

    keresett = input("Melyik ellenfél érdekel? ")
    i = kereses(ELLENFEL, keresett)
    if i == -1:
        print("Nem játszottunk ellenük.")
    else:
        print(f"{keresett}: {LOTT[i]}-{KAPOTT[i]}")

def osszeg(lista):                         # összegzés
    s = 0
    for x in lista:
        s += x
    return s

def gyozelmek():                           # megszámlálás
    db = 0
    for i in range(len(LOTT)):
        if LOTT[i] > KAPOTT[i]:
            db += 1
    return db

def volt_e_dontetlen():                    # eldöntés
    for i in range(len(LOTT)):
        if LOTT[i] == KAPOTT[i]:
            return True
    return False

def elso_vereseg():                        # keresés
    for i in range(len(LOTT)):
        if LOTT[i] < KAPOTT[i]:
            return i
    return -1

def legnagyobb_gyozelem():                 # maximumkiválasztás
    hely = 0
    for i in range(1, len(LOTT)):
        if LOTT[i] - KAPOTT[i] > LOTT[hely] - KAPOTT[hely]:
            hely = i
    return hely

def kereses(lista, mit):                   # keresés
    for i in range(len(lista)):
        if lista[i] == mit:
            return i
    return -1

main()
