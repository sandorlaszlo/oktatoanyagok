# Osztálykirándulás szervezése: kiválogatás, különbség, metszet, unió, rendezés

OSZTALY = ["Anna", "Bence", "Csilla", "Dani", "Emma", "Feri", "Gréta", "Huba"]
JELENTKEZETT = ["Dani", "Anna", "Gréta", "Bence", "Emma"]
BEFIZETES = [12000, 15000, 15000, 5000, 15000]       # a jelentkezők sorrendjében
AR = 15000

KAJAK = ["Anna", "Dani", "Emma"]
MUZEUM = ["Gréta", "Emma", "Bence", "Anna"]

def main():
    print("Nem jön:", kulonbseg(OSZTALY, JELENTKEZETT))

    print("Tartozók:")
    for h in tartozok(BEFIZETES, AR):
        print(f"  {JELENTKEZETT[h]}: {AR - BEFIZETES[h]} Ft")

    print("Mindkét program:", metszet(KAJAK, MUZEUM))
    print("Csak kajak:", kulonbseg(KAJAK, MUZEUM))

    nevsor = unio(KAJAK, MUZEUM)
    rendez(nevsor)
    print("Névsor a buszhoz:", nevsor)

def kulonbseg(a, b):
    uj = []
    for x in a:
        if x not in b:
            uj.append(x)
    return uj

def metszet(a, b):
    uj = []
    for x in a:
        if x in b:
            uj.append(x)
    return uj

def unio(a, b):
    uj = a.copy()
    for x in b:
        if x not in a:
            uj.append(x)
    return uj

def tartozok(befizetes, ar):
    """Azoknak az indexe, akik még nem fizették ki a teljes árat."""
    helyek = []
    for i in range(len(befizetes)):
        if befizetes[i] < ar:
            helyek.append(i)
    return helyek

def rendez(lista):
    for i in range(len(lista) - 1):
        hely = i
        for j in range(i + 1, len(lista)):
            if lista[j] < lista[hely]:
                hely = j
        lista[i], lista[hely] = lista[hely], lista[i]

main()
