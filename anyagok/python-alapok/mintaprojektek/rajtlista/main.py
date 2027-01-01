# Rajtlista: futóverseny a nevezéstől az eredményhirdetésig
import random

print("=== FUTÓVERSENY ===")

# 1. Nevezés: mindenki csak egyszer
nevek = []
nev = input("Név (Enter = vége): ")
while nev != "":
    if nev in nevek:
        print("  Már nevezett.")
    else:
        nevek.append(nev)
    nev = input("Név (Enter = vége): ")

if len(nevek) < 3:
    print("Legalább három futó kell.")
else:
    # 2. Rajtsorrend
    random.shuffle(nevek)
    print()
    print("Rajtsorrend:")
    for rajtszam, nev in enumerate(nevek, 1):
        print(f"{rajtszam:>3}. {nev}")

    # 3. Időeredmények (másodperc), a két lista indexe összetartozik
    idok = []
    for nev in nevek:
        idok.append(random.randint(700, 1100) / 10)

    print()
    print("Idők:")
    for i in range(len(nevek)):
        print(f"  {nevek[i]}: {idok[i]} mp")

    # 4. Dobogó: a rendezett idők első három helye
    print()
    print("Eredmény:")
    legjobbak = sorted(idok)[:3]
    for hely, ido in enumerate(legjobbak, 1):
        print(f"  {hely}. {nevek[idok.index(ido)]} ({ido} mp)")

    atlag = sum(idok) / len(idok)
    print(f"Átlagidő: {atlag:.1f} mp")
