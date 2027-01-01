# Kockapárbaj a gép ellen: minden fordulóban a nagyobb dobás nyer
import random

print("=== KOCKAPÁRBAJ ===")
nev = input("Neved: ")
fordulok = int(input("Hány forduló legyen? "))
print()

# Gyűjtők: indulóértékek
sajat_pont = 0
gep_pont = 0
dobasok_osszege = 0
legjobb = 0              # a kockán nincs 1-nél kisebb, ezért a 0 itt jó

for i in range(1, fordulok + 1):
    sajat = random.randint(1, 6)
    gep = random.randint(1, 6)

    if sajat > gep:
        sajat_pont += 1
        eredmeny = "tiéd"
    elif gep > sajat:
        gep_pont += 1
        eredmeny = "a gépé"
    else:
        eredmeny = "döntetlen"

    dobasok_osszege += sajat
    if sajat > legjobb:
        legjobb = sajat
    print(f"{i}. forduló: {sajat} - {gep}  {eredmeny}")

print()
print(f"Végeredmény: {nev} {sajat_pont} - {gep_pont} gép")
if fordulok > 0:
    print(f"Dobásaid átlaga: {dobasok_osszege / fordulok:.2f}, a legjobb: {legjobb}")

if sajat_pont > gep_pont:
    print("Nyertél!")
elif sajat_pont < gep_pont:
    print("A gép nyert. Visszavágó?")
else:
    print("Döntetlen!")
