# Sárkányvadászat: körökre osztott játék
import random

print("=== SÁRKÁNYVADÁSZAT ===")
nev = input("A hős neve: ")

elet = 30
sarkany = 40
ital = 2
kor = 0

while elet > 0 and sarkany > 0:
    kor += 1
    print()
    print(f"{kor}. kör | {nev}: {elet} élet, {ital} ital | sárkány: {sarkany}")

    valasz = input("1 - támadás, 2 - gyógyital: ")
    while valasz != "1" and valasz != "2":
        valasz = input("Csak 1 vagy 2 lehet: ")

    if valasz == "1":
        sebzes = random.randint(4, 10)
        sarkany -= sebzes
        print(f"Megsebezted: -{sebzes}")
    elif ital > 0:
        ital -= 1
        elet += 12
        print("Ittál egy gyógyitalt: +12 élet")
    else:
        print("Üres az üveg! Elvesztegetted a kört.")

    if sarkany > 0:
        tuz = random.randint(2, 8)
        elet -= tuz
        print(f"A sárkány tüzet okád: -{tuz}")

print()
if sarkany <= 0:
    print(f"{nev} legyőzte a sárkányt {kor} kör alatt!")
else:
    print("A sárkány győzött. Próbáld újra!")
